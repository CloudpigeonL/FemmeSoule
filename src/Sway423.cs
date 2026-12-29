using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// FemmeSoule_Standby_B02: 12 exposures, including the duplicate holds.
// Direction is screen-space. The left run exchanges joints, never the artwork.
internal sealed class Sway423 {
    internal const int Lead=240, Cycle=500, Count=5, Switch=Lead+Count*Cycle,
        End=Switch+Count*Cycle, Duration=End+320;
    static readonly int[] cue={0,40,80,130,170,210,250,290,330,380,420,460,500};
    internal readonly double On,Dir,Aim,Dip,Rise,Nod,Turn,Fan,Hang,Arm,Fall;
    readonly double phase;
    internal readonly Pose Body;
    static double Ease(double x){return Hops.Ease(x);}
    static double Slope(double a,double b){return a*b<=0?0:2*a*b/(a+b);}
    // Match the source timing at the knots. Zero tangents on the held poses.
    double Key(double a,double b,double c,double d,double e,double f,double g){
        double[] v={a,b,c,c,d,d,e,e,f,g,g,g,a};
        int i=0;while(i<11 && phase>=cue[i+1])i++;
        int l=(i+11)%12,r=(i+1)%12;
        double dt=cue[i+1]-cue[i],u=(phase-cue[i])/dt;
        double left=(v[l+1]-v[l])/(cue[l+1]-cue[l]),s=(v[i+1]-v[i])/dt;
        double right=(v[r+1]-v[r])/(cue[r+1]-cue[r]);
        return On*(v[i]+(v[i+1]-v[i])*Ease(u)+dt*u*(1-u)*((1-u)*Slope(left,s)-u*Slope(s,right)));
    }
    internal Sway423(long ms){
        On=Ease((ms-30)/210.0)*(1-Ease((ms-End)/276.0));
        // Cut the B02 loop inside its 80..130 ms low hold. Both ends of
        // each beat are now the same centred crouch, even on the hand-off.
        long clock=Math.Max(0,Math.Min(ms-Lead,End-Lead));
        phase=(clock+100)%Cycle;
        Dir=ms<Switch?1:-1;
        // Wrists, eartips and the bell settle before switching sides.
        // Keep the full high pose. Suppress the extra tilt in the pickup.
        double beat=clock%Cycle;
        Aim=Dir*On*Ease((beat-5)/146.0)*(1-Ease((beat-348)/136.0));
        Dip=Key(.34,.77,1,.15,0,0,0);
        Rise=Key(0,0,0,.45,.9,.96,1);
        Nod=Key(.15,1.55,2.45,-.35,-1.75,-1.85,-1.95);
        Turn=Dir*Key(-1.25,-.42,0,-1.42,-2.15,-2.35,-2.45);
        Fan=Key(.35,.82,1,.64,.24,.06,0);
        Hang=Key(.14,0,0,.44,.72,.88,1);
        Arm=.65*Key(.42,.17,0,.53,.92,.97,1)+.35*Math.Abs(Aim);
        Fall=Key(.65,.32,0,.78,.93,.99,1);
        double heel=.46*Rise+.07*(On-Dip);
        Body=new Pose(Dir*Key(1.68,.5,0,2.04,3.48,3.92,4.15),
            Key(1.3,3.85,5.3,-.95,-2.3,-2.55,-2.7),
            Dir*Key(4.25,1.25,0,4.8,8.4,9.27,9.6),
            heel*(1+Dir)*.5,heel*(1-Dir)*.5,
            Key(.21,.03,-.3,.41,.64,.4,.19),0,0,Dir*Key(.4,.13,0,.47,.76,.82,.83));
    }
}

internal sealed partial class Ink {
    Sway423 Sway {get{return m.Sway;}}
    void Dance423(BitmapSource idle){
        var d=Sway;
        double w=d.On;
        // Hands travel from behind the waist. Keep the shoulders inside
        // their original stitched caps while the fists clear the side locks.
        rearArms419=()=>Arms423(false);
        dc.PushTransform(new MatrixTransform(.641,0,0,.726,-153*.641,-135.452));
        PetiteSuit(idle,new Rect(0,0,idle.PixelWidth,idle.PixelHeight),d.Nod,1+.044*d.Fan-.032*d.Hang,1+.055*d.Hang-.042*d.Fan);
        dc.Pop();
        Skirt(0);Sash();
        dc.PushTransform(new TranslateTransform(2.5*d.Aim,d.Nod*.726));
        dc.PushTransform(new RotateTransform(d.Turn,0,-28));
        dc.PushTransform(new MatrixTransform(.641,0,0,.726,-153*.641,-135.452));
        HopEars(0);
        model=true;StartHead();Frame414();
        // Keep the approved idle face at the ends of the closing/opening arc.
        if(w<.09){
            RestInk430("idle1");
        }else{
            double pitch=5.7*d.Rise-1.35*d.Dip;
            Shape(complexion,-1,0,"M101,96 Q106,58 153,58 Q200,58 205,96 L203,113 183,126 171,140 Q153,145 135,140 L116,124 103,114Z");
            Rose419(120-pitch,.08+.6*w);
            for(int side=-1;side<=1;side+=2)
                Eye420(side,153.4,102.9-pitch-3.45*w,0,Math.Min(1,w*1.3),Iris420.Classic,0,0,.32+.63*d.Rise);
            Smile419(128-8.4*w-pitch,10-3.2*w+1.1*d.Dip,2.8+14*w+2.3*d.Rise,3.6-4.4*w,0);
            lift429=pitch*.82;
            drift429=-2.1*d.Aim;
        }
        EndHead();dc.Pop();dc.Pop();dc.Pop();
        Arms423(true);
    }
    void Arms423(bool front){
        var d=Sway;
        for(int s=-1;s<=1;s+=2){
            double up=(1-s*d.Aim)*.5;
            double k=d.On;
            double wx=s*Mix(6,Mix(37+6*d.Fall,51-3*d.Arm,up),k);
            double wy=Mix(4,Mix(-6+10*d.Fall,-13-20*d.Arm,up),k);
            double ex=s*Mix(18.5,Mix(31,38+4*d.Arm,up),k);
            double ey=Mix(-2,Mix(-4,4-11*d.Arm,up),k);
            double angle=-s*Mix(31,Mix(17+4*d.Fall,6+5*d.Arm,up),k)-p.Lean;
            if(!front){
                SoftArm411(s,ex,ey,wx,wy);
            }
            if(front!=(k>.78))continue;
            Hammer424(s,wx,wy,angle);
        }
    }
}
