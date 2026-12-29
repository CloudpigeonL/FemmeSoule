using System;
using System.Windows;
using System.Windows.Media;
internal sealed partial class Ink {
    void FallingGlass424(Point lip){
        double u=Limit(0,1,(m.Elapsed-1292)/112.0);
        double swallowed=Smooth((m.Elapsed-1404)/52.0);
        Point center=P(Mix(90,lip.X,u),Mix(18,lip.Y,u*u)+swallowed*3);
        dc.PushTransform(new TranslateTransform(center.X,center.Y));
        dc.PushTransform(new RotateTransform(-30+64*u));
        double size=1-.2*u-.77*swallowed;
        dc.PushTransform(new ScaleTransform(size,size));
        Shape(0xf6d7df,Black,1.7,"M-10,-15 Q0,-20 10,-15 L14,9 Q2,20 -14,9Z");
        Shape(0xffeeee,-1,0,"M-7,-14 L-4,-14 -7,7 -10,8Z");
        Dot(0x301e27,P(0,9),14.5,9.2);Dot(0xe7b4c4,P(0,9),12.65,7.55);Dot(0xb3879a,P(0,9),10.2,5.5);
        Arc(0xffdae4,1.5,P(-10,9),P(-4,1),P(8,7));
        dc.Pop();dc.Pop();dc.Pop();
    }
    // Standby_B02: the hand rolls from a side view into the curled
    // knuckles as it rises. Thumb and wrist sit behind the near fingers.
    void Hammer424(int side,double x,double y,double angle){
        Cuff411(x,y,angle,1.045);
        dc.PushTransform(new TranslateTransform(x,y));
        dc.PushTransform(new RotateTransform(angle));
        dc.PushTransform(new ScaleTransform(-side,1));
        var d=Sway;
        double turn=Smooth((d.Arm-.16)/.78)*(.5-.5*side*d.Aim);
        Func<double,double,double,double,Point> pt=(a,b,c,f)=>P(Mix(a,c,turn),Mix(b,f,turn));
        Shape(0xa195b1,Black,1.03,"M-5.8,-10 H5 L4.5,-3.7 Q.5,-1 -5.2,-3.6Z");
        // Short opposing thumb tucked beneath the index, on the inner side.
        Paint(0xb8adc6,Black,1.02,pt(2,-12,2,-10),g=>{
            C(g,pt(5,-15,5,-11),pt(8.8,-14.4,9,-8.8),pt(8,-11.4,8,-6.7));
            Q(g,pt(7.6,-7.1,7,-4.7),pt(5.5,-6.1,2.3,-3.3));
            C(g,pt(3.6,-5.1,.2,-3.0),pt(2.1,-6.1,-.4,-4.9),pt(2.8,-8.4,1,-6.5));});
        Arc(0xf6eaf4,.82,pt(4.7,-6.95,2,-4.4),pt(5.8,-6.9,3.3,-4.6),pt(6.5,-8.7,4.1,-5.1));
        // Trace one closed silhouette through all four folded fingertips.
        Point pinky=pt(-6.8,-7.8,-8.5,-9.1),ring=pt(-2.9,-5.2,-4,-6.4);
        Point middle=pt(.4,-6,.2,-6.7),index=pt(2.6,-7.6,4.1,-7.6);
        Point far=pt(4.4,-13,8,-9.1),bend=pt(4.4,-9.4,7.6,-6.7);
        Paint(0xcfc7db,Black,1.14,pinky,g=>{
            C(g,pt(-8.3,-11.2,-10,-11),pt(-7.8,-16.7,-7.5,-13),pt(-6.2,-17.7,-5,-14.2));
            C(g,pt(-4,-20.1,-2,-16.1),pt(2.2,-17.9,2.4,-18.5),pt(4.4,-16.2,5.8,-19.1));
            C(g,pt(5.5,-15.1,8,-19.4),pt(5.5,-13.7,8.2,-16.1),far);
            Q(g,bend,index);
            Q(g,pt(1.8,-6.6,2,-5.25),middle);
            Q(g,pt(-.65,-5.1,-2.1,-4.45),ring);
            Q(g,pt(-5.7,-5.25,-7.8,-4.9),pinky);});
        Paint(0xf6ecf6,-1,0,pt(-6.65,-10.8,-8.2,-10.5),g=>{
            Q(g,pt(-5,-6.9,-6.2,-6.8),pt(.7,-7.1,3,-7.8));
            Q(g,pt(-4.8,-3.9,-6.6,-4.3),pt(-6.2,-8.2,-8.2,-9.1));});
        // The index fold slides along the exact outer Bezier, staying
        // attached as it rotates from a side crease into the first joint.
        double r=1-turn;
        Point fold=P(r*r*far.X+2*r*turn*bend.X+turn*turn*index.X,
                     r*r*far.Y+2*r*turn*bend.Y+turn*turn*index.Y);
        Arc(Plum,.97,fold,pt(2.2,-14.15,3.7,-10),pt(-3,-14.2,3.3,-14.5));
        if(turn>0){
            dc.PushOpacity(turn);
            Arc(Plum,.95,middle,pt(-.15,-7.1,-.3,-8.1),pt(-2.1,-9,-1.3,-12.3));
            Arc(Plum,.86,ring,pt(-3.4,-6.05,-4.92,-7.7),pt(-4.9,-7.5,-5.7,-10.38));
            dc.Pop();
        }
        dc.Pop();dc.Pop();dc.Pop();
    }
}
