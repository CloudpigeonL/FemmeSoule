using System;
using System.Collections.Generic;
using System.Linq;

internal sealed class Beat
{
    internal readonly string Frame;
    internal readonly int Duration;
    internal Beat(string frame,int duration){Frame=frame;Duration=duration;}
}
// FemmeSoule_Drink_B2 frames 20..42 occupy [830,1790) ms in the GIF.
// Keep the silhouette clock separate from the gesture and the physical jump.
internal static class DrinkB2
{
    internal const int Start=2050, Blink=420, Reopen=500, Lift=880, Span=960;
    internal const int Duration=Start+Span+1468;
    internal const int ExitKey=Start+380;
    internal static long Hold(long ms){return Math.Max(0,Math.Min(Span-380,ms-2200));}
}
internal static class Choreography
{
    internal static readonly Dictionary<string,Beat[]> Clips=new Dictionary<string,Beat[]>();
    internal static readonly string[] Demo={"bow","tap","deal","pistols","sip","tipsy","wild","dance","glare","jump","watch","hush","hops","dizzy","pat"};
    internal static readonly string[] MenuNames={"背手鞠躬","背手点脚","摊掌邀局","眨眼双指枪","第一杯 · 抿一口","第二杯 · 仰头倒酒","第三杯 · 杯子呢？","微醺摇摆","沉脸盯人","蹦一下","只看我","嘘，替我保密","背手小跳 ×10","圈圈眼摇摆 ×10","Darling · 摸摸头"};
    internal static readonly string[] Drinks={"sip","tipsy","wild"};
    internal static readonly string[] IdleActs={"watch","deal","sip","pistols","hush","tipsy","dance","dizzy","wild","hops","bow"};
    static void Add(string name,string spec)
    {
        Clips[name]=spec.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries)
            .Select(s=>s.Split('/')).Select(t=>new Beat(t[0],int.Parse(t[1]))).ToArray();
    }
    static Choreography()
    {
        // Deliberate holds between quick, hand-drawn accents. The blink follows A_Blink 44..47.
        Add("blink","idle4/45 idle5/85 idle4/45 idle1/190");
        Add("smile","idle4/55 idle8/460 idle4/95 idle1/180");
        Add("notice","idle2/230 idle3/290 idle2/98 idle4/70 idle1/240");
        Add("bow","idle1/160 idle4/65 idle5/90 idle6/104 idle7/430 idle6/100 idle5/66 idle4/55 idle2/330 idle1/200");
        Add("tap","idle1/235 eyes8/245 eyes9/205 eyes6/228 idle4/72 idle8/422 idle4/84 idle1/336");
        Add("glare","idle4/68 idle5/160 idle9/900 idle4/110 idle5/90 idle1/240");
        Add("deal","idle1/160 offer1/92 offer2/235 offer3/98 offer4/560 offer3/111 offer2/96 offer1/88 idle1/220");
        Add("pistols","idle1/100 offer1/72 offer2/125 offer5/130 offer6/88 offer7/52 offer8/490 offer9/160 offer6/86 offer5/66 offer2/85 offer1/70 idle1/170");
        // A and B use continuous poses on the same idle skeleton.
        Add("sip","idle1/2931");
        Clips["tipsy"]=new[]{new Beat("idle1",DrinkB2.Duration)};
        // C2: swallow, silhouette, spring forward and recover.
        Clips["wild"]=new[]{new Beat("idle1",DrinkC2.Duration)};
        Clips["dance"]=new[]{new Beat("idle1",Sway423.Duration)};
        Add("jump","idle1/84 drag8/149 drag7/230 drag8/123 idle5/75 idle8/312 idle4/96 idle1/210");
        // These gestures use continuously keyed facial and arm controls.
        Add("watch","idle1/3000");
        Add("hush","idle1/2800");
        Clips["dizzy"]=new[]{new Beat("idle1",Dizzy.Duration)};
        Clips["hops"]=new[]{new Beat("idle1",Hops.Duration)};
        Add("pat","idle1/4800");
        Add("land","drag8/115 drag9/192 idle8/124 idle1/182");
        Add("left","drag1/104 drag2/88 drag3/109 drag2/91");
        Add("right","drag4/104 drag5/88 drag6/109 drag5/91");
    }
    internal static string DrinkAt(int index){return Drinks[index%Drinks.Length];}
    internal static int Gaze(double x,double y,int current)
    {
        double distance=x*x+y*y;
        if(distance<32*32||distance>425*425)return -1;
        double raw=(Math.Atan2(y,x)*4/Math.PI+8)%8;
        if(current>=0 && Math.Abs((raw-current+12)%8-4)<0.63)return current;
        return ((int)Math.Round(raw))%8;
    }
    internal static readonly string[] Directions={"eyes6","eyes9","eyes8","eyes7","eyes4","eyes1","eyes2","eyes3"};
}
internal sealed partial class Actor
{
    internal string Frame="idle1";
    internal long Started {get;private set;}
    internal string ActionName {get;private set;}
    internal bool Busy {get{return ActionName!=null;}}
    internal bool Paused;
    internal int Look=-1;
    internal bool DemoMode {get;private set;}
    internal int CupIndex {get;private set;}
    int index,nextDemo,demoEnd,queuedCups;
    // Startup, a random performance or a pat earns a full idle interval.
    bool renewIdleInterval=true;
    long nextBeat,gestureAt=12500,blinkAt=2300,cupAt=-100000,lookAt;
    readonly Random random=new Random();
    internal void Begin(string name,long now)
    {
        DemoMode=false;
        queuedCups=0;
        Start(name,now);
    }
    void Start(string name,long now)
    {
        if(name=="pat")RememberStart525(now);
        trackingBlink525=-1000;
        Look=-1;
        // A vertical pickup also starts a drag loop. Clear the shy face
        // only after crossing the drag threshold, before capturing the face.
        if((name=="left" || name=="right") && Rest==RestFace.Shy) Rest=normal;
        BeforeAction=name=="pat"?patFace525:Busy&&ActionName!="blink"?RestFace.Relaxed:Rest;
        if(name=="pat"){Rest=RestFace.Shy;renewIdleInterval=true;}
        ActionName=name;Started=now;
        index=0;
        var first=Choreography.Clips[name][0];
        Frame=first.Frame;
        nextBeat=now+first.Duration;
    }
    internal void Reset(long now)
    {
        if(Busy&&ActionName!="blink")settleAt=now;
        DemoMode=false;queuedCups=0;ActionName=null;Look=-1;Frame="idle1";
        blinkAt=now+2400;gestureAt=now+15000;renewIdleInterval=false;
    }
    internal void Demo(long now,bool newGestures=false)
    {
        Reset(now);
        int first=newGestures?Array.IndexOf(Choreography.Demo,"watch"):0;
        demoEnd=newGestures?Array.IndexOf(Choreography.Demo,"hush")+1:Choreography.Demo.Length;
        DemoMode=true;nextDemo=first+1;Start(Choreography.Demo[first],now);
    }
    internal void Drink(long now)
    {
        if(Busy && !DemoMode && Array.IndexOf(Choreography.Drinks,ActionName)>=0){
            queuedCups=Math.Min(queuedCups+1,2);return;
        }
        DemoMode=false;
        if(now-cupAt>90000)CupIndex=0;
        cupAt=now;Start(Choreography.DrinkAt(CupIndex),now);CupIndex=(CupIndex+1)%3;
    }
    internal void Seek(int target,long now)
    {
        if(Busy||Paused||now<lookAt)return;
        if(target==Look)return;
        if(target<0){
            Frame=Look<0?"idle1":"eyes5";
            Look=-1;lookAt=now+84;return;
        }
        if(Look<0)Look=target;
        else {
            int delta=(target-Look+8)%8;
            // A sudden pointer jump crosses center, never whips the head through a full arc.
            if(delta>=3&&delta<=5){Frame="eyes5";Look=-1;lookAt=now+75;return;}
            Look=(Look+(delta>4?7:1))%8;
        }
        Frame=Choreography.Directions[Look];lookAt=now+83;
    }
    internal void Step(long now,bool dragging,bool pointerActive,bool over,bool interacting=false)
    {
        if(Busy){
            if(now<nextBeat)return;
            var seq=Choreography.Clips[ActionName];
            if(++index>=seq.Length){
                if(dragging && (ActionName=="left"||ActionName=="right"))index=0;
                else {
                    if(ActionName!="blink"){
                        settleAt=ActionName=="pat"?now-SettleTime:now;
                        // Manual clips need a short settling period. Repeated requests
                        // must not restart the entire automatic countdown each time.
                        gestureAt=renewIdleInterval||DemoMode ? now+random.Next(14500,20800)
                                                             : Math.Max(gestureAt,now+1200);
                        renewIdleInterval=false;
                    }
                    ActionName=null;Frame="idle1";
                    if(queuedCups>0){queuedCups--; Drink(now);return;}
                    if(DemoMode && nextDemo<demoEnd){
                        Start(Choreography.Demo[nextDemo++],now);return;
                    }
                    DemoMode=false;
                    blinkAt=now+random.Next(2100,4200);
                    return;
                }
            }
            Frame=seq[index].Frame;
            nextBeat=Math.Max(now+seq[index].Duration/2,nextBeat+seq[index].Duration);
            return;
        }
        if(Paused||dragging)return;
        // Gaze and panel hover may defer the gesture briefly, never indefinitely.
        // A pending click still takes priority over starting an automatic clip.
        if(!interacting && now>=gestureAt && (!(pointerActive||over) || now-gestureAt>=900)){
            RandomAct(now);
            return;
        }
        if(pointerActive){BlinkWhileLooking525(now);return;}
        if(Look>=0){Seek(-1,now);blinkAt=Math.Max(blinkAt,now+360);return;}
        if(now>=lookAt)Frame="idle1";
        if(now>=blinkAt)Start("blink",now);
    }
}
