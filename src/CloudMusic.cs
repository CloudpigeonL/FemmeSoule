using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using Windows.Media.Control;
using Windows.Storage.Streams;
using Manager=Windows.Media.Control.GlobalSystemMediaTransportControlsSessionManager;
using Session=Windows.Media.Control.GlobalSystemMediaTransportControlsSession;
using Status=Windows.Media.Control.GlobalSystemMediaTransportControlsSessionPlaybackStatus;

internal sealed class MusicState {
    internal string Title="",Artist="",Message="";
    internal BitmapSource Cover;
    internal bool Available,Playing,CanPrevious,CanToggle,CanNext,Vinyl;
    internal Task<BitmapSource> Pending;
}

// Prefer Windows media controls, then the verified native desktop playback bar.
internal sealed class CloudMusic {
    readonly object sync=new object();
    Task<MusicState> reading;
    string displayedSource;
    IntPtr barHost,recordHost;
    readonly CloudBackground background=new CloudBackground();
    string recordTitle;
    long recordChanged;
    BitmapSource recordCover;
    bool sending;
    string coverKey;
    long coverAt;
    BitmapSource cachedCover;
    const string Missing="请在网易云音乐中播放歌曲";
    const string ReadOnly="网易云音乐未提供系统媒体控制";
    const string Denied="无法读取系统媒体会话";

    internal Task<MusicState> ReadAsync(){
        lock(sync){
            if(reading==null||reading.IsCompleted)reading=Task.Run((Func<Task<MusicState>>)ReadWorker);
            return reading;
        }
    }
    internal Task<bool> PreviousAsync(){return Send(-1);}
    internal Task<bool> ToggleAsync(){return Send(0);}
    internal Task<bool> NextAsync(){return Send(1);}

    // SourceAppUserModelId can be a registered AppID or a complete executable
    // path with a Windows known-folder GUID as the first path component.
    internal static bool IsNetEase(string id){
        if(String.IsNullOrWhiteSpace(id))return false;
        string value=id.Trim().Replace('/','\\').ToLowerInvariant();
        switch(value){
        case "cloudmusic.exe":case "cloudmusic":case "netease.cloudmusic":
        case "netease.cloudmusic.exe":case "netease cloud music":case "网易云音乐":
            return true;
        }
        return value.EndsWith(@"\netease\cloudmusic\cloudmusic.exe",StringComparison.Ordinal)||
               value.EndsWith(@"\cloudmusic\cloudmusic.exe",StringComparison.Ordinal);
    }
    static async Task<Session> Find(string required,CancellationToken token){
        var manager=await Manager.RequestAsync().AsTask(token).ConfigureAwait(false);
        Session best=null;
        int score=-1;
        foreach(var session in manager.GetSessions()){
            try{
                string source=session.SourceAppUserModelId;
                if(!IsNetEase(source)||(required!=null&&!String.Equals(required,source,StringComparison.OrdinalIgnoreCase)))continue;
                var info=session.GetPlaybackInfo();
                if(info==null||info.PlaybackStatus==Status.Closed)continue;
                int priority=info.PlaybackStatus==Status.Playing?3:info.PlaybackStatus==Status.Paused?2:1;
                if(priority>score){best=session;score=priority;}
            }catch(Exception){/* A player can close during enumeration. */}
        }
        return best;
    }
    static bool ToggleAllowed(GlobalSystemMediaTransportControlsSessionPlaybackControls controls,bool playing){
        return controls!=null&&(controls.IsPlayPauseToggleEnabled||(playing?controls.IsPauseEnabled:controls.IsPlayEnabled));
    }
    Task<bool> Send(int key){
        lock(sync){
            if(sending||(displayedSource==null&&barHost==IntPtr.Zero))return Task.FromResult(false);
            sending=true;
            var source=displayedSource;
            var host=barHost;
            return Task.Run(async delegate {
                try{
                    if(source==null){
                        string title;
                        if(FindHost(out title)!=host||ParseTitle(title)==null)return false;
                        if(!CloudBackground.Hidden(host))return CloudBar.Send(host,key);
                        if(!CloudBackground.Send(host,key))return false;
                        background.Changed();
                        await Task.Delay(key==0?300:520).ConfigureAwait(false);
                        return true;
                    }
                    using(var deadline=new CancellationTokenSource(2500))
                        return await SendCore(key,source,deadline.Token).ConfigureAwait(false);
                }catch(Exception){return false;}
                finally{lock(sync)sending=false;}
            });
        }
    }
    static async Task<bool> SendCore(int key,string source,CancellationToken token){
        var session=await Find(source,token).ConfigureAwait(false);
        if(session==null||token.IsCancellationRequested)return false;
        var info=session.GetPlaybackInfo();
        if(info==null||info.Controls==null)return false;
        var c=info.Controls;
        if(key<0)return c.IsPreviousEnabled&&await session.TrySkipPreviousAsync().AsTask(token).ConfigureAwait(false);
        if(key>0)return c.IsNextEnabled&&await session.TrySkipNextAsync().AsTask(token).ConfigureAwait(false);
        bool playing=info.PlaybackStatus==Status.Playing;
        if(!ToggleAllowed(c,playing))return false;
        if(playing&&c.IsPauseEnabled)return await session.TryPauseAsync().AsTask(token).ConfigureAwait(false);
        if(!playing&&c.IsPlayEnabled)return await session.TryPlayAsync().AsTask(token).ConfigureAwait(false);
        return await session.TryTogglePlayPauseAsync().AsTask(token).ConfigureAwait(false);
    }
    async Task<MusicState> ReadWorker(){
        try{
            using(var deadline=new CancellationTokenSource(2600)){
                var state=await FromSession(deadline.Token).ConfigureAwait(false);
                if(state!=null)return state;
            }
            return FromWindow(Missing);
        }catch(Exception){return FromWindow(Denied);}
    }
    async Task<MusicState> FromSession(CancellationToken token){
        var session=await Find(null,token).ConfigureAwait(false);
        if(session==null)return null;
        var id=session.SourceAppUserModelId;
        var info=session.GetPlaybackInfo();
        if(info==null||info.PlaybackStatus==Status.Closed)return null;
        var state=new MusicState{Available=true,Playing=info.PlaybackStatus==Status.Playing};
        var c=info.Controls;
        state.CanToggle=ToggleAllowed(c,state.Playing);
        state.CanPrevious=c!=null&&c.IsPreviousEnabled;
        state.CanNext=c!=null&&c.IsNextEnabled;
        if(!state.CanNext&&!state.CanPrevious&&!state.CanToggle)state.Message=ReadOnly;
        try{
            var track=await session.TryGetMediaPropertiesAsync().AsTask(token).ConfigureAwait(false);
            if(track!=null){
                state.Title=(track.Title??"").Trim();
                state.Artist=(String.IsNullOrWhiteSpace(track.Artist)?track.AlbumArtist??"":track.Artist).Trim();
                if(state.Title.Length!=0)
                    state.Cover=await Cover(track.Thumbnail,id+"\0"+state.Title+"\0"+state.Artist+"\0"+track.AlbumTitle,token).ConfigureAwait(false);
            }
        }catch(Exception){/* Missing metadata must not discard working controls. */}
        if(state.Title.Length==0){
            var window=ReadTitle();
            if(window!=null){state.Title=window.Title;if(state.Artist.Length==0)state.Artist=window.Artist;}
            else if(state.Message.Length==0)state.Message="播放器暂未提供曲目信息";
        }
        lock(sync){displayedSource=id;barHost=IntPtr.Zero;}
        return state;
    }
    async Task<BitmapSource> Cover(IRandomAccessStreamReference art,string key,CancellationToken token){
        long now=Stopwatch.GetTimestamp();
        if(coverKey==key&&cachedCover!=null&&now-coverAt<Stopwatch.Frequency*30L)return cachedCover;
        if(art==null)return null;
        using(var file=await art.OpenReadAsync().AsTask(token).ConfigureAwait(false)){
            ulong size=file.Size;
            if(size==0||size>8*1024*1024)return null;
            using(var reader=new DataReader(file.GetInputStreamAt(0))){
                uint loaded=await reader.LoadAsync((uint)size).AsTask(token).ConfigureAwait(false);
                if(loaded!=size)return null;
                var bytes=new byte[loaded];reader.ReadBytes(bytes);
                var image=Decode(bytes);
                cachedCover=image;coverAt=now;coverKey=key;
                return image;
            }
        }
    }
    internal static BitmapSource Decode(byte[] bytes){
        using(var input=new MemoryStream(bytes,false)){
            var image=new BitmapImage();
            image.BeginInit();
            image.CacheOption=BitmapCacheOption.OnLoad;
            image.CreateOptions=BitmapCreateOptions.IgnoreColorProfile;
            image.StreamSource=input;
            image.DecodePixelWidth=192;
            image.EndInit();
            image.Freeze();
            return image;
        }
    }

    MusicState FromWindow(string message){
        cachedCover=null;coverKey=null;
        string title;
        var host=FindHost(out title);
        var state=ParseTitle(title);
        bool same=host==recordHost&&title==recordTitle;
        long now=Stopwatch.GetTimestamp();
        if(!same)recordChanged=now;
        // The vinyl spins in the client. Refresh once after a track switch,
        // then hold the disc steady rather than sampling a different angle.
        if(state!=null&&same&&recordChanged<0)state.Cover=recordCover;
        bool valid=state!=null&&CloudBar.Read(host,state);
        if(valid&&recordChanged>=0&&now-recordChanged>Stopwatch.Frequency)recordChanged=-1;
        if(!valid&&state!=null){
            state.Message="暂时无法识别网易云播放栏";
            if(same){state.Cover=recordCover;state.Vinyl=recordCover!=null;}
            valid=background.Read(host,state);
        }
        if(valid||host!=recordHost||title!=recordTitle){
            recordHost=host;recordTitle=title;recordCover=valid?state.Cover:null;
        }
        if(state!=null&&CloudBackground.Hidden(host))background.Attach(state);
        lock(sync){displayedSource=null;barHost=valid?host:IntPtr.Zero;}
        return state??new MusicState{Message=message};
    }
    static class NetEaseWindows {
        internal delegate bool Handler(IntPtr hwnd,IntPtr data);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        internal static extern bool EnumWindows(Handler handler,IntPtr data);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        internal static extern uint GetWindowThreadProcessId(IntPtr hwnd,out int pid);
        [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
        internal static extern int GetClassName(IntPtr hwnd,System.Text.StringBuilder buffer,int length);
        [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
        internal static extern int GetWindowText(IntPtr hwnd,System.Text.StringBuilder buffer,int length);
    }
    // MainWindowHandle can be the lyrics overlay. Enumerate top-level windows
    // even when hidden in the tray and never target the icon or lyrics window.
    internal static IntPtr FindHost(out string title){
        title="";
        IntPtr host=IntPtr.Zero;
        int hostPid=0;
        string caption="",trayCaption="";
        var icons=new System.Collections.Generic.Dictionary<int,string>();
        try{
            var players=Process.GetProcessesByName("cloudmusic");
            try{
                if(players.Length==0)return IntPtr.Zero;
                var identities=new System.Collections.Generic.Dictionary<int,Process>();
                foreach(var p in players)identities[p.Id]=p;
                var trusted=new System.Collections.Generic.HashSet<int>();
                var buffer=new System.Text.StringBuilder(1024);
                NetEaseWindows.EnumWindows(delegate(IntPtr window,IntPtr data){
                    try{
                        int pid;
                        Process p;
                        NetEaseWindows.GetWindowThreadProcessId(window,out pid);
                        if(!identities.TryGetValue(pid,out p))return true;
                        if(NetEaseWindows.GetClassName(window,buffer,buffer.Capacity)==0)return true;
                        string kind=buffer.ToString();
                        if(kind!="OrpheusBrowserHost"&&kind!="icon")return true;
                        if(!trusted.Contains(pid)){
                            var binary=p.MainModule;
                            var info=binary.FileVersionInfo;
                            if(!String.Equals(binary.ModuleName,"cloudmusic.exe",StringComparison.OrdinalIgnoreCase)||
                               !String.Equals(info.CompanyName,"NetEase",StringComparison.OrdinalIgnoreCase)||
                               !(String.Equals(info.ProductName,"NetEase Cloud Music",StringComparison.OrdinalIgnoreCase)||
                                 info.ProductName=="网易云音乐"))return true;
                            trusted.Add(pid);
                        }
                        string text=NetEaseWindows.GetWindowText(window,buffer,buffer.Capacity)>0?buffer.ToString().Trim():"";
                        if(kind=="icon"){
                            if(ParseTitle(text)!=null){
                                icons[pid]=text;
                                if(trayCaption.Length==0)trayCaption=text;
                            }
                        }else if(host==IntPtr.Zero||ParseTitle(text)!=null){
                            host=window;hostPid=pid;caption=text;
                        }
                    }catch(Exception){/* The playback process may have exited. */}
                    return true;
                },IntPtr.Zero);
                if(host==IntPtr.Zero){title=trayCaption;return host;}
                int check;
                NetEaseWindows.GetWindowThreadProcessId(host,out check);
                if(check!=hostPid||identities[hostPid].HasExited)return IntPtr.Zero;
                string icon;
                title=ParseTitle(caption)==null&&icons.TryGetValue(hostPid,out icon)?icon:caption;
                return host;
            }finally{foreach(var p in players)p.Dispose();}
        }catch(Exception){return IntPtr.Zero;}
    }
    static MusicState ReadTitle(){
        string title;
        FindHost(out title);
        return ParseTitle(title);
    }
    internal static MusicState ParseTitle(string raw){
        string title=(raw??"").Trim();
        foreach(string suffix in new[]{" - 网易云音乐"," - NetEase Cloud Music"}){
            if(title.EndsWith(suffix,StringComparison.OrdinalIgnoreCase))title=title.Substring(0,title.Length-suffix.Length).Trim();
        }
        int split=title.LastIndexOf(" - ",StringComparison.Ordinal);
        if(split<=0||split+3>=title.Length)return null;
        string song=title.Substring(0,split).Trim(),artist=title.Substring(split+3).Trim();
        if(song=="网易云音乐"||song.Length==0||artist.Length==0)return null;
        return new MusicState{Available=true,Title=song,Artist=artist,Message=ReadOnly};
    }
}

