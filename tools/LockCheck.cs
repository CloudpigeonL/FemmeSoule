#if TEST_WINDOW
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Forms=System.Windows.Forms;
using Pt=System.Drawing.Point;
internal sealed partial class PetWindow {
    [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr w);
    [DllImport("user32.dll")]static extern void mouse_event(uint f,uint x,uint y,uint d,UIntPtr extra);
    [DllImport("user32.dll")]static extern bool PostMessage(IntPtr w,uint m,IntPtr a,IntPtr b);
    internal static int Host(Application app){
        var w=new Window{Title="音乐桌宠 · 全屏交互测试",Left=0,Top=0,Width=SystemParameters.PrimaryScreenWidth,Height=SystemParameters.PrimaryScreenHeight,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,ShowInTaskbar=true,
            Background=new SolidColorBrush(Color.FromRgb(43,35,52)),Content=new TextBlock{Foreground=Brushes.White,Text="梵醺儿  ·  全屏点击测试    /    数秒后自动退出",FontSize=20,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}};
        int hits=0;
        w.MouseLeftButtonDown+=delegate{hits++;};
        w.Loaded+=async delegate{
            w.Activate();SetForegroundWindow(new WindowInteropHelper(w).Handle);
            await Task.Delay(8500);if(w.IsLoaded)w.Close();
        };
        app.Run(w);return hits;
    }
    void TestClock(){
        var body=(FrameworkElement)panel.Children[0];
        var date=(TextBlock)body.FindName("LocalDate");
        var day=(TextBlock)body.FindName("Weekday");
        var time=(TextBlock)body.FindName("LocalClock");
        panel.SetLocalTime(new DateTime(2026,12,31,23,59,59));
        Check(date.Text=="2026年12月31日"&&day.Text=="星期四"&&time.Text=="23:59:59","before year change");
        panel.SetLocalTime(new DateTime(2027,1,1,0,0,0));
        Check(date.Text=="2027年1月1日"&&day.Text=="星期五"&&time.Text=="00:00:00","midnight");
        Check(((BitmapSource)((Image)body.FindName("PlayerLogo")).Source).PixelWidth==96,"embedded application icon");
        panel.SetLocalTime(DateTime.Now);
    }
    async Task PressHost(IntPtr host,Pt at){
        if(GetForegroundWindow()!=host||Forms.Cursor.Position!=at||WindowFromPoint(at)!=host)
            throw new Exception("input target changed, aborted");
        mouse_event(2,0,0,0,UIntPtr.Zero);
        await Task.Delay(54);
        mouse_event(4,0,0,0,UIntPtr.Zero);
        await Task.Delay(58);
    }
    async Task TestIdleLock(){
        TestClock();
        Item("回到待机");Actor.Paused=true;await Task.Delay(220);
        var g=new ThreeClicks();
        Func<int,bool,bool> click=(int ms,bool hit)=>{
            g.Button(true,hit,new Point(44,50),ms);return g.Button(false,hit,new Point(44,50),ms+25);
        };
        Check(!click(0,true)&&!click(80,false)&&!click(160,true)&&!click(240,true),"off-body click cancels sequence");
        Check(!click(5300,true)&&!click(5380,true)&&click(5460,true),"slow clicks expire");
        Check(!stage.Hit(null,1,1)&&stage.Hit(null,126,90),"silhouette excludes transparent corner");
        ReadMock=()=>Task.FromResult(new MusicState{Available=true,Title="窗口自测",CanToggle=true});
        nextProbe=long.MaxValue;game=petHandle;
        TestPosition=view.PointToScreen(new Point(126*scale,90*scale));
        SetLock(false,watch.ElapsedMilliseconds);
        await Task.Delay(350);
        Check(CardOpen,"card after unlock");
        Touch();
        long start=lastUse;
        while(watch.ElapsedMilliseconds-start<11000&&!locked)await Task.Delay(15);
        long elapsed=watch.ElapsedMilliseconds-start;
        Check(locked&&!CardOpen&&elapsed>=10000&&elapsed<10600,"real idle relock in "+elapsed+"ms with cursor resting on pet");
        game=IntPtr.Zero;SetLock(false,watch.ElapsedMilliseconds);
    }
    async Task TestFullscreen(){
        TestClock();
        ReadMock=()=>Task.FromResult(new MusicState{Available=true,Title="本机测试",CanToggle=true});
        Left=SystemParameters.PrimaryScreenWidth*.2;Top=SystemParameters.PrimaryScreenHeight*.22;
        Item("回到待机");Actor.Paused=true;UpdateLayout();
        await Task.Delay(460);
        var cursor=Forms.Cursor.Position;
        var target=view.PointToScreen(new Point(126*scale,90*scale));
        var at=new Pt((int)target.X,(int)target.Y);
        var child=Process.Start(new ProcessStartInfo{FileName=System.Reflection.Assembly.GetExecutingAssembly().Location,Arguments="--host",UseShellExecute=false});
        IntPtr h=IntPtr.Zero;
        try{
            for(int i=0;i<30;i++){await Task.Delay(85);child.Refresh();h=child.MainWindowHandle;if(h!=IntPtr.Zero&&game==h&&locked)break;}
            if(h==IntPtr.Zero)throw new Exception("No test host, exited="+child.HasExited+" game="+game+" fg="+GetForegroundWindow());
            Log("locked="+locked+" raw="+observing+" game="+game+" host="+h+" top="+GetForegroundWindow());
            Check(game==h&&locked,"automatic foreground fullscreen lock");
            Forms.Cursor.Position=at;
            await Task.Delay(325);
            Check(!CardOpen&&WindowFromPoint(at)==h,"no hover and real click-through");
            await PressHost(h,at);await PressHost(h,at);
            Check(locked&&!CardOpen,"double stays locked");
            await PressHost(h,at);await Task.Delay(260);
            Check(!locked&&WindowFromPoint(at)==petHandle,"triple unlocks on release");
            Check(CardOpen&&!single.IsEnabled&&Actor.ActionName!="pat","panel reachable without petting or drinking");
            Check(GetForegroundWindow()==h,"foreground preserved");
            lastUse=watch.ElapsedMilliseconds-9300;
            await Task.Delay(150);
            panel.RaiseEvent(new System.Windows.Input.MouseButtonEventArgs(System.Windows.Input.Mouse.PrimaryDevice,Environment.TickCount,System.Windows.Input.MouseButton.Left){RoutedEvent=System.Windows.Input.Mouse.PreviewMouseDownEvent});
            Check(watch.ElapsedMilliseconds-lastUse<160,"panel resets idle timer");
            lastUse=watch.ElapsedMilliseconds-9530;
            await Task.Delay(230);
            Check(!locked,"unlocked before 10 seconds");
            await Task.Delay(450);
            Check(locked&&!CardOpen&&WindowFromPoint(at)==h,"auto-lock after 10 seconds");
        }finally{
            if(Forms.Cursor.Position==at)Forms.Cursor.Position=cursor;
            if(h!=IntPtr.Zero&&!child.HasExited)PostMessage(h,16,IntPtr.Zero,IntPtr.Zero);
        }
        await Task.Delay(420);
        Check(child.HasExited&&child.ExitCode==3,"test host received all three clicks");
        Check(!locked&&game==IntPtr.Zero&&WindowFromPoint(at)==petHandle,"returned to desktop");
        child.Dispose();
    }
}
#endif
