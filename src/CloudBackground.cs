using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Media.Imaging;
using System.Web.Script.Serialization;

internal sealed class CloudBackground {
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr w,out int pid);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll",SetLastError=true)] static extern bool RegisterHotKey(IntPtr w,int id,uint mods,uint key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr w,int id);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    [StructLayout(LayoutKind.Explicit,Size=40)]
    struct Input {
        [FieldOffset(0)] public uint type;
        [FieldOffset(8)] public ushort code;
        [FieldOffset(12)] public uint flags;
    }
    [DllImport("user32.dll")] static extern uint SendInput(uint count,Input[] array,int size);
    internal static bool Hidden(IntPtr h){return h!=IntPtr.Zero&&(IsIconic(h)||!IsWindowVisible(h));}

    // Only the default NetEase combinations, never global media keys. Do not
    // type into the foreground window if the shortcut isn't registered.
    static bool Bound(uint key){
        const int testId=0x3725;
        if(!RegisterHotKey(IntPtr.Zero,testId,3,key))return Marshal.GetLastWin32Error()==1409;
        UnregisterHotKey(IntPtr.Zero,testId);
        return false;
    }
    static bool Ready(){return Bound(80)&&Bound(37)&&Bound(39)&&Bound(38)&&Bound(40);}
    internal static bool Send(IntPtr host,int action){
        string title;
        if(!Hidden(host)||CloudMusic.FindHost(out title)!=host||CloudMusic.ParseTitle(title)==null||!Ready())return false;
        ushort k=(ushort)(action<0?37:action>0?39:80);
        foreach(int key in new int[]{16,17,18,91,92,k})if(GetAsyncKeyState(key)<0)return false;
        ushort[] sequence={17,18,k,k,18,17};
        var data=new Input[sequence.Length];
        for(int i=0;i<data.Length;i++)data[i]=new Input{type=1,code=sequence[i],flags=(i>=3?2u:0u)|(k!=80&&sequence[i]==k?1u:0u)};
        return SendInput(6,data,Marshal.SizeOf(typeof(Input)))==6;
    }

    long lastSound;
    string lastSong;
    internal bool Read(IntPtr host,MusicState state){
        if(!Hidden(host))return false;
        int pid;GetWindowThreadProcessId(host,out pid);
        string exe;
        try{using(var p=Process.GetProcessById(pid))exe=p.MainModule.FileName;}catch(Exception){return false;}
        int level=PlayerAudio.Active(exe);
        if(level>0)lastSound=Stopwatch.GetTimestamp();
        bool same=lastSong==state.Title;
        lastSong=state.Title;
        state.Playing=level>0||(same&&lastSound!=0&&Stopwatch.GetTimestamp()-lastSound<Stopwatch.Frequency*0.75);
        bool bound=Ready();
        state.CanNext=state.CanPrevious=state.CanToggle=bound;
        state.Message=bound?"":"请启用网易云默认全局快捷键";
        return bound;
    }
    internal void Changed(){lastSound=0;}

    // Only use the cover of an exact title/artist match. Do not transmit track
    // names or send player cookies. The cache is memory-only and bounded.
    static readonly string queue=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Netease","CloudMusic","webdata","file","playingList");
    public class Artist { public string name {get;set;} }
    public class Album { public string picUrl {get;set;} public string cover {get;set;} }
    public class Track { public string name {get;set;} public Artist[] artists {get;set;} public Album album {get;set;} }
    public class Entry { public Track track {get;set;} }
    public class QueueData { public Entry[] list {get;set;} }
    readonly Dictionary<string,string> album=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
    DateTime stamp;
    string current;
    Task<BitmapSource> inFlight;
    long retry;
    readonly Dictionary<string,BitmapSource> art=new Dictionary<string,BitmapSource>();
    readonly Queue<string> order=new Queue<string>();
    static string Key(string s){return s.Replace(" ","").Replace("、","/").Replace("／","/");}
    string Url(MusicState state){
        var when=File.GetLastWriteTimeUtc(queue);
        if(when!=stamp){
            string json;
            using(var file=new FileStream(queue,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)){
                if(file.Length>32*1024*1024)return null;
                using(var reader=new StreamReader(file))json=reader.ReadToEnd();
            }
            var parser=new JavaScriptSerializer{MaxJsonLength=33554432};
            var list=parser.Deserialize<QueueData>(json).list;
            if(list==null)return null;
            album.Clear();
            foreach(var row in list){
                var t=row==null?null:row.track;
                if(t==null||t.album==null||t.artists==null||String.IsNullOrEmpty(t.name))continue;
                var artists=String.Join("/",Array.ConvertAll(t.artists,a=>a==null?"":a.name));
                var url=t.album.picUrl??t.album.cover;
                if(!String.IsNullOrEmpty(url))album[Key(t.name+" - "+artists)]=url;
            }
            stamp=when;
        }
        string raw;
        if(!album.TryGetValue(Key(state.Title+" - "+state.Artist),out raw))return null;
        Uri uri;
        if(!Uri.TryCreate(raw,UriKind.Absolute,out uri)||!uri.IsDefaultPort||uri.UserInfo.Length>0||
           !(uri.Scheme=="http"||uri.Scheme=="https")||
           !uri.Host.EndsWith(".music.126.net",StringComparison.OrdinalIgnoreCase))return null;
        return "https://"+uri.Host+uri.AbsolutePath+"?param=200y200";
    }
    internal void Attach(MusicState state){
        try{
            string url=Url(state);
            if(url==null)return;
            BitmapSource image;
            if(art.TryGetValue(url,out image)){state.Cover=image;state.Vinyl=false;return;}
            if(current!=url||inFlight==null||(inFlight.IsCompleted&&inFlight.Result==null&&Stopwatch.GetTimestamp()>retry)){
                current=url;
                retry=Stopwatch.GetTimestamp()+Stopwatch.Frequency*12;
                inFlight=Task.Run(()=>Download(url));
            }
            if(inFlight.IsCompleted){
                image=inFlight.Result;
                if(image!=null){
                    if(order.Count>=10)art.Remove(order.Dequeue());
                    art[url]=image;order.Enqueue(url);
                    state.Cover=image;state.Vinyl=false;
                }
            }else state.Pending=inFlight;
        }catch(Exception){/* Client rewrites its queue on track changes. Retry on next poll. */}
    }
    static BitmapSource Download(string url){
        try{
            var request=(HttpWebRequest)WebRequest.Create(url);
            request.AllowAutoRedirect=false;request.UseDefaultCredentials=false;
            request.Timeout=4000;request.ReadWriteTimeout=4000;
            using(var response=(HttpWebResponse)request.GetResponse()){
                if(response.StatusCode!=HttpStatusCode.OK||!response.ContentType.StartsWith("image/")||response.ContentLength>2097152)return null;
                using(var body=response.GetResponseStream())
                using(var ms=new MemoryStream()){
                    int read;var buffer=new byte[8192];
                    while((read=body.Read(buffer,0,buffer.Length))>0){
                        if(ms.Length+read>2097152)return null;
                        ms.Write(buffer,0,read);
                    }
                    return CloudMusic.Decode(ms.ToArray());
                }
            }
        }catch(Exception){return null;}
    }
}
