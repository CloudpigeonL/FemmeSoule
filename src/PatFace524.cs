using System;
using System.Windows.Media;

internal sealed partial class Ink {
    double patBrow524;
    // A15's two lashes converge at the inner corner. Fold them together
    // before revealing A12's clipped irises, without cross-fading eye shapes.
    void Squeeze524(int s,double fold,double release){
        dc.PushTransform(new MatrixTransform(s,0,0,1,153.4,0));
        double inside=Mix(8.6,10.3,release)+2.6*fold;
        double y=Mix(108.1,108.8,release)-2.2*fold;
        double tip=Mix(44.5,50.2,release)-1.9*fold;
        double thick=2.02+.11*fold;
        for(int i=-1;i<=1;i+=2){
            double end=y+1.12+fold*(i<0?-11.4:6.7);
            double bend=(1-fold)*-3.55;
            Paint(0x190e18,-1,0,P(inside-.65,y-thick+.52),g=>{
                Q(g,P(inside-.12,y-thick-.23),P(inside+1.6,y-thick));
                Q(g,P(27,(y+end)*.5+bend-thick),P(tip,end-thick));
                To(g,P(tip+.68,end+thick));
                Q(g,P(27,(y+end)*.5+bend+thick),P(inside+.4,y+thick));
                Q(g,P(inside-1.1,y+thick-.14),P(inside-.65,y-thick+.52));
            });
        }
        dc.Pop();
    }
    void PatFace524(double t,double look,double y,double width,double height,double joy,double pout){
        double release=Cue(t,3090,3230),open=Cue(t,3230,3440);
        double squeeze=Cue(t,1370,1510)*(1-release);
        double glow=Window(t,1240,1510,3080,3330);
        double shy=Cue(t,3140,3410);
        double laugh=Cue(t,1240,1530);
        patBrow524=glow;
        bashfulBrow=shy*.52;
        if(glow<1 && t<1510){
            dc.PushOpacity(1-glow);
            Rose419(120,.71);Bashful427(0,.82,false);
            dc.Pop();
        }
        if(shy>0){dc.PushOpacity(shy);Cheeks525();dc.Pop();}
        if(glow>0){
            dc.PushOpacity(glow);
            for(int s=-1;s<=1;s+=2){
                dc.DrawEllipse(ColorOf(0xdb7580),Edge(0xad4359,1.04),P(153.4+s*35.6,118.4),10.12,3.88);
            }
            dc.Pop();
        }
        // Move a single highlight clear of the mouth during both changes.
        double nose=Mix(119.7,114.7,glow);
        dc.PushTransform(new TranslateTransform(0,nose-119.7));
        Blob(0xffe5df,P(153.1,117.6),P(155.1,120.1),P(152.5,120.8));
        dc.Pop();
        for(int s=-1;s<=1;s+=2){
            if(t<1370){
                double close=Cue(t,1240,1370);
                Eye420(s,153.4,102.9-3.6*close,0,close,Iris420.Classic,look,0,.18+.78*Cue(t,1140,1540));
            }else if(t<3230)Squeeze524(s,squeeze,release);
            else ShyEye525(s,look,1-open,1,1);
        }
        double relax=Cue(t,3090,3410);
        if(relax>=1){LipA12(1);return;}
        // Round open mouth under the highlight. Its lower edge retracts
        // before the mouth settles into the small closed smile.
        double top=Mix(Mix(y,120.25,laugh),126.6,relax);
        double w=Mix(Mix(width,10.7,laugh),9.76,relax);
        double deep=Mix(Mix(Mix(height,1.05,pout),17.65,laugh),5.29,relax);
        double arc=Mix(Mix(3.8-4.8*joy-9.7*pout,.84,laugh),7.14,relax);
        double tilt=-.91*(1-laugh);
        dc.PushTransform(new TranslateTransform(153.45,top));
        for(int s=-1;s<=1;s+=2){
            dc.PushTransform(new ScaleTransform(s,1));
            Paint(relax>.86?0x391321:0x200f19,0x29101c,1.04*(1-relax),P(w,s<0?0:tilt),g=>{
                Q(g,P(w*Mix(.5,.64,relax),arc*.5),P(-.41,arc*.5));
                To(g,P(-.41,deep));
                C(g,P(w*Mix(.56,.4,relax),deep),P(w*Mix(1,.8,relax),Mix(deep*.75,3.68,relax)),P(w+.15*relax,.89*relax));
                Q(g,P(w+.79*relax,.29*relax),P(w,s<0?0:tilt));
            });
            dc.Pop();
        }
        dc.Pop();
        SweatA12(shy);
    }
}
