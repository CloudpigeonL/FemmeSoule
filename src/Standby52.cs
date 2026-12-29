using System;
using System.Windows;
using System.Windows.Media;

internal enum RestFace { Relaxed, Open, Shy }

internal sealed partial class Actor {
    internal RestFace Rest {get;private set;}
    internal RestFace BeforeAction {get;private set;}
    RestFace normal=RestFace.Relaxed;
    const int SettleTime=248;
    long settleAt=-SettleTime;
    readonly string[] bag=(string[])Choreography.IdleActs.Clone();
    int remaining;
    string lastPick;

    // Only the automatic scheduler and the explicit random menu use this.
    // Manual playback of the same clip, gaze, dragging and blinks do not.
    internal void RandomAct(long now){
        if(remaining==0){
            remaining=bag.Length;
            for(int i=remaining-1;i>0;i--){
                int j=random.Next(i+1);
                string swap=bag[i];bag[i]=bag[j];bag[j]=swap;
            }
            if(remaining>1 && bag[remaining-1]==lastPick){
                bag[remaining-1]=bag[0];bag[0]=lastPick;
            }
        }
        lastPick=bag[--remaining];
        Begin(lastPick,now);
        renewIdleInterval=true;
        normal=normal==RestFace.Open?RestFace.Relaxed:RestFace.Open;
        Rest=normal;
    }
    internal void UpdateMotion(Motion m,long now,bool suspended){
        long elapsed=now-Started;
        m.HeldPose525=ActionName=="pat" && elapsed<82?interrupted525:null;
        if(m.HeldPose525!=null)return;
        m.PatOpening525=ActionName=="pat"?patAmount525:0;
        m.Update(ActionName,elapsed,now,Paused,suspended);
        bool blink=ActionName=="blink";
        bool pat=ActionName=="pat";
        m.Aim52(Look,now,(Busy&&!m.PatLead525)||suspended||Paused);
        RestFace face=Rest;
        double strength=DrinkC2.Ease(now-settleAt,0,SettleTime);
        if(Busy && !blink){
            face=BeforeAction;
            strength=pat?patAmount525*(1-DrinkC2.Ease(elapsed,155,460)):1-DrinkC2.Ease(elapsed,0,118);
            if(ActionName=="pat" && elapsed>=3230){
                face=RestFace.Shy;
                strength=DrinkC2.Ease(elapsed,3230,3440);
            }
        }
        m.RestWide=face==RestFace.Open?strength:0;
        m.RestShy=face==RestFace.Shy?strength:0;
        m.RestSettled=!Busy&&strength>=1;
        m.RestBlink=blink?Blink525(elapsed):pat?patBlink525*(1-DrinkC2.Ease(elapsed,interrupted525==null?0:85,154)):
            !Busy?Blink525(now-trackingBlink525):0;
        RememberRendered525(m,now);
    }
}
internal sealed partial class Motion {
    internal double RestWide,RestShy,RestBlink;
    internal bool RestSettled;
}

internal sealed partial class Ink {
    // A01 and A12 share the same collar, jaw, hair foreground and mouth socket.
    double bashfulBrow;
    bool SpecialRest52 {get{return m.RestWide>0 || m.RestShy>0;}}
    void IdleFace52(double look,double pitch,double ready=0){
        double shy=m.RestShy,wide=m.RestWide,blink=m.RestBlink;
        if(shy>0){
            dc.PushOpacity(shy);
            bashfulBrow=shy*.52;
            Cheeks525();
            Blob(0xffe5df,P(153.1,117.6),P(155.1,120.1),P(152.5,120.8));
            dc.Pop();
        }
        if(wide>0){
            dc.PushOpacity(wide);
            Dot(0xffe6e7,P(153.9,119.55),.96,1.13);
            dc.Pop();
        }
        for(int s=-1;s<=1;s+=2){
            if(shy>0){
                ShyEye525(s,look,blink,shy,shy);
            }else if(wide>0){
                // The head already turns six units. The nasal edge leaves less
                // room for the trailing iris than the outside corner does.
                double offset=look*(s*look<0?.49:1.27);
                Eye420(s,153.4,102.9-3.6*blink,wide,blink,Iris420.Classic,offset,0,.18);
            }else{
                SoftLid430(s,.5*(1-blink),look,pitch,0,ready*(1-shy),shy);
            }
        }
        if(shy>0){
            LipA12(shy);
        }else Lip430(0,false);
    }
}
