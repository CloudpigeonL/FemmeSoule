using System;
using System.Windows;
using System.Windows.Media;

// Local registration for small features that must stay attached to the head
// or the prop. Coordinates here are native atlas pixels, before placement.
internal sealed partial class Ink
{
    internal string sheet;
    int arc;
    internal int Take {get{return arc;}}
    double phase;
    internal double follow,rock;
    static double Smooth(double t) { t=Limit(0,1,t);return t*t*(3-2*t); }
    internal string PoseFor(string key)
    {
        double t=m.Elapsed;
        if(Toast419){sheet="idle1";return sheet;}
        if (m.Action=="wild" && t>=630 && t<851){
            arc=2;phase=(t-630)/221;key="idle1";
            follow=Mix(-15.5,12.5,Smooth(phase));
        }
        if((m.Action=="left"||m.Action=="right")&&key!="drag7"){
            // Ease through a two-fisted centre drawing as the hair changes side.
            if(Math.Abs(p.Push)<4.25){
                key="winning7";follow=p.Push*1.25;
            }else if((p.Push<0)!=(m.Action=="right")){
                key=p.Push<0?"drag4":"drag1";
            }
        }
        // The head, gloves and rim bank together. The hips and feet
        // counterbalance the lean. Return to centre before the gulp.
        if(key=="wild3"||key=="wild4"||key=="wild5"||key=="wild6"){
            rock=key=="wild3"?-10:key=="wild4"?-8:-9;
            if(m.Action=="wild"){
                if(key=="wild3")rock=Mix(-14,-8,Smooth((t-890)/112));
                if(key=="wild6")rock-=15*Smooth((t-1680)/234);
            }
        }
        if(key=="wild7"&&m.Action=="wild")rock=8*(1-Smooth((t-1916)/180));

        if(key=="idle1")GesturePose();
        sheet=key;return key;
    }
    void EmptyGlass(double x,double y,double w,double h,double tilt,bool trace)
    {
        dc.PushTransform(new TranslateTransform(x,y));
        dc.PushTransform(new RotateTransform(tilt));
        dc.PushTransform(new ScaleTransform(w/20,h/16));
        Shape(0xb9a9ad,-1,0,"M-10,0 Q0,2 10,0 L8.65,16 Q0,14 -8.8,16Z");
        Shape(0xdacacd,-1,0,"M-9.7,0 Q-1,2.6 9.85,0 L9.5,3 Q.4,5.3 -9.4,3Z");
        Shape(0x998991,-1,0,"M-8,4 L3,6 7.8,14 -6.8,14Z");
        Shape(0xffedf1,-1,0,"M-8.2,2 L-6.1,3 -5,13 -6.2,12Z M7.8,1 L8.7,1 8,10 6.3,11Z");
        Dot(0xfff4f7,P(-4,5),1.9,.92);
        if(trace)Shape(0xd87191,-1,0,"M-8.8,13.4 Q1,15.2 8.9,12.5 L8.7,16 Q-3,14.2 -8.7,16Z");
        dc.Pop();dc.Pop();dc.Pop();
    }
    void Tilted(double x,double y,double w,double h,double angle,double left)
    {
        dc.PushTransform(new TranslateTransform(x,y));dc.PushTransform(new RotateTransform(angle));
        dc.PushTransform(new ScaleTransform(w/20,h/20));
        var path=Geometry.Parse("M-8.4,-8.3 L8,-10 Q12,-.2 8.7,10 L-9,8.2 Q-6,2 -9,0 Q-6,-3 -8.4,-8.3Z");
        dc.PushClip(path);
        Shape(0xdbc5cf,-1,0,"M-11,-11 H11 V12 H-11Z");
        Shape(0xb8a4b2,-1,0,"M-9,-9 L10,6 11,11 -10,9Z");
        if(left>0){
            double line=9.25-left*16;
            Paint(0xe4567c,-1,0,P(-11,line),g=>{
                Q(g,P(-1,line+2),P(11,line-2));To(g,P(11,12));To(g,P(-11,12));});
            Arc(0xffabc1,1.25,P(-8,line),P(1,line+1.9),P(10,line-1.3));
        }
        Arc(0xfff0ef,1.8,P(7.7,-9),P(10,.2),P(7.4,10));
        Line(0xffedf2,1.4,P(-4,-6.3),P(4,-7.2));Dot(0xfff4f3,P(-.5,-3.3),2.6,1.45);
        dc.Pop();dc.Pop();dc.Pop();dc.Pop();
    }
    internal void Details()
    {
        double t=m.Elapsed;
        if(sheet.StartsWith("eyes")||sheet=="sip6"||sheet=="sip7")GazeDetails();
        else {GloveDetails();SoftFeatures();}
        switch(sheet){
        case "idle1":
            if(acting)GestureFace();
            if(arc==2){
                Shape(0x170f17,Black,.56,"M135,124 Q152,128 171,123 Q164,146 153,146 Q141,145 135,124Z");
                Shape(0xb94e60,-1,0,"M146,142 Q153,133 162,139 Q154,151 146,142Z");
                for(int i=0;i<4;i++){
                    Line(0xda7b89,.9,P(119+i*3,117),P(117+i*3,122));
                    Line(0xda7b89,.9,P(179+i*3,117),P(177+i*3,122));
                }
            }
            break;
        case "idle8":
            Shape(0x180e17,0x2c1520,.75,"M146.9,127.7 Q157.3,126.8 168.1,127.7 C167.2,149.6 146,149.5 146.9,127.7Z");
            break;
        case "sip1":
            if((m.Action=="sip"&&t>2200)||(m.Action=="tipsy"&&t>3000))EmptyGlass(89,232.1,22.6,19.8,1.8,m.Action=="tipsy");
            break;
        case "sip6":
            if(m.Action=="sip"&&t>1540)
                Shape(0xe6cbd4,-1,0,"M146,120 Q162,111 165,121 Q164,130 148,130Z");
            break;
        case "tipsy4":
            if(t>1100&&t<1250)Shape(0x32141f,-1,0,"M143,128 Q153,131 168,128 Q157,143 143,128Z");
            break;
        case "tipsy5":
        case "tipsy6":
            double f=sheet=="tipsy6"?Smooth((t-1457)/302):(t>1600?1:0);
            Tilted(142,47.7,21.5,21.1,19,.97-.955*f);
            if(sheet=="tipsy6"){
                Shape(0xe65377,-1,0,"M148.8,56 C148.5,71 151.5,94 157,105 Q158.5,107 160,104 C154,88 153,70 153.5,53Z");
                Arc(0xffa4ae,.95,P(151.4,58),P(151.9,73),P(153.8,80));
            }
            break;
        case "tipsy7": Tilted(130.6,110.7,20.3,18,15,.055);break;
        case "tipsy8": EmptyGlass(145.9,163.9,17.35,16.5,2,true);break;
        case "tipsy9": EmptyGlass(148.1,164,17.7,16.4,2,true);break;
        case "wild3":
            Shape(0xe95578,-1,0,"M99.8,44 Q111,85 146,119 Q151,121 150,116 Q116,74 104.8,42Z");
            break;
        case "wild5":
            if(m.Action=="wild" && t<1410){
                // Hold the palm open as the glass falls.
                double u=Limit(0,1,(t-1292)/112),fall=u*u;
                dc.PushTransform(new TranslateTransform(90+64*u,18+100*fall));
                dc.PushTransform(new RotateTransform(-30+64*u));
                Shape(0xf6d7df,Black,1.7,"M-10,-15 Q0,-20 10,-15 L14,9 Q2,20 -14,9Z");
                Shape(0xffeeee,-1,0,"M-7,-14 L-4,-14 -7,7 -10,8Z");
                Dot(0x301e27,P(0,9),14.5,9.2);Dot(0xe7b4c4,P(0,9),12.65,7.55);Dot(0xb3879a,P(0,9),10.2,5.5);
                Arc(0xffdae4,1.5,P(-10,9),P(-4,1),P(8,7));
                dc.Pop();dc.Pop();
            }
            else {
                dc.PushTransform(new TranslateTransform(155,117));
                dc.PushTransform(new RotateTransform(34));
                Shape(0xe1b7c8,Black,1.4,"M-10,-11 H10 L8,8 Q0,14 -8,8Z");
                Dot(Black,P(0,-10),10.6,4.6);
                Dot(0xffdfed,P(0,-10),9,3);
                dc.Pop();dc.Pop();
            }
            break;
        }
    }
    internal void Reach(){if(armSide!=0)GestureArm();else if(arc!=0)DrawReach(arc,phase);}
    static Point Quadratic(Point a,Point b,Point c,double t) {return Mix(Mix(a,b,t),Mix(b,c,t),t);}
    Point Shoulder(int side){
        double r=follow*Math.PI/180;
        return P(side*28.3*Math.Cos(r)+10.2*Math.Sin(r),-12+side*28.3*Math.Sin(r)-10.2*Math.Cos(r));
    }
    void DrawReach(int take,double t)
    {
        double u=Smooth(t);
        Point shoulder=Shoulder(-1),elbow,grip;
        double a;
        if(take==1){
            elbow=Quadratic(P(-43,-6),P(-61,-28),P(-60,-69),u);
            grip=Quadratic(P(-10,-19),P(-45,-61),P(-28,-111),u);
            a=Mix(3,97,u);
        }else if(take==2){
            elbow=Quadratic(P(-42,5),P(-59,-8),P(-46,-55),u);
            grip=Quadratic(P(-65,-8),P(-69,-75),P(-19,-96),u);
            a=Mix(-8,37,u);
        }else{
            elbow=Quadratic(P(-36,-7),P(-51,-20),P(-53,-64),u);
            grip=Quadratic(P(-39,-18),P(-63,-43),P(-70,-104),u);
            a=Mix(-5,6,u);
        }
        if(take==3||take==2)Balance(take,u);
        Sleeve(shoulder,elbow,grip);
        dc.PushTransform(new TranslateTransform(grip.X,grip.Y));
        dc.PushTransform(new RotateTransform(a));
        // Perspective changes through the reach. Match the painted
        // fingers in the next exposure without scaling the upper arm.
        double size=1.13+(take==3?.40:take==2?.27:.21)*u;
        dc.PushTransform(new ScaleTransform(size,size,0,1));
        // Rim and the visible free surface have independent orientations.
        Shape(0xfde8ed,Black,1.1,"M-6.3,-19 Q0,-21 6.7,-19 L5,3 Q1,5 -4.5,3Z");
        Shape(0xe1afb9,-1,0,"M-5.6,-18 Q0,-16.3 6,-18 L4.1,2 -3.6,2Z");
        double spill=Limit(-2.8,2.8,Math.Sin(a*Math.PI/180)*3.4);
        Paint(0xdc3561,-1,0,P(-5,-13+spill),g=>{
            Q(g,P(0,-11.86),P(5.42,-13-spill));To(g,P(4,1));To(g,P(-3.57,1));});
        Shape(0xf37c9a,-1,0,"M-4,-9 Q-1,-6 4,-8 L4,-1 -3.7,1Z");
        Dot(0xffeaed,P(-2,-10),1.75,1.2);
        Arc(0xffffff,.85,P(-5.3,-18.3),P(0,-16.8),P(5,-18.4));
        Line(0xffebed,1.03,P(4.92,-16),P(4,-5.4));
        // The thumb curls around the far side, with the fingers covering the glass.
        Shape(0xa59db9,Black,1.07,"M-9,-4 Q-6,-11 .6,-8 L4.2,-4 Q7,-8.4 8.4,-6 Q10,-4 6.2,.5 Q4.8,7 -2,8 Q-11,8 -9,-4Z");
        Shape(0xcac3d7,Black,1.01,"M-8.6,-4.6 Q-6.3,-10.4 1.05,-9 Q6,-8 3.8,-5 L2.4,-4.2 Q5.3,-3 2.4,-.44 Q4.15,1.6 .55,3.05 Q1,6.1 -4.35,6 Q-11,5.8 -8.6,-4.6Z");
        Arc(0xf5f2fc,.91,P(-7,-5.1),P(-4.8,-8.3),P(-1.45,-8.02));
        Arc(0xa89cb8,1.12,P(-7.97,-1),P(-7.96,4.4),P(-4.65,5.45));
        Arc(Plum,.83,P(-5,-4.4),P(-1.1,-5.5),P(2.7,-4.3));
        Arc(Plum,.82,P(-5.9,-.52),P(-1.5,-1.5),P(2.6,-.6));
        Arc(Plum,.72,P(-6.5,2.6),P(-2.9,2.24),P(.85,2.9));
        dc.Pop();dc.Pop();dc.Pop();
    }
    void Balance(int take,double u){
        double v=take==3?u:Limit(0,1,u);
        Point s=Shoulder(1),e=P(39+6*v,-1+v*.9);
        Point wrist=take==3?Quadratic(P(48,12),P(68,7),P(60,-15),v):P(47+17*v,9+11*v);
        Sleeve(s,e,wrist);
        dc.PushTransform(new TranslateTransform(wrist.X,wrist.Y));
        dc.PushTransform(new RotateTransform(take==3?36-63*v:57-39*v));
        if(take==3&&v>.53){
            Shape(0xccc5d8,Black,1.08,"M-5,-6 Q1,-13 6,-9 Q11,-7 9,-3 Q13,0 9,3 L7,6 Q6,11 -2,9 L-6,4Z");
            Arc(0x392732,1,P(7,-8),P(-5,-1),P(5,1));
            Arc(0x392732,1,P(-1,-6),P(5,-1),P(-1,4));
            Arc(0x392732,.84,P(9,-3),P(4,.4),P(5,2));
            Line(Plum,.95,P(5,2),P(8,2.8));
        }else{
            Shape(0xc9c2d6,Black,1.05,"M-8,-4 L-2,-7 Q3,-15 4.8,-12 Q5.5,-11 3.8,-7 L13,-6 Q17,-4.2 13,-3 L6,-2 L15.6,.3 Q18,2.7 14.2,3.2 L6,2.5 L12,7 Q14,10.2 10,9 L3,6 L7,11 Q7,14.5 3.5,12.3 L-4,7 Q-6,6 -9,5Z");
            Arc(0x8d839e,.7,P(0,-4),P(.2,-1),P(-3,1));
        }
        dc.Pop();dc.Pop();
    }
    void Sleeve(Point shoulder,Point elbow,Point grip){
        UpperSleeve(shoulder,elbow);
        LowerSleeve(shoulder,elbow,grip);
    }
    void UpperSleeve(Point shoulder,Point elbow){
        var upper=elbow-shoulder;upper.Normalize();
        var n=new Vector(upper.Y,-upper.X);
        Paint(0x30282f,Black,1.12,shoulder+n*9.7,g=>{
            Q(g,Mix(shoulder,elbow,.45)+n*11.5,elbow+n*9.5);Q(g,elbow+upper*14.3,elbow-n*9.35);
            Q(g,Mix(elbow,shoulder,.52)-n*8.8,shoulder-n*10.35);
            Q(g,shoulder-upper*12.6,shoulder+n*10.1);});
        Paint(0x463944,-1,0,shoulder+n*7.85,g=>{
            Q(g,Mix(shoulder,elbow,.43)+n*9.6,elbow+n*7);
            Q(g,Mix(shoulder,elbow,.35)+n*7.2,shoulder+n*4.1);});
        var crease=Mix(shoulder,elbow,.28);
        Arc(0x201821,.86,crease-n*9.7,crease-n*6.1+upper*2.1,crease-n*2.2+upper*2.5);
        // Shoulder seam and the cross-stitched edge of the short mantle.
        double side=shoulder.X>0?1:-1;
        dc.PushTransform(new TranslateTransform(shoulder.X,shoulder.Y));
        dc.PushTransform(new ScaleTransform(side*1.13,1.12));
        dc.PushTransform(new RotateTransform(follow*side-2+5*upper.Y));
        Shape(0x332b33,Black,.82,"M-7.3,-9.6 Q3.4,-11.5 11,-2.1 Q8,1.1 2.1,4.8 L-.5,4.5 Q-3.4,6.8 -6.8,5.9 Q-4.1,-1.9 -7.3,-9.6Z");
        Shape(0x413741,-1,0,"M-5,-9.1 Q1,-12 9,-3 Q4,-4 1.5,-2 Q-3,-1 -5,-9.1Z");
        Arc(0x8e7681,.53,P(-6,5.1),P(1,3.4),P(10,-2.8));
        Line(0xab9098,.69,P(.5,-7.2),P(3.75,-2.3));
        Line(0xab9098,.68,P(-.4,-3.3),P(4.05,-6.3));
        dc.Pop();dc.Pop();dc.Pop();
        Dot(0x322932,elbow,8.1,8.1);
    }
    void LowerSleeve(Point shoulder,Point elbow,Point grip){
        var upper=elbow-shoulder;upper.Normalize();
        var lower=grip-elbow;if(lower.Length<.01)lower=upper;else lower.Normalize();
        var l=new Vector(lower.Y,-lower.X);
        if((Toast419||Pour425)&&(grip-elbow).Length<14){
            Point cuff=Mix(grip,elbow,.36);
            dc.DrawEllipse(ColorOf(0x362c35),Edge(Black,1.1),cuff,11.7,11.7);
            dc.DrawEllipse(null,Edge(0xbfa8b1,.86),cuff,9.95,9.95);
            for(int j=0;j<20;j++){
                var d=new Vector(Math.Cos(j*Math.PI/10),Math.Sin(j*Math.PI/10));
                Line(0xb39da8,.69,cuff+d*9,cuff+d*10.95);
            }
            return;
        }
        Point wrist=grip-lower*4;
        Paint(0x362c35,Black,1.15,elbow-l*9.25,g=>{
            Q(g,elbow-lower*17.8,elbow+l*9.25);Q(g,Mix(elbow,wrist,.66)+l*11.55,wrist+l*12.35);
            Q(g,wrist+lower*6,wrist-l*12.35);Q(g,Mix(wrist,elbow,.57)-l*11.42,elbow-l*9.25);});
        // Soften the inside bend while retaining the outer silhouette.
        if((grip-elbow).Length>17){
            Dot(0x362c35,elbow-lower*3.3,4.9,4.9);
            Arc(0x241c23,.76,elbow+l*7.8,elbow+l*5.2+lower*1.5,elbow+l*2.1+lower*1.7);
        }
        Paint(0x281e29,-1,0,elbow-l*8.65,g=>{
            Q(g,Mix(elbow,wrist,.77)-l*11.8,wrist-l*11.22);
            To(g,wrist-l*8);
            Q(g,elbow-l*5,elbow-l*8.65);});
        Paint(0x473943,-1,0,elbow+l*5.8,g=>{
            To(g,wrist+l*10);To(g,wrist+l*7);To(g,elbow+l*3.6);});
        Point band=wrist-lower*6;
        Arc(0xc1a5b0,1,band-l*11.3,band-lower*4,band+l*11.5);
        for(int i=-4;i<=4;i++){
            var at=band+l*i*2.44-lower*(2-.1*i*i);
            Line(0xb39da8,.65,at-lower*1.12,at+lower*1.12);
        }
    }
}

