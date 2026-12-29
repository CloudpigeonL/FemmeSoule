using System;

// A row of joined radial gores. The waist is constrained to the pose;
// below it each fold has a free hem, with a lighter second flounce sewn on.
// State is advanced once by the animation clock, never by drawing or hit tests.
internal sealed class Drape
{
    const int Last=12;
    struct Spring {
        internal double x,v;
        internal void Step(double goal,double frequency,double damping,double h){
            v+=(frequency*frequency*(goal-x)-2*damping*frequency*v)*h;
            x+=v*h;
        }
    }
    struct Fold {
        public Spring hem,edge;
        public double lift,trim,dx,drift;
    }
    readonly Fold[] panels=new Fold[Last+1];
    Spring turn,swish,waist,rise,spread;
    Pose previous;
    internal double Spin,Wind,Panel,Volume,Skew,Compression;
    internal void Rest(){
        turn=swish=waist=rise=spread=new Spring();
        Array.Clear(panels,0,panels.Length);previous=new Pose();
        Spin=Wind=Panel=Volume=Skew=Compression=0;
    }
    static double Bound(double a,double b,double x){return Math.Max(a,Math.Min(b,x));}
    static double Arch(double x){double f=Math.Max(0,1-x*x);return f*f;}
    static double Blend(double a,double b,double x){return a+(b-a)*x;}
    // A raised knee pushes cloth locally. Off its contact patch the hem
    // is free to continue travelling after the foot has touched down.
    static double Knee(double x,double k,double side,double shift){
        double u=x-(side*(.32+.225*k)-shift);
        return k*(.16+.84*Arch(u/.78));
    }
    internal void Step(Pose end,double ms,double time){
        int count=Math.Max(1,(int)Math.Ceiling(ms/5));
        double h=ms*.001/count;
        for(int step=1;step<=count;step++){
            Pose p=Pose.Blend(previous,end,step/(double)count);
            double crouch=Math.Max(0,p.Y),force=p.Twist+p.Push*.066;
            double legs=p.L+p.R;
            waist.Step(p.X,17,.64,h);
            rise.Step(p.Y,20,.6,h);
            turn.Step(force,22,.67,h);
            swish.Step(force,16,.63,h);
            double heave=Bound(-6,4,(rise.x-p.Y)*.51);
            // Kick out on deceleration. The visible fabric fans farther on a
            // landing than in anticipation, even at equal knee compression.
            double fan=.48*crouch+3.1*legs+2.1*Math.Abs(force)+.53*Math.Max(0,-heave);
            spread.Step(fan,24,.56,h);
            Volume=Bound(0,11,.49*fan+.51*spread.x);
            Spin=Bound(-1.1,1.1,.36*force+.64*turn.x);
            double lag=Bound(-6.5,6.5,(waist.x-p.X)*.59);
            Wind=Bound(-19.5,19.5,Spin*13.5+lag+.67*p.Lean+p.Push*.52);
            Panel=Bound(-4.4,4.4,5*(force-swish.x)+.28*lag);
            Skew=Bound(-1,1,turn.v*.055+lag*.046);
            Compression=crouch;
            double shift=Bound(-.35,.35,(p.X+.44*Wind-p.Push)/49);
            for(int i=0;i<=Last;i++){
                double u=2.0*i/Last-1,edge=Math.Abs(u);
                double contact=Knee(u,p.L,-1,shift)+Knee(u,p.R,1,shift);
                double pull=Bound(0,1,contact);
                double stretch=Wind/18;
                double fly=2.7*stretch*stretch+edge*edge*(2.2*stretch*u+Volume*.31);
                double load=-.69*crouch-11.1*pull-fly+heave;
                double neighbours=(panels[Math.Max(i-1,0)].hem.x+panels[Math.Min(i+1,Last)].hem.x)/2;
                double goal=load+.18*(neighbours-panels[i].hem.x);
                panels[i].hem.Step(goal,31-6*edge,.63,h);
                double upper=.51*load+.49*panels[i].hem.x;
                upper=Math.Min(upper,2.8-12.7*pull-.73*crouch);
                double movement=Bound(0,1,legs+Math.Abs(Spin)+Math.Abs(heave)*.24);
                double flutter=movement*(1.46*Math.Sin(8.7*u-3.6*Spin+Skew)+.46*Math.Sin(time*5.3+4.8*u));
                panels[i].lift=Bound(-23.5,3.25,upper+flutter);
                panels[i].edge.Step(panels[i].lift,24-4*edge,.57,h);
                panels[i].trim=Bound(-3.5,3.5,.76*(panels[i].edge.x-panels[i].lift)+flutter*.46);
                // The lining lags the outer folds but stays caught in the seam.
                panels[i].drift=Bound(-4,4,5.2*(swish.x-Spin)+u*(spread.x-fan)*.64);
                panels[i].dx=Wind+u*Volume+(.92-u*u)*Spin*3.2+flutter*.79;
            }
        }
        previous=end;
    }
    internal void Sample(double u,out double dx,out double dy,double trim){
        double t=Bound(0,Last,(u+1)*.5*Last);
        int i=Math.Min(Last-1,(int)t);
        Fold a=panels[i],b=panels[i+1];
        dx=Blend(a.dx+trim*a.drift,b.dx+trim*b.drift,t-i);
        dy=Blend(a.lift+trim*a.trim,b.lift+trim*b.trim,t-i);
    }
}
