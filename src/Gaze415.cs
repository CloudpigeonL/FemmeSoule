using System;
using System.Windows;
using System.Windows.Media;

internal sealed partial class Ink {
    void FollowEye(int side){
        bool follow=m.Action==null||m.PatLead525;
        SoftLid430(side,.5,yaw414*(follow?6.3:5.4),pitch414*(follow?2.45:1.68),0);
    }
    // All relaxed lids use the same landmarks as the previous gaze.
    // Lift acts on the upper lash, the bottom rim stays where it was.
    void SoftLid430(int side,double aperture,double look,double pitch,double glint,double ready=0,double shy=0){
        double close=Limit(0,1,1-2*aperture);
        double lift=Limit(0,1,(aperture-.5)/.55);
        double playful=m.Action=="hush"&&side<0?Window(m.Elapsed,905,1085,1485,1680):0;
        double bow=playful*5.9;
        double a=Mix(-3.6-3.66*lift,4.7,close);
        double b=Mix(-6.4-6.85*lift,2.7-bow,close);
        double d=Mix(-1.6-2.47*lift,5.1,close);
        double y=Mix(6.8,4.7,close*close);
        double o=Mix(7.7,5.1,close*close);
        // Interpolate the landmarks, never dissolve two rendered faces.
        a=Mix(a,-1.6,ready);b=Mix(b,-5.1,ready);d=Mix(d,-2.1,ready);
        y=Mix(y,9.1,ready);o=Mix(o,10.1,ready);
        dc.PushTransform(new MatrixTransform(side,0,0,1,Mix(153.65,153.4,ready)+side*30.2,105));
        double soft=shy*(1-close);
        a+=1.9*soft;b+=3.75*soft;d-=.72*soft;
        o+=.35*soft;
        if(shy>0){
            dc.PushOpacity(shy);
            // Short eyelid crease, separate from the brow in the head layer.
            Arc(0x542833,1.02,P(-17,-6),P(-8,-5.4),P(-2,-7.5));
            dc.Pop();
        }
        if(close<.985){
            var hole=new StreamGeometry();
            using(var p=hole.Open()){
                p.BeginFigure(P(-18.9,a),true,true);
                Q(p,P(-2,b),P(17.8,d));Q(p,P(16.8,Mix(4,5,close)),P(12,o));
                Q(p,P(1,y-.2),P(-18.9,y));}
            hole.Freeze();
            dc.PushClip(hole);
            Shape(0xcebec3,-1,0,"M-22,-17 H22 V10 H-22Z");
            Paint(0x99868e,-1,0,P(-20,-16),p=>{To(p,P(20,-16));To(p,P(17,d+5));Q(p,P(1,b+2),P(-20,a+4));});
            dc.PushTransform(new TranslateTransform(-5.5+side*look-1.28*ready, .85+pitch-.74*lift+2.18*ready+1.56*soft));
            Dot(0x20151e,P(0,0),11.9-.52*ready,14-.58*ready);
            Dot(side<0?0x302733:0xdc315d,P(0,0),9.6,12.8);
            if(side<0){
                Dot(0x473842,P(0,5),8.8,4.6);
                Line(0xfff0e9,1.95,P(0,-3.8-1.8*lift-3.85*ready),P(0,3.85+3.85*ready));
                Line(0xfff0e9,1.95,P(-5.25,0),P(5.25,0));
            }else{
                Dot(0xfd7596,P(-1,4.9),8,3.6);
                Dot(0xffcad7,P(-1,6.2),5.3,2.1);
                Dot(0xfff5ee,P(-3+1.1*ready,-1.75-2.68*ready),3.35+1.57*ready+.65*soft,2.16+.44*lift-.98*soft);
                if(ready>0){
                    dc.PushOpacity(ready);
                    Dot(0x331923,P(0,.7),1.44,2.56);
                    Dot(0xffeef0,P(0,-.1),.85,1.58);
                    dc.Pop();
                }
                Dot(0xffffff,P(1.7,-1.5),1.1,1.12);
                if(glint>.001){
                    dc.PushTransform(new ScaleTransform(glint,glint,4,-3.1));
                    Shape(0xfff8f9,-1,0,"M4,-7 Q4.5,-3.7 7.4,-3.1 Q4.5,-2.7 4,.98 Q3.6,-2.7 .65,-3.1 Q3.6,-3.7 4,-7Z");
                    dc.Pop();
                }
            }
            if(shy>0)IrisA12(side,shy);
            dc.Pop();dc.Pop();
            double k=1-Cue(close,.53,.93);
            if(k>.001){
                dc.PushOpacity(k);
                Paint(-1,0x2e1721,1.42,P(-18.9,y),p=>{Q(p,P(1,y-.2),P(12,o));Q(p,P(16,5),P(17,d));});
                dc.Pop();
            }
        }
        Paint(0x1d1019,-1,0,P(-21,a-2.45),p=>{
            Q(p,P(-2,b-3.65),P(18.7,d-3.45));
            Q(p,P(20.95,d-3.4),P(22.8,d-5.45));
            To(p,P(20.1,d-.52));
            Q(p,P(19,4.23),P(12,o+.4));
            Q(p,P(14.8,4.12),P(15,d+.87));
            Q(p,P(0,b+.87),P(-18.5,a+.66));
            To(p,P(-19,Mix(y-.6,a+.4,close)));To(p,P(-20,a+.5));To(p,P(-21.75,a+1.45-1.9*close));});
        if(ready>0){
            dc.PushOpacity(ready);
            Arc(0x482331,1.01,P(-14.75,-8.74),P(-9.8,-9.72),P(-3.15,-8.74));
            dc.Pop();
        }
        if(playful>.01){
            dc.PushOpacity(playful);
            Arc(0x6d3541,1.04,P(-8,-3),P(0,-6.4),P(9,-4.1));
            dc.Pop();
        }
        dc.Pop();
    }
}
