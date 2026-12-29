using System;
using System.Windows;
using System.Windows.Media;

// In jaw coordinates the relaxed lashes run from about 9 to 52 on
// each side. Only the aperture, curvature and gaze change with acting.
internal sealed partial class Ink {
    const int lash417=0x1c101a;
    const double mid417=153.5;
    void Lid417(int side,double y,double bend,double slope,bool gleam=false){
        dc.PushTransform(new MatrixTransform(side,0,0,1,mid417,y));
        // The control points of the two lid arcs move as a pair.
        double apex=-2*bend+slope*.5;
        Paint(lash417,-1,0,P(7.85,.62),g=>{
            Q(g,P(24,apex-4.7),P(45,slope-2.1));
            Q(g,P(49,slope-.9),P(52,slope-3.1));
            Q(g,P(50,slope+1.7),P(45.4,slope+3.15));
            Q(g,P(26,apex+2.2),P(8.8,2.1));To(g,P(7.85,.62));});
        Arc(lash417,1.22,P(46.1,slope+.4),P(48.6,slope-.8),P(48.4,slope-3.3));
        if(gleam){
            Paint(lash417,-1,0,P(8.2,1),g=>{
                Q(g,P(26,apex+10),P(46,slope+5.2));To(g,P(47,slope+.4));
                Q(g,P(26,apex-2),P(8.2,1));});
            Paint(0xe1ced0,-1,0,P(12,.6),g=>{
                Q(g,P(28,apex+.8),P(43.8,slope+1.7));Q(g,P(29,apex+6.6),P(12,.6));});
        }
        dc.Pop();
    }
    // Remove just the old eyelash band. Keep the central fringe, mouth,
    // glass, streaming liquid and hand outside this drawing pass.
    void Close417(double y,double bend,double slope,double roll,double top,double bottom,bool gleam=false){
        for(int s=-1;s<=1;s+=2){
            dc.PushTransform(new MatrixTransform(s,0,0,1,mid417,0));
            double shift=s*roll;
            double h=top+shift;
            if(s==1&&(sheet=="tipsy5"||sheet=="tipsy6"||sheet=="tipsy7"))h-=1.4;
            if(sheet=="offer4"||sheet=="tipsy2"||sheet=="offer6")h-=1.35;
            // Walk around the old lashes, leaving the pointed ends of the fringe.
            double edge=gleam?8:bend>3?5:2;
            Paint(complexion,-1,0,P(3,h+3),g=>{
                C(g,P(13,h+1),P(33,h-4),P(44,h+edge*.5));
                Q(g,P(49,h+edge),P(54,h+edge-1));
                To(g,P(54,bottom));To(g,P(1,bottom));To(g,P(1,h+6));});
            dc.Pop();
            Lid417(s,y+shift,bend,slope,gleam);
        }
    }
    static readonly Geometry bright417=Trace("M10,4 C10,-6 16,-11.4 28,-11.4 C40,-11.4 48,-5 48,3 Q46,11 39,11.2 Q26,12.2 13,10.2Z");
    void Open417(int side,double y,double focus){
        dc.PushTransform(new MatrixTransform(side,0,0,1,mid417,y));
        dc.PushClip(bright417);
        Shape(0xf1e1e1,-1,0,"M8,-13 H50 V14 H8Z");
        Shape(0xc4b1b7,-1,0,"M9,-13 H49 V6 Q46,-8 30,-7 Q13,-8 9,3Z");
        // Iris width, reflected light and cross use the idle gaze scale.
        dc.PushTransform(new TranslateTransform(25.5+side*focus,.45));
        Dot(0x23151e,P(0,0),11.9,13.8);
        Dot(side<0?0x302733:0xdc315d,P(0,0),10.05,12.65);
        if(side<0){
            Dot(0x463742,P(0,6.8),8.8,4);
            Line(0xfff0e9,2.02,P(0,-5.1),P(0,5.1));
            Line(0xfff0e9,2.02,P(-5.25,0),P(5.25,0));
        }else{
            Dot(0xfd7596,P(0,6),8.5,4.6);
            Dot(0xffcad7,P(0,9),6.4,3.7);
            Dot(0xfff5ee,P(-3.1,-5.2),3.85,2.65);
            Dot(0xfff9f4,P(1.4,-3.55),1.18,1.19);
        }
        dc.Pop();dc.Pop();
        Shape(-1,0x4a2631,1.1,"M12,9.8 Q24,12.3 39,11 M41,11 Q46,10 48,3");
        Shape(lash417,-1,0,"M8,5 C6,-8 15,-15 28,-15 C39,-15 45,-9 48,-4 Q49,-2 52,-4 Q51,-1 49,1 Q48,7 43,10 C48,-1 41,-10.4 28,-10.4 C16,-10.4 10,-4 9,6Z");
        dc.Pop();
    }
    void Startled417(double y,double top,double focus=0){
        for(int s=-1;s<=1;s+=2){
            dc.PushTransform(new MatrixTransform(s,0,0,1,mid417,0));
            Paint(complexion,-1,0,P(7,top+12),g=>{
                C(g,P(11,top-2),P(34,top-6),P(45,top+6));
                Q(g,P(49,top+9),P(54,top+8));
                To(g,P(54,121));To(g,P(6,121));To(g,P(6,top+13));});
            dc.Pop();
            Open417(s,y,focus);
        }
    }
    void Eyes417(){
        switch(sheet){
        case "offer4": Close417(97,4.8,3,-1,91,105);break;
        case "tipsy3": Close417(98,4.3,3,-2,91,105);break;
        case "tipsy4": Close417(105,2.3,2,-1,99,111);break;
        case "tipsy5":case "tipsy6":case "tipsy7":
            Close417(91,4.6,2,0,85,98);break;
        case "idle8": Close417(111,5.5,1,0,103,117);break;
        case "offer5":Close417(109,-2.6,-1,0,103,116);break;
        case "offer6":Close417(104,1,1,1,97,110);break;
        case "offer9":Close417(111,4.3,-1,.6,101,117);break;
        case "idle9":
            for(int s=-1;s<=1;s+=2)Eye420(s,153.4,102.9,0,0,Iris420.Classic,sheet=="idle9"?0:1);
            if(sheet=="idle9"){
                dc.PushClip(new EllipseGeometry(P(153,94),55,31));
                dc.PushOpacity(.91);dc.DrawEllipse(veil,null,P(153,95),55,30);dc.Pop();dc.Pop();
                Arc(0x542534,1.73,P(145,129),P(153,128.4),P(161,129));
            }
            break;
        case "drag8":Close417(111,2,0,0,106,116);break;
        case "drag9":Close417(99,4.55,3,-2,91,106);break;
        case "tipsy2":Close417(111,3.7,-1,0,104,116);break;
        case "drag1":case "drag2":case "drag3":
        case "drag4":case "drag5":case "drag6":
            Close417(103,3,3,sheet=="drag1"||sheet=="drag6"?-.85:.35,96,116);break;
        case "offer7":case "offer8":
            // Keep the wink and the turned glance separate. The open eye
            // shares the raised-glass iris and brow-to-lid arc.
            Shape(complexion,-1,0,"M163,99 Q172,79 191,81 Q201,81 207,94 V118 L174,119 161,114Z");
            Open417(1,sheet=="offer8"?99:101,-.25);
            if(sheet=="offer8"){
                Shape(complexion,-1,0,"M99,101 Q110,97 116,96 Q133,92 150,95 L155,102 154,112 H99Z");
                Lid417(-1,101,3,5);
            }
            break;
        case "wild7":
            for(int s=-1;s<=1;s+=2){
                dc.PushTransform(new MatrixTransform(s,0,0,1,mid417,98));
                Shape(complexion,-1,0,"M11,-11 C15,-20 42,-21 47,-12 L54,-5 V14 L34,19 H12Z");
                dc.Pop();
                Eye420(s,mid417,98,1,0,Iris420.Classic);
            }
            break;
        case "winning7":case "wild8":
            for(int s=-1;s<=1;s+=2){
                bool high=sheet=="wild8";
                dc.PushTransform(new MatrixTransform(s,0,0,1,mid417,high?85:98));
                Shape(complexion,-1,0,high?"M6,-8 Q24,-14 54,-9 V11 L27,9 H6Z":"M8,-5 Q29,-15 54,-17 V12 H8Z");
                Shape(lash417,-1,0,"M8,-1 Q23,-7 49,-12 L46,-9 51,-9 Q33,-5 19,0 Q40,5 51,10 L46,10 49,12 Q26,5 8,2Z");
                dc.Pop();
            }
            break;
        case "idle2":case "idle3":case "drag7":Alert418();break;
        case "sip2": Startled417(108,88,-1);break;
        }
    }
}

