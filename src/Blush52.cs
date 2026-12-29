using System;
using System.Windows;
using System.Windows.Media;

// The artbook's embarrassed face is A12. Keep the tint inside the cheek
// region, below both eyes and under the foreground hair.
internal sealed partial class Ink {
    static readonly Brush blush52=Blush52Brush();
    static Brush Blush52Brush(){
        var b=new RadialGradientBrush();
        b.GradientStops.Add(new GradientStop(Color.FromArgb(51,220,69,91),0));
        b.GradientStops.Add(new GradientStop(Color.FromArgb(64,222,78,97),.64));
        b.GradientStops.Add(new GradientStop(Color.FromArgb(0,220,79,97),1));
        b.Freeze();return b;
    }
    void FlushA12(bool withLight=true){
        dc.DrawEllipse(blush52,null,P(153.4,115.8),47.5,13.6);
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<4;j++){
                double x=153+s*(25.3+3.03*j),h=3.2-.7*Math.Abs(j-1);
                Line(0xd36c7e,.83,P(x-.55,118.7-h),P(x+.58,118.7+h));
            }
        }
        if(withLight)Blob(0xffe5df,P(153.1,117.6),P(155.1,120.1),P(152.5,120.8));
    }
    // Draw inside the same lid clip as the normal pupils. No detached mark
    // can remain on the cheek at the bottom of a blink.
    void IrisA12(int side,double amount){
        dc.PushOpacity(Cue(amount,0,.62));
        Dot(side<0?0x291e29:0xf05378,P(0,0),9.83,12.85);
        dc.Pop();
        dc.PushOpacity(Cue(amount,.3,.97));
        int shine=side<0?0xd4bfc9:0xffeff1;
        dc.DrawEllipse(null,Edge(shine,.86),P(0,0),6.45,4.54);
        dc.DrawEllipse(null,Edge(shine,.85),P(0,0),3.63,2.53);
        Dot(shine,P(.07,.04),1.28,1.1);
        dc.Pop();
    }
    void LipA12(double u){
        // Match the slightly upturned A12 smile at the end of the pat.
        double lift=Cue(u,0,1);
        double w=10.5-.74*lift;
        dc.PushTransform(new TranslateTransform(153.45,128.45-1.85*lift));
        for(int s=-1;s<=1;s+=2){
            dc.PushTransform(new ScaleTransform(s,1));
            double gap=1.23-1.64*lift;
            Paint(0x391321,-1,0,P(w,0),g=>{
                Q(g,P(w*.64,2.37+1.1*lift),P(gap,1.87+1.70*lift));
                To(g,P(gap,1.87+3.42*lift));
                Q(g,P(w*.65,4.5+.62*lift),P(w+.15,1.21-.32*lift));
                Q(g,P(w+.79,.29),P(w,0));
            });
            dc.Pop();
        }
        dc.Pop();
        SweatA12(Cue(u,.32,.94));
    }
    void SweatA12(double opacity){
        dc.PushOpacity(opacity);
        Paint(-1,0x391823,1.22,P(166.8,133.65),g=>{
            C(g,P(167.35,138.45),P(169.82,138.65),P(170,131.92));
        });
        dc.Pop();
    }
}

internal sealed partial class Motion {
    // Retarget in head space, including an interrupted turn. Do not stretch
    // the jaw or move the whole body to follow the pointer.
    internal double AimX,AimY;
    internal bool Turning;
    int aim=-1;
    long turnStart;
    double startX,startY,targetX,targetY;
    internal void Aim52(int direction,long now,bool stop){
        if(stop){
            aim=-1;AimX=AimY=targetX=targetY=0;Turning=false;
            return;
        }
        if(Turning){
            double f=DrinkC2.Ease(now-turnStart,0,aim<0?146:112);
            AimX=startX+(targetX-startX)*f;AimY=startY+(targetY-startY)*f;
            if(f>=1){AimX=targetX;AimY=targetY;Turning=false;}
        }
        if(aim==direction)return;
        startX=AimX;startY=AimY;
        aim=direction;turnStart=now;Turning=true;
        int d=direction<0?4:Choreography.Directions[direction][4]-'1';
        targetX=d%3-1;targetY=d/3-1;
    }
}
