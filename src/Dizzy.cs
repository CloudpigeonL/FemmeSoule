using System;

// Standby_B01 has two opposite four-beat arcs. Keep the eight drawings
// on the uploaded 120 ms clock; only the approach and release sit outside.
internal static class Dizzy
{
    internal const int Lead=240, Step=120, Cycle=8*Step, Count=10;
    internal const int End=Lead+Cycle*Count, Duration=End+400;
    static double Slope(double x,double y){return x*y<=0?0:2*x*y/(x+y);}
    internal static double Sample(double ms,double rest,params double[] pose){
        if(ms<Lead)return rest+(pose[0]-rest)*Hops.Ease(ms/Lead);
        if(ms>=End){
            double d=ms-End;
            double overshoot=rest-.09*(pose[0]-rest);
            if(d<=248)return pose[0]+(overshoot-pose[0])*Hops.Ease(d/248);
            return overshoot+(rest-overshoot)*Hops.Ease((d-248)/152);
        }
        double at=(ms-Lead)%Cycle/Step;
        int n=pose.Length,k=(int)at,i=k%n;
        double t=at-k;
        double a=pose[i],b=pose[(i+1)%n];
        double m=Slope(a-pose[(i+n-1)%n],b-a),r=Slope(b-a,pose[(i+2)%n]-b);
        return a+(b-a)*Hops.Ease(t)+t*(1-t)*((1-t)*m-t*r);
    }
    internal static Pose At(double t){
        // Both shoes take weight at the bottom. The relieved heel rises
        // on the way up, and returns before the other side sinks down.
        double x=Sample(t,0,-4.9,-2.2,-.92,.77,4.9,2.2,.92,-.77);
        double y=Sample(t,0,5.95,2.17,-.05,-2.72);
        double lean=Sample(t,0,1.93,2.22,2.18,2.73,-1.93,-2.22,-2.18,-2.73);
        double turn=Sample(t,0,-.34,-.48,-.36,-.05,.34,.48,.36,.05);
        double l=Sample(t,0,0,0,0,0,0,.3,.392,.24);
        double r=Sample(t,0,0,.3,.392,.24,0,0,0,0);
        return new Pose(x,y,lean,l,r,Sample(t,0,.13,.52,.41,-.06,.2,.64,.52,.04),0,0,turn);
    }
}

internal sealed partial class Ink
{
    bool Dazed {get{return m.Action=="dizzy";}}
    double Bob(double rest,double a,double b,double c,double d){return Dizzy.Sample(m.Elapsed,rest,a,b,c,d);}
    double Across(double a,double b,double c,double d){return Dizzy.Sample(m.Elapsed,0,a,b,c,d,-a,-b,-c,-d);}
}
