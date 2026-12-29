using System;
using System.Windows;
using System.Windows.Media;

internal sealed partial class Ink {
    // Drink_C2 80–103. Both hand-offs happen on fully closed lids.
    // Work in face space. x increases from the bridge towards each temple.
    void LaughEyeC2(int side,double ms,double pitch,double smile){
        bool left=side<0;
        double act=Window(ms,3410,3530,4690,4880);
        double joy=Window(ms,3410,3520,3680,3830);
        double squeeze=Window(ms,3660,3770,3810,3900);
        double sly=Window(ms,3760,3900,4070,4170);
        double crack=Window(ms,3810,3920,4650,4790);
        double burst=Window(ms,4070,4180,4580,4770);
        double snap=Window(ms,4090,4180,4180,4290);
        double lunge=Window(ms,4160,4260,4490,4710);
        double release=Window(ms,4580,4690,4750,4880);
        double rise=6.05;
        double root=rise+2.7*squeeze+2*joy+1.0*sly-3.8*crack;
        double edge=rise+.75-8.2*squeeze-4.2*sly-2*crack+joy;
        double arch=rise-2.64*smile-5.4*joy-1.7*act-3*sly;
        dc.PushTransform(new MatrixTransform(side,0,0,1,153.4,102.9-pitch));
        Point a=Mix(P(8.28,root),P(9.5,-2.2-1.6*snap),burst);
        Point b=Mix(P(43.6,edge),P(47,left?9.6:5.6),burst);
        Point c=Mix(P(15.6,arch+3*squeeze),P(14,left?-12.2:-14.1),burst);
        Point d=Mix(P(31.5,arch-.6),P(45,left?-13.1:-11.2),burst);
        // The lower rim meets the lash along exactly the same cubic.
        // Let the viewer-left eye sag at the outside during the close-up.
        Point e=Mix(d,P(38,3.6+2.35*sly+4.8*release),crack);
        Point f=Mix(c,P(20.5,6.2+2.35*sly+5.6*release),crack);
        e=Mix(e,P(45.3,(left?22.6:11.7)+4.3*snap),burst);
        f=Mix(f,P(19.8,(left?15:7.8)+4.3*snap),burst);
        const int ink=0x140b13;
        if(crack>0){
            var eye=new StreamGeometry();
            using(var g=eye.Open()){
                g.BeginFigure(a,true,true);
                C(g,c,d,b);C(g,e,f,a);
            }
            eye.Freeze();
            dc.DrawGeometry(ColorOf(0xc9babb),null,eye);
            dc.PushClip(eye);
            double x=Mix(23.3,24.3,burst)+.42*Math.Sin((ms-4200)*.037)*lunge;
            double y=Mix(2.6-.88*sly,left?2.1:-.7,burst)+1.5*snap;
            double angle=burst*(left?33:8)+sly*7+3*lunge*Math.Sin((ms-4170)*.027);
            dc.PushTransform(new RotateTransform(angle,x,y));
            double rx=Mix(11.6,10.1,burst),ry=Mix(7.1,5.85,burst)+1.15*snap;
            Dot(0x100910,P(x,y),rx,ry);
            for(int j=1;j<=2;j++){
                double r=.365*j;
                dc.DrawEllipse(null,Edge(0xe43c61,.61),P(x,y),r*rx,r*ry);
            }
            Dot(0xff5475,P(x,y),1.48,.99);
            dc.Pop();dc.Pop();
            dc.PushOpacity(crack);
            Paint(-1,ink,.89,b,g=>C(g,e,f,a));
            dc.Pop();
        }
        // One continuous lash, with two swept outer tips and a short crease.
        double thick=1.58+.72*act+.34*sly;
        Paint(ink,-1,0,a,g=>{
            C(g,c+new Vector(-.7,-thick),d+new Vector(1,-thick),b+new Vector(.2,-1.7));
            Q(g,b+new Vector(3,0),b+new Vector(7.2,-2.9-1.6*act));
            Q(g,b+new Vector(6,.5),b+new Vector(2.1,1.2));
            Q(g,b+new Vector(4.5,2),b+new Vector(6.2,1.5));
            Q(g,b+new Vector(2.5,4.3),b+new Vector(-1.8,1.5));
            C(g,d+new Vector(-.4,thick*.89),c+new Vector(.4,thick*.72),a);
        });
        double flutter=joy+.82*burst;
        if(flutter>0){
            for(int j=0;j<2;j++){
                double t=.82+.086*j;
                Point u=Mix(a,c,t),v=Mix(c,d,t),z=Mix(d,b,t);
                Point basePt=Mix(Mix(u,v,t),Mix(v,z,t),t);
                Blob(ink,basePt+new Vector(-1.5,0),basePt+new Vector(2.85*flutter,-4.9*flutter),basePt+new Vector(1.45,.3));
            }
        }
        Point mid=Mix(Mix(a,c,.5),Mix(c,d,.5),.5);
        Arc(0x512336,.92,P(14,mid.Y-4.4),P(18,mid.Y-6.1),P(25,mid.Y-5.7));
        dc.Pop();
    }

    void LaughMouthC2(double ms,double pitch,double y,double w,double h,double curve){
        double act=Window(ms,3390,3510,4650,4910);
        double grin=Window(ms,3700,3860,4070,4160);
        double oval=Window(ms,4070,4170,4180,4270);
        double laugh=Window(ms,4090,4260,4560,4780);
        double top=Track(ms,3510,115.8,3640,115.2,3750,117.5,3850,120,4060,119,
            4170,115.4,4270,116.7,4520,115.6,4690,117.8,4910,120);
        double height=Track(ms,3510,24.6,3640,25,3750,15,3850,9.7,4060,9.3,
            4170,33,4270,35.6,4480,34.5,4590,33,4760,22.6,4910,12);
        double width=Track(ms,3510,10,3640,10.8,3760,14,3890,19.7,4050,18.1,
            4170,13.1,4270,19.7,4480,19.2,4590,18.3,4780,12,4910,10);
        y=Mix(y,top-pitch,act);
        w=Mix(w,width,act);
        h=Mix(h,Math.Min(height,141.8-y),act);
#if PET_AUDIT
        if(ms<DrinkC2.ColorIn || y+h>142.5 || h<0 || w<0 || y+pitch<113)
            throw new InvalidOperationException("C2 expression outside mouth area");
#endif
        double lift=Mix(.91,1.7*grin+3* laugh+.6,act);
        double sag=Mix(curve*.5,2.2-7.9*oval+1.8*laugh,act);
        // At the smirk, the two edges come together into a single raised smile.
        double dx=Mix(.51,.53+.15*oval,act);
        double outer=Mix(.97,1+.16*oval,act);
        double bend=Mix(.54,.52-.28*oval,act);
        Point a=P(-w,0),b=P(w,-lift),baseLip=P(.5+.9*laugh,h);
        Point l=P(-w*outer,h*bend),r=P(w*outer,h*bend);
        Point li=P(-w*dx,h),ri=P(w*dx,h);
        Point control=P(.4,2*sag);
        Point upperL=Mix(a,control,.5),upperR=Mix(control,b,.5);
        Point peak=Mix(Mix(upperL,upperR,.5),baseLip+new Vector(0,-.67),grin);
        Point topL=Mix(Mix(a,upperL,2.0/3),l+new Vector(1.3,-1.1),grin);
        Point topR=Mix(Mix(b,upperR,2.0/3),r+new Vector(-1.3,-1.1),grin);
        Point innerL=Mix(Mix(upperL,upperR,1.0/6),li+new Vector(0,-.67),grin);
        Point innerR=Mix(Mix(upperR,upperL,1.0/6),ri+new Vector(0,-.67),grin);
        dc.PushTransform(new TranslateTransform(153.4,y));
        Paint(0x1a0b13,0x290f1b,1.08,a,g=>{
            C(g,topL,innerL,peak);
            C(g,innerR,topR,b);
            C(g,r,ri,baseLip);C(g,li,l,a);
        });
        if(laugh>0){
            double x=w*.71;
            Arc(Black,1.12,P(x,h*.54),P(x+.7,h*.72),P(x-1.1,h*(.66+.27*laugh)));
            Arc(Black,.85,P(-x,h*.57),P(-x-.3,h*.69),P(-x+.7,h*(.65+.21*laugh)));
        }
        dc.Pop();
    }
}

