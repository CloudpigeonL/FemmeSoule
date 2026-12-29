using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

internal sealed partial class PetWindow {
    readonly CloudMusic player=new CloudMusic();
    long nextClock,nextSong;
    bool querying,controlling;
    int revision;
#if TEST_WINDOW
    internal Func<Task<MusicState>> ReadMock {get; set;}
    internal Func<int,Task<bool>> CommandMock {get; set;}
#endif
    bool InsidePanel(Point position){
        if(PresentationSource.FromVisual(panel)==null)return false;
        var at=panel.PointFromScreen(position);
        return panel.IsMouseCaptureWithin ||
            (at.X>=4 && at.Y>=4 && at.X<panel.ActualWidth-4 && at.Y<panel.ActualHeight-4);
    }
    bool MovingToPanel(Point from,Point to){
        if(PresentationSource.FromVisual(panel)==null)return false;
        Point p=panel.PointFromScreen(to),q=panel.PointFromScreen(from);
        if(p.Y<0||p.Y>panel.ActualHeight)return false;
        double half=panel.ActualWidth*.5;
        double distance=Math.Abs(p.X-half);
        return distance<=half+Stage.Width*.52*scale && distance<Math.Abs(q.X-half);
    }
    void UpdateMusic(long time){
        if(time>=nextClock){
            nextClock=time+200;
            panel.SetLocalTime(DateTime.Now);
#if TEST_WINDOW
            panel.SetTime(usage.Total,usage.Session,true);
#else
            panel.SetTime(usage.Total,usage.Session,usage.Saved);
#endif
        }
        if(!querying&&!controlling&&time>=nextSong)ReadSong();
    }
    async void ReadSong(){
        int request=revision;
        querying=true;
        try{
            MusicState current;
#if TEST_WINDOW
            if(ReadMock!=null)current=await ReadMock();
            else
#endif
            current=await player.ReadAsync();
            if(closed||request!=revision)return;
            panel.ShowTrack(current);
            panel.Busy(false);
            nextSong=watch.ElapsedMilliseconds+1300;
            if(current.Pending!=null)UpdateArt(current,request);
        }catch(Exception){
            if(closed||request!=revision)return;
            panel.ShowTrack(new MusicState{Message="暂时无法读取播放信息"});
            panel.Busy(false);
            nextSong=watch.ElapsedMilliseconds+2500;
        }finally{querying=false;}
    }
    async void UpdateArt(MusicState item,int request){
        var image=await item.Pending;
        if(!closed&&CardOpen&&request==revision&&image!=null)panel.ApplyCover(item,image);
    }
    async void ControlMusic(int command){
        if(closed||locked||controlling||!CardOpen)return;
        Touch();
        controlling=true;
        int request=++revision;
        panel.Busy(true);
        bool ok=false;
        try{
#if TEST_WINDOW
            if(CommandMock!=null)ok=await CommandMock(command);
            else
#endif
            ok=await (command<0?player.PreviousAsync():command>0?player.NextAsync():player.ToggleAsync());
        }catch(Exception){ok=false;}
        finally{
            controlling=false;
            if(!closed){
                if(request!=revision||!CardOpen){
                    panel.Busy(false);
                    nextSong=0;
                }else if(ok){
                    // Keep the previous play/pause icon disabled until re-read.
                    nextSong=watch.ElapsedMilliseconds+240;
                }else{
                    panel.Busy(false);
                    panel.ReportFailure();
                    nextSong=watch.ElapsedMilliseconds+1500;
                }
            }
        }
    }
}
