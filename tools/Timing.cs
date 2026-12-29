#if TEST_WINDOW
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Diagnostics;
using System.Collections.Generic;
internal sealed partial class PetWindow {
    bool measure;
    readonly List<double> intervals=new List<double>(),workTimes=new List<double>(),drawTimes=new List<double>();
    double beginRun,beginDraw,lastRun;
    static double Stamp(){return Stopwatch.GetTimestamp()*(1000.0/Stopwatch.Frequency);}
    partial void TimedStart(){
        if(!measure)return;
        beginRun=Stamp();
        if(lastRun>0)intervals.Add(beginRun-lastRun);
        lastRun=beginRun;
    }
    partial void TimedStop(){if(measure)workTimes.Add(Stamp()-beginRun);}
    partial void TimedDraw(){if(measure)beginDraw=Stamp();}
    partial void Drawn(){if(measure)drawTimes.Add(Stamp()-beginDraw);}
    static double P95(List<double> t){return t.Count==0?0:t.OrderBy(x=>x).ElementAt((int)((t.Count-1)*.95));}
    async Task Scene(string name,int length){
        var proc=Process.GetCurrentProcess();
        double cpu=proc.TotalProcessorTime.TotalMilliseconds;
        int gc=GC.CollectionCount(0);
        double start=Stamp();
        intervals.Clear();workTimes.Clear();drawTimes.Clear();lastRun=0;measure=true;
        while(Stamp()-start<length){
            double a=(Stamp()-start)/280;
            if(name=="gaze")TestPosition=view.PointToScreen(new Point(94+164*Math.Cos(a),80+137*Math.Sin(a)));
            if(name=="panel")TestPosition=view.PointToScreen(new Point(94+19*Math.Cos(a),67+10*Math.Sin(a)));
            await Task.Delay(18);
        }
        measure=false;
        double ms=Stamp()-start;
        double usage=(proc.TotalProcessorTime.TotalMilliseconds-cpu)/ms*100;
        proc.Dispose();
        Log(String.Format("{0} fps={1:F1} step={2:F2} p95={3:F2} max={4:F2} over50={5} run={6:F2} build={7:F2} CPUcore={8:F1} GC0={9} card={10}",name,drawTimes.Count*1000/ms,intervals.Average(),P95(intervals),intervals.Max(),intervals.Count(x=>x>=50),workTimes.Average(),drawTimes.DefaultIfEmpty().Average(),usage,GC.CollectionCount(0)-gc,CardOpen));
    }
    async Task Perf(){
        Left=SystemParameters.WorkArea.Left+20;Top=SystemParameters.WorkArea.Bottom-Height-12;
        TestPosition=view.PointToScreen(new Point(-200,-200));
        ReadMock=()=>Task.FromResult(new MusicState{Title="音乐面板测试",Artist="桌宠",CanToggle=true,Available=true});
        await Task.Delay(1710);
        Item("回到待机");
        track=false;await Task.Delay(260);
        await Scene("idle",3000);
        track=true;
        await Scene("gaze",3150);
        TestPosition=view.PointToScreen(new Point(-200,-200));
        Actor.Begin("wild",watch.ElapsedMilliseconds);
        await Scene("drink",4400);
        Actor.Begin("pat",watch.ElapsedMilliseconds);
        await Scene("petting",4000);
        Item("回到待机");await Task.Delay(250);
        await Scene("panel",2850);
    }
}
#endif
