using System;
using System.Windows;
using System.Linq;
using System.Collections.Generic;
using System.IO;
internal static class PetTests
{
    static int n;
    static void Verify(bool value,string reason){if(!value)throw new Exception(reason);n++;}
    static void CheckIdleFaces()
    {
        // Exercise the same scheduler and motion updates as the live window.
        foreach(string mode in new[]{"tracking","hover","manual","quiet"}){
            var a=new Actor();
            var m=new Motion();
            int changes=0, lastChange=0, nextTap=12000;
            bool wideBlink=false;
            var last=RestFace.Relaxed;
            a.Begin("bow",0);
            for(int t=0;t<=110000;t+=40){
                bool tracking=mode=="tracking";
                if(tracking)a.Seek(t/1000%8,t);
                if(mode=="manual" && t>=nextTap && !a.Busy){
                    a.Begin("tap",t);nextTap=t+11700;
                }
                a.Step(t,false,tracking,mode=="hover");
                a.UpdateMotion(m,t,false);
                if(m.RestWide==1 && m.RestBlink>.9)wideBlink=true;
                if(!m.RestSettled || m.RestBlink!=0 || a.Rest==last)continue;
                Verify(a.Rest==(last==RestFace.Relaxed?RestFace.Open:RestFace.Relaxed),mode+" alternates");
                Verify(m.RestWide==(a.Rest==RestFace.Open?1:0) && m.RestShy==0,mode+" visible idle face");
                Verify(t-lastChange<40000,mode+" bounded switch");
                changes++;last=a.Rest;lastChange=t;
            }
            Verify(changes>=3,mode+" no starvation");
            if(mode=="tracking")Verify(wideBlink,"wide blink during gaze");
        }
        var pet=new Actor();
        var live=new Motion();
        pet.Step(17000,false,true,true,true);
        Verify(pet.Rest==RestFace.Relaxed,"pending click takes priority");
        pet.Reset(18000);
        pet.RandomAct(18000);
        for(int t=18000;t<=30000;t+=20)pet.Step(t,false,false,false);
        pet.UpdateMotion(live,30000,false);
        Verify(live.RestWide==1,"explicit random opens eyes");
        pet.Begin("pat",30020);
        Verify(pet.BeforeAction==RestFace.Open,"pat from open");
        pet.Step(34820,false,false,false);
        pet.UpdateMotion(live,34820,false);
        Verify(live.RestShy==1 && live.RestWide==0,"pat settles shy");
        pet.Begin("right",34900);
        Verify(pet.Rest==RestFace.Open,"pickup restores open");
        pet.Begin("land",34950);
        for(int t=34950;t<=36200;t+=20)pet.Step(t,false,false,false);
        pet.UpdateMotion(live,36200,false);
        Verify(live.RestWide==1,"landing keeps open");
        pet.Begin("pat",36220);
        pet.Step(41020,false,false,false);
        pet.Step(42100,false,true,true);
        Verify(pet.Rest==RestFace.Shy,"short hover preserves shy");
        pet.Step(64000,false,true,true);
        Verify(pet.Rest==RestFace.Relaxed && Choreography.IdleActs.Contains(pet.ActionName),"random leaves shy");
    }

    static void CheckUsageImport()
    {
        string root = Path.Combine(Path.GetTempPath(), "pet-import-" + Guid.NewGuid().ToString("N"));
        string old = Path.Combine(root, "old"), current = Path.Combine(root, "new");
        Directory.CreateDirectory(old);
        string file = Path.Combine(old, "usage.txt");
        try {
            File.WriteAllText(file, "broken");
            File.WriteAllText(file + ".bak", "120");
            using (var usage = new PetUsage(current, () => 3, 30000, old))
                Verify(usage.Total.Ticks == 123, "import previous backup");
            Verify(File.ReadAllText(file) == "broken", "old files untouched");
            File.WriteAllText(file, "350");
            using (var usage = new PetUsage(current, () => 5, 30000, old))
                Verify(usage.Total.Ticks == 128, "existing counter has priority");
            using (var usage = new PetUsage(Path.Combine(root, "first"), () => 4, 30000, old))
                Verify(usage.Total.Ticks == 354, "import original primary");
        } finally { Directory.Delete(root, true); }
    }

    static void CheckHover(Stage stage)
    {
        var outside=new Point(4,202);
        var tail=new Point(195,214.5); // Review pixel (390,429) at 2x.
        var gate=new HoverGate();
        gate.Reset(outside);
        Verify(!gate.Change(0,outside,false,false),"hidden");
        Verify(!gate.Change(20,tail,true,false),"delay");
        Verify(!gate.Change(119,tail,true,false),"early hover");
        Verify(gate.Change(120,tail,true,false),"enter");
        Verify(gate.Change(200,outside,false,false),"leave debounce");
        Verify(gate.Change(334,outside,true,false),"early leave");
        Verify(!gate.Change(335,outside,true,false),"leave even if tail sweeps back");
        Verify(!gate.Change(340,tail,true,false),"reenter");
        Verify(gate.Change(440,tail,true,false),"reopen");
        Verify(!gate.Change(450,tail,true,true),"drag hides card");
        Verify(!gate.Change(650,tail,true,false),"no passive reopening");
        var waist=new Point(Stage.Center,Stage.Belt);
        Verify(!gate.Change(700,waist,true,false)&&gate.Change(800,waist,true,false),"fresh hover");
        Verify(!gate.Change(805,waist,true,true),"menu hides card");
        Verify(!gate.Change(1000,waist,true,false),"blocked hover reset");

        // Feed actual animated alpha, once arriving on the tail and once
        // arriving in the empty space it has just left.
        var entered=new HoverGate();
        var missed=new HoverGate();
        entered.Reset(outside);missed.Reset(outside);
        int firstHit=-1;
        bool gap=false,returned=false;
        for(int t=0;t<=5000;t+=40){
            stage.Live.Update(null,0,t,false,false);
            stage.Present("idle1");
            bool hit=stage.Hit(null,tail.X,tail.Y);
            if(firstHit<0&&hit)firstHit=t;
            if(firstHit>=0&&!hit)gap=true;
            if(gap&&hit)returned=true;
            if(firstHit>=0)Verify(entered.Change(t,tail,hit,false)==(t-firstHit>=100),"tail hover blink");
            if(gap)Verify(!missed.Change(t,tail,hit,false),"tail activated stationary cursor");
        }
        Verify(returned,"tail probe missed its sweep");
        Verify(entered.Change(5100,outside,false,false)&&!entered.Change(5235,outside,false,false),"real move leaves tail");
    }
    static void CheckDrag()
    {
        var d=new DragHeading();
        d.Reset();
        Verify(d.Move(0,new Vector(0,-5))==null&&d.Suspended(0),"vertical pickup");
        Verify(d.Move(20,new Vector(2,-32))==null&&d.Suspended(20),"vertical drag");
        for(int i=1;i<=6;i++)d.Move(20+i,new Vector(2+i,-32));
        Verify(!d.Suspended(26)&&d.Move(27,new Vector(5,-32))=="right","ignore horizontal jitter");
        Verify(d.Move(29,new Vector(2,-32))=="left","deliberate reverse");
        Verify(!d.Suspended(169)&&d.Suspended(170),"hold to suspend");
        Verify(d.Move(180,new Vector(-7,-32))=="left"&&!d.Suspended(180),"resume drag");
        Verify(d.Move(200,new Vector(-6,0))==null&&d.Suspended(200),"vertical return");
        d.Reset();
        Verify(d.Move(300,new Vector(-10,0))=="left","fresh left pickup");
    }
    static void CheckHops(){
        Verify(Choreography.IdleActs.Contains("hops"),"auto hop");
        Verify(Choreography.Clips["hops"].Sum(b=>b.Duration)==5760,"hop clip duration");
        foreach(int interval in new[]{16,19,25,33,40,53,73}){
            var actor=new Actor();
            actor.Paused=interval==19;
            var motion=new Motion();
            int up=0,down=0;
            bool air=false;
            actor.Begin("hops",180);
            for(int t=0;t<5760;t+=interval){
                actor.Step(t+180,false,true,true);
                actor.Seek(3,t+180);
                Verify(actor.ActionName=="hops"&&actor.Frame=="idle1","uninterrupted smile");
                motion.Update(actor.ActionName,t,t+180,actor.Paused,false);
                var p=motion.Body;
                if(p.Air>0&&!air)up++;
                if(p.Air==0&&air)down++;
                air=p.Air>0;
                if(air)Verify(Math.Abs(p.Air+p.Y)<.001 && Math.Abs(p.L-p.R)<.001,"shoe sync");
                if(t>=5360)Verify(!air,"extra flight");
            }
            Verify(up==10&&down==10,"ten contacts on desktop clock");
            actor.Step(5940,false,false,false);
            Verify(!actor.Busy&&actor.Frame=="idle1"&&!actor.DemoMode,"return after ten hops");
            actor.Begin("hops",6150);actor.Reset(6800);
            Verify(!actor.Busy&&actor.Frame=="idle1","cancel manual hop");
        }
        for(int i=0;i<10;i++){
            int start=Hops.Lead+i*520;
            Verify(Hops.At(start+82).Y>6,"load knees");
            Verify(Hops.At(start+178).Air==0&&Hops.At(start+179).Air>0,"leave");
            Verify(Hops.At(start+349).Air>10.8,"apex");
            Verify(Hops.At(start+519).Air>0&&Hops.At(start+520).Air==0,"touch");
        }
    }
    static void CheckPlayer427(){
        Verify(!Choreography.IdleActs.Contains("pat")&&!Choreography.Drinks.Contains("pat"),"manual only");
        Verify(Choreography.Clips["pat"].Sum(q=>q.Duration)==4800,"stroke time");
        Verify(Choreography.MenuNames[Array.IndexOf(Choreography.Demo,"pat")]=="Darling · 摸摸头","pat entry");
        foreach(int interval in new[]{16,19,25,33,40,51,67}){
            var actor=new Actor();var live=new Motion();
            actor.Paused=interval==19;
            actor.Begin("pat",320);
            for(int t=0;t<4800;t+=interval){
                actor.Step(320+t,false,true,true);actor.Seek(4,320+t);
                Verify(actor.ActionName=="pat"&&actor.Frame=="idle1","unbroken pat");
                live.Update("pat",t,t+320,actor.Paused,false);
                var pose=live.Body;
                Verify(pose.Air==0&&Math.Abs(pose.Lean)<2&&pose.Y<5,"gentle grounded pat");
                if((t>=1060&&t<=1110)||(t>=1740&&t<=1800)||(t>=2410&&t<=2470))
                    Verify(pose.Y>3.6,"recoil under stroke");
            }
            actor.Step(5120,false,false,false);
            Verify(!actor.DemoMode&&!actor.Busy&&actor.Frame=="idle1","pat release");
            actor.Begin("pat",5500);actor.Reset(7600);
            Verify(!actor.Busy&&actor.Frame=="idle1","pat reset");
        }
    }
    static void CheckDizzy(){
        Verify(Choreography.IdleActs.Contains("dizzy"),"dizzy available");
        Verify(Choreography.Clips["dizzy"].Sum(b=>b.Duration)==10240,"time for ten cycles");
        foreach(int interval in new[]{16,19,25,33,40,51,67}){
            var actor=new Actor();
            var live=new Motion();
            actor.Paused=interval==19;
            actor.Begin("dizzy",210);
            bool left=false,right=false;
            int upL=0,upR=0;
            for(int t=0;t<10240;t+=interval){
                actor.Step(t+210,false,true,true);
                actor.Seek(4,t+210);
                Verify(actor.ActionName=="dizzy"&&actor.Frame=="idle1","no interruption");
                live.Update(actor.ActionName,t,t+210,actor.Paused,false);
                var p=live.Body;
                Verify(p.Air==0&&Math.Min(p.L,p.R)<.16,"grounded");
                if(p.L>.23&&!left)upL++;
                if(p.R>.23&&!right)upR++;
                left=p.L>.23;right=p.R>.23;
            }
            Verify(upL==10&&upR==10,"exactly ten left and right crests");
            actor.Step(10450,false,false,false);
            Verify(!actor.Busy&&!actor.DemoMode&&actor.Frame=="idle1","dizzy settles");
        }
    }
    [STAThread] static void Main(){
        try{Run();}catch(Exception ex){Console.Error.WriteLine("Failed after "+n+": "+ex.Message);Environment.ExitCode=1;}
    }
    static void Run()
    {
        var a=new Actor();
        CheckDrag();CheckHops();CheckDizzy();CheckPlayer427();
        var swayActor=new Actor();
        swayActor.Begin("dance",0);
        Verify(Choreography.Clips["dance"].Sum(b=>b.Duration)==5560,"B02 total");
        for(int roundB=0;roundB<10;roundB++){
            long start=240+500*roundB;
            int sign=roundB<5?1:-1;
            var low=new Sway423(start);
            var high=new Sway423(start+320);
            Verify(low.Body.Lean==0 && low.Body.X==0 && low.Aim==0 && low.Turn==0,"B02 returns to center");
            Verify(low.Dir==sign && high.Dir==sign && high.Body.Lean*sign>9,"B02 side");
            Verify(low.Body.Y>5 && high.Body.Y< -2.5 && high.Arm==1 && low.Arm==0,"B02 accent");
            Verify(low.Fan==1 && high.Hang==1 && high.Rise==1,"B02 ear delay");
            Verify(high.Body.Air==0 && (sign>0?high.Body.R:high.Body.L)==0,"B02 support");
        }
        // Count *all* excursions from the start of the clip through the
        // release, including a pickup which a per-cycle peak test misses.
        foreach(int step in new[]{8,16,19,25,33,40,50,67}){
            var motion=new Motion();
            int hits=0,current=0;
            double peak=0;
            for(int t=0;t<Sway423.Duration;t+=step){
                motion.Update("dance",t,t,false,false);
                double lean=motion.Body.Lean;
                if(Math.Abs(lean)<1.9 && current!=0){
                    Verify(peak>8.8,"complete sway");
                    current=0;peak=0;
                }
                if(Math.Abs(lean)>=2.5 && current==0){
                    current=Math.Sign(lean);
                    Verify(current==(hits<5?1:-1),"five right then five left");
                    hits++;
                }
                if(current!=0)peak=Math.Max(peak,current*lean);
            }
            Verify(hits==10 && current==0,"ten complete movements including pickup and release");
        }
        for(int t=0;t<5560;t+=19){
            swayActor.Step(t,false,false,false);
            Verify(swayActor.ActionName=="dance" && swayActor.Frame=="idle1","B02 continuity");
        }
        swayActor.Step(5560,false,false,false);
        Verify(!swayActor.Busy && new Sway423(5560).On==0,"B02 release");
        var second=new Motion();
        long lastKey=0;
        int airborne=0;
        for(int ms=0;ms<4478;ms++){
            second.Update("tipsy",ms,ms,false,false);
            Verify((second.SilhouetteMs>=0)==(ms>=2050 && ms<3010),"B2 silhouette");
            Verify(second.BlinkB2==(ms>=2470 && ms<2550),"B2 blink");
            Verify(second.LiftB2==(ms>=2930 && ms<3010),"B2 lift");
            if(ms<3010)Verify(second.Elapsed==ms-DrinkB2.Hold(ms),"B2 lead-in");
            else {
                Verify(second.Elapsed>=lastKey && second.Elapsed-lastKey<=3,"B2 clock");
                Verify((second.Body.Air>0)==(ms>3310&&ms<3650),"B2 paired lift");
                if(second.Body.Air>0)airborne++;
                if(ms==3200)Verify(second.Body.Y>8,"B2 gather");
                if(ms==3480)Verify(second.Body.Air>11.9,"B2 apex");
                if(ms==3718)Verify(second.Body.Y>5,"B2 landing");
            }
            lastKey=second.Elapsed;
        }
        Verify(airborne==339&&lastKey==3538,"B2 endpoint");
        second.Update("left",0,4497,false,false);
        Verify(second.TasteMs<0&&second.Elapsed==0,"B2 reset");
        second.Update("tipsy",2480,6600,false,false);
        second.Update("right",0,6620,false,true);
        Verify(second.SilhouetteMs<0 && !second.BlinkB2 && second.Elapsed==0,"B2 interrupted");
        var third=new Motion();
        for(int ms=0;ms<DrinkC2.Duration;ms+=10){
            third.Update("wild",ms,ms,false,false);
            Verify(third.C2Shadow==(ms>=2130 && ms<3170) && third.SilhouetteMs<0,"C2 shadow at "+ms);
            double hinge=DrinkC2.Fold(ms),reach=DrinkC2.Reach(ms);
            Verify(hinge>.35 && hinge<=1 && reach>=0 && reach<=1,"C2 projection "+ms);
            Verify(ms>3690 && ms<5150 || (hinge==1 && reach==0),"C2 recovery "+ms);
        }
        Verify(DrinkC2.Fold(4280)<.36 && DrinkC2.Reach(4300)==1,"C2 leads with face");
        // Check every millisecond, including the borders that can fall
        // between playback ticks. Allow no second pulse on withdrawal.
        foreach(int part in new[]{-1,0,1}){
            int peak=part==0?4260:4310+part*12;
            double previous=0;
            for(int ms=3600;ms<=5200;ms++){
                double v=part==0?DrinkC2.FaceNear(ms):DrinkC2.GloveNear(ms,part);
                if(v<0 || v>1 || (ms<4050||ms>=5130)&&v!=0 ||
                   (ms<=peak?v<previous:v>previous) || ms==peak&&v!=1 ||
                   (ms>peak && previous-v>.0046))
                    throw new Exception("C2 projection discontinuity "+part+" at "+ms);
                previous=v;
            }
            Verify(previous==0,"C2 projection back to normal "+part);
        }
        foreach(int tick in new[]{10,20,25,33,50}){
            var moving=new Motion();
            int arcs=0;
            bool c2Lift=false;
            for(int at=0;at<5500;at+=tick){
                moving.Update("wild",at,at,false,false);
                Pose pose=moving.Body;
                if(pose.Air>0&&!c2Lift)arcs++;
                c2Lift=pose.Air>0;
                if(at<3850||at>5220)continue;
                if(Math.Abs(pose.Air-8*DrinkC2.Flight(at))>1e-6 ||
                   Math.Abs(pose.Lean)>2.25 || Math.Abs(pose.X)>5.71)
                    throw new Exception("C2 unbalanced at "+at+" tick "+tick);
                if(DrinkC2.PickUp(at,1)*DrinkC2.PickUp(at,-1)>0)
                    throw new Exception("Both feet lifted on return");
                foreach(int side in new[]{-1,1}){
                    double offset=DrinkC2.Spread(at,side);
                    if(!c2Lift && DrinkC2.PickUp(at,side)==0 &&
                       Math.Min(Math.Abs(offset),Math.Abs(offset-11))>.0001)
                        throw new Exception("C2 sliding at "+at);
                }
            }
            Verify(arcs==1,"C2 single hop, tick "+tick);
        }
        Verify(DrinkC2.Flight(4110)==1 && DrinkC2.Spread(4300,-1)==11 &&
               DrinkC2.Spread(4300,1)==11 && DrinkC2.Spread(5200,-1)==0 &&
               DrinkC2.Spread(5200,1)==0,"C2 opens and closes");
        third.Update("wild",2410,6000,false,false);
        third.Update("pat",0,6010,false,false);
        Verify(!third.C2Shadow && third.C2Time<0 && third.Elapsed==0,"C2 interrupted");
        foreach(string drink in new[]{"sip","tipsy","wild"}){
            var flow=new Actor();flow.Begin(drink,0);
            int duration=Choreography.Clips[drink].Sum(b=>b.Duration);
            Verify(duration==(drink=="sip"?2931:drink=="tipsy"?4478:DrinkC2.Duration),"drink duration "+duration);
            for(int at=0;at<duration;at+=20){
                flow.Step(at,false,false,false);
                Verify(flow.ActionName==drink,"drink interrupted");
            }
            flow.Step(duration,false,false,false);
            Verify(!flow.Busy&&flow.Frame=="idle1","drink release");
        }
        for(int i=0;i<8;i++){
            var theta=i*Math.PI/4;
            Verify(Choreography.Gaze(105*Math.Cos(theta),105*Math.Sin(theta),-1)==i,"direction");
        }
        Verify(Choreography.Gaze(20,8,0)==-1,"deadzone");
        var st=new Stage();var set=new HashSet<string>(st.Names);
        foreach(string name in set){
            Verify(!st.Hit(name,5,5) && !st.Hit(name,235,237),"clear margins");
            Verify(st.Hit(name,Stage.Center,Stage.Belt),"waist missing: "+name);
        }
        // The drawing used by the desktop Image must stay fixed-size even when
        // a source sheet contains transparent margins or the pelvis rotates.
        int nSteps=0;
        foreach(string clipName in Choreography.Demo){
            int t=0;
            foreach(var beat in Choreography.Clips[clipName]){
                for(int offset=0;offset<beat.Duration;offset+=40){
                    st.Live.Update(clipName,t+offset,nSteps*40,false,false);nSteps++;
                    st.Present(beat.Frame);
                    Verify(Math.Abs(st.Picture.Width-Stage.Width)<.1 && Math.Abs(st.Picture.Height-Stage.Height)<.1,"window bounds");
                    if(offset==0){
                        Verify(st.Hit(null,Stage.Center+st.Live.Body.X,Stage.Belt+st.Live.Body.Y),"live hit");
                        Verify(!st.Hit(null,4,202),"empty pixel hit");
                    }
                    if(clipName!="jump"&&clipName!="hops")Verify(Math.Min(st.Live.Body.L,st.Live.Body.R)<.16,"missing support");
                }
                t+=beat.Duration;
            }
        }
        // Anchor the idle hit coordinates at a fixed tail phase, independent of demo length.
        st.Live.Update(null,0,nSteps*40,true,false);
        st.Live.Time=2.2;
        Verify(st.Live.Still&&st.Live.Body.X==0&&st.Live.Body.Air==0,"pause");
        st.Present("idle1");
        Verify(st.Hit(null,Stage.Center+63,Stage.Belt+43),"tail hit");
        Verify(!st.Hit(null,Stage.Center,Stage.Floor+2),"below sole");
        Verify(!st.Hit(null,Stage.Center+14,Stage.Floor-4),"no round toe overhang");
        Verify(st.Hit(null,Stage.Center-6,Stage.Floor-4),"left shoe");
        Verify(st.Hit(null,Stage.Center+6,Stage.Floor-4),"right shoe");
        Verify(st.Hit(null,Stage.Center-38,Stage.Belt+27),"skirt edge");
        Verify(st.Hit(null,Stage.Center+43,Stage.Belt+1),"hair tip");
        CheckHover(new Stage());
        var csv=new List<string>();
        foreach(var clip in Choreography.Clips){
            foreach(var b in clip.Value){
                Verify(set.Contains(b.Frame),"Missing frame "+b.Frame);Verify(b.Duration>=40,"Bad time");
                csv.Add(clip.Key+","+b.Frame+","+b.Duration);
            }
        }
        File.WriteAllLines("qa/animation.csv",csv);
        a.Reset(0);a.Drink(0);a.Drink(15);a.Drink(75);
        var visited=new List<string>();
        for(int t=0;t<14400 && a.Busy;t+=16){
            if(!visited.Contains(a.ActionName))visited.Add(a.ActionName);
            a.Step(t,false,false,false);
        }
        Verify(visited.SequenceEqual(Choreography.Drinks),"3 clicks cycle");
        Verify(a.Frame=="idle1"&&!a.Busy,"return to reference");
        a.Drink(18000);Verify(a.ActionName=="sip","cycle");
        a.Reset(19000);a.Drink(110000);Verify(a.ActionName=="sip","cooldown");
        a.Reset(0);a.Paused=true;a.Step(90000,false,false,false);Verify(!a.Busy,"pause");
        a.Paused=false;a.Demo(0);
        visited.Clear();
        for(int t=0;t<60000&&a.Busy;t+=16){
            if(!visited.Contains(a.ActionName))visited.Add(a.ActionName);
            a.Step(t,false,false,false);
        }
        Verify(visited.SequenceEqual(Choreography.Demo),"Complete demo");
        Verify(!a.DemoMode && a.Frame=="idle1","demo end");
        Verify(Choreography.Demo.Length==15&&set.Count==66&&Choreography.IdleActs.Length==11,"active repertoire");
        foreach(string removed in new[]{"hiccup","palm","victory"})
            Verify(!Choreography.Clips.ContainsKey(removed)&&!Choreography.IdleActs.Contains(removed)&&!Choreography.Demo.Contains(removed),"retired actions");
        Verify(Choreography.MenuNames.Length==Choreography.Demo.Length,"complete menu");
        a.Demo(0,true);
        visited.Clear();
        for(int t=0;t<10000&&a.Busy;t+=19){
            if(!visited.Contains(a.ActionName))visited.Add(a.ActionName);
            a.Step(t,false,false,false);
        }
        Verify(visited.SequenceEqual(new[]{"watch","hush"}),"gesture replay");
        Verify(!a.DemoMode&&!a.Busy&&a.Frame=="idle1","gesture exits");
        foreach(string act in visited){
            Verify(Choreography.IdleActs.Contains(act),"missing from automatic sequence");
            a.Begin(act,0);
            a.Step(1230,false,true,false);
            a.Seek(3,1260);
            Verify(a.Busy && a.ActionName==act,"pointer interruptions");
            a.Reset(1270);
            Verify(!a.Busy&&a.Frame=="idle1","reset after grip");
        }
        Verify(MusicCard.Duration(TimeSpan.FromSeconds(60*60*125+67))=="125:01:07","total hours");
        Verify(MusicCard.Duration(TimeSpan.Zero)=="00:00:00","empty timer");
        CheckIdleFaces();
        CheckUsageImport();
        Console.WriteLine(n+" checks passed. "+set.Count+" frames.");
    }
}

