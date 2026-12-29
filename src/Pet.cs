using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Forms=System.Windows.Forms;

internal sealed class HoverGate
{
    readonly int delay;
    internal HoverGate(int leaveDelay=135){delay=leaveDelay;}
    Point? sampled;
    long enter=-1,leave=-1;
    public bool Visible {get;private set;}
    internal bool Over {get;private set;}
    internal bool Moved(Point cursor){return sampled!=cursor;}
    internal void KeepCrossing(){if(Visible)leave=-1;}
    internal void Reset(Point cursor)
    {
        sampled=cursor;enter=leave=-1;Visible=Over=false;
    }
    internal bool Change(long now,Point cursor,bool hit,bool blocked)
    {
        if(blocked){Reset(cursor);return false;}
        // A moving silhouette can change IsMouseOver without a mouse move.
        // Hold the last intentional hit (or miss) through the entire idle cycle.
        if(Moved(cursor)){sampled=cursor;Over=hit;}
        if(Over){
            leave=-1;if(enter<0)enter=now;
            if(now-enter>=100)Visible=true;
        }else{
            enter=-1;if(leave<0)leave=now;
            if(now-leave>=delay)Visible=false;
        }
        return Visible;
    }
}
internal sealed class DragHeading
{
    Vector origin;
    string direction;
    long horizontalAt;
    internal void Reset(){origin=new Vector();direction=null;}
    internal bool Suspended(long now){return direction==null||now-horizontalAt>140;}
    internal string Move(long now,Vector offset)
    {
        // Use accumulated displacement in DIPs so small events at high polling
        // rates still add up. A vertical stroke goes back to the hanging pose.
        var delta=offset-origin;
        if(Math.Abs(delta.Y)>=12 && Math.Abs(delta.Y)>2*Math.Abs(delta.X)){
            direction=null;origin=offset;
        }else if(Math.Abs(delta.X)>=6){
            direction=delta.X>0?"right":"left";horizontalAt=now;origin=offset;
        }
        return direction;
    }
}
internal sealed partial class PetWindow:Window
{
    private readonly PetView view;
    private readonly MusicCard panel;
    private readonly PetUsage usage;
    private readonly Popup hud;
    private readonly Stage stage;
    private readonly EventWaitHandle restore;
    private readonly DispatcherTimer single=new DispatcherTimer();
    private readonly Stopwatch watch=Stopwatch.StartNew();
    private readonly HoverGate gate=new HoverGate(300);
    private readonly DragHeading heading=new DragHeading();
    internal readonly Actor Actor=new Actor();

    private MenuItem onTop;
    private long movedAt=-5000, nextRestore;
    private bool allowCard=true,track=true,dragging,pressed,closed;
    private Point last,down,pos,panelCursor;
    private double scale=.75;
    private string drawn;
    RestFace lastStill=(RestFace)(-1);
    internal bool CardOpen {get{return hud.IsOpen;}}
    private static Point Pointer(){
#if TEST_WINDOW
        if(TestPosition.HasValue)return TestPosition.Value;
#endif
        var p=Forms.Cursor.Position;return new Point(p.X,p.Y);
    }
    internal PetWindow(Stage art,EventWaitHandle signal)
    {
        stage=art;restore=signal;
        Title="梵醺儿 · 音乐桌宠 1.0.3(N)";
        WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;
        AllowsTransparency=true;Background=null;ShowInTaskbar=false;
        ShowActivated=false;Topmost=true;
        Width=Stage.Width*scale;Height=Stage.Height*scale;
        view=new PetView(stage){Cursor=Cursors.Hand};
        RenderOptions.SetBitmapScalingMode(view,BitmapScalingMode.HighQuality);
        Content=view;
        var area=SystemParameters.WorkArea;
        Left=area.Right-Width-9;Top=area.Bottom-Height-8;
        panel=new MusicCard();
        // Prepare the card's text, layout and button templates before hovering.
        panel.Measure(new Size(panel.Width,panel.Height));
        panel.Arrange(new Rect(0,0,panel.Width,panel.Height));
        panel.UpdateLayout();
        usage=new PetUsage();
        panel.Transport+=ControlMusic;

        hud=new Popup{Child=panel,AllowsTransparency=true,StaysOpen=true,Focusable=false,
            IsHitTestVisible=true,PlacementTarget=view,Placement=PlacementMode.Custom,
            PopupAnimation=PopupAnimation.Fade,CustomPopupPlacementCallback=PositionCard};
        view.MouseLeftButtonDown+=Press;
        view.MouseLeftButtonUp+=Release;
        view.MouseMove+=Drag;
        view.LostMouseCapture+=delegate{if(pressed && dragging)Land();pressed=false;};
        BuildMenu();
        single.Interval=TimeSpan.FromMilliseconds(Forms.SystemInformation.DoubleClickTime+12);
        single.Tick+=delegate{single.Stop();if(locked)return;Actor.Drink(watch.ElapsedMilliseconds);Draw();};

        Loaded+=delegate{RestorePlacement();last=Pointer();gate.Reset(last);InitLock();Actor.Begin("bow",watch.ElapsedMilliseconds);clock=new FrameClock(Dispatcher,RenderFrame);};
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged+=OnDisplay;
        Closed+=delegate{
            closed=true;DisposeLock();hud.IsOpen=false;if(clock!=null)clock.Dispose();single.Stop();usage.Dispose();
            Microsoft.Win32.SystemEvents.DisplaySettingsChanged-=OnDisplay;
        };
    }
    private CustomPopupPlacement[] PositionCard(Size c,Size pet,Point ignored)
    {
        // Popup placement sizes may already be scaled on a high-DPI screen.
        // Map the work area into the same units and exclude the taskbar.
        var origin=view.PointToScreen(new Point(0,0));
        var far=view.PointToScreen(new Point(view.ActualWidth,view.ActualHeight));
        double dx=pet.Width/Math.Max(1,far.X-origin.X);
        double dy=pet.Height/Math.Max(1,far.Y-origin.Y);
        var a=Forms.Screen.FromHandle(new WindowInteropHelper(this).Handle).WorkingArea;
        double low=(a.Top-origin.Y)*dy, high=(a.Bottom-origin.Y)*dy-c.Height;
        double left=(a.Left-origin.X)*dx, right=(a.Right-origin.X)*dx-c.Width;
        double y=Math.Max(low,Math.Min(high,(pet.Height-c.Height)/2));
        double x1=-c.Width+pet.Width*.045,x2=pet.Width*.955;
        double x3=Math.Max(left,Math.Min(right,(pet.Width-c.Width)/2));
        double y3=Math.Max(low,Math.Min(high,low<=-c.Height?-c.Height:pet.Height));
        var first=new CustomPopupPlacement(new Point(x1,y),PopupPrimaryAxis.Vertical);
        var second=new CustomPopupPlacement(new Point(x2,y),PopupPrimaryAxis.Vertical);
        var third=new CustomPopupPlacement(new Point(x3,y3),PopupPrimaryAxis.Horizontal);
        if(x1>=left)return new[]{first,second,third};
        if(x2<=right)return new[]{second,first,third};
        return new[]{third,first,second};
    }
    private void OnDisplay(object sender,EventArgs e)
    {
        if(!closed)Dispatcher.BeginInvoke(new Action(delegate{HideCard();Clamp();}));
    }
    // Optional handoff from a running build. The screen origin is in desktop
    // pixels. Keep the hit-test scale synchronized with the WPF control size.
    private void RestorePlacement()
    {
        var args=Environment.GetCommandLineArgs();
        int x,y,percent;
        if(args.Length!=5 || args[1]!="--placement" ||
           !int.TryParse(args[2],out x) || !int.TryParse(args[3],out y) ||
           !int.TryParse(args[4],out percent) ||
           Array.IndexOf(new[]{75,90,100,125,150},percent)<0)return;
        var source=PresentationSource.FromVisual(view);
        if(source==null)return;
        var origin=source.CompositionTarget.TransformFromDevice.Transform(new Point(x,y));
        scale=percent/100.0;
        Width=Stage.Width*scale;Height=Stage.Height*scale;
        Left=origin.X;Top=origin.Y;
        Clamp();
    }
    private void Restore()
    {
        HideCard();var work=SystemParameters.WorkArea;
        Left=work.Right-Width-9;Top=work.Bottom-Height-8;
        Topmost=false;Topmost=true;onTop.IsChecked=true;
        Clamp();Actor.Begin("bow",watch.ElapsedMilliseconds);
    }
    private void Clamp()
    {
        var src=PresentationSource.FromVisual(view);
        if(src==null)return;
        var a=Forms.Screen.FromHandle(new WindowInteropHelper(this).Handle).WorkingArea;
        var m=src.CompositionTarget.TransformFromDevice;
        var lo=m.Transform(new Point(a.Left,a.Top));
        var hi=m.Transform(new Point(a.Right,a.Bottom));
        Left=Math.Max(lo.X,Math.Min(Left,hi.X-Width));Top=Math.Max(lo.Y,Math.Min(Top,hi.Y-Height));
    }
    private void Resize(double factor)
    {
        HideCard();
        double x=Left+Stage.Center*scale,y=Top+Stage.Floor*scale;
        scale=factor;Width=Stage.Width*scale;Height=Stage.Height*scale;
        Left=x-Stage.Center*scale;Top=y-Stage.Floor*scale;Clamp();
    }
    private static MenuItem Add(ItemsControl menu,string name,Action work)
    {
        var it=new MenuItem{Header=name};it.Click+=delegate{work();};
        menu.Items.Add(it);return it;
    }
    private static MenuItem Toggle(ItemsControl menu,string name,bool init,Action<bool> work)
    {
        var it=new MenuItem{Header=name,IsCheckable=true,IsChecked=init};
        it.Click+=delegate{work(it.IsChecked);};menu.Items.Add(it);return it;
    }
    private void BuildMenu()
    {
        var menu=new ContextMenu{FontFamily=new FontFamily("Microsoft YaHei UI"),FontSize=13};
        view.ContextMenu=menu;
        menu.Opened+=delegate{single.Stop();HideCard();};

        Add(menu,"随机动作",delegate{Actor.RandomAct(watch.ElapsedMilliseconds);Draw();});
        Add(menu,"干杯！",delegate{Actor.Drink(watch.ElapsedMilliseconds);});
        Add(menu,"Darling · 摸摸头",delegate{Actor.Begin("pat",watch.ElapsedMilliseconds);});
        Add(menu,"圈圈眼摇摆 ×10",delegate{Actor.Begin("dizzy",watch.ElapsedMilliseconds);});
        Add(menu,"背手小跳 ×10",delegate{Actor.Begin("hops",watch.ElapsedMilliseconds);});
        Add(menu,"连播两段眼神动作",delegate{Actor.Demo(watch.ElapsedMilliseconds,true);});
        Add(menu,"演示全部动作",delegate{Actor.Demo(watch.ElapsedMilliseconds);});
        var choices=new MenuItem{Header="指定动作"};menu.Items.Add(choices);
        for(int i=0;i<Choreography.Demo.Length;i++)
        {
            string name=Choreography.Demo[i];
            Add(choices,Choreography.MenuNames[i],delegate{Actor.Begin(name,watch.ElapsedMilliseconds);});
        }
        Add(menu,"回到待机",delegate{Actor.Reset(watch.ElapsedMilliseconds);});
        menu.Items.Add(new Separator());
        Toggle(menu,"悬停显示音乐面板",true,delegate(bool value){allowCard=value;HideCard();});

        Toggle(menu,"目光跟随鼠标",true,delegate(bool v){track=v;Actor.Reset(watch.ElapsedMilliseconds);});
        Toggle(menu,"暂停自动动作",false,delegate(bool v){Actor.Paused=v;Actor.Reset(watch.ElapsedMilliseconds);});
        onTop=Toggle(menu,"保持置顶",true,delegate(bool v){Topmost=v;});
        var sizes=new MenuItem{Header="大小"};menu.Items.Add(sizes);
        foreach(int n in new[]{75,90,100,125,150}){double f=n/100.0;Add(sizes,n+"%",delegate{Resize(f);});}
        menu.Items.Add(new Separator());
        Add(menu,"退出桌宠",Close);
    }
    private void HideCard()
    {
        gate.Reset(Pointer());hud.IsOpen=false;revision++;
    }
    private void Press(object sender,MouseButtonEventArgs e)
    {
        single.Stop();e.Handled=true;if(locked)return;
        if(e.ClickCount==2){
            pressed=false;dragging=false;
            Actor.Begin("pat",watch.ElapsedMilliseconds);
            Draw();
            return;
        }
        down=last=Pointer();pos=new Point(Left,Top);pressed=true;dragging=false;
#if !TEST_WINDOW
        view.CaptureMouse();
#endif
    }
    private void Drag(object sender,MouseEventArgs e)
    {
        if(!pressed||e.LeftButton!=MouseButtonState.Pressed)return;
        MovePressedPointer();
    }
    private void MovePressedPointer()
    {
        var p=Pointer();var d=PresentationSource.FromVisual(view).CompositionTarget.TransformFromDevice.Transform(p-down);
        if(!dragging && Math.Abs(d.X)<SystemParameters.MinimumHorizontalDragDistance && Math.Abs(d.Y)<SystemParameters.MinimumVerticalDragDistance)return;
        long now=watch.ElapsedMilliseconds;
        bool start=!dragging;
        if(start){dragging=true;HideCard();heading.Reset();}
        string clip=heading.Move(now,d);
        // Keep a looping drag action underneath drag7 even on a vertical pickup.
        if(start||(clip!=null&&Actor.ActionName!=clip))Actor.Begin(clip??"right",now);
        last=p;Left=pos.X+d.X;Top=pos.Y+d.Y;
    }
    private void Land()
    {
        dragging=false;HideCard();Clamp();Actor.Begin("land",watch.ElapsedMilliseconds);
    }
    private void Release(object sender,MouseButtonEventArgs e)
    {
        if(!pressed||locked)return;pressed=false;view.ReleaseMouseCapture();e.Handled=true;
        if(dragging)Land();else single.Start();
    }
    private void Draw()
    {
        long now=watch.ElapsedMilliseconds;
        bool suspended=dragging&&heading.Suspended(now);
        string key=suspended?"drag7":Actor.Frame;
        Actor.UpdateMotion(stage.Live,now,suspended);
        if(stage.Live.Still&&drawn==key&&lastStill==Actor.Rest&&stage.Live.RestSettled)return;
        lastStill=stage.Live.RestSettled?Actor.Rest:(RestFace)(-1);
        drawn=key;TimedDraw();stage.Present(key);Drawn();
    }
    partial void TimedStart();
    partial void TimedStop();
    partial void TimedDraw();
    partial void Drawn();
    private void Run()
    {
        TimedStart();
        long now=watch.ElapsedMilliseconds;
        if(now>=nextRestore){nextRestore=now+400;if(restore.WaitOne(0))Restore();}
        UpdateLock(now);
        bool menu=view.ContextMenu.IsOpen;
        var pointer=Pointer();
        bool blocked=menu||dragging||locked;
        bool hit=false;
        bool onView=view.IsMouseOver||afterUnlock;
        afterUnlock=false;
#if TEST_WINDOW
        onView=onView||TestPosition.HasValue;
#endif
        if(!blocked&&gate.Moved(pointer)&&onView){
            hit=PointerOnPet(pointer);
        }
        bool overControls=CardOpen && InsidePanel(pointer);
        // Keep the controls reachable when a slow pointer passes through
        // the transparent margin of the character, without making it clickable.
        if(CardOpen&&!blocked&&!overControls&&!hit&&pointer!=panelCursor&&MovingToPanel(panelCursor,pointer))
            gate.KeepCrossing();
        panelCursor=pointer;
        bool show=gate.Change(now,pointer,hit||overControls,blocked)&&allowCard;
        if(show!=hud.IsOpen){
            if(show){nextSong=0;nextClock=0;panel.ShowTrack(null);}else revision++;
            hud.IsOpen=show;
        }
        if(show)UpdateMusic(now);
        if(menu&&Actor.ActionName!="pat"&&Actor.ActionName!="hops"&&Actor.ActionName!="dizzy")return;
        bool moving=false;
        if(!locked&&track&&!Actor.Paused&&!pressed&&!dragging&&!Actor.Busy){
            if((pointer-last).Length>3){last=pointer;movedAt=now;}
            if(!gate.Over&&now-movedAt<900){
                var v=view.PointFromScreen(pointer);
                int dir=Choreography.Gaze(v.X/scale-Stage.Center,v.Y/scale-97,Actor.Look);
                if(dir>=0){moving=true;Actor.Seek(dir,now);}
            }
        }
        Actor.Step(now,dragging,moving,gate.Over,pressed||single.IsEnabled||menu);
        Draw();

        TimedStop();
    }
}
internal static class Program
{
    [STAThread]
    public static int Main()
    {
        using(var back=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\FemmeSouleN.Music.Show.1"))
        using(var guard=new Mutex(false,@"Local\FemmeSouleN.Music.1"))
        {
            bool own;
            try{own=guard.WaitOne(0);}catch(AbandonedMutexException){own=true;}
            if(!own){back.Set();return 0;}
            try{return new Application().Run(new PetWindow(new Stage(),back));}
            finally{guard.ReleaseMutex();}
        }
    }
}
