using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Diagnostics;

internal sealed partial class PetWindow
{
    static Point? TestPosition;
    static readonly string folder=AppDomain.CurrentDomain.BaseDirectory;
    internal static void Log(string s){File.AppendAllText(folder+"window-test.log",s+Environment.NewLine);}
    void Check(bool success,string name){
        if(!success)throw new Exception(name);
        Log("PASS "+name);
    }
    void Item(string header){
        var item=view.ContextMenu.Items.OfType<MenuItem>().Single(i=>(string)i.Header==header);
        item.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent,item));
    }
    void Click(int count,bool up=false) {
        var e=new MouseButtonEventArgs(Mouse.PrimaryDevice,Environment.TickCount,MouseButton.Left);
        e.RoutedEvent=up?UIElement.MouseLeftButtonUpEvent:UIElement.MouseLeftButtonDownEvent;
        typeof(MouseButtonEventArgs).GetProperty("ClickCount").SetValue(e,count,null);
        view.RaiseEvent(e);
    }
    void Screen(string file){
        var b=new RenderTargetBitmap(252,244,96,96,PixelFormats.Pbgra32);
        b.Render(view);Stage.Save(b,folder+"live/"+file+".png");
    }
    void SnapPanel(string key){
        panel.UpdateLayout();
        var pic=new RenderTargetBitmap((int)panel.ActualWidth*2,(int)panel.ActualHeight*2,192,192,PixelFormats.Pbgra32);
        pic.Render(panel);Stage.Save(pic,folder+"live/"+key+".png");
    }
    internal static BitmapSource CoverSample(){
        // Synthetic artwork, only linked into this test executable.
        return Stage.Render(100,100,dc=>{
            var sky=new LinearGradientBrush(Color.FromRgb(41,43,86),Color.FromRgb(244,161,159),84);
            dc.DrawRectangle(sky,null,new Rect(0,0,100,100));
            dc.DrawEllipse(Brushes.OldLace,null,new Point(63,35),16,16);
            for(int j=0;j<37;j++)dc.DrawEllipse(Brushes.Linen,null,new Point(6+(j*53)%89,5+(j*j*11)%46),.4,.4);
            dc.DrawGeometry(new SolidColorBrush(Color.FromRgb(107,84,132)),null,Geometry.Parse("M0,43 L16,54 28,50 55,64 84,48 103,54 V100 H0 Z"));
            dc.DrawGeometry(new SolidColorBrush(Color.FromRgb(51,45,91)),null,Geometry.Parse("M0,64 L20,60 39,71 65,67 82,54 100,54 V100 H0 Z"));
            dc.DrawGeometry(new SolidColorBrush(Color.FromRgb(228,159,174)),null,Geometry.Parse("M0,74 H100 V100 H0 Z"));
            dc.DrawGeometry(new SolidColorBrush(Color.FromRgb(40,33,66)),null,Geometry.Parse("M0,69 L20,75 33,79 17,80 63,89 85,85 100,83 V100 H0 Z"));
            for(int j=0;j<7;j++)dc.DrawRectangle(Brushes.PeachPuff,null,new Rect(58+j%3,75+j*1.62,11-j, .85));
        });
    }
    async Task MusicTest(){
        Item("回到待机");Actor.Paused=true;
        TestPosition=view.PointToScreen(new Point(-50,-50));
        var art=CoverSample();
        int index=0,commands=0;
        bool playing=true,missing=false;
        ReadMock=()=>Task.FromResult(missing?new MusicState{Message="请在网易云音乐中播放歌曲"}:new MusicState{
            Available=true,Title=index==0?"月光落在杯沿":index>0?"一首有着很长很长名字的测试歌曲":"晚风",
            Artist=index==0?"梵醺儿 · 夜航":"测试歌手",Cover=index==0?art:null,
            Playing=playing,CanPrevious=true,CanToggle=true,CanNext=true});
        CommandMock=async key=>{
            ++commands;await Task.Delay(55);
            if(key==0)playing=!playing;else index+=key;
            return true;
        };
        await Task.Delay(500);
        Check(!CardOpen,"starts hidden");
        TestPosition=view.PointToScreen(new Point(126,93));await Task.Delay(390);
        Check(CardOpen&&panel.Toggle.IsEnabled&&panel.IsVisible,"interactive panel");
        var from=TestPosition.Value;
        var to=panel.Toggle.PointToScreen(new Point(19,19));
        for(int i=1;i<=44;i++){
            TestPosition=from+(to-from)*(i/44.0);await Task.Delay(42);
            if(!CardOpen)throw new Exception("lost slow pointer at step "+i);
        }
        await Task.Delay(580);
        Check(CardOpen,"move from pet to music and stay");
        var hwnd=((System.Windows.Interop.HwndSource)PresentationSource.FromVisual(panel)).Handle;
        Check(WindowFromPoint(new System.Drawing.Point((int)to.X,(int)to.Y))==hwnd,"button is not click through");
        var client=panel.PointFromScreen(to);
        Check(panel.InputHitTest(client)!=null,"button hit test");
        SnapPanel("playing");
        Screen("music-pet");
        await PressTransport(panel.Toggle);Check(!playing&&commands==1,"pause");
        SnapPanel("paused");
        await PressTransport(panel.Toggle);Check(playing&&commands==2,"play");
        await PressTransport(panel.Next);Check(index==1&&commands==3,"next");
        SnapPanel("long");
        var label=(TextBlock)((FrameworkElement)panel.Children[0]).FindName("Song");
        await Task.Delay(1700);
        var offset=((TranslateTransform)label.RenderTransform).X;
        Check(!SystemParameters.ClientAreaAnimation||offset<-2,"long title scrolls, respecting Windows motion preferences");
        SnapPanel("long-scroll");
        await PressTransport(panel.Previous);Check(index==0&&commands==4,"previous");
        Check(((TranslateTransform)label.RenderTransform).X==0,"short title rests at origin");
        Check(!Actor.Busy&&!single.IsEnabled&&!dragging,"transport isolated from pet");
        var pending=new TaskCompletionSource<bool>();
        CommandMock=key=>pending.Task;
        panel.Toggle.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,panel.Toggle));
        TestPosition=view.PointToScreen(new Point(-600,-600));await Task.Delay(550);
        Check(!CardOpen,"close with request pending");
        TestPosition=from;await Task.Delay(380);
        Check(CardOpen&&!panel.Toggle.IsEnabled,"new panel waits for previous request");
        pending.SetResult(false);await Task.Delay(420);
        Check(panel.Toggle.IsEnabled&&!Actor.Busy,"stale error does not block re-open");
        missing=true;nextSong=0;await Task.Delay(330);
        Check(!panel.Previous.IsEnabled&&!panel.Toggle.IsEnabled&&!panel.Next.IsEnabled,"no session disables all controls");
        SnapPanel("waiting");
        TestPosition=view.PointToScreen(new Point(-600,-600));await Task.Delay(540);
        Check(!CardOpen,"hidden after leaving both");
        foreach(double factor in new[]{.75,1,1.5}){
            foreach(bool left in new[]{true,false}){
                Resize(factor);Left=left?SystemParameters.WorkArea.Left:SystemParameters.WorkArea.Right-Width;
                Top=left?SystemParameters.WorkArea.Bottom-Height:SystemParameters.WorkArea.Top;Clamp();UpdateLayout();
                await Task.Delay(100);TestPosition=view.PointToScreen(new Point(126*factor,93*factor));
                await Task.Delay(420);Check(CardOpen,"show at edge "+factor);
                var position=panel.PointToScreen(new Point(0,0));
                var end=panel.PointToScreen(new Point(panel.ActualWidth,panel.ActualHeight));
                var area=System.Windows.Forms.Screen.FromHandle(new System.Windows.Interop.WindowInteropHelper(this).Handle).WorkingArea;
                Log("corner "+position+" .. "+end+" work "+area);
                Check(position.X>=area.Left-1&&position.Y>=area.Top-1&&end.X<=area.Right+1&&end.Y<=area.Bottom+1,"inside work area "+left+" "+factor);
                TestPosition=view.PointToScreen(new Point(-600,-600));await Task.Delay(405);
            }
        }
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern IntPtr WindowFromPoint(System.Drawing.Point point);
    async Task PressTransport(Button btn){
        TestPosition=btn.PointToScreen(new Point(btn.ActualWidth/2,btn.ActualHeight/2));
        await Task.Delay(90);
        Check(CardOpen&&btn.IsEnabled,"available button "+btn.Name);
        btn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,btn));
        Check(!btn.IsEnabled,"no second click while pending");
        await Task.Delay(140);
        Check(!btn.IsEnabled,"no double command before refresh");
        await Task.Delay(335);
    }
    internal async Task Test(){
        Directory.CreateDirectory(folder+"live");

        Log("scale="+scale+" WPF="+Width+" x "+Height+" measured="+ActualWidth+" x "+ActualHeight);
        Check(scale==.75&&Math.Abs(ActualWidth-Stage.Width*.75)<1&&Math.Abs(ActualHeight-Stage.Height*.75)<1,"default 75 percent");
        if(Environment.GetCommandLineArgs().Contains("--perf")){await Perf();return;}
        if(Environment.GetCommandLineArgs().Contains("--idlelock")){await TestIdleLock();return;}
        if(Environment.GetCommandLineArgs().Contains("--fullscreen")){await TestFullscreen();return;}
        if(Environment.GetCommandLineArgs().Contains("--reader")){
            Item("回到待机");
            TestPosition=view.PointToScreen(new Point(-20,-20));await Task.Delay(230);
            TestPosition=view.PointToScreen(new Point(126*scale,93*scale));await Task.Delay(1800);
            Check(CardOpen&&panel.IsVisible,"visible in real mode");
            var tree=(FrameworkElement)panel.Children[0];
            var artSlot=(Border)tree.FindName("Art");
            for(int i=0;i<35&&artSlot.Background==null;i++)await Task.Delay(110);
            var brush=artSlot.Background as ImageBrush;
            Check(brush!=null&&((BitmapSource)brush.ImageSource).PixelWidth==192,"full background artwork rendered");
            Check(panel.Toggle.IsEnabled&&panel.Previous.IsEnabled&&panel.Next.IsEnabled,"all background controls enabled");
            Check(((TextBlock)tree.FindName("Song")).Text.Length>0,"track displayed");
            return;
        }
        Resize(1);UpdateLayout();await Task.Delay(150);
        if(Environment.GetCommandLineArgs().Contains("--music")){await MusicTest();return;}
        if(Environment.GetCommandLineArgs().Contains("--all-gaze")){
            track=true;
            TestPosition=view.PointToScreen(new Point(-600,-600));
            Item("回到待机");await Task.Delay(300);
            foreach(string face in new[]{"relaxed","open","shy"}){
                if(face!="relaxed")Item(face=="open"?"随机动作":"Darling · 摸摸头");
                while(Actor.Busy)await Task.Delay(30);
                await Task.Delay(380);
                RestFace required=face=="open"?RestFace.Open:face=="shy"?RestFace.Shy:RestFace.Relaxed;
                Check(Actor.Rest==required,"entry "+face);
                Screen(face+"-eyes5");
                foreach(int j in new[]{0,1,2,3,4,5,6,7,3,7}){
                    double a=j*Math.PI/4;
                    TestPosition=view.PointToScreen(new Point(126+192*Math.Cos(a),97+192*Math.Sin(a)));
                    await Task.Delay(398);
                    var key=Choreography.Directions[j];int cell=key[4]-'1';
                    Check(Actor.Frame==key && Actor.Rest==required && !stage.Live.Turning &&
                        stage.Live.AimX==cell%3-1 && stage.Live.AimY==cell/3-1 &&
                        stage.Live.RestShy==(face=="shy"?1:0) && stage.Live.RestWide==(face=="open"?1:0),
                        "gaze "+face+" "+key);
                    Screen(face+"-"+key);
                }
                TestPosition=view.PointToScreen(new Point(-600,-600));
                await Task.Delay(290);
                Check(Actor.Frame=="idle1" && Actor.Rest==required && !stage.Live.Turning &&
                    stage.Live.AimX==0 && stage.Live.AimY==0,"center "+face);
                Screen(face+"-return");
            }
            return;
        }
        if(Environment.GetCommandLineArgs().Contains("--standby")){
            TestPosition=view.PointToScreen(new Point(126,96));
            track=false;Item("回到待机");
            await Task.Delay(350);
            Check(Actor.Rest==RestFace.Relaxed,"initial relaxed");
            Screen("relaxed");
            foreach(string name in new[]{"open","shy","relaxed-return"}){
                bool pat=name=="shy";
                Item(pat?"Darling · 摸摸头":"随机动作");
                Check(pat?Actor.ActionName=="pat":Choreography.IdleActs.Contains(Actor.ActionName),"start "+name+" via "+Actor.ActionName);
                while(Actor.Busy)await Task.Delay(35);
                await Task.Delay(400);
                Check((name=="shy"?stage.Live.RestShy==1:name=="open"?stage.Live.RestWide==1:stage.Live.RestShy+stage.Live.RestWide==0),"settled "+name);
                Screen(name);
                foreach(double factor in new[]{.75,.9,1,1.25,1.5}){
                    Resize(factor);Clamp();UpdateLayout();
                    Check(Math.Abs(ActualWidth-252*factor)<1 && Math.Abs(ActualHeight-244*factor)<1,"idle window "+name+" "+factor);
                }
                Resize(1);Clamp();UpdateLayout();
            }
            return;
        }
        if(Environment.GetCommandLineArgs().Contains("--pat-start")){
            track=true;
            TestPosition=view.PointToScreen(new Point(-610,-610));
            Item("回到待机");await Task.Delay(360);
            foreach(string face in new[]{"relaxed","open","shy"}){
                if(face=="open"){
                    Actor.RandomAct(watch.ElapsedMilliseconds);
                    Actor.Reset(watch.ElapsedMilliseconds);await Task.Delay(320);
                }
                TestPosition=view.PointToScreen(new Point(260,-42));
                await Task.Delay(364);
                Check(Actor.Look==7,"entry tracking "+face);
                Screen(face+"-before");
                Item("Darling · 摸摸头"); Draw();
                Check(Actor.ActionName=="pat" && Actor.BeforeAction.ToString().ToLowerInvariant()==face,"entry pose "+face);
                Screen(face+"-start");
                TestPosition=view.PointToScreen(new Point(-610,-610));
                await Task.Delay(215);Screen(face+"-approach");
                while(Actor.Busy)await Task.Delay(35);
                await Task.Delay(260);Check(stage.Live.RestShy==1,"settled "+face);
            }
            return;
        }
        if(Environment.GetCommandLineArgs().Contains("--clicks")){

            TestPosition=view.PointToScreen(new Point(126,96));
            Item("回到待机");
            await Task.Delay(130);
            Click(1);Click(1,true);
            await Task.Delay(75);
            Check(single.IsEnabled,"first click waits for double click");
            Click(2);Click(2,true);
            long start=Actor.Started;
            Check(Actor.ActionName=="pat"&&!pressed&&!single.IsEnabled,"double click starts pat and cancels the pending drink");
            await Task.Delay(1600);
            Check(Actor.ActionName=="pat"&&Actor.Started==start,"one pat in progress");
            Screen("double-pat");
            while(watch.ElapsedMilliseconds-Actor.Started<3520)await Task.Delay(16);
            Check(Actor.ActionName=="pat"&&stage.Live.RestShy==1,"A12 immediately on reopening");
            Screen("double-open");
            while(watch.ElapsedMilliseconds-start<4620)await Task.Delay(30);
            Check(Actor.ActionName=="pat" && Actor.Started==start && !single.IsEnabled,"no repeated pat or drink");
            await Task.Delay(420);
            Check(!Actor.Busy&&Actor.ActionName==null,"pat returned to idle");
            Check(Actor.Rest==RestFace.Shy && stage.Live.RestShy==1,"pat settled on A12");
            Screen("double-return");
            Click(1);MovePressedPointer();
            Check(!dragging && Actor.Rest==RestFace.Shy,"simple press keeps shy");
            TestPosition=view.PointToScreen(new Point(126,121));MovePressedPointer();
            await Task.Delay(300);
            Check(dragging&&Actor.Rest!=RestFace.Shy&&stage.Live.RestShy==0,"pickup clears shy");
            Click(1,true);
            await Task.Delay(1120);
            Check(!dragging&&!Actor.Busy&&Actor.Rest!=RestFace.Shy&&stage.Live.RestShy==0,"land stays normal");
            Screen("after-drop");

            Click(1);Click(1,true);
            await Task.Delay(System.Windows.Forms.SystemInformation.DoubleClickTime+200);
            Check(Actor.ActionName=="sip","single click still starts the first drink");
            return;
        }
        if(Environment.GetCommandLineArgs().Contains("--placement")){
            await Task.Delay(360);
            var a=Environment.GetCommandLineArgs();
            var pos=view.PointToScreen(new Point(0,0));
            Check(Math.Abs(pos.X-int.Parse(a[2]))<=1 && Math.Abs(pos.Y-int.Parse(a[3]))<=1,"restored screen position "+pos);
            Check(Math.Abs(scale*100-int.Parse(a[4]))<.01 && Math.Abs(ActualWidth-Stage.Width*scale)<1,"restored scale "+scale);
            TestPosition=view.PointToScreen(new Point(126*scale,96*scale));
            await Task.Delay(290);
            Check(CardOpen,"hover at restored scale");
            {
                Click(1);Click(1,true);Click(2);Click(2,true);
                await Task.Delay(1660);
                Check(!single.IsEnabled && Actor.ActionName=="pat","double click at restored scale");
                Screen("double-small");
                await Task.Delay(3400);
                Check(!Actor.Busy,"idle after pat at restored scale");
            }
            return;
        }
        TestPosition=view.PointToScreen(new Point(0,0));
        await Task.Delay(550);
        Check(!CardOpen,"outside/transparent");
        TestPosition=view.PointToScreen(new Point(126,93));
        await Task.Delay(460);
        Check(CardOpen&&panel.IsVisible&&panel.IsHitTestVisible,"hover popup");
        Log("Music card visible");
        TestPosition=view.PointToScreen(new Point(2,1));
        await Task.Delay(370);
        Check(!CardOpen,"leave");
        Item("回到待机");TestPosition=view.PointToScreen(new Point(220,-45));
        await Task.Delay(220);
        Check(Actor.Frame=="eyes3","upper right");
        Screen("eyes3");
        if(Environment.GetCommandLineArgs().Contains("--gaze-only")){
            foreach(int j in new[]{0,1,2,3,4,5,6,7}){
                double a=j*Math.PI/4;
                TestPosition=view.PointToScreen(new Point(126+193*Math.Cos(a),97+193*Math.Sin(a)));
                await Task.Delay(355);
                var name=Choreography.Directions[j];
                Check(Actor.Frame==name,"direction "+name+" got "+Actor.Frame);
                Screen(name);
            }
            return;
        }
        if(Environment.GetCommandLineArgs().Contains("--c2")){
            TestPosition=view.PointToScreen(new Point(-10,-10));
            Left=SystemParameters.WorkArea.Left+9;Clamp();await Task.Delay(130);
            var initial=new Point(Left,Top);
            var initialSize=new Size(ActualWidth,ActualHeight);
            var menu=view.ContextMenu.Items.OfType<MenuItem>().Single(i=>(string)i.Header=="指定动作");
            var third=menu.Items.OfType<MenuItem>().Single(i=>((string)i.Header).StartsWith("第三杯"));
            third.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent,third));
            int next=0;
            int[] samples={1100,1440,1680,1830,2090,2190,2290,3070,3280,3550,3900,3990,4100,4180,4230,4310,4440,4590,4710,4850,4970,5090,5220,5320,5550,5780};
            double max=0,high=0;
            int hops=0;bool lifted=false;
            while(Actor.ActionName=="wild"){
                await Task.Delay(12);
                long ms=stage.Live.C2Time;
                double air=stage.Live.Body.Air;
                high=Math.Max(high,air);
                if(air>0&&!lifted)hops++;
                lifted=air>0;
                double z=view.RenderTransform.Value.M11;
                max=Math.Max(max,z);
                var bounds=view.TransformToAncestor(this).TransformBounds(new Rect(0,0,view.ActualWidth,view.ActualHeight));
                if(z!=1 || view.RenderTransform.Value.M22!=1 ||
                    Math.Abs(Left-initial.X)>.01 || Math.Abs(Top-initial.Y)>.01 ||
                    Math.Abs(ActualWidth-initialSize.Width)>.01 || Math.Abs(ActualHeight-initialSize.Height)>.01)
                    throw new Exception("C2 changed size or position "+ms);
                if(bounds.Left< -1 || bounds.Top< -1 || bounds.Right>ActualWidth+1 || bounds.Bottom>ActualHeight+1)
                    throw new Exception("viewport clips "+ms+" "+bounds+" window "+ActualWidth+"x"+ActualHeight);
                if(next<samples.Length && ms>=samples[next]){
                    var image=new RenderTargetBitmap((int)Math.Ceiling(ActualWidth),(int)Math.Ceiling(ActualHeight),96,96,PixelFormats.Pbgra32);
                    image.Render(this);
                    Stage.Save(image,folder+"live/c2-"+samples[next]+".png");
                    Log("C2 "+ms+" air "+air+" hip "+stage.Live.Body.Y+" face "+DrinkC2.HeadScale(ms)+" scale "+z+" bounds "+bounds+" at "+Left+","+Top);
                    next++;
                }
            }
            Check(hops==1&&high>7,"one C2 hop, peak "+high);
            Check(max==1&&next==samples.Length,"constant scale and all beats "+max);
            Check(Math.Abs(ActualWidth-initialSize.Width)<.01&&Math.Abs(ActualHeight-initialSize.Height)<.01&&Math.Abs(Left-initial.X)<.01&&Math.Abs(Top-initial.Y)<.01,"restored position and size");
            foreach(double factor in new[]{.75,.9,1,1.25,1.5}){
                Resize(factor);Left=SystemParameters.WorkArea.Right-Width;Top=SystemParameters.WorkArea.Top;Clamp();UpdateLayout();
                var point=new Point(Left,Top);
                var area=new Size(ActualWidth,ActualHeight);
                Actor.Begin("wild",watch.ElapsedMilliseconds-4330);
                Draw();UpdateLayout();
                var rect=view.TransformToAncestor(this).TransformBounds(new Rect(0,0,view.ActualWidth,view.ActualHeight));
                Check(Left+rect.Right<=SystemParameters.WorkArea.Right+1 && Top+rect.Top>=SystemParameters.WorkArea.Top-1,"top right bounds "+factor);
                Check(DrinkC2.HeadScale(stage.Live.C2Time)>1.30 && DrinkC2.Fold(stage.Live.C2Time)<.60 && view.RenderTransform.Value.IsIdentity && ActualWidth==area.Width && ActualHeight==area.Height && Left==point.X && Top==point.Y, "local perspective, fixed window at "+factor);
                var target=view.PointFromScreen(view.PointToScreen(new Point(126*factor,95*factor)));
                Check(Math.Abs(target.X-126*factor)<1 && Math.Abs(target.Y-95*factor)<1,"screen mapping at "+factor);
                Item("回到待机");Draw();UpdateLayout();
                Check(Math.Abs(Left-point.X)<1 && Math.Abs(Top-point.Y)<1 && Math.Abs(ActualWidth-252*factor)<1,"interrupt at "+factor);
            }
            return;
        }
        if(Environment.GetCommandLineArgs().Contains("--hush")){
            Item("回到待机");
            await Task.Delay(90);
            Screen("new-idle");
            Actor.Begin("hush",watch.ElapsedMilliseconds);
            int id=0;
            foreach(int ms in new[]{360,920,1200,1580,1740,2100,2720}){
                while(watch.ElapsedMilliseconds-Actor.Started<ms&&Actor.ActionName=="hush")await Task.Delay(9);
                Check(Actor.ActionName=="hush","hush "+ms);
                Screen("hush-"+(id++));
            }
            await Task.Delay(225);
            Check(Actor.ActionName!="hush","hush return");
            Screen("hush-rest");
            return;
        }
        if(Environment.GetCommandLineArgs().Contains("--alert")){
            TestPosition=view.PointToScreen(new Point(121,104));
            Item("回到待机");
            await Task.Delay(95);
            Screen("rest");
            Actor.Begin("notice",watch.ElapsedMilliseconds);
            await Task.Delay(125);
            Check(Actor.Frame=="idle2","alert, smile");Screen("idle2");
            await Task.Delay(240);
            Check(Actor.Frame=="idle3","alert, round mouth");Screen("idle3");
            await Task.Delay(650);
            Click(1);TestPosition=view.PointToScreen(new Point(121,61));MovePressedPointer();
            await Task.Delay(300);
            Check(dragging&&heading.Suspended(watch.ElapsedMilliseconds)&&!CardOpen,"lift and hold");
            Screen("lift");
            Click(1,true);Check(!dragging&&Actor.ActionName=="land","release and land");
            return;
        }
        TestPosition=view.PointToScreen(new Point(121,104));Click(1);Click(1,true);
        await Task.Delay(System.Windows.Forms.SystemInformation.DoubleClickTime+230);
        Check(Actor.ActionName=="sip","single click");
        Click(1);TestPosition=view.PointToScreen(new Point(58,87));MovePressedPointer();
        Check(dragging&&Actor.ActionName=="left"&&!CardOpen,"drag left");
        TestPosition=view.PointToScreen(new Point(210,88));MovePressedPointer();
        Check(Actor.ActionName=="right","drag right");
        Click(1,true);Check(!dragging&&Actor.ActionName=="land","land");
        Item("回到待机");
        if(Environment.GetCommandLineArgs().Contains("--skip-focus"))Log("Skipped repeat focus test");
        else{
            Click(1);Click(1,true);Click(2);Click(2,true);
            Check(!single.IsEnabled && !pressed && Actor.ActionName=="pat","double click starts pat immediately and cancels single");
            long patStart=Actor.Started;
            while(watch.ElapsedMilliseconds-patStart<1650)await Task.Delay(25);
            Check(!single.IsEnabled && Actor.ActionName=="pat" && Actor.Started==patStart,"pat holds");
            Screen("double-pat");
            while(watch.ElapsedMilliseconds-Actor.Started<3520)await Task.Delay(16);
            Check(Actor.ActionName=="pat"&&stage.Live.RestShy==1,"A12 immediately on reopening");
            Screen("double-open");
            while(watch.ElapsedMilliseconds-patStart<4610)await Task.Delay(25);
            Check(Actor.ActionName=="pat" && Actor.Started==patStart,"pat not interrupted");
            await Task.Delay(415);
            Check(!Actor.Busy && Actor.ActionName==null,"pat returned to idle without a drink");
            Screen("double-return");
            Click(1);MovePressedPointer();
            Check(!dragging && Actor.Rest==RestFace.Shy,"simple press keeps shy");
            TestPosition=view.PointToScreen(new Point(126,121));MovePressedPointer();
            await Task.Delay(300);
            Check(dragging&&Actor.Rest!=RestFace.Shy&&stage.Live.RestShy==0,"pickup clears shy");
            Click(1,true);
            await Task.Delay(1120);
            Check(!dragging&&!Actor.Busy&&Actor.Rest!=RestFace.Shy&&stage.Live.RestShy==0,"land stays normal");
            Screen("after-drop");
        }
        TestPosition=view.PointToScreen(new Point(-625,-510));
        var actions=view.ContextMenu.Items.OfType<MenuItem>().Single(i=>(string)i.Header=="指定动作");
        Check(actions.Items.OfType<MenuItem>().Select(i=>(string)i.Header).SequenceEqual(Choreography.MenuNames)
            && Choreography.MenuNames.Length==15 && !Choreography.MenuNames.Contains("卷耳狂笑"),"15 menu entries, no retired action");
        Item("演示全部动作");
        var order=new List<string>();var captured=new HashSet<string>();
        var t=Stopwatch.StartNew();
        while(Actor.DemoMode&&t.ElapsedMilliseconds<80000){
            if(Actor.ActionName!=order.LastOrDefault()){order.Add(Actor.ActionName);Log("demo "+Actor.ActionName);}
            if(Actor.ActionName!=null&&watch.ElapsedMilliseconds-Actor.Started>480&&!captured.Contains(Actor.ActionName)){captured.Add(Actor.ActionName);Screen(Actor.ActionName);}
            string name=Actor.ActionName;
            if(name=="dance" && stage.Live.Sway!=null){
                int tDance=(int)stage.Live.Elapsed-240;
                if(tDance>=0 && tDance<5000){
                    string part="B02-"+(tDance/500+1).ToString("D2");
                    if(tDance%500>=295 && stage.Live.Body.Lean*(tDance<2500?1:-1)>9 && captured.Add(part)){
                        Log(part+" at "+stage.Live.Elapsed+" ms lean "+stage.Live.Body.Lean);
                        Screen(part);
                    }
                }
            }
            if(name=="deal"||name=="pistols"||name=="pat"||name=="dance"){
                string tag=name+"-"+(stage.Live.Elapsed/100).ToString("D2");
                if(captured.Add(tag))Screen(tag);
            }
            if(name=="tipsy"){
                long raw=watch.ElapsedMilliseconds-Actor.Started;
                string beat=raw>=4110?"out":raw>=3710?"land":raw>=3480?"air":raw>=3300?"launch":raw>=3170?"press":null;
                if(beat!=null && captured.Add("taste-"+beat)){
                    Log("taste "+beat+" "+raw+"ms pose="+stage.Live.Elapsed);
                    Screen("taste-"+beat);
                }
            }
            if(name=="sip"||name=="tipsy"||name=="wild"||name=="dizzy"){
                int at=(int)(watch.ElapsedMilliseconds-Actor.Started);
                if(name=="wild"){
                    long clock=stage.Live.Elapsed;
                    string beat=clock>=1730?"return":clock>=1560?"swallow":clock>=1405?"mouth":clock>=1292?"release":clock>=1020?"pour":null;
                    if(beat!=null && captured.Add("C2-"+beat)){
                        Log("C2 "+beat+" at "+clock+" ms lean "+stage.Live.Body.Lean);
                        Screen("C2-"+beat);
                    }
                }
                if(name=="tipsy" && at>=2000 && at<=3090){
                    string part=stage.Live.SilhouetteMs<0 ? (at<2400?"before":"after") :
                        stage.Live.BlinkB2?"blink":stage.Live.LiftB2?"lift":stage.Live.SilhouetteMs<420?"open":"reopen";
                    if(captured.Add("B2-"+part)){
                        Log("B2 "+part+" at "+at+" ms (silhouette "+stage.Live.SilhouetteMs+")");
                        Screen("B2-"+part);
                    }
                }
                if(name!="dizzy"||at<=1250||at>9760){
                    string label=name+"-"+(at/120).ToString("D2");
                    if(captured.Add(label))Screen(label);
                }
            }
            await Task.Delay(39);
        }
        Check(!Actor.DemoMode&&order.SequenceEqual(Choreography.Demo),"15 live actions "+t.ElapsedMilliseconds+"ms");
    }
}
internal class PreviewWindow {
    [STAThread] static int Main(){
        var app=new Application();
        if(Environment.GetCommandLineArgs().Contains("--host"))return PetWindow.Host(app);
        File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"window-test.log"),"");
        int result=1;
        using(var signal=new EventWaitHandle(false,EventResetMode.AutoReset)){
            var win=new PetWindow(new Stage(),signal);
            win.Title="梵醺儿 1.0.3(N) · 动作核对";
            win.Loaded+=async delegate{
                try{await win.Test();result=0;}
                catch(Exception ex){PetWindow.Log(ex.ToString());}
                finally{win.Close();}
            };
            app.Run(win);
        }
        return result;
    }
}

