using System;
using System.Windows;
using System.Windows.Media;

// The stage owns a single immutable hair master. No face pixels are copied
// between poses, including during a blink or a change of costume.
internal sealed class Portrait412 {
    internal readonly Fringe429 Fringe=new Fringe429();
}
internal sealed partial class Ink {
    internal Portrait412 Portrait;
    void RestInk430(string key){
        if(SpecialRest52){IdleFace52(0,0);return;}
        double open=m.PatLead525?.5*(1-m.RestBlink):key=="idle5"?0:key=="idle4"?.21:.5;
        Express430(open,open,0,0,0);
    }
    void Express430(double left,double right,double look,double grin,double gleam){
        SoftLid430(-1,left,look,0,0);
        SoftLid430(1,right,look,0,gleam);
        Lip430(grin,m.Action=="hush");
    }
    // Two strokes at rest, with the same small break in the middle as
    // Standby_A_Blink. The outer corner lifts towards the raised finger.
    void Lip430(double amount,bool playful){
        double s=Limit(0,1,amount);
        double tip=128.4-(playful?3.2:1.63)*s;
        dc.PushTransform(new TranslateTransform(153.45,0));
        Paint(0x3a1425,-1,0,P(-10.6-1.6*s,128.2-.52*s),g=>{
            Q(g,P(-7,130.5),P(-1.25+1.3*s,130.18+.68*s));
            Q(g,P(-6,132.82+1.1*s),P(-10.92-1.4*s,129.42-.35*s));
            Q(g,P(-11.33-1.7*s,128.61),P(-10.6-1.6*s,128.2-.52*s));});
        Paint(0x3a1425,-1,0,P(1.3-1.55*s,130.23+.68*s),g=>{
            Q(g,P(7,130.37),P(9.75+2.53*s,tip));
            Q(g,P(11+2*s,tip-.47),P(10.47+2*s,tip+1.17));
            Q(g,P(6.3,132.6+2.1*s),P(1.3-1.55*s,130.23+.68*s));});
        dc.Pop();
    }
    // Match the lip contours in the registered cels at their real jaw
    // positions. Props and fingers are still drawn on the later pass.
    void Mouth430(){
        switch(sheet){
        case "idle8":Shape(0x20101b,-1,0,"M143.2,125.5 Q153,124.8 163.6,125.5 C163.8,147.9 143.1,148 143.2,125.5Z");break;
        case "winning7":Shape(0x190d16,-1,0,"M143,110.5 Q154.5,110 166,111 C160.9,146.9 149.4,147.5 143,110.5Z");break;
        case "drag8":
            dc.PushTransform(new TranslateTransform(0,4.4));
            dc.PushTransform(new ScaleTransform(.76,.94,153,129));Lip430(0,false);dc.Pop();dc.Pop();break;
        case "drag9":Shape(0x1c0e18,-1,0,"M147.3,117 H162 C160.9,143.4 149.9,144.9 147.3,117Z");break;
        case "drag1":case "drag2":case "drag3":case "drag4":case "drag5":case "drag6":
            Shape(0x1d101a,-1,0,"M146,114.8 Q153.5,113 161.5,114.8 C160.6,128.6 158.9,137.5 154.1,138.3 C149.9,138.2 147.5,127.9 146,114.8Z");break;
        case "idle2":case "idle3":case "idle6":case "idle7":case "drag7":case "idle9":break;
        default:
            // Individually requested source keys (outside the action graph)
            // also use the vector portrait when previewed from Stage.Names.
            if(Overhead)break;
            bool closed=sheet=="tipsy3"||sheet=="tipsy4"||sheet=="tipsy5"||sheet=="tipsy6"||sheet=="tipsy7"||
                sheet=="tipsy2"||sheet=="sip2"||sheet=="offer4"||sheet=="offer5"||sheet=="offer6"||
                sheet=="offer8"||sheet=="offer9"||sheet=="wild7"||sheet=="wild8";
            if(!closed){
                SoftLid430(-1,.5,0,0,0);
                if(sheet!="offer7")SoftLid430(1,.5,0,0,0);
            }
            if(sheet=="offer4"||sheet=="offer7"||sheet=="offer8"||sheet=="wild8")Smile419(120,11,14,-1,0);
            else Lip430(.2,false);
            break;
        }
    }
}
