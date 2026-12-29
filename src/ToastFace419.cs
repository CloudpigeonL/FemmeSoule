using System;
using System.Windows;
using System.Windows.Media;
internal sealed partial class Ink {
    bool Toast419 {get{return (m.Action=="sip"||m.Action=="tipsy")&&m.Elapsed>=55&&m.Elapsed<=(m.Action=="sip"?2810:3460);}}
    bool Crazy419 {get{return m.Action=="wild"&&(sheet=="wild8"||sheet=="wild9");}}
    void Rose419(double y,double strength){
        for(int s=-1;s<=1;s+=2){
            dc.PushTransform(new MatrixTransform(s,0,0,1,153,y));
            dc.PushOpacity(.32+.62*strength);
            dc.DrawEllipse(bloom,null,P(33,0),16,6+4*strength);
            for(int j=-2;j<=2;j++){
                double x=32+j*3,h=2+(4-.52*Math.Abs(j))*strength;
                Line(0xc35e74,.92,P(x-.9,-h),P(x+.8,h));
            }
            dc.Pop();dc.Pop();
        }
    }

    void Smile419(double y,double width,double height,double curve,double drip){
        dc.PushTransform(new TranslateTransform(153.4,y));
        double w=width,h=height;
        Paint(0x1a0b13,0x290f1b,1.1,P(-w,0),g=>{
            Q(g,P(.4,curve),P(w,-.91));
            C(g,P(w*.97,h*.54),P(w*.52,h),P(.5,h));
            C(g,P(-w*.51,h),P(-w,h*.52),P(-w,0));});
        if(drip>0){
            double d=drip*Math.Max(0,Math.Min(8,143-y-h));
            Arc(Black,1.2,P(3,h-2),P(3.45,h+1),P(2,h+d));
            Arc(Black,.87,P(1,h-1),P(.6,h+1),P(1,h+d*.65));
        }
        dc.Pop();
    }
    void ToastFace419(bool b,double pitch){
        double t=m.Elapsed;
        double cheers=Window(t,360,680,990,1330),sip=Window(t,1190,1360,1970,2090);
        double glow=b?Window(t,1200,1630,3170,3440):Window(t,1320,1750,2480,2830);
        double laugh=Window(t,682,780,1110,1320),pour=Window(t,1430,1550,1770,1940);
        double shock=Window(t,2000,2070,2410,2470),startle=Window(t,2430,2520,2630,2750);
        double finish=Window(t,2850,2980,3200,3380);
        double line=105-pitch,faceY=128-pitch;
        Shape(complexion,-1,0,"M101,96 Q106,58 153,58 Q200,58 205,96 L203,113 183,126 171,140 Q153,145 135,140 L116,124 103,114Z");
        Rose419(line+15,.05+.9*glow);
        // Drink_A_Base and B2 still have true closures. During a held
        // squint the aperture always returns to the idle drawing.
        double wide=b?Track(t,55,0,206,.76,380,.24,475,0,740,0,815,.25,1020,0,1980,0,2050,1,2420,1,2490,0,3020,.15,3180,0):
                      Track(t,55,0,195,1,370,1,665,.4,1080,.48,1210,.22,1300,0);
        double close=b?Window(t,408,490,680,778)+Window(t,1190,1300,1980,2050)+Window(t,2430,2500,2880,3010)+Window(t,3240,3300,3320,3400):
                       Window(t,1220,1340,1980,2100)+Window(t,2500,2570,2600,2700);
        for(int s=-1;s<=1;s+=2){
            bool rings=b&&t<1260;
            Eye420(s,153.4,102.9-pitch,wide,close,rings?Iris420.Rings:Iris420.Classic,
                   b?0:-2.75*cheers,rings?1-wide:0,b?.78-.6*pour:.29);
        }
        if(!b||shock<=.5){
            Dot(0xffe5e5,P(153,line+12.6),1.07,1.37);
            if(!b){
                if(sip>.45)dc.DrawEllipse(ColorOf(0x52172d),Edge(Black,1.02),P(153,faceY),6.12,4.8);
                else Smile419(faceY,9+5*cheers,2.5+1.75*cheers,3.59,0);
            }else{
                double grin=Window(t,2580,2770,2850,2960);
                double w=11+6*grin-4*finish-3*startle+2*pour;
                double h=3.5+21*laugh+25*pour+20*finish;
                double y=faceY-10*laugh-10*pour-9*finish;
                double savor=Window(m.TasteMs,0,90,207,315);
                double lift=Window(m.TasteMs,263,368,559,730);
                Smile419(y-5*lift,w-2*savor,h+10*lift-1.2*savor,4.4-5*pour-5.7*savor,finish);
            }
        }
        lift429=pitch*.9;
    }
    void AfterGlass419(){
        lift429=14.5;
        // C2 drawings 80,84,88,91,94,97,99,100,102. Keep the original
        // hair, hands, two peace signs, pose clock and body playback.
        double t=m.Elapsed;
        double joy=Window(t,2100,2210,2400,2510);
        double stare=Window(t,2600,2670,3000,3110);
        double half=Window(t,2460,2520,2590,2630);
        double squeeze=Window(t,2680,2750,2800,2940);
        double y=92+6*half-1.75*stare;
        Shape(complexion,-1,0,"M99,90 L103,80 Q120,64 134,71 L141,84 150,87 163,88 169,72 Q187,65 202,78 L207,84 L205,105 184,119 176,138 Q153,147 130,138 L123,119 103,106Z");
        Rose419(110,.94);
        double blink=1-Window(t,2440,2510,3020,3120);
        double open=Window(t,2600,2670,3000,3110);
        for(int s=-1;s<=1;s+=2){
            Eye420(s,153.4,89.5+half*5-2.9*open,open,blink,
                   t>=2620&&t<3090?Iris420.RedRings:Iris420.Classic,0,squeeze,.88);
        }
        Dot(0xffe6e5,P(153.4,y+10.4),1.2,1.42);
        double laugh=1-Window(t,2390,2480,2590,2650);
        Smile419(y+18-4*stare+4*half,16-5*joy+3*stare,4+23*laugh+6*stare,5-6*Window(t,2580,2630,2660,2700),stare);
    }
}


