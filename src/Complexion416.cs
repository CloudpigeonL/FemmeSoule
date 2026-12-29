using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// One base colour across all expressions. Blush is composited separately.
internal static class Complexion416 {
    internal const int Base=0xe99da5;
}
internal sealed partial class Ink {
    const int complexion=Complexion416.Base;
    static int SkinTone(){return complexion;}
    void WarmCheeks(){
        double t=m.Elapsed,a=0;
        if(m.Action=="sip")a=.44*Window(t,1320,1860,2290,2710);
        if(m.Action=="tipsy")a=.74*Window(t,1480,2010,2840,3200);
        if(m.Action=="wild")a=.78*Window(t,910,1390,2950,3420);
        if(a<=0)return;
        double y=Overhead?103:sheet=="wild8"||sheet=="wild9"?106:sheet=="tipsy7"?108:119;
        dc.PushOpacity(a);
        for(int side=-1;side<=1;side+=2){
            double x=153+side*33;
            dc.DrawEllipse(bloom,null,P(x,y),17,8.3);
            for(int i=-1;i<=1;i++)
                Line(0xcb6676,.96,P(x+3*i+1,y-2.1),P(x+3*i-.7,y+2.3));
        }
        dc.Pop();
    }
}
