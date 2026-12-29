using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using Forms=System.Windows.Forms;

// All three clicks must finish over visible pixels. Input goes through to
// the fullscreen application until the third release, including both edges.
internal sealed class ThreeClicks {
    int count;
    bool down;
    Point origin;
    long previous;
    internal void Reset(){count=0;down=false;}
    internal bool Button(bool press,bool hit,Point p,long now){
        if(!hit){Reset();return false;}
        int limit=Forms.SystemInformation.DoubleClickTime;
        int tolerance=Math.Max(8,Forms.SystemInformation.DoubleClickSize.Width);
        if(press){
            if(down||now-previous>limit||(p-origin).Length>tolerance)Reset();
            if(count==0)origin=p;
            previous=now;down=true;
        }else{
            if(!down||now-previous>limit||(p-origin).Length>tolerance){Reset();return false;}
            down=false;
            if(++count==3){Reset();return true;}
        }
        return false;
    }
}

internal static class Fullscreen {
    [StructLayout(LayoutKind.Sequential)]struct Box {public int left,top,right,bottom;}
    [StructLayout(LayoutKind.Sequential)]struct Position {public int x,y;}
    [StructLayout(LayoutKind.Sequential)]struct Monitor {public int size;public Box bounds,work;public uint flags;}
    [StructLayout(LayoutKind.Sequential)]struct Device {public ushort page,usage;public uint flags;public IntPtr target;}
    [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]static extern IntPtr GetShellWindow();
    [DllImport("user32.dll")]static extern bool IsIconic(IntPtr w);
    [DllImport("user32.dll")]static extern bool IsWindowVisible(IntPtr w);
    [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr w,out Box client);
    [DllImport("user32.dll")]static extern bool ClientToScreen(IntPtr w,ref Position pos);
    [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr w,out int pid);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetClassName(IntPtr w,StringBuilder s,int len);
    [DllImport("user32.dll")]static extern IntPtr MonitorFromWindow(IntPtr w,uint flags);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool GetMonitorInfo(IntPtr h,ref Monitor m);
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")]static extern int Style(IntPtr w,int n);
    [DllImport("user32.dll",EntryPoint="SetWindowLongW")]static extern int Style(IntPtr w,int n,int value);
    [DllImport("user32.dll")]static extern bool RegisterRawInputDevices(ref Device devices,uint count,uint size);
    [DllImport("user32.dll")]static extern uint GetRawInputData(IntPtr handle,uint kind,IntPtr data,ref uint size,uint header);
    [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
    static readonly int self=System.Diagnostics.Process.GetCurrentProcess().Id;
    internal static IntPtr Detect(IntPtr pet,IntPtr previous){
        IntPtr top=GetForegroundWindow();
        int pid;GetWindowThreadProcessId(top,out pid);
        if(pid==self||top==IntPtr.Zero)top=previous;
        if(top==IntPtr.Zero||top==pet||top==GetShellWindow()||IsIconic(top)||!IsWindowVisible(top))return IntPtr.Zero;
        var screen=MonitorFromWindow(pet,2);
        var m=new Monitor{size=Marshal.SizeOf(typeof(Monitor))};
        Position pos=new Position();Box b;
        if(!GetMonitorInfo(screen,ref m)||!GetClientRect(top,out b)||!ClientToScreen(top,ref pos))return IntPtr.Zero;
        var r=m.bounds;
        if(pos.x>r.left+1||pos.y>r.top+1||pos.x+b.right<r.right-1||pos.y+b.bottom<r.bottom-1)return IntPtr.Zero;
        var cls=new StringBuilder(96);GetClassName(top,cls,cls.Capacity);
        switch(cls.ToString()){
            case "Progman":case "WorkerW":case "Shell_TrayWnd":case "Shell_SecondaryTrayWnd":return IntPtr.Zero;
        }
        return top;
    }
    const int passthrough=0x20,noActivate=0x08000000;
    internal static int Initial(IntPtr w){return Style(w,-20)&(passthrough|noActivate);}
    internal static void Mode(IntPtr w,int original,bool full,bool locked){
        int current=Style(w,-20);
        int desired=(current&~(passthrough|noActivate))|original|(full?noActivate:0)|(locked?passthrough:0);
        if(current!=desired)Style(w,-20,desired);
    }
    internal static bool Observe(IntPtr w,bool enable){
        var d=new Device{page=1,usage=2,flags=enable?0x100u:1u,target=enable?w:IntPtr.Zero};
        return RegisterRawInputDevices(ref d,1,(uint)Marshal.SizeOf(typeof(Device)));
    }
    // RAWINPUTHEADER is 24 bytes on the x64 target. Only read mouse button
    // transition flags. No keyboard device, movement history or low-level hook.
    internal static int Flags(IntPtr raw,IntPtr buffer){
        uint bytes=64;
        if(GetRawInputData(raw,0x10000003,buffer,ref bytes,24)==UInt32.MaxValue||bytes<30||Marshal.ReadInt32(buffer)!=0)return 0;
        return Marshal.ReadInt16(buffer,28);
    }
    internal static bool Held(){return GetAsyncKeyState(1)<0;}
}

internal sealed partial class PetWindow {
    readonly ThreeClicks gesture=new ThreeClicks();
    IntPtr petHandle,game,rawMemory;
    HwndSource messages;
    int previousFlags;
    long lastUse,nextProbe;
    bool locked,observing,held,afterUnlock;
    void InitLock(){
        petHandle=new WindowInteropHelper(this).Handle;
        previousFlags=Fullscreen.Initial(petHandle);
        messages=HwndSource.FromHwnd(petHandle);
        rawMemory=Marshal.AllocHGlobal(64);
        messages.AddHook(HandleInput);
        view.PreviewMouseDown+=delegate{Touch();};
        view.PreviewMouseUp+=delegate{Touch();};
        panel.PreviewMouseDown+=delegate{Touch();};
        panel.PreviewMouseUp+=delegate{Touch();};
        panel.PreviewMouseWheel+=delegate{Touch();};
        view.ContextMenu.PreviewMouseDown+=delegate{Touch();};
        view.ContextMenu.PreviewKeyDown+=delegate{Touch();};
        view.ContextMenu.ContextMenuOpening+=delegate{Touch();};
        UpdateLock(watch.ElapsedMilliseconds);
    }
    void DisposeLock(){
        if(observing)Fullscreen.Observe(petHandle,false);
        if(messages!=null&&!messages.IsDisposed)messages.RemoveHook(HandleInput);
        if(rawMemory!=IntPtr.Zero)Marshal.FreeHGlobal(rawMemory);
        rawMemory=IntPtr.Zero;
    }
    void Touch(){if(!locked&&game!=IntPtr.Zero)lastUse=watch.ElapsedMilliseconds;}
    void SetLock(bool value,long now){
        locked=value;
        lastUse=now;gesture.Reset();afterUnlock=false;
        if(value){
            single.Stop();
            if(dragging)Land();
            pressed=false;
            view.ReleaseMouseCapture();
            view.ContextMenu.IsOpen=false;
            if(panel.IsMouseCaptureWithin)Mouse.Capture(null);
            hud.PopupAnimation=System.Windows.Controls.Primitives.PopupAnimation.None;
            HideCard();
        }else{
            hud.PopupAnimation=System.Windows.Controls.Primitives.PopupAnimation.Fade;
            afterUnlock=game!=IntPtr.Zero;
            gate.Reset(new Point(-100000,-100000));
        }
        Fullscreen.Mode(petHandle,previousFlags,game!=IntPtr.Zero,value);
        if(observing&&!value){Fullscreen.Observe(petHandle,false);observing=false;}
        if(value&&!observing){held=Fullscreen.Held();observing=Fullscreen.Observe(petHandle,true);}
    }
    void UpdateLock(long now){
        if(now>=nextProbe){
            nextProbe=now+90;
            var next=Fullscreen.Detect(petHandle,game);
            if(next!=game){
                game=next;SetLock(game!=IntPtr.Zero,now);
            }
        }
        if(game==IntPtr.Zero)return;
        if(locked&&!observing){
            bool downNow=Fullscreen.Held();
            if(held!=downNow){held=downNow;ButtonEdge(held,now);}
        }else if(!locked){
            if(pressed||panel.IsMouseCaptureWithin)lastUse=now;
            if(now-lastUse>=10000)SetLock(true,now);
        }
    }
    void ButtonEdge(bool press,long now){
        if(!locked||closed||!view.IsLoaded)return;
        var cursor=Pointer();
        Point at=view.PointFromScreen(cursor);
        bool hit=stage.Hit(null,at.X/scale,at.Y/scale);
        if(gesture.Button(press,hit,cursor,now)&&Fullscreen.Detect(petHandle,game)==game)SetLock(false,now);
    }
    IntPtr HandleInput(IntPtr w,int msg,IntPtr wp,IntPtr lp,ref bool handled){
        if(closed)return IntPtr.Zero;
        if(msg==0x21&&game!=IntPtr.Zero){handled=true;return new IntPtr(locked?4:3);}
        if(msg==0xff&&locked&&observing){
            int flags=Fullscreen.Flags(lp,rawMemory);
            if((flags&0x3fc)!=0)gesture.Reset();
            if((flags&1)!=0)ButtonEdge(true,watch.ElapsedMilliseconds);
            if((flags&2)!=0)ButtonEdge(false,watch.ElapsedMilliseconds);
        }
        return IntPtr.Zero;
    }
}
