using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal sealed partial class Ink {
    // Each turn pivots on the collar. The cheek can slide horizontally,
    // but the bottom of the jaw always covers the socket.
    void Look411(string key,BitmapSource image,BitmapSource idle){
        if((key.StartsWith("eyes")&&key!="eyes5") || (m.Turning&&(m.Action==null||m.PatLead525))){
            Gaze415(key,idle);return;
        }
        double cx=153,chin=148,sy=.726,sx=.641,dx=0,dy=0,turn=0;
        switch(key){
            case "eyes5":case "idle1":case "idle4":case "idle5":
                dc.PushTransform(new MatrixTransform(.641,0,0,.726,-153*.641,-134.0-2*.726));
                HopPortrait(key=="eyes5"?idle:image,new Rect(0,0,idle.PixelWidth,idle.PixelHeight));
                dc.Pop();return;
            case "idle2":cx=155;chin=149;break;
            case "idle3":cx=177;chin=149;break;
            case "idle8":cx=157;chin=150;break;
            case "idle9":cx=155;chin=150;break;
            case "idle6":
                cx=140;chin=147;dy=2;
                break;
            case "idle7":
                cx=130;chin=172;dy=6; sx=.628;
                break;
            default:throw new InvalidOperationException(key);
        }
        sy=(105.96+dy)/(chin-2.7);
        if(key=="idle7")sy=.602;
        if(key=="idle6")sy=.72;
        Suit411(idle);
        dc.PushTransform(new TranslateTransform(dx*.7,dy));
        Ears411(turn);
        dc.Pop();
        double left=dx-sx*cx,top=-27.36+dy-chin*sy;
        dc.PushTransform(new MatrixTransform(sx,0,0,sy,left,top));
        StartHead(cx,chin,sx,sy);
        EndHead();dc.Pop();
    }
}
