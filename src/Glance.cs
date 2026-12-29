using System;
using System.Windows;
using System.Windows.Media;

// Blink and wink share the same sharp vector landmarks as idle.
internal sealed partial class Ink
{
    bool acting;
    int armSide;
    double raise,poseTime,faceMix,leftOpen,rightOpen,focus,shade,smirk,flush,glint;
    static double Cue(double t,double a,double b){return Smooth((t-a)/(b-a));}
    static double Window(double t,double a,double b,double c,double d){
        return Cue(t,a,b)*(1-Cue(t,c,d));
    }
    void GesturePose(){
        string name=m.Action;
        if(name!="watch"&&name!="hush")return;
        acting=true;
        double t=poseTime=m.Elapsed;
        double end=name=="watch"?3000:2800;
        faceMix=Window(t,92,186,end-294,end-132);
        if(name=="watch"){
            // A short intake, a sustained stare, then an innocent blink.
            rock=-1.4*Window(t,85,252,273,504)+6.4*Window(t,340,1080,2080,2380)
                 +1.35*Window(t,1660,1940,1980,2130)-1.9*Window(t,2160,2400,2440,2740);
            double open=.5+.55*Window(t,311,536,895,1410)+.29*Window(t,934,1380,1950,2220);
            leftOpen=rightOpen=open*(1-Window(t,183,260,306,437))*(1-Window(t,2100,2210,2340,2500));
            focus=-.26*Window(t,418,783,1710,1920);
            shade=Window(t,495,1170,2010,2230);
            smirk=.56*Window(t,310,780,2140,2560)+.43*Window(t,1440,1850,1980,2210);
            flush=Window(t,390,1140,2170,2670);
            glint=Window(t,1840,1935,1980,2130);
        }else if(name=="hush"){
            armSide=1;
            raise=Window(t,104,953,1870,2635);
            rock=1.8*Window(t,55,281,297,532)-4.85*Window(t,332,847,1850,2261)+1.3*Window(t,2037,2380,2440,2665);
            double open=.5+.24*Window(t,335,726,1640,2190);
            leftOpen=open*(1-Window(t,943,1083,1490,1645));
            rightOpen=open+.155*Window(t,891,1155,1490,1610);
            double blink=1-Window(t,1980,2080,2150,2270);
            leftOpen*=blink;rightOpen*=blink;
            focus=.75*Window(t,151,380,500,780);
            smirk=.64*Window(t,347,766,1980,2390)+.36*Window(t,934,1150,1440,1710);
            flush=Window(t,402,1000,1960,2460);
            glint=Window(t,1030,1180,1270,1430);
        }
    }
    static Brush Falloff(byte r,byte g,byte b,byte a){
        var brush=new RadialGradientBrush();
        brush.GradientStops.Add(new GradientStop(Color.FromArgb(a,r,g,b),0));
        brush.GradientStops.Add(new GradientStop(Color.FromArgb((byte)(a*.74),r,g,b),.54));
        brush.GradientStops.Add(new GradientStop(Color.FromArgb(0,r,g,b),1));brush.Freeze();return brush;
    }
    static readonly Brush veil=Falloff(54,16,43,148),bloom=Falloff(229,55,87,118);
    void GestureFace(){
        Express430(Mix(.5,leftOpen,faceMix),Mix(.5,rightOpen,faceMix),focus,smirk,glint);
        // Let the brow cast a shadow without painting over the cross.
        if(shade>0 && m.Action=="watch"){
            dc.PushOpacity(.91*shade);
            dc.DrawEllipse(veil,null,P(153,85),57,37);
            dc.Pop();
        }
        dc.PushOpacity(flush);
        dc.DrawEllipse(bloom,null,P(124,119.5),17.4,7.1);
        dc.DrawEllipse(bloom,null,P(183.3,119.5),17.4,7.1);
        for(int j=0;j<3;j++){
            double dx=j*3.25;
            Line(0xcc6a7d,.84,P(121+dx,117),P(119.5+dx,120.3));
            Line(0xcc6a7d,.84,P(183+dx,117),P(181.5+dx,120.3));
        }
        dc.Pop();
    }
}
