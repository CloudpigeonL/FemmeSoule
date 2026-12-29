using System;

// One clock for both shoes and all secondary motion. The six exposures in
// the supplied GIF begin at 0, 80, 160, 240, 360 and 440 ms.
internal static class Hops
{
    internal const int Lead=160, Cycle=520, Count=10, End=Lead+Cycle*Count, Duration=End+400;
    const double Takeoff=178, Flight=Cycle-Takeoff, Height=10.9;
    static double Clamp(double x){return Math.Max(0,Math.Min(1,x));}
    internal static double Ease(double x){x=Clamp(x);return x*x*(3-2*x);}
    internal static double Weight(double time){return Ease(time/Lead)*(1-Ease((time-End-76)/290));}
    static double Cubic(double u,double a,double b,double tangA,double tangB){
        return a+(b-a)*Ease(u)+u*(1-u)*((1-u)*tangA-u*tangB);
    }
    internal static Pose At(double time){
        double t=time-Lead;
        double speed=4*Height/Flight;
        if(t<0)return new Pose();
        if(time>=End){
            // The very last contact follows through. Never wrap into an
            // eleventh takeoff, even while the ears are still settling.
            double d=time-End;
            double sink=d<72?Cubic(d/72,0,5.1,speed*72,0):
                d<236?5.1-(5.1+.64)*Ease((d-72)/164):-.64*(1-Ease((d-236)/128));
            return new Pose(0,sink,0,0,0,-.2*Weight(time));
        }
        double k=t%Cycle;
        if(k<Takeoff){
            double y=k<82 ? Cubic(k/82,0,6.25,t<Cycle?0:speed*82,0) :
                Cubic((k-82)/(Takeoff-82),6.25,0,0,-speed*(Takeoff-82));
            return new Pose(0,y,0,0,0,-.24*Ease(y/6.25));
        }
        double u=(k-Takeoff)/Flight;
        double air=Height*4*u*(1-u);
        double toes=.365*Ease(u/.47)*(1-Ease((u-.55)/.45));
        return new Pose(0,-air,0,toes,toes,.69*air/Height,air);
    }
    // Monotone cubic interpolation at the sheet's nonuniform timings. This
    // keeps an ear moving through the passing poses without overshooting.
    static readonly int[] cues={0,80,160,240,360,440,520};
    static double Slope(double a, double b){return a*b<=0?0:2*a*b/(a+b);}
    internal static double Sample(double time,double rest,double a,double b,double c,double d,double e,double f){
        if(time<=0||time>=Duration)return rest;
        if(time<Lead)return rest+(a-rest)*Weight(time);
        if(time>=End){
            double after=time-End;
            if(after<76)return Cubic(after/76,a,b,76*Slope((a-f)/80,(b-a)/80),0);
            double over=rest+.11*(rest-b);
            return after<243?b+(over-b)*Ease((after-76)/167):over+(rest-over)*Ease((after-243)/134);
        }
        double t=(time-Lead)%Cycle;
        int i=0;while(t>=cues[i+1])i++;
        double[] v={a,b,c,d,e,f,a};
        int prev=(i+5)%6,next=(i+1)%6;
        double step=cues[i+1]-cues[i];
        double left=(v[i]-v[prev])/(cues[prev+1]-cues[prev]);
        double main=(v[i+1]-v[i])/step;
        double right=(v[next+1]-v[next])/(cues[next+1]-cues[next]);
        return Cubic((t-cues[i])/step,v[i],v[i+1],step*Slope(left,main),step*Slope(main,right));
    }
}
