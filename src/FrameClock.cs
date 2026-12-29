using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Threading;
using Microsoft.Win32.SafeHandles;

// One one-shot timer, one pending UI callback. The next deadline follows the
// animation clock, independent of how long the previous pose took to build.
internal sealed class FrameClock : IDisposable {
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]
    static extern SafeWaitHandle CreateWaitableTimerEx(IntPtr attr,string name,uint flags,uint access);
    [DllImport("kernel32.dll")]
    static extern bool SetWaitableTimer(SafeWaitHandle handle,ref long delay,int period,IntPtr routine,IntPtr argument,bool resume);
    readonly AutoResetEvent stop=new AutoResetEvent(false);
    readonly Dispatcher dispatcher;
    readonly Func<int> render;
    readonly Action update;
    readonly Thread worker;
    volatile int rate=60;
    volatile bool closed;
    int queued;
    internal FrameClock(Dispatcher ui,Func<int> draw){
        dispatcher=ui;render=draw;
        update=Tick;
        worker=new Thread(Pump){IsBackground=true,Name="Pet frame clock"};
        worker.Start();
    }
    void Tick(){
        try{if(!closed)rate=render();}
        finally{Interlocked.Exchange(ref queued,0);}
    }
    void Pump(){
        using(var timer=new EventWaitHandle(false,EventResetMode.AutoReset)){
            var native=CreateWaitableTimerEx(IntPtr.Zero,null,2,0x100002);
            bool precise=!native.IsInvalid;
            if(precise)timer.SafeWaitHandle=native;
            else native.Dispose();
            var wait=new WaitHandle[]{stop,timer};
            long target=Stopwatch.GetTimestamp();
            while(!closed){
                long now=Stopwatch.GetTimestamp();
                long interval=Stopwatch.Frequency/rate;
                if(now-target>=interval)target=now;
                if(Interlocked.CompareExchange(ref queued,1,0)==0){
                    if(dispatcher.HasShutdownStarted)break;
                    dispatcher.BeginInvoke(DispatcherPriority.Input,update);
                }
                target+=interval;
                long until=Math.Max(1,target-Stopwatch.GetTimestamp());
                long due=-Math.Max(1,until*10000000L/Stopwatch.Frequency);
                if(precise&&SetWaitableTimer(native,ref due,0,IntPtr.Zero,IntPtr.Zero,false)){
                    if(WaitHandle.WaitAny(wait)==0)break;
                }else if(stop.WaitOne((int)Math.Max(1,until*1000/Stopwatch.Frequency)))break;
            }
        }
    }
    public void Dispose(){
        if(closed)return;
        closed=true;stop.Set();worker.Join();stop.Dispose();
    }
}
