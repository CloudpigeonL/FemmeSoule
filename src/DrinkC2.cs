using System;
using System.Windows;
using System.Windows.Media;

// GIF frame starts in ms (zero-based). The artbook cuts on the close-up.
// Use a separate clock for playback, so adding the exit never alters the pour.
internal static class DrinkC2 {
    internal const int Shadow=2130, Jolt=3040, ColorIn=3170, Duration=5880;
    static readonly int[] time={0,1500,1630,2130,2210,3030,3170,3300,3360,3530,3670,3830,3920,4100,4220,4370,4560,4870,5220,5600,5880};
    static readonly int[] key ={0,1500,1570,1605,1610,1660,1870,2050,2150,2290,2340,2450,2490,2580,2730,2830,2940,3150,3420,3670,3892};
    internal static long Key(long ms){
        for(int i=1;i<time.Length;i++)if(ms<=time[i])
            return key[i-1]+(long)Math.Round((ms-time[i-1])*(double)(key[i]-key[i-1])/(time[i]-time[i-1]));
        return key[key.Length-1];
    }
    internal static double Ease(double t,double a,double b){
        double f=Math.Max(0,Math.Min(1,(t-a)/(b-a)));return f*f*(3-2*f);
    }
    // Keep the contact times in playback milliseconds. The legs remain
    // continuous tapered silhouettes; weight changes happen at the pelvis.
    internal const int Takeoff=4000, Touchdown=4220;
    internal const double Height=8.0, Stance=11.0;
    internal static double FeetWeight(long ms){
        return Ease(ms,3700,3850)*(1-Ease(ms,5220,5490));
    }
    internal static double Flight(long ms){
        if(ms<=Takeoff || ms>=Touchdown)return 0;
        double u=(ms-Takeoff)/(double)(Touchdown-Takeoff);
        return 4*u*(1-u);
    }
    static int StepStart(int side){return side>0?4750:4990;}
    internal static double PickUp(long ms,int side){
        double u=(ms-StepStart(side))/210.0;
        if(u<=0 || u>=1)return 0;
        double arc=4*u*(1-u);
        return arc*arc;
    }
    internal static double Spread(long ms,int side){
        int start=StepStart(side);
        // Move across only after leaving the floor, finish before contact.
        return Stance*Glide(ms,Takeoff+12,Touchdown-16)*(1-Glide(ms,start+14,start+193));
    }
    static double Hip(long ms){
        const double rise=6.45, sink=6.1;
        if(ms<3900)return 9;
        if(ms<Takeoff){
            double u=(ms-3900)/100.0;
            return 9*(1-u*u*(3-2*u))+4*rise*100/220*u*u*(1-u);
        }
        if(ms<=Touchdown)return -rise*Flight(ms);
        if(ms<4300){
            double u=(ms-Touchdown)/80.0;
            return sink*u*u*(3-2*u)+4*rise*80/220*u*(1-u)*(1-u);
        }
        return sink-4.1*Ease(ms,4300,4470)+.8*Ease(ms,4470,4630)
            +1.3*Ease(ms,4650,4750)-2.8*Ease(ms,4750,4860)
            +2.5*Ease(ms,4860,4970)-3.1*Ease(ms,4970,5090)
            +1.1*Ease(ms,5090,5220);
    }
    internal static Pose StepPose(Pose source,Pose key,long ms){
        double weight=FeetWeight(ms);
        if(weight<=0)return source;
        double transfer=-5.7*Ease(ms,4630,4820)+8.7*Ease(ms,4860,5040)-3*Ease(ms,5080,5280);
        Pose goal=source;
        goal.X=transfer;
        goal.Y=Hip(ms);
        goal.Air=Height*Flight(ms);
        goal.L=.23*PickUp(ms,-1);
        goal.R=.23*PickUp(ms,1);
        // Use the authored pose, not the filtered pose that already contains
        // the last tick's transfer. Weight stays consistent at any frame rate.
        goal.Lean=key.Lean+.18*transfer;
        goal.Twist=key.Twist+.036*transfer;
        goal.Flick=key.Flick+.23*Flight(ms);
        return Pose.Blend(source,goal,weight);
    }
    // Pitch about the belt. The shoulder plane recedes as the head leads
    // the gesture. All perspective stays local to the pose.
    internal static double Lean(long ms){
        double load=Ease(ms,3690,3830)*(1-Ease(ms,3850,4040));
        double drive=Ease(ms,4070,4280)*(1-Ease(ms,4510,5150));
        return .47*load+drive*(1-.08*Ease(ms,4280,4480));
    }
    internal static double Reach(long ms){
        return Ease(ms,4130,4300)*(1-Ease(ms,4510,4890));
    }
    // C2 frames 91-103. The face breaks out of the crouch, the hands
    // catch it from either side. Ease off separately, without a camera move.
    static double Glide(double ms,double start,double end){
        double u=Math.Min(1,Math.Max(0,(ms-start)/(end-start)));
        return u*u*u*(10+u*(-15+6*u));
    }
    internal static double FaceNear(long ms){
        return Ease(ms,4070,4260)*(1-.097*Glide(ms,4260,4450))*(1-Glide(ms,4490,5130));
    }
    internal static double GloveNear(long ms,int side){
        double t=ms-side*12;
        return Ease(t,4130,4310)*(1-.11*Glide(t,4310,4480))*(1-Glide(t,4480,4940));
    }
    internal static double HeadScale(long ms){
        return 1+.375*FaceNear(ms);
    }
    internal static double Fold(long ms){
        return Math.Cos(Lean(ms)*1.21);
    }
}

internal sealed partial class Ink {
    internal void ShadowC2(Ink pose){
        dc.PushTransform(new TranslateTransform(Stage.Center+p.X,Stage.Belt+p.Y));
        dc.PushTransform(new RotateTransform(p.Lean));
        dc.PushTransform(new TranslateTransform(0,pose.nodC2));
        dc.PushTransform(new RotateTransform(pose.tiltC2,0,-28));
        double y=-135.452+.726*(99.3-pose.pitchC2);
        for(int s=-1;s<=1;s+=2){
            Point a=P(s*10,y),b=P(s*23,y-.6);
            Line(Black,3.05,a,b);Line(0xfff8f7,1.48,a,b);
        }
        dc.Pop();dc.Pop();dc.Pop();dc.Pop();
        if(m.C2Time>=DrinkC2.Jolt){
            double u=(m.C2Time-DrinkC2.Jolt)/130.0;
            dc.PushTransform(new TranslateTransform(119+4*u,43-17*u));
            dc.PushTransform(new RotateTransform(-15+21*u));
            Shape(0xd07d92,Black,1.1,"M-6,-17 L3,-4 L6,-9 L10,11 L3,3 L0,8 Z");
            dc.Pop();dc.Pop();
        }
    }
    double nodC2,tiltC2,pitchC2;
}
