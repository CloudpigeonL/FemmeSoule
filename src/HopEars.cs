using System;
using System.Windows;
using System.Windows.Media;

internal sealed partial class Ink
{
    // The ribbon runs from behind the temple to the centre of the rounded
    // tip. Its edge, the notch and both tape strips use the same local axes.
    struct EarRibbon {
        internal Point b,c,d;
        internal double inset;
        internal Point At(double t,double offset){
            Point a=P(44.8-inset,65);
            Point i=Mix(a,b,t),j=Mix(b,c,t),k=Mix(c,d,t);
            Point r=Mix(i,j,t),s=Mix(j,k,t);
            Vector dir=s-r;dir.Normalize();
            double w=16.15+2.1*Math.Sin(Math.PI*t)-1.85*t*t;
            return Mix(r,s,t)+new Vector(-dir.Y,dir.X)*(offset*w);
        }
        internal Point Cap(double a,double scale){
            Vector dir=d-c;dir.Normalize();
            return d+dir*(18.6*Math.Sin(a)*scale)-new Vector(-dir.Y,dir.X)*(14.3*Math.Cos(a)*scale);
        }
    }
    double Beat(double rest,double a,double b,double c,double d,double e,double f){
        return m.Action!="hops"?rest:Hops.Sample(m.Elapsed,rest,a,b,c,d,e,f);
    }
    void HopEars(double nod){
        var path=new EarRibbon{
            b=P(Beat(75.5,78,83,76,78,78,78),Beat(105,103,108,94,94,104,104)),
            c=P(Beat(110,112,120,97,109,115,114),Beat(139,116,122,125,115,117,112)),
            d=P(Beat(133,149,150,103,126,146,149),Beat(142,109,101,159,146,117,113))};
        if(sheet!=null&&(sheet.StartsWith("eyes")||sheet.StartsWith("wild")||sheet.StartsWith("tipsy")))path.inset=16;
        if(m.PatLead525 && m.Turning)path.inset=16*(1-Cue(m.Elapsed,0,146));
        if(!Dazed && m.Action!="hops"){
            double flutter=1.93*Math.Sin(m.Time*2.46-.63)+m.Trail*.7;
            double lift=sheet=="idle3"?18.0:sheet=="idle7"?-9.1:sheet=="idle6"?-4.4:sheet=="offer4"?6.3:sheet=="offer2"?-8.2:
                sheet=="sip7"?6:sheet=="sip6"?3.15:sheet=="sip5"?-2.8:0;
            if(Toast419)lift=earLift419;
            if(m.Action=="pat")lift=Track(m.Elapsed,345,0,745,14,917,10,1160,-10,1510,2,
                1860,-8,2210,2,2520,-7,2870,4,3190,-6,3580,9,3840,-3,4230,2,4510,0);
            path.c=P(110,139+(flutter-lift)*.64);
            path.d=P(133+lift*.21,142+flutter-lift);
        }
        EarRibbon root=path;
        for(int side=-1;side<=1;side+=2){
            if(m.Action=="wild"){
                path=root;
                double hang=Window(m.Elapsed,745,1030,1540,1910);
                path.b=Mix(root.b,side>0?P(80,86):P(75,119),hang);
                path.c=Mix(root.c,side>0?P(122,105):P(124,159),hang);
                path.d=Mix(root.d,side>0?P(135,99):P(126,178),hang);
                if(side<0){
                    double sweep=Window(m.C2Time,1360,1720,2980,3250);
                    path.b=Mix(path.b,P(76,90),sweep);
                    path.c=Mix(path.c,P(117,103),sweep);
                    path.d=Mix(path.d,P(142,99),sweep);
                }
                double air=Window(m.C2Time,4050,4260,4440,4990);
                path.c=Mix(path.c,P(117,119),air);
                path.d=Mix(path.d,P(146,114+side*6),air);
                // As the head approaches, ears trail behind the cheek plane.
                double near=DrinkC2.FaceNear(m.C2Time);
                double drag=DrinkC2.FaceNear(m.C2Time-68);
                path.b=Mix(path.b,P(72,111),near);
                path.c=Mix(path.c,P(99,142+side*3),near);
                path.d=Mix(path.d,P(110,128+23*drag+side*4),near);
            }
            if(Dazed){
                // The uncropped B01 exposes the entire pale rim on the
                // right. Droop is strongest on the inside of each lean.
                path.b=P(Bob(75.5,77,82,75,71),Bob(105,98,107,99,98));
                path.c=P(Bob(110,112,111,101,93),Bob(139,120,134,133,137));
                path.d=P(Bob(133,149,117,103,92)+side*Across(-.6,.87,1.2,-1.5),
                    Bob(142,117,161,168,173)+side*Across(5,-.5,1.2,3.7));
            }
            if(Sway!=null){
                var d=Sway;
                double outboard=side*d.Aim;
                double drop=d.Hang*(1+.32*outboard);
                path.b=P(75.5+d.Fan*6,105+d.Fan*6-3*d.Hang);
                path.c=P(110+8*d.Fan-13*drop,139-12*d.Fan+9*d.Hang);
                path.d=P(133+9*d.Fan-24*drop,142-45*d.Fan+18*drop+outboard*(6*d.Fan-3*d.Hang));
            }
            dc.PushTransform(new MatrixTransform(side,0,0,1,153,nod));
            var outline=new StreamGeometry();
            using(var g=outline.Open()){
                g.BeginFigure(path.At(0,-1),true,true);
                for(int j=1;j<=48;j++){
                    double u=j/48.0;
                    if(side<0&&u>.615&&u<.852)continue;
                    if(side<0&&j==41){
                        // The bite is part of the silhouette, including when
                        // the lock of hair behind it becomes visible.
                        To(g,path.At(.615,-1));
                        for(int z=1;z<=20;z++){
                            double ang=z*Math.PI/20;
                            To(g,path.At(.733-.118*Math.Cos(ang),-1+.95*Math.Sin(ang)));
                        }
                    }
                    To(g,path.At(u,-1));
                }
                for(int j=1;j<=32;j++)To(g,path.Cap(Math.PI*j/32,1));
                for(int j=47;j>=0;j--)To(g,path.At(j/48.0,1));
            }
            outline.Freeze();
            var tint=new LinearGradientBrush(Color.FromRgb(182,101,125),Color.FromRgb(218,138,156),new Point(0,0),new Point(1,.5));
            tint.Freeze();
            dc.DrawGeometry(tint,null,outline);
            dc.PushClip(outline);
            Paint(0xffd9e0,-1,0,path.At(.05,1.12),g=>{
                for(int j=3;j<=40;j++){
                    double f=j/40.0;
                    To(g,path.At(f,1.04-.47*Smooth((f-.16)/.65)));
                }
                for(int j=0;j<24;j++)To(g,path.Cap(Math.PI*(1-.73*j/23),.57+.52*Math.Pow(j/23.0,1.54)));
                for(int j=12;j<=40;j++)To(g,path.Cap(Math.PI*j/40,1.11));
                for(int j=39;j>1;j--)To(g,path.At(j/40.0,1.14));
            });
            Paint(0xb05d78,-1,0,path.At(0,-1.2),g=>{
                To(g,path.At(.47,-1.2));Q(g,path.At(.38,-.92),path.At(.12,-.50));To(g,path.At(0,.07));});
            if(side>0)for(int j=0;j<2;j++){
                double u=.59+.112*j;
                Paint(0x261e25,Black,1.52,path.At(u,-1.09),g=>{
                    To(g,path.At(u+.092,-1.12));To(g,path.At(u+.087,-.28));
                    To(g,path.At(u+.003,-.22));});
                Line(0x44343e,.97,path.At(u+.02,-.91),path.At(u+.074,-.94));
            }
            dc.Pop();
            dc.DrawGeometry(null,Edge(Black,2.21),outline);
            dc.Pop();
        }
    }
}
