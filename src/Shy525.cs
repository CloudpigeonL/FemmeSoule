using System;
using System.Windows.Media;

internal sealed partial class Actor {
    RestFace patFace525;
    double patAmount525,patBlink525,lastBlink525,lastWide525,lastShy525;
    long lastPaint525=-1000,trackingBlink525=-1000;
    string lastFrame525,interrupted525;
    void BlinkWhileLooking525(long now){
        if(Rest!=RestFace.Relaxed && Look>=0 && now>=blinkAt){
            trackingBlink525=now;
            blinkAt=now+random.Next(2350,4200);
        }
    }
    static double Blink525(long t){
        return DrinkC2.Ease(t,0,72)*(1-DrinkC2.Ease(t,116,209));
    }
    void RememberRendered525(Motion m,long now){
        lastPaint525=now;
        lastFrame525=Frame;
        lastWide525=m.RestWide;lastShy525=m.RestShy;
        lastBlink525=ActionName=="blink"&&Rest==RestFace.Relaxed?
            (Frame=="idle5"?1:Frame=="idle4"?.58:0):m.RestBlink;
    }
    void RememberStart525(long now){
        bool recent=now>=lastPaint525 && now-lastPaint525<150;
        bool idle=!Busy||ActionName=="blink";
        patBlink525=recent?lastBlink525:ActionName=="blink"?Blink525(now-Started):0;
        // In a point-blank interruption keep the last painted pose (including
        // any props) for the lead-in, then break contact with a short blink.
        interrupted525=recent&&!idle?lastFrame525:null;
        if(interrupted525!=null&&ActionName!="pat")patBlink525=1;
        patFace525=Rest;
        patAmount525=Rest==RestFace.Relaxed?0:1;
        if(recent && (idle||ActionName=="pat")){
            patFace525=lastShy525>0?RestFace.Shy:lastWide525>0?RestFace.Open:RestFace.Relaxed;
            patAmount525=Math.Max(lastWide525,lastShy525);
            if(interrupted525!=null && lastShy525==0 && lastWide525==0)patBlink525=1;
        }
    }
}
internal sealed partial class Motion {
    internal string HeldPose525;
    internal double PatOpening525;
    internal bool PatLead525 {get{return Action=="pat"&&Elapsed<155;}}
}
internal sealed partial class Ink {
    void Cheeks525(){
        dc.PushTransform(new TranslateTransform(0,3.7));
        FlushA12(false);dc.Pop();
    }
    void ShyEye525(int side,double look,double blink,double aperture,double rings){
        // Lead with the gaze. Limit travel at the narrower nasal edge.
        double offset=look*(side*look<0?.68:1.23);
        Eye420(side,153.4,102.9-3.6*blink,aperture,blink,Iris420.ShyWide,offset,rings,.18);
    }
    void WideIris525(int s,double u,double look,double rings){
        double x=look+3.25*rings*(1-Cue(Math.Abs(look),0,4.8));
        double y=10.1*(1-u)+2.55*rings+pitch414*3.8;
        dc.PushTransform(new TranslateTransform(x*s,y));
        if(rings<.55)Classic418(s>0,1-u);
        if(rings>0){
            dc.PushOpacity(Cue(rings,0,.55));
            dc.PushTransform(new TranslateTransform(42.4,.2));
            Shape(s<0?0x291e29:0xf05378,0x100d12,3.25,IrisPath418);
            dc.PushOpacity(Cue(rings,.22,.88));
            int highlight=s<0?0xdcc7d1:0xffe6ec;
            dc.DrawEllipse(null,Edge(highlight,1.80),P(0,0),12.08,13.5);
            dc.DrawEllipse(null,Edge(highlight,1.65),P(0,0),6.45,7.29);
            Dot(highlight,P(.07,.04),2.53,2.96);
            Dot(s<0?0xdcc7d1:0xfff2f5,P(-s*8,-13.6),2.85,3.02);
            dc.Pop();
            // Keep the catchlight through the handoff from rings to the cross.
            if(rings<.88){
                dc.PushOpacity(1-Cue(rings,.57,.88));
                Dot(s<0?0xefe1e8:0xfff4f4,P(0,0),2.4,2.9);
                Dot(0xfff4f4,P(-s*8,-13.6),2.5,2.6);
                dc.Pop();
            }
            dc.Pop();dc.Pop();
        }
        dc.Pop();
    }
    // Continue the incoming aperture as the hand approaches. The open
    // and shy eyes never dip to the relaxed half-lid on the way up.
    void PatStart525(double t,double focus,double ready,double wide,double y,double w,double h,double joy){
        double shy=m.RestShy,start=Math.Max(shy,m.RestWide);
        double aperture=wide;
        if(start>0){
            if(shy>0){
                bashfulBrow=.52*shy;
                dc.PushOpacity(shy);Cheeks525();dc.Pop();
                SweatA12(shy);
            }
            dc.PushOpacity(start);
            Blob(0xffe5df,P(153.1,117.6),P(155.1,120.1),P(152.5,120.8));
            dc.Pop();
        }
        Rose419(120,.06*(1-start));
        for(int s=-1;s<=1;s+=2){
            if(shy>0)ShyEye525(s,focus,0,aperture,shy);
            else if(start>0||ready>=1)Eye420(s,153.4,102.9,aperture,0,Iris420.Classic,focus,0,.18);
            else SoftLid430(s,.5,focus,0,0,ready);
        }
        if(ready>=1){Smile419(y,w,h,3.8-4.8*joy,0);return;}
        if(shy>0){
            double k=ready;
            dc.PushTransform(new TranslateTransform(153.45,Mix(126.6,y,k)));
            for(int s=-1;s<=1;s+=2){
                dc.PushTransform(new ScaleTransform(s,1));
                double width=Mix(9.76,w,k),end=s>0?-.91*k:0;
                Paint(0x391321,0x290f1b,k*1.1,P(width,end),g=>{
                    Q(g,P(width*.64,Mix(3.47,1.45,k)),P(-.41,Mix(3.57,1.67,k)));
                    To(g,P(-.41,Mix(5.29,h,k)));
                    Q(g,P(width*.65,Mix(5.12,h,k)),P(width+.15,end+.89*(1-k)));
                    Q(g,P(width+.79*(1-k),end+.29*(1-k)),P(width,end));
                });
                dc.Pop();
            }
            dc.Pop();
        }else Lip430(ready,false);
    }
}
