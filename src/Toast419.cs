using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal sealed partial class Ink {
    internal void Still419(){
        dc.PushTransform(new TranslateTransform(Stage.Center+p.X,Stage.Belt+p.Y));
        dc.PushTransform(new RotateTransform(p.Lean));
        if(m.BlinkB2){
            Line(Black,2.55,P(-25.4,-56.7),P(-11.3,-56.5));
            Line(Black,2.55,P(11.4,-56.5),P(25.55,-55.85));
        }else{
            bool tug=m.LiftB2;
            for(int side=-1;side<=1;side+=2){
                dc.PushTransform(new TranslateTransform(side*15.1,-60+side*.16-(tug?2.2:0)));
                dc.PushTransform(new RotateTransform(3));
                if(tug){
                    Shape(0xfff7fa,Black,1.18,"M-.5,-10.7 C2.1,-10.4 1.35,-7.1 2,-4 Q2.7,1 1.8,6 Q1.3,10.2 -.1,10 Q-2,10 -2,1 Q-2.5,-4 -1.7,-6 Q-1.7,-9.1 -.5,-10.7 Z");
                    Arc(Black,1.23,P(side*.6,-9.6),P(side*3.5,-8.8),P(side*3.8,-12.3));
                }else{
                    Shape(0xfff7fa,Black,1.18,"M0,-10 C2.2,-10 2.12,-4 2.03,.5 Q1.8,10 0,10 Q-2,10 -2,1 C-2.1,-5 -1.6,-10 0,-10 Z");
                    Arc(Black,1.23,P(side*.6,-9.5),P(side*3.8,-8.2),P(side*3.9,-11.5));
                }
                dc.Pop();dc.Pop();
            }
        }
        dc.PushTransform(new TranslateTransform(-5,-14));
        Glass419(0,17,0,0,0);
        dc.Pop();dc.Pop();dc.Pop();
    }
    double earLift419;
    internal static double Track(double t,params double[] a){
        for(int i=2;i<a.Length;i+=2){
            if(t<=a[i]){
                double span=a[i]-a[i-2],u=Limit(0,1,(t-a[i-2])/span);
                double f=(a[i+1]-a[i-1])/span;
                double before=i==2?0:(a[i-1]-a[i-3])/(a[i-2]-a[i-4]);
                double after=i+2>=a.Length?0:(a[i+3]-a[i+1])/(a[i+2]-a[i]);
                double l=f*before<=0?0:2*f*before/(f+before);
                double r=f*after<=0?0:2*f*after/(f+after);
                return Mix(a[i-1],a[i+1],Smooth(u))+span*u*(1-u)*((1-u)*l-u*r);
            }
        }
        return a[a.Length-1];
    }
    void PlayToast(BitmapSource idle){
        double t=m.Elapsed;
        bool b=m.Action=="tipsy";
        double roll=b?Track(t,0,0,245,1,407,6,559,10,690,-1,866,-6,1130,-5,1370,0,1950,0,2430,0,2520,-4,2660,2,2800,9,3020,-7,3210,-6,3430,0):
            Track(t,0,0,386,1,681,3,1030,3,1270,0,1690,-2,2010,.2,2300,-3,2560,-2,2800,0);
        double nod=b?Track(t,0,0,360,-1,610,3,665,4,825,-1,1100,0,1370,1.7,1650,-1.3,1960,3.5,2070,0,2420,0,2510,5,2670,3,2790,-1,2960,2,3180,.5,3400,0):
            Track(t,0,0,203,0,438,2.9,673,.8,1260,2,1570,-1,1840,-.7,2060,3,2300,0,2510,.8,2780,0);
        double pitch=b?Track(t,0,0,606,-3,692,-5,853,6,1110,2,1380,0,1620,17,1750,17,1960,-3,2060,0,2410,0,2510,-4,2660,-3,2820,9,2980,4,3240,1,3400,0):
            Track(t,0,0,400,-2,660,1,1010,1,1280,0,1380,4,1580,13,1730,14,1850,11,2050,-2,2330,0);
        if(b && m.TasteMs>=0){
            double tuck=Window(m.TasteMs,0,96,213,326);
            nod+=2.85*tuck;pitch-=4.3*tuck;roll-=3.2*tuck;
        }
        earLift419=b?Track(t,0,0,389,-7,649,26,854,-17,1110,13,1300,2,1680,-14,2030,16,2180,0,2370,0,2440,32,2530,11,2620,26,2830,-22,2960,35,3050,21,3210,10,3450,0):
            Track(t,0,0,491,8,729,-8,1120,1,1610,-7,2080,13,2380,-3,2650,1,2820,0);
        double enter=Window(t,55,201,b?3310:2660,b?3460:2810);
        // Begin and end behind the actual bodice and skirt. The cuff
        // clears the hip before the hand crosses in front of the body.
        if(enter<1)rearArms419=()=>ToastArms419(b,t,roll,pitch,nod,enter);
        Suit411(idle);Skirt(0);Sash();
        dc.PushTransform(new TranslateTransform(0,nod*.726));
        dc.PushTransform(new RotateTransform(roll,0,-28));
        dc.PushTransform(new MatrixTransform(.641,0,0,.726,-153*.641,-134-2*.726));
        HopEars(0);model=true;StartHead();Frame414();
        ToastFace419(b,pitch);
        EndHead();dc.Pop();dc.Pop();dc.Pop();
        if(enter>=1)ToastArms419(b,t,roll,pitch,nod,enter);
    }
    Action rearArms419;
    void ToastArms419(bool b,double t,double roll,double pitch,double nod,double enter){
        if(b)ToastBalance(t,enter);
        // The rim, not the wrist, is the anchor. Track the moving lips
        // in belt space, then solve back from the cup axis to the grip.
        Point mouth=new RotateTransform(roll,0,-28).Transform(P(.25,-135.452+.726*(128-pitch+nod)));
        double contact=Window(t,1100,1370,1890,2110);
        double angle,fill;Point elbow,rim;
        double stream=0;
        if(!b){
            double x=Track(t,0,-36,231,-39,387,-40,600,-53,738,-51,1060,-50,1200,-36,1360,-2,2160,-4,2450,-6,2600,-12,2720,-40,2830,-34);
            double y=Track(t,0,9,222,-19,392,-20,651,-54,790,-52,1050,-52,1180,-48,1360,-44,2120,-35,2340,-32,2520,-30,2720,-12,2830,9);
            rim=Mix(P(x,y),mouth,contact);
            angle=Track(t,0,-9,236,-4,534,4,668,2,1090,2,1360,24,1610,60,1750,67,1900,27,2140,4,2420,1,2690,-9);
            fill=1-Cue(t,1440,1850);
            elbow=P(Track(t,0,-21,237,-34,725,-43,1070,-43,1410,-37,1640,-44,1860,-41,2140,-32,2550,-31,2730,-34,2840,-21),
                    Track(t,0,0,200,7,438,5,706,-11,1060,-9,1350,-12,1660,-27,1860,-21,2130,-3,2480,0,2670,4,2840,1));
        }else{
            double x=Track(t,0,-36,223,-39,430,-51,650,-35,849,-65,963,-62,1140,-60,1320,-7,1390,-5,1570,0,1740,0,1840,-10,1980,-5,2410,-5,2550,-21,2640,-29,2820,-53,2890,-56,3040,-81,3190,-77,3380,-42,3470,-25);
            double y=Track(t,0,9,210,-24,395,-37,652,-26,872,-106,1130,-83,1350,-34,1400,-34,1570,-96,1740,-98,1850,-75,1980,-31,2420,-31,2560,-19,2640,-25,2830,-120,2880,-117,3030,-57,3190,-49,3370,-22,3470,9);
            angle=Track(t,0,-10,201,1,420,-6,630,4,864,-3,1100,7,1360,0,1430,6,1580,142,1660,166,1750,165,1850,74,1980,0,2410,0,2580,8,2840,-8,3020,-14,3200,-11,3380,2,3450,-7);
            fill=1-Cue(t,1550,1755);
            stream=Window(t,1550,1590,1735,1810);
            rim=P(x,y);
            elbow=P(Track(t,0,-21,244,-35,420,-42,670,-37,850,-55,1110,-52,1350,-33,1520,-55,1680,-53,1760,-53,1870,-49,2000,-34,2430,-34,2600,-37,2820,-51,2900,-54,3040,-51,3200,-49,3400,-32,3470,-21),
                    Track(t,0,1,239,4,421,-3,652,0,862,-51,1120,-37,1340,-5,1540,-51,1660,-61,1760,-60,1850,-43,1990,-4,2410,-4,2590,1,2830,-57,2890,-57,3030,-25,3180,-22,3380,4,3470,0));
        }
        double foreshorten=b?0:Window(t,1310,1590,1760,2010);
        double length=17-5*foreshorten;
        double a=angle*Math.PI/180;
        Point grip=rim+new Vector(-Math.Sin(a),Math.Cos(a))*length;
        if(enter<1){
            grip=Mix(P(-3,3),grip,enter);
            elbow=Mix(P(-20,-1),elbow,enter);
        }

        Sleeve(P(-21.5,-13),elbow,grip);
        if(stream>0){
            // The low lip is on the left as the glass inverts. Hold it
            // over the mouth until the last drop has cleared the lower rim.
            Point end=P(mouth.X,mouth.Y-1);
            Point from=P(rim.X-3.7,rim.Y+Math.Sin(a)*4.8);
            double grow=Cue(t,1550,1618),tail=Cue(t,1730,1810);
            Point first=Mix(from,end,tail),last=Mix(from,end,grow);
            Line(0xc32b54,2.6*stream+.25,first,last);
            Line(0xff91a9,1.5*stream+.18,first,last);
            Line(0xffeeee,.62,Mix(first,last,.25),Mix(first,last,.72));
            Dot(0xff9eb2,last,1.53*stream,2.39*stream);
        }
        dc.PushTransform(new TranslateTransform(grip.X,grip.Y));
        dc.PushTransform(new RotateTransform(angle));
        Glass419(fill,length,foreshorten,angle,b?Window(t,476,534,566,631):0);
        // Two accents, on recovery and on the outward snap, follow the
        // top corner of the glass instead of floating in desktop space.
        if(b){
            double pop=Window(t,2430,2460,2490,2540)+Window(t,2930,2970,3000,3060);
            if(pop>0){
                dc.PushTransform(new TranslateTransform(-5,-length));
                dc.PushTransform(new ScaleTransform(pop,pop));
                Shape(0x2a1a28,-1,0,"M1,1 L-9,-6 -5,-6 -12,-17 -1,-9 -5,-9Z");
                dc.Pop();dc.Pop();
            }
        }
        dc.Pop();dc.Pop();
    }
    void Glass419(double fill,double length,double near,double angle,double splash,bool onlyGlass=false){

        dc.PushTransform(new TranslateTransform(0,-length));
        double h=length+4, lip=1.26+.78*near;
        var cup=new StreamGeometry();
        using(var g=cup.Open()){
            g.BeginFigure(P(-6,0),true,true);
            Q(g,P(0,-lip*2),P(6,0));To(g,P(4.92,h));Q(g,P(0,h+2),P(-4.92,h));
        }
        cup.Freeze();
        dc.DrawGeometry(ColorOf(0xfce2e7),Edge(Black,1.08),cup);
        dc.PushClip(cup);
        if(fill>.005){
            double level=Mix(h,4,fill),slope=Math.Sin(angle*Math.PI/180)*5;
            dc.PushOpacity(Math.Min(1,fill*4));
            double inversion=Cue(angle,62,120);
            dc.PushTransform(new RotateTransform(180*inversion,0,h*.5));
            Paint(0xef527b,-1,0,P(-6,level+slope),g=>{
                Q(g,P(0,level+1),P(6,level-slope));To(g,P(6,h));To(g,P(-6,h));});
            Dot(0xff89a5,P(0,level+4),4.3,2.8);
            Dot(0xfff5ed,P(-1.4,level+3),1.43,1.08);
            dc.Pop();
            dc.Pop();
        }
        Line(0xfff5f3,1.18,P(4.4,2),P(3.4,h-2));dc.Pop();
        Arc(0xa74961,.76,P(-5.8,.2),P(0,2*lip),P(5.8,.2));
        if(splash>0){
            Arc(0xe4376a,1.6,P(-2,4),P(-4,-8*splash),P(-1,-9*splash));
            Dot(0xff739b,P(1,-6*splash),1.18,1.86);
        }
        dc.Pop();
        if(onlyGlass)return;
        // Palm behind the curled fingers; the index tracks the far edge.
        Shape(0xa49cb6,Black,1.04,"M-9,-3 Q-7,-12 0,-8 L4,-5 Q6,-9 8,-7 Q10,-5 6,0 Q4,8 -3,8 Q-10,8 -9,-3Z");
        Shape(0xcac3d7,Black,1.03,"M-9,-4 Q-6,-9 0,-9 L4,-8 Q6,-6 3,-5 L2,-4.7 Q5,-3 2,-1 Q4,1 1,3 Q1,6 -4,6 Q-10,6 -9,-4Z");
        Arc(0xf5f2fc,.94,P(-7,-5),P(-4,-8),P(1,-8));
        for(int j=0;j<3;j++)Arc(Plum,.85,P(-5,-4+j*3.5),P(-1,-5+j*3.5),P(2.6-j,-4.5+j*3.5));
        if(near>.02){
            dc.PushOpacity(near);
            dc.DrawEllipse(ColorOf(0xfbe2e7),Edge(0x391623,1.05),P(4,2),4.14,4.98);
            if(fill>.12)Dot(0xee6691,P(4,2),2.9*fill,3.28*fill);
            Arc(0xffffff,.78,P(5,.4),P(6,1),P(5.6,3));dc.Pop();
        }
    }
    void ToastBalance(double t,double enter){
        double fist=Window(t,424,600,1090,1330)+Window(t,2410,2520,2740,2880);
        double x=Track(t,0,43,245,46,410,51,666,35,855,63,1120,54,1350,44,1670,42,2020,36,2430,36,2570,32,2790,39,3000,77,3190,75,3450,41);
        double y=Track(t,0,3,244,18,421,12,673,-14,865,9,1120,-13,1370,19,1900,17,2060,8,2410,8,2560,-18,2810,20,3020,1,3220,6,3380,13,3460,2);
        double turn=Track(t,0,65,430,39,670,-43,870,16,1140,-27,1400,55,1980,65,2520,-40,2790,60,3000,-17,3190,-8,3400,55);
        double reach=enter*(1-Window(t,2050,2070,2390,2430));
        x=Mix(4,x,reach);y=Mix(4,y,reach);
        Point w=P(x,y);
        if(reach<=0)return;
        Sleeve(P(21.5,-13),P(30+(x-30)*.42,Math.Max(-7,y*.46+4)),w);
        dc.PushTransform(new TranslateTransform(x,y));dc.PushTransform(new RotateTransform(turn));
        if(fist>.58){
            Shape(0xcac3d7,Black,1.12,"M-6,-4 Q-4,-12 2,-9 Q8,-11 9,-4 Q12,1 8,4 Q5,10 -3,8 L-6,4Z");
            Arc(Plum,.97,P(8,-4),P(-4,-6),P(1,2));Arc(Plum,.91,P(5,-9),P(4,-7),P(4,-4));
            Arc(Plum,.82,P(-2,1),P(3,4),P(8,2));
        }else{
            Shape(0xc9c2d6,Black,1.05,"M-6,-4 L-2,-7 Q3,-15 4.8,-12 Q5.5,-11 3.8,-7 L13,-6 Q17,-4.2 13,-3 L6,-2 L15.6,.3 Q18,2.7 14.2,3.2 L6,2.5 L12,7 Q14,10.2 10,9 L3,6 L7,11 Q7,14.5 3.5,12.3 L-4,7 Q-6,6 -7,5Z");
            Arc(0x8d839e,.91,P(0,-4),P(.2,-1),P(-3,1));
        }
        dc.Pop();dc.Pop();
    }
}
