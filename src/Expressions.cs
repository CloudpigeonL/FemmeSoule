using System;
using System.Windows;
using System.Windows.Media;

internal sealed partial class Ink
{
    // Source coordinates for the individual turns. The collar socket,
    // jaw and lips are independent landmarks. The cheek turns around the
    // neck, while the collar and the bell stay registered to the body.
    void GazeDetails(){
        const int edge=0x26141e;
        switch(sheet){
        case "sip6":
            Shape(0xca7885,-1,0,"M156,150.7 Q166,152.6 176,151.4 L176,154.4 Q167,158.4 156,155Z");
            Shape(-1,edge,1.67,"M149.4,150 Q166.8,154 184,150.4");
            break;
        case "sip7":
            Shape(0xc97887,-1,0,"M158,148.4 Q168.5,149.7 178,148.5 L177.9,152.9 Q168,155.5 158,152.6Z");
            Shape(-1,edge,1.68,"M151.7,147.6 Q168,151.3 184,148.4");
            break;
        }
    }
    static readonly Brush cheek=CheekShade();
    static Brush CheekShade(){
        var tint=new RadialGradientBrush();
        tint.GradientStops.Add(new GradientStop(Color.FromRgb(233,157,165),.66));
        tint.GradientStops.Add(new GradientStop(Color.FromArgb(0,233,157,165),1));
        tint.Freeze();return tint;
    }
    void BlendCheek(double x,double y,double w,double h){dc.DrawEllipse(cheek,null,P(x,y),w,h);}
    void Smile(double x,double y,double angle,double size){
        dc.PushTransform(new TranslateTransform(x,y));
        dc.PushTransform(new RotateTransform(angle));
        dc.PushTransform(new ScaleTransform(size,size));
        Shape(0x34141e,-1,0,"M-11,-2.4 Q-5.4,.24 -.9,.13 Q-1.19,1.54 -3.18,1.52 Q-9,1.09 -11,-2.4Z M1,.17 Q6.25,.1 10.1,-2.7 Q9,1.1 3.7,1.55 Q1.92,1.58 1,.17Z");
        Dot(0xffdcde,P(.4,-9.2),.92,1.03);
        dc.Pop();dc.Pop();dc.Pop();
    }
}
