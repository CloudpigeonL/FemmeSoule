using System;
using System.Windows;
using System.Windows.Media;

internal sealed partial class Ink
{
    // Shoulder, elbow, wrist and the finger on her lips share the same
    // waist rotation as the cel. The wrist travels around the silhouette
    // before crossing the bodice, then retreats along the same arc.
    internal bool UnderSkirt{get{return armSide!=0&&raise<.49;}}
    void GestureArm(){
        double u=raise;
        if(u<=.0001)return;
        double time=poseTime;
        double tick=Window(time,1060,1230,1300,1480);
        double a=Cue(u,0,.45),b=Cue(u,.34,1);
        Point shoulder=P(armSide*27,-17);
        Point elbow=P(armSide*(24.7+9.6*a-4.8*b),-6.5+4.35*a-2.2*b);
        // Reach out around the elbow rather than interpolating through
        // it. Project the forearm shorter as it points out at the viewer.
        double sweep=Mix(-54,225.75,u);
        double r=19.4+17.6*b;
        double theta=sweep*Math.PI/180;
        Point grip=elbow+new Vector(armSide*r*Math.Sin(theta),r*Math.Cos(theta));
        double angle;
        {
            grip.X+=.5*tick;
            // Follow the cheek below the eye before the fingertip settles on the lip.
            grip.Y+=7.7*Window(u,.56,.8,.865,1)-.58*tick;
            angle=Mix(180-sweep,-8.6,Cue(u,.49,.95))-1.1*tick;
        }
        dc.PushTransform(new RotateTransform(rock,0,-28));
        dc.PushTransform(new ScaleTransform(.8,.86));
        // At rest the cuff is tucked behind the waist. Reveal it around
        // the flank instead of fading the hand across the skirt.
        if(u<.345){
            dc.PushTransform(new ScaleTransform(armSide,1));
            ClipCel("M16,9 L16,-4 Q20,-9 22,-14 L22,-31 H90 V60 H16Z");
            dc.PushTransform(new ScaleTransform(armSide,1));
        }
        // Grow the reveal along the rounded outer sleeve. The moving
        // elbow replaces the tucked forearm just as it clears the waist.
        double enter=Cue(u,.008,.186);
        if(enter<1)dc.PushClip(new EllipseGeometry(P(0,-23),11.75+55*enter,22+57*enter));
        BentSleeve(shoulder,elbow,grip);
        dc.PushTransform(new TranslateTransform(grip.X,grip.Y));
        dc.PushTransform(new RotateTransform(angle));
        QuietFinger(Cue(u,.39,.86));
        dc.Pop();dc.Pop();
        if(enter<1)dc.Pop();
        if(u<.345){dc.Pop();dc.Pop();dc.Pop();}
        dc.Pop();dc.Pop();
    }
    // The rounded shoulder already belongs to the short bodice. Join
    // the moving forearm under that cap; keep its cuff normal to the wrist.
    void BentSleeve(Point shoulder,Point elbow,Point grip){
        Vector dir=grip-elbow;
        dir.Normalize();
        var n=new Vector(-dir.Y,dir.X);
        Line(Black,17.5,shoulder,elbow);
        Line(0x302630,15.4,shoulder,elbow);
        // The stitched trim belongs to the upper arm, not the turning cuff.
        dc.PushTransform(new TranslateTransform(shoulder.X,shoulder.Y));
        dc.PushTransform(new ScaleTransform(armSide,1));
        Arc(0x50404b,.88,P(-5,-4),P(2,-10),P(6,-2));
        Arc(0x786472,.78,P(-5,6),P(3,3),P(7.5,.2));
        for(int i=0;i<2;i++){
            double x=-3+6.1*i, y=.6-3*i;
            Line(0xa58f99,.87,P(x+1.75,y+1.8),P(x-1.75,y-1.7));
            Line(0xa58f99,.95,P(x+1.4,y-1.94),P(x-1.46,y+1.75));
        }
        dc.Pop();dc.Pop();
        var wrist=grip-dir*3.8;
        Paint(0x362c35,Black,1.14,elbow-n*9.1,g=>{
            Q(g,elbow-dir*17.6,elbow+n*9.1);
            Q(g,Mix(elbow,wrist,.56)+n*10.94,wrist+n*12.47);
            Q(g,wrist+dir*5.95,wrist-n*12.47);
            Q(g,Mix(wrist,elbow,.54)-n*10.82,elbow-n*9.1);});
        Paint(0x241c23,-1,0,elbow+n*8.6,g=>{
            Q(g,Mix(elbow,wrist,.56)+n*9.8,wrist+n*11.7);
            To(g,wrist+n*8.8);
            Q(g,Mix(elbow,wrist,.56)+n*7.9,elbow-dir*5.8);});
        Arc(0x4d404a,1.6,elbow-n*7,Mix(elbow,wrist,.5)-n*8,wrist-n*9.2);
        Arc(0x1b121b,1.17,wrist-n*11.5,wrist+dir*5.7,wrist+n*11.5);
        double len=(grip-elbow).Length;
        if(len>18)Arc(0x241c23,.76,elbow+n*7.5,elbow+n*4.9+dir*1.5,elbow+n*2.1+dir*1.7);
        var band=wrist-dir*6;
        Arc(0xc1a5b0,1,band-n*11.3,band-dir*4,band+n*11.5);
        for(int i=-4;i<=4;i++){
            var at=band+n*i*2.44-dir*(2-.1*i*i);
            Line(0xb39da8,.65,at-dir*1.12,at+dir*1.12);
        }
    }
    const int milk=0xd6cfe3,shadow=0xa9a0bb,thread=0x57495f;
    void QuietFinger(double reach){
        // Knuckles turn into a loose fist as the index finger unfolds.
        double top=-9.3-11.9*reach;
        Paint(milk,Plum,1.08,P(-5.4,4.1),g=>{
            C(g,P(-9,1),P(-9,-3),P(-6.5,-6));
            Q(g,P(-5,-7.6),P(-3.6,-7.2));
            To(g,P(-3.05,top+3.1));
            C(g,P(-2.8,top-.8),P(2.6,top-1),P(2.76,top+2.8));
            To(g,P(2.94,-8.6));
            Q(g,P(6.9,-10.9),P(7.68,-7.3));
            Q(g,P(11.6,-6.04),P(9.05,-.56));
            Q(g,P(8.5,2.33),P(5.75,4.5));
            Q(g,P(-.27,6.62),P(-5.4,4.1));});
        Shape(shadow,-1,0,"M-7.6,-1 Q-4,1 1,.9 L6.8,-3.3 L9,-3 Q8,1 5.8,3.6 Q-4,7 -7.6,-1Z");
        Paint(0xa59ab6,-1,0,P(1.1,top+2.2),g=>{Q(g,P(2.75,top+4),P(2.37,-6.6));To(g,P(.59,-6.6));});
        Arc(0xfff8fb,.84,P(-1.8,top+4.9),P(-2.1,top+1.4),P(.08,top+1.54));
        if(reach>.35){
            Arc(0x9b90a7,.61,P(-2.67,top+7.4),P(-1.26,top+6.8),P(-.11,top+7.6));
            Shape(0x93849f,-1,0,"M-.6,-8 L2.5,-11 L2.6,-7Z");
        }
        Shape(0xc8bfd7,Plum,.79,"M2.8,-8.3 Q5.9,-10.4 7.3,-7.1 Q8.1,-4.1 5.5,-2.6 Q2.3,-2.1 2.8,-8.3Z");
        Shape(0xc9bfd5,Plum,.79,"M6.8,-6.9 Q10.6,-7.2 10.3,-3 Q9.28,-.65 6.55,-1.61 Q5.12,-3.34 6.8,-6.9Z");
        Shape(0xbcb2ce,Plum,.79,"M7.5,-2 Q10.98,-3.9 9.42,.31 Q8.9,2.8 5.45,2 Q4.47,.54 7.5,-2Z");
        Line(Stitch,.82,P(4.38,-6.6),P(4.46,-7.2));
        Shape(milk,Plum,.84,"M-7.55,-3 Q-6.5,-7.9 -2.5,-6.1 Q1.8,-6.8 3.2,-4.7 Q3.2,-2.6 .22,-2.3 Q-1.2,.36 -3.8,.14");
        Arc(Stitch,.8,P(-5.5,-4.6),P(-4.1,-5.8),P(-2.56,-5.1));
        Arc(thread,.65,P(-4.8,2.11),P(-1.2,3.9),P(4.4,2.06));
        Arc(Stitch,.82,P(-4,3.2),P(0,4.7),P(4.2,3.05));
    }
}
