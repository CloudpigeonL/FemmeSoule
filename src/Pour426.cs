using System;
using System.Windows;
using System.Windows.Media;
internal sealed partial class Ink {
    // The cup and the stream share the vertical through the mouth in
    // screen space. Undo body roll once, keeping shoulder and wrist joined.
    void HighPour426(double t,Point elbow,Point wrist,double original){
        var body=new RotateTransform(p.Lean);
        Point lip=body.Transform(lip424);
        double reach=Window(t,660,928,1540,1810);
        double rise=Cue(t,660,928);
        double release=Cue(t,1292,1430);
        double angle=Mix(original+p.Lean,180,rise);
        double a=angle*Math.PI/180;
        Vector axis=new Vector(Math.Sin(a),-Math.Cos(a));
        Point rim=P(lip.X,lip.Y-Track(t,928,36,1060,39,1220,37,1292,35));
        Point held=rim-axis*17;
        Point raised=held+new Vector(-40*release,-6*release);
#if PET_AUDIT
        if(t>=928 && t<=1478){
            if(Math.Abs(held.X-lip.X)>.001 || Math.Abs(rim.X-lip.X)>.001 || held.Y>=rim.Y || rim.Y>=lip.Y)
                throw new InvalidOperationException("C2 glass, rim and mouth must share one vertical");
            if(p.Lean<10)throw new InvalidOperationException("C2 missed rightward arch");
        }
#endif
        Point grip=Mix(body.Transform(wrist),raised,reach);
        Point bend=Mix(body.Transform(elbow),P(-26-12*release,held.Y+16+6*release),reach);
        // The empty hand folds back over the shoulder. Swing the forearm
        // about the elbow while the fingers open, then tuck behind the chin.
        double ms=m.C2Time;
        double suspend=Cue(ms,1390,1710);
        double twitch=Window(ms,2150,2220,2400,2860);
        Point shoulder=body.Transform(P(-21.5,-13));
        double upper=.44+.045*Math.Sin((ms-1710)*.005);
        double lower=-.08+.025*twitch+.02*Cue(ms,2520,3010);
        Point hinged=shoulder+new Vector(-27*Math.Cos(upper),-27*Math.Sin(upper));
        Point hand=hinged+new Vector(29*Math.Sin(lower),-29*Math.Cos(lower));
        double drawIn=Cue(ms,3020,3190);
        Point foldWrist=body.Transform(P(-9.5,-30));
        Point foldElbow=body.Transform(P(-19.5,-7));
        bend=Mix(bend,Mix(hinged,foldElbow,drawIn),suspend);
        grip=Mix(grip,Mix(hand,foldWrist,drawIn),suspend);
        if(ms>=3190){
            double link=Cue(ms,3190,3260);
            bend=Mix(foldElbow,body.Transform(elbow),link);
            grip=Mix(foldWrist,body.Transform(wrist),link);
        }
#if PET_AUDIT
        if(ms>=1710 && ms<=3020 && (Math.Abs((bend-shoulder).Length-27)>.001 || Math.Abs((grip-bend).Length-29)>.001))
            throw new InvalidOperationException("C2 arm length changed");
#endif
        dc.PushTransform(new RotateTransform(-p.Lean));
        Sleeve(body.Transform(P(-21.5,-13)),bend,grip);
        if(t<1292){
            double pour=Window(t,928,969,1215,1287);
            if(pour>0){
                Point start=Mix(rim,lip,Cue(t,1215,1287));
                Point end=Mix(rim,lip,Cue(t,928,992));
                double width=(2.85+.22*Math.Sin(t*.073))*pour;
                Line(0xb72650,width+.35,start,end);
                Line(0xff7397,width*.73,start,end);
                Line(0xffdfdb,width*.31,Mix(start,end,.12),Mix(start,end,.91));
            }
            if(t>1203 && t<1292){
                double drop=(t-1203)/89;
                double size=Math.Sin(drop*Math.PI);
                Point last=Mix(rim,lip,drop*drop);
                Dot(0xeb5477,last,1.05*size,2.15*size);
                Dot(0xffcfcd,last,.48*size,1.25*size);
            }
            dc.PushTransform(new TranslateTransform(grip.X,grip.Y));
            dc.PushTransform(new RotateTransform(angle));
            Glass419(1-Cue(t,928,1215),17,0,angle,0);
            dc.Pop();dc.Pop();
        }else{
            if(t<1478){
                double u=Limit(0,1,(t-1292)/186.0);
                double dy=61*u*u;
                // Keep the physical cup intact. The near lip occludes
                // the rim first and the base last, instead of scaling it away.
                dc.PushClip(new RectangleGeometry(new Rect(lip.X-8.5,lip.Y-72,17,78),7,5));
                dc.PushTransform(new TranslateTransform(held.X,held.Y+dy));
                dc.PushTransform(new RotateTransform(angle));
                Glass419(0,17,0,angle,0,true);
                double reveal=Cue(t,1292,1350);
                dc.DrawEllipse(ColorOf(0xe8b5c6),Edge(Black,.95),P(0,4),4.92,1+1.25*reveal);
                Dot(0xe7c0ce,P(0,-16.7),5.37,1+reveal);
                Arc(0xffeff0,1.02,P(-3.7,4),P(-.8,2-2*reveal),P(3,3.2));
                dc.Pop();dc.Pop();dc.Pop();
            }
            double turn=Track(t,1292,42,1390,3,1550,-7,1740,-1,1916,18)+p.Lean;
            Fingers425(grip,-1,Mix(Mix(turn,Track(t,1292,118,1410,81,1570,62,1790,25),reach),12+7*twitch,suspend*(1-drawIn)),
                Window(t,1292,1358,1420,1550)*.43+.96*twitch,Cue(t,1292,1352));
        }
        dc.Pop();
    }
}
