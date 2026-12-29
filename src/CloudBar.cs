using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Media.Imaging;

// NetEase desktop 3.x can play without publishing a Windows media session.
// Only examine the player's own bottom bar. Never look at the desktop, move the
// cursor, take focus, use global keys or write a window image to disk.
internal static class CloudBar {
    [StructLayout(LayoutKind.Sequential)]
    struct Rect { internal int Left,Top,Width,Height; }
    delegate bool Visitor(IntPtr window, IntPtr extra);
    [DllImport("user32.dll")]static extern bool EnumChildWindows(IntPtr parent,Visitor callback,IntPtr param);
    [DllImport("user32.dll")]static extern bool IsWindowVisible(IntPtr host);
    [DllImport("user32.dll")]static extern bool IsIconic(IntPtr host);
    [DllImport("user32.dll")]static extern bool IsWindowEnabled(IntPtr host);
    [DllImport("user32.dll")]static extern bool IsHungAppWindow(IntPtr host);
    [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr host,out Rect rect);
    [DllImport("user32.dll")]static extern IntPtr SetThreadDpiAwarenessContext(IntPtr value);
    [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr hwnd,out int pid);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetClassName(IntPtr hwnd,StringBuilder buf,int n);
    [DllImport("user32.dll")]static extern bool PrintWindow(IntPtr h,IntPtr dc,uint flags);
    [DllImport("user32.dll")]static extern bool PostMessage(IntPtr w,uint msg,IntPtr param,IntPtr pos);

    static IntPtr Renderer(IntPtr host,Rect size){
        IntPtr target=IntPtr.Zero;
        int pid;GetWindowThreadProcessId(host,out pid);
        var name=new StringBuilder(128);
        EnumChildWindows(host,delegate(IntPtr w,IntPtr unused){
            int child;
            Rect r;
            GetWindowThreadProcessId(w,out child);
            if(child==pid&&IsWindowVisible(w)&&GetClassName(w,name,name.Capacity)>0&&
               name.ToString()=="Chrome_RenderWidgetHostHWND"&&GetClientRect(w,out r)&&
               Math.Abs(size.Width-r.Width)<=2&&Math.Abs(size.Height-r.Height)<=2){
                target=w;
                return false;
            }
            return true;
        },IntPtr.Zero);
        return target;
    }
    static bool Red(Color c){return c.R>=155&&c.R-c.G>80&&c.R-c.B>58;}
    static bool White(Color c){return c.G>185&&c.B>185&&c.R>190&&Math.Abs(c.R-c.G)<45;}
    static bool Arrow(Bitmap frame,int x,int y,double scale){
        int lit=0;
        // Contrast between the solid centre of each skip glyph and the bar.
        var bg=frame.GetPixel(x,y+(int)Math.Round(14*scale));
        for(int i=-3;i<=3;i++){
            var glyph=frame.GetPixel(x+(int)Math.Round(i*scale),y);
            if(Math.Abs(glyph.G-bg.G)>70)lit++;
        }
        return lit>=4;
    }
    static BitmapSource Record(Bitmap frame,int y,double scale){
        int radius=(int)Math.Round(29.6*scale),diameter=2*radius;
        int x=(int)Math.Round(59.5*scale);
        if(x<radius||y<radius||y+radius>frame.Height)return null;
        // Mask the original vinyl to keep the player's theme out of the card.
        var pixels=new byte[diameter*diameter*4];
        using(var crop=frame.Clone(new Rectangle(x-radius,y-radius,diameter,diameter),PixelFormat.Format32bppRgb)){
            var bits=crop.LockBits(new Rectangle(0,0,diameter,diameter),ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb);
            try{Marshal.Copy(bits.Scan0,pixels,0,pixels.Length);}finally{crop.UnlockBits(bits);}
        }
        for(int i=0;i<diameter;i++)
            for(int j=0;j<diameter;j++){
                double dx=i+.5-radius,dy=j+.5-radius;
                pixels[(i*diameter+j)*4+3]=(byte)(255*Math.Max(0,Math.Min(1,radius-Math.Sqrt(dx*dx+dy*dy))));
            }
        var cover=BitmapSource.Create(diameter,diameter,96,96,System.Windows.Media.PixelFormats.Bgra32,null,pixels,diameter*4);
        cover.Freeze();
        return cover;
    }
    // Fit the circular button to the current client scale. Require both skip
    // arrows and an identifiable play triangle or two pause bars before use.
    internal static bool Locate(Bitmap frame,MusicState state,int key,out Point hit){
        hit=Point.Empty;
        int x=frame.Width/2,h=frame.Height;
        if(x<200||h<120)return false;
        int bottom=h-9;
        while(bottom>=h-106&&!Red(frame.GetPixel(x,bottom)))bottom--;
        if(bottom<h-106)return false;
        double rough=(h-bottom)/18.5;
        int y0=h-(int)Math.Round(39.5*rough);
        if(y0<0)return false;
        int top=bottom;
        for(int i=bottom-1;i>=Math.Max(0,y0-(int)(29*rough));i--)
            if(Red(frame.GetPixel(x,i)))top=i;
        int y=(top+bottom+1)/2;
        double scale=(h-y)/39.5;
        int r=(int)Math.Round(20.7*scale);
        int step=(int)Math.Round(52*scale);
        if(scale<.68||scale>4.0||Math.Abs(bottom-top+1-2*r)>4||x<step+r||
           y<2*r||y+r>=h)return false;
        int side=(int)Math.Round(r*.72),bar=(int)Math.Round(4.6*scale);
        foreach(int sign in new[]{-1,1}){
            if(!Red(frame.GetPixel(x+sign*side,y))||!Red(frame.GetPixel(x,y+sign*side))||
               !Arrow(frame,x+sign*step,y,scale))return false;
        }
        Color centre=frame.GetPixel(x,y);
        bool pauseGlyph=Red(centre)&&White(frame.GetPixel(x-bar,y))&&White(frame.GetPixel(x+bar,y));
        if(!pauseGlyph&&!White(centre))return false;
        hit=new Point(x+Math.Sign(key)*step,y);
        if(state!=null){
            state.Playing=pauseGlyph;
            state.CanPrevious=state.CanToggle=state.CanNext=true;
            state.Message="";
            if(state.Cover==null)state.Cover=Record(frame,y,scale);
            state.Vinyl=state.Cover!=null;
        }
        return true;
    }
    internal static bool Read(IntPtr host,MusicState state){return Access(host,state,0);}
    internal static bool Send(IntPtr host,int key){return Access(host,null,key);}
    static bool Access(IntPtr host,MusicState state,int key){
        IntPtr old=IntPtr.Zero;
        try{
            if(host==IntPtr.Zero||!IsWindowVisible(host)||IsIconic(host)||!IsWindowEnabled(host)||IsHungAppWindow(host))return false;
            old=SetThreadDpiAwarenessContext(new IntPtr(-4));
            Rect r;
            if(!GetClientRect(host,out r)||r.Width<600||r.Height<300||(long)r.Width*r.Height>17000000)return false;
            var widget=Renderer(host,r);
            if(widget==IntPtr.Zero)return false;
            Point target;
            using(var pixels=new Bitmap(r.Width,r.Height,PixelFormat.Format32bppRgb)){
                using(var g=Graphics.FromImage(pixels)){
                    IntPtr dc=g.GetHdc();
                    try{if(!PrintWindow(host,dc,2))return false;}
                    finally{g.ReleaseHdc(dc);}
                }
                if(!Locate(pixels,state,key,out target))return false;
            }
            if(state!=null)return true;
            // Resolve again for every command, including after a resize or restart.
            Rect now;
            string title;
            if(CloudMusic.FindHost(out title)!=host||CloudMusic.ParseTitle(title)==null||
               !GetClientRect(host,out now)||r.Width!=now.Width||r.Height!=now.Height||
               !IsWindowEnabled(host)||IsIconic(host)||Renderer(host,r)!=widget)return false;
            IntPtr pos=new IntPtr((target.Y<<16)|target.X);
            if(!PostMessage(widget,0x200,IntPtr.Zero,pos))return false;
            Thread.Sleep(24);
            if(!PostMessage(widget,0x201,new IntPtr(1),pos))return false;
            Thread.Sleep(32);
            bool sent=PostMessage(widget,0x202,IntPtr.Zero,pos);
            PostMessage(widget,0x2A3,IntPtr.Zero,IntPtr.Zero);
            return sent;
        }catch(Exception){return false;}
        finally{if(old!=IntPtr.Zero)SetThreadDpiAwarenessContext(old);}
    }
}
