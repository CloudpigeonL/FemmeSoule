using System;
using System.Windows;
using System.Windows.Media;

internal sealed partial class Ink
{
    void DizzyFace(){
        double t=m.Elapsed;
        // The irises change in the blink. Do not dissolve two faces together.
        if(t<74||t>Dizzy.End+312){
            double f=.5*(1-Window(t,0,56,Dizzy.End+319,Dizzy.End+386));
            Express430(f,f,0,0,0);
            return;
        }
        // The brows and lashes sit on a curved face. On the upstroke the
        // upper lashes settle while the rings flatten on beats four and eight.
        double turn=Across(-1,-.73,-.27,-.09);
        double open=Window(t,68,212,Dizzy.End+165,Dizzy.End+318);
        double pitch=Bob(0,1,-.05,-.35,-1);
        double cx=153.5+turn*5.64;
        double ey=Mix(104,Bob(103,105.95,93.64,92.3,89.81),open);
        double nose=Mix(117,Bob(116,117.77,105.12,103.39,98.8),open);
        double my=Mix(129.2,Bob(130,131.1,120.5,119.15,114.4),open);

        // A single unbroken cheek plane under the movable fringe.
        Shape(complexion,-1,0,"M108,81 Q122,68 137,71 L155,68 Q188,67 200,80 L202,95 200,103 196,114 180,121 169,135 Q154,146 137,137 L125,123 110,113 105,99Z");
        Shape(complexion,-1,0,"M97.3,99.4 Q101,100 106,96 L107,85 Q121,78 137,72 L155,69 Q185,72 200,83 L201,97 Q206,101 210,99.3 L201,106 196,114.2 189,117.4 Q184,122 176,126 L173,134 Q153,151 133,134 L131,126 115,117 109.4,112.9 106,108Z");
        Shape(complexion,-1,0,"M105,97 Q104,78 125,74 Q157,63 189,74 Q204,80 201,94 Q169,78 156,85 Q132,79 105,97Z");
        BlendCheek(153.5,132,17,6.9);
        for(int side=-1;side<=1;side+=2){
            double near=side*turn;

            double x=cx+28.5*side;
            double y=ey+1.34*near+1.35;
            double cheekY=nose+3.15+1.08*near;
            dc.PushOpacity(.47*open);
            dc.DrawEllipse(bloom,null,P(x+side*3.8,cheekY),15.1,7.3);
            for(int k=-1;k<=1;k++){
                double bx=x+side*7.5+k*3;
                Line(0xc36174,.95,P(bx+.31,cheekY-2.7),P(bx-.46,cheekY+2.53));
            }
            dc.Pop();
            double high=Bob(0,0,0,.08,1);
            double wide=Limit(0,1,1-high*.78-.055*Math.Abs(near));
            Eye420(side,cx,y-3.3,wide*open,1-open,Iris420.Rings,
                   3.4*turn,high,.32);
        }
        Dot(0xffe8e9,P(cx+turn*2.88,nose),1.12,1.46);
        dc.PushTransform(new TranslateTransform(cx+.41*turn,my));
        dc.PushTransform(new RotateTransform(turn*4.9));
        double w=Mix(10.2,Bob(6,5.14,5.73,6.26,5.05),open);
        double h=Mix(.86,Bob(10,9.14,10.28,10.82,11.37),open);
        Paint(0x1c101a,0x2d1420,.78,P(-w,-h+.99),g=>{
            Q(g,P(0,Mix(2.44,-h-1.26,open)),P(w,-h+.85));
            C(g,P(w+.15,.19*h),P(w*.45,h),P(0,h));
            C(g,P(-w*.43,h),P(-w-.07,.15*h),P(-w,-h+.99));});
        dc.Pop();dc.Pop();
        lift429=(102-Bob(90,92.74,88.35,86.05,85.8))*open;
        drift429=turn*2.15;
    }


}
