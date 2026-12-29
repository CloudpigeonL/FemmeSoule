using System;
using System.Collections.Generic;

// Local units are DIPs. Each line is a pose of the pelvis, weight bearing
// and tail effort. Time is measured against the original exposure sheet.
internal struct Pose
{
    public double X,Y,Lean,L,R,Flick,Air,Push,Twist;
    internal Pose(double x,double y,double lean,double l,double r,double flick,double air=0,double push=0,double tw=0)
    { X=x;Y=y;Lean=lean;L=l;R=r;Flick=flick;Air=air;Push=push;Twist=tw; }
    internal static Pose Blend(Pose a,Pose b,double u)
    {
        double v=1-u;
        return new Pose(v*a.X+u*b.X,v*a.Y+u*b.Y,v*a.Lean+u*b.Lean,v*a.L+u*b.L,v*a.R+u*b.R,
            v*a.Flick+u*b.Flick,v*a.Air+u*b.Air,v*a.Push+u*b.Push,v*a.Twist+u*b.Twist);
    }
}
internal sealed partial class Motion
{
    struct Key {
        public int T;
        public Pose P;
        public Key(int t,Pose p){T=t;P=p;}
    }
    static Key K(int t,double x=0,double y=0,double lean=0,double l=0,double r=0,double f=0,double air=0,double push=0,double tw=0)
    {return new Key(t,new Pose(x,y,lean,l,r,f,air,push,tw));}
    static Dictionary<string,Key[]> paths=new Dictionary<string,Key[]> {
        // A small turn at the belt is carried much farther at the free edge.
        // Positive twist opens the skirt to screen right. Loaded legs stay put.
        {"bow",new[]{K(0),K(182,-1,-1.8,-.5,0,.13,.06,tw:-.13),
            K(454,1,8.4,.6,0,0,.58,tw:.16),K(662,1.4,6.9,.6,0,0,.56,tw:.13),
            K(781,1,7.6,.4,0,0,.53),K(1010,-1.5,-2.6,-.9,0,.24,-.26,tw:-.2),K(1170,0,1.2),K(1420)}},
        {"tap",new[]{K(0),K(264,-4,2,-1,tw:.16),K(562,-7,-.6,-1.8,0,.34,.31,tw:-.13),
            K(759,-9,-1.2,-2.6,0,.76,.47,tw:.36),K(929,-7,2.8,-.5,0,0,.21,tw:-.24),
            K(1050,-7,2,-.6,0,0,.22,tw:-.26),K(1191,-8,-1.4,-2,0,.79,.51,tw:.44),
            K(1377,-5,2.3,.5,0,0,-.06,tw:-.14),K(1570,1,-.6,.9),K(1810)}},
        {"smile",new[]{K(0),K(184,-4,-1.8,-1.6,0,.43,.44,tw:-.27),K(409,-3,.5,-.6,0,.22,.25,tw:.12),K(755)}},
        {"notice",new[]{K(0),K(285,5,-1.7,1.6,.37,0,.64,tw:.3),K(506,2,1.8,.6,tw:-.07),K(805)}},
        {"glare",new[]{K(0),K(180,1,4.6,.4,tw:.17),K(419,-4,.4,-1.6,0,.22,-.38,tw:-.35),
            K(860,-5,1.5,-1,0,.1,-.3,tw:-.26),K(1101,-4,2.6,-.4,tw:-.19),K(1310,1,-.9,.6,tw:.13),K(1490)}},
        {"deal",new[]{K(0),K(315,5,3,1.7,.2,0,-.08,tw:.43),K(602,-8,-2.5,-2.45,0,.8,.52,tw:-.76),
            K(810,-7,0,-1.4,0,.42,.4,tw:-.5),K(1080,-8,-.9,-1.8,0,.52,.55,tw:-.62),
            K(1330,2,3.7,1,0,0,-.15,tw:.26),K(1505,1,-.6,.4),K(1640)}},
        {"pistols",new[]{K(0),K(270,-6,2.3,-2,0,.34,tw:-.42),K(452,-4,6,-2.9,0,0,-.2,tw:-.51),
            K(632,8,-3.2,3,1,0,.72,tw:.83),K(816,7,.3,1.6,.64,0,.61,tw:.55),
            K(1007,8,-1.4,2.1,.82,0,.58,tw:.69),K(1190,5,.1,1,.47,0,.25,tw:.31),K(1353,-1,3,-.7,tw:-.28),K(1630)}},
        {"sip",new[]{K(0),K(248,1,.7,.35),K(435,3,3.3,1,tw:.15),K(719,6,-1.5,1.6,.43,0,.36,tw:.55),
            K(1050,5,.45,1.3,.26,0,.24,tw:.37),K(1275,1,2,.35,tw:-.1),K(1520,-4,-.5,-1,0,.21,.23,tw:-.33),
            K(1740,-5,-2.3,-1.65,0,.5,.3,tw:-.45),K(1860,-4,-1.4,-1.4,0,.4,.28,tw:-.36),
            K(2070,0,4,0,0,0,-.26,tw:.13),K(2360,4,-1,.95,.32,0,.35,tw:.31),K(2580,3,.5,.56,tw:.2),K(2860)}},
        {"tipsy",new[]{K(0),K(214,1,1,.3),K(365,5,-2,1.7,.46,0,.18,tw:.33),K(563,8,3,5,0,0,-.21,tw:.59),
            K(682,2,7,.4,tw:-.22),K(866,-8,-3.5,-3,0,.86,.7,tw:-.79),K(1100,-6,0,-1.8,0,.37,.35,tw:-.54),
            K(1360,1,3,.45,tw:.09),K(1600,6,-2,1.45,.64,0,.41,tw:.56),K(1780,6,-1,1.2,.53,0,.37,tw:.52),
            K(1970,0,4,0,0,0,-.35),K(2090),K(2420),K(2510,-2,9,-1,tw:-.23),K(2650,1,5,.3,tw:.26),
            K(2800,8,-3.1,3.2,.73,0,.66,tw:.96),K(2910,1,3,.6,tw:.14),K(3020,-7,1.3,-2,0,.51,.27,tw:-.67),K(3220,-6,.2,-1.7,0,.32,.3,tw:-.39),K(3480)}},
        // Wind up on the left, brace against the lean with the left leg,
        // then take the weight on both knees when she swallows the glass.
        {"pat",new[]{K(0),K(275),K(630,.65,-.72,.15,f:.05,tw:.08),K(830,.6,-.42,.12),
            K(1080,-.82,4.15,-.4,f:.19,tw:-.13),K(1450,-2.95,1,-1.08,f:.61,tw:-.37),
            K(1770,-1.2,4.6,-.68,f:.27,tw:-.1),K(2130,2.35,1.1,.77,f:-.48,tw:.35),
            K(2440,1.66,3.95,.63,f:-.27,tw:.15),K(2790,-2.3,.8,-.91,f:.52,tw:-.27),
            K(3110,-1.86,3.15,-.54,f:.35,tw:-.16),K(3450,-.66,-.38,-.25,f:-.13,tw:.12),
            K(3740,1.9,1.63,.82,f:-.34,tw:.24),K(4120,1.5,1.08,.47,f:-.17,tw:.16),K(4560)}},
        {"wild",new[]{K(0),K(310,4,1.6,1,tw:.32),K(530,-7,.1,-2.7,0,.52,.24,tw:-.74),
            K(666,-6,4.8,-2.2,0,.14,-.17,tw:-.82),K(842,-8,-1,.5,0,.55,.34,tw:.26),
            K(1033,-11,-1.7,2,0,.92,.61,tw:.95),K(1250,-12,-2.6,2.4,0,1,.84,tw:1),
            K(1450,-10,3,1,0,.55,.38,tw:.59),K(1645,-11,-.8,1.7,0,.91,.31,tw:.87),
            K(1840,-7,.6,.2,0,.5,.05,tw:.54),K(2020,4,11.2,10,0,0,-.43,tw:-.68),
            K(2160,3,4,-1),K(2290,-3,-3,-5,0,.4,.52,tw:.45),K(2340,-2,-1,-4),K(2450,1,10.2,0,tw:-.45),K(2580,1,6.9,0,tw:-.26),
            K(2650,1,-1.9,0,0,0,.3,tw:.13),K(2790,2,3.4,1,0,0,.86,tw:.38),K(2930,1,2,.6,0,0,.48,tw:.17),K(3090,0,3.6,-1),
            K(3240,-2,5.5,0,tw:-.28),K(3455,0,.6,-.3,0,0,.18,tw:-.05),K(3640,1,1.5,.6),K(3820)}},
        {"jump",new[]{K(0),K(174,0,11,0,0,0,-.31),K(229,0,-1,0,0,0,.08),K(294,0,-12,0,.32,.44,.55,13),
             K(351,0,-16,-1.8,.64,.9,.81,17,tw:-.38),K(407,0,-12,0,.41,.5,.74,13),K(474,0,0,0,0,0,.3),K(541,1,11.5,1.3,0,0,-.33,tw:.26),
             K(708,0,-.8,0,0,0,.48),K(888,0,1),K(1130)}},
        {"watch",new[]{K(0),K(238,-1,2.6,-.8,tw:-.1),K(512,2,-1.3,1,.27,0,.2,tw:.26),
            K(895,4,.9,1.2,.31,0,.42,tw:.42),K(1330,3,1.9,1.5,.18,0,.68,tw:.34),
            K(1870,3,1.9,1.5,.18,0,.28,tw:.34),K(2030,4,1.1,1.7,.24,0,.57,tw:.41),
            K(2260,-2,3.8,-.5,0,0,-.17,tw:-.19),K(2500,-4,-1.1,-1,0,.42,.25,tw:-.28),K(2820,1,.2,.3),K(3000)}},
        {"hush",new[]{K(0),K(282,1.8,3.7,.55,tw:.18),K(581,-4.4,-1.4,-1.3,0,.52,.38,tw:-.4),
            K(892,-5,.35,-1.5,0,.31,.51,tw:-.42),K(1244,-6,-.9,-1.55,0,.53,.58,tw:-.38),
            K(1630,-5,.45,-1.3,0,.28,.17,tw:-.36),K(1870,-4,-.75,-1.1,0,.35,.24,tw:-.29),
            K(2180,.8,3.2,.45,0,0,-.16,tw:.19),K(2460,3,-1.4,1,.43,0,.23,tw:.32),K(2740)}},
        {"land",new[]{K(0,0,0),K(95,0,11,.65,0,0,-.28,tw:.23),K(241,-3,-2,-1.7,0,.27,.55,tw:-.31),K(397,1,1),K(590)}}
    };
    static readonly Key[] Arch426={
            K(666,-6,4.8,-2.2,0,.14,-.17,tw:-.82),K(842,-8,.5,14,0,.14,.34,tw:.26),
            K(968,-10,1,20,0,0,.61,tw:.95),K(1250,-11,.6,21,0,0,.84,tw:1),
            K(1450,-11,1,21,0,0,.38,tw:.81),K(1550,-10,3.6,17,0,0,-.12,tw:.62),K(1645,-9,1,12,0,.09,.31,tw:.57),
            K(1840,-7,.6,.2,0,.5,.05,tw:.54)
    };
    static Pose At(string act,double elapsed)
    {
        Key[] list;
        if(act==null||!paths.TryGetValue(act,out list))return new Pose();
        Pose basePose=Sample426(list,elapsed);
        if(act!="wild" || elapsed<=Arch426[0].T || elapsed>=Arch426[Arch426.Length-1].T)
            return basePose;
        // The arch has a separate time base. Keep the tail's original
        // impulse so the delayed tip settles on the same beat as before.
        Pose arch=Sample426(Arch426,elapsed);
        arch.Flick=basePose.Flick;
        return arch;
    }
    static Pose Sample426(Key[] list,double elapsed){
        for(int i=1;i<list.Length;i++)if(elapsed<=list[i].T){
            double u=Math.Max(0,(elapsed-list[i-1].T)/(list[i].T-list[i-1].T));
            return Pose.Blend(list[i-1].P,list[i].P,u*u*(3-2*u));
        }
        return list[list.Length-1].P;
    }
    public Pose Body;
    internal readonly Drape Cloth=new Drape();
    internal string Action;
    internal long C2Time=-1;
    internal bool C2Shadow {get{return C2Time>=DrinkC2.Shadow && C2Time<DrinkC2.ColorIn;}}
    internal long Elapsed, TasteMs=-1;
    internal Sway423 Sway;
    long held;
    internal long SilhouetteMs=-1;
    internal bool BlinkB2 { get {return SilhouetteMs>=DrinkB2.Blink && SilhouetteMs<DrinkB2.Reopen;} }
    internal bool LiftB2 { get {return SilhouetteMs>=DrinkB2.Lift;} }
    public double Time,Wave,Flare,Trail,Float;
    public bool Still;
    long last=-1;
    double delayed,mid,clothX,clothY,extra;
    static double Follow(double v,double target,double ms,double tau){return v+(target-v)*(1-Math.Exp(-ms/tau));}
    static double Sat(double x){return Math.Max(0,Math.Min(1,x));}
    public void Update(string action,long elapsed,long now,bool paused,bool suspended)
    {
        // The eyes play on the GIF clock while the body and its springs
        // hold. Never carry the hold into the next action or an interruption.
        long offset=action=="tipsy"?DrinkB2.Hold(elapsed):0;
        long added=Action=="tipsy" && action=="tipsy" ? Math.Max(0,offset-held) : 0;
        held=offset;
        long phaseB=elapsed-DrinkB2.Start;
        SilhouetteMs=action=="tipsy" && phaseB>=0 && phaseB<DrinkB2.Span ? phaseB : -1;
        C2Time=action=="wild"?elapsed:-1;
        if(C2Time>=0)elapsed=DrinkC2.Key(C2Time);
        elapsed-=offset;
        TasteMs=action=="tipsy" && elapsed>=DrinkB2.ExitKey ? elapsed-DrinkB2.ExitKey : -1;
        if(TasteMs>=0)elapsed=Reaction425.Key(TasteMs);
        Action=action;
        Sway=action=="dance"?new Sway423(elapsed):null;
        Elapsed=elapsed;
        double dt=last<0?32:Math.Min(65,Math.Max(0,now-last-added)); last=now;
        if(added>0 && dt==0 && !suspended)return;
        Still=paused&&action==null;
        if(Still){
            Cloth.Rest();Body=new Pose();Float=Trail=Flare=Wave=delayed=mid=clothX=clothY=extra=0;
            return;
        }
        Time+=dt*.001;
        bool hops=action=="hops",dizzy=action=="dizzy";
        Pose p=Sway!=null?Sway.Body:dizzy?Dizzy.At(elapsed):hops?Hops.At(elapsed):At(action,elapsed);
        Pose keyPose=p;
        if(action=="jump" && elapsed>=226 && elapsed<=474){
            double f=(elapsed-226)/248.0;
            p.Air=16*4*f*(1-f);
            p.Y=-p.Air;
        }
        bool flight=action=="left"||action=="right"||suspended;
        if(flight){
            double dir=action=="left"?-1:1;
            double kick=Math.Sin(Time*12);
            p=suspended?new Pose(0,-5+Math.Sin(Time*3),1.25*Math.Sin(Time*4),.42+.26*Math.Sin(Time*4),.42-.26*Math.Sin(Time*4),.2,5,0,.28*Math.Sin(Time*4-.6)):
                new Pose(0,-5,dir*2,.6-.39*kick,.6+.39*kick,.38,7,-dir*9,-dir*.38-.2*kick);
        }
        // Small, independent idle weight transfer. No change of camera scale.
        double shift=Math.Sin(Time*1.23);
        if(TasteMs>=0)p=Reaction425.Taste(TasteMs,p);
        double quiet=1-Sat((Math.Abs(p.X)+Math.Abs(p.Y)*2+p.Air)/7);
        // Do not mix the idle sway back in on the exact takeoff/landing
        // frames just because the belt crosses neutral on the way past.
        if(TasteMs>=0)quiet*=1-Hops.Ease(TasteMs/70.0)*(1-Hops.Ease((TasteMs-668)/173.0));
        if(action=="jump")quiet*=1-Sat(elapsed/120.0)*Sat((986-elapsed)/210.0);
        if(dizzy)quiet*=1-Hops.Ease(elapsed/180.0)*(1-Hops.Ease((elapsed-Dizzy.End-196)/204.0));
        if(hops)quiet*=1-Hops.Ease(elapsed/152.0)*(1-Hops.Ease((elapsed-Hops.End-208)/192.0));
        if(action=="pat")quiet*=1-Hops.Ease((elapsed-120)/450.0)*(1-Hops.Ease((elapsed-4110)/470.0));
        if(Sway!=null)quiet*=1-Sway.On;
        p.X+=2.75*quiet*shift;
        p.Y+=.82*quiet*Math.Sin(Time*2.46);
        p.Lean+=.81*quiet*shift;
        p.Twist+=quiet*(.14*shift+.065*Math.Sin(Time*2.46-.6));
        // Fidget independently of blinks and eye movements. Ease the interrupted
        // contact back out when a gesture takes priority.
        double phase=(Time+5.65)%8.4;
        double patSettle=action=="pat"?1-Hops.Ease(elapsed/350.0):0;
        if(action==null||action=="blink"||action=="notice"||action=="smile"||patSettle>0){
            double weight=.5-.5*Math.Cos(2*Math.PI*Sat(phase/2.42));
            double rocker=.5-.5*Math.Cos(2*Math.PI*Sat((phase-.62)/1.27));
            double other=Math.Cos(Math.PI*Math.Floor((Time+5.65)/8.4));
            if(action=="pat")other*=patSettle;
            p.X+=other*weight*5.25;
            p.Lean+=other*weight*1.3;
            p.Twist+=other*(weight*.28-.48*rocker);
            p.Y+=weight*1.52-2.21*rocker;
            p.Flick+=rocker*.43;
            // Shift the weight without opening either ankle.
            p.Lean+=other*rocker*.32;
        }
        double tap=Math.Max(0,Math.Sin(Time*1.23)) * quiet;
        if(!hops && action!=null && action!="blink")p.L+=.118*tap*tap*(1-patSettle);
        if(!hops && action!=null && action!="blink")p.R+=.089*Math.Pow(Math.Max(0,-shift),2)*quiet*(1-patSettle);
        Float=Follow(Float,flight?1:0,dt,64);
        // Drag starts and direction changes can interrupt any pose. Dissipate the
        // difference without snapping the feet or flipping the tail to the other side.
        if(flight || (action=="land"&&elapsed<105)){
            // Let both shoes pass through centre on a reversal, independently
            // of the faster kicking cycle. Restore contact promptly on release.
            double push=Follow(Body.Push,p.Push,dt,118);
            p=Pose.Blend(Body,p,1-Math.Exp(-dt/(flight?53:23)));
            if(flight)p.Push=push;
        }else if(action!="jump"&&(TasteMs<0||TasteMs>=841)&&(!hops||elapsed<100)&&(!dizzy||elapsed<92)){
            p=Pose.Blend(Body,p,1-Math.Exp(-dt/31));
        }
        // Do not low-pass the takeoff and landing through the pose filter.
        if(C2Time>=0&&!flight)p=DrinkC2.StepPose(p,keyPose,C2Time);
        Cloth.Step(p,dt,Time);
        Body=p;
        clothX=Follow(clothX,p.X,dt,81);
        clothY=Follow(clothY,p.Y,dt,86);
        Trail=Math.Max(-6,Math.Min(6,(clothX-p.X)*.67));
        Flare=Math.Max(-2.8,Math.Min(5.1,(p.Y-clothY)*.38+(p.L+p.R)*2.1+Float));
        mid=Follow(mid,p.Flick,dt,102);
        delayed=Follow(delayed,mid,dt,155);
        extra=Follow(extra,p.Push,dt,190);
        Wave=.32+.27*Math.Sin(Time*1.94-.8)+.095*Math.Sin(Time*3.28)+delayed*.86+extra*.014;
    }
}

