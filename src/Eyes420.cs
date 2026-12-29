using System;
using System.Windows;
using System.Windows.Media;

internal sealed partial class Ink {
    static readonly Geometry wideClip52=Geometry.Parse(EyeWhite418);
    enum Iris420 { Classic, Rings, RedRings, ShyWide }

    // Aperture 0 = the relaxed idle1 drawing. Aperture 1 = the actual
    // suspended drag7 drawing. A blink is a separate motion of the upper lid.
    void Eye420(int side,double center,double axis,double aperture,double close,
                Iris420 iris,double look=0,double squash=0,double smile=0){
        bool sealLid=LiveFace424||iris==Iris420.ShyWide;
        double u=Limit(0,1,aperture);
        close=Limit(0,1,close);
        dc.PushTransform(new MatrixTransform(side*.552,0,0,.508,center,axis));
        if(u==1 && close==0){
            Rim418();
            bool following=iris==Iris420.ShyWide || m.RestWide>0 && (look!=0||pitch414!=0);
            if(following)dc.PushClip(wideClip52);
            Pupil420(side,iris,u,look,squash);
            if(following)dc.Pop();
            dc.Pop();return;
        }
        // In the same coordinates as AlertEye418. The lower edge never
        // follows the raised cheek. Match the inner and outer corners of
        // idle1, its level lash and its very shallow lower arc.
        const int ink=0x160e16;
        double low=Mix(22,27,u),outY=Mix(24,23,u);
        double lid=Mix(1,-19,u),lift=Mix(-4,-37,u);
        double outside=Mix(0,-23,u);
        double end=Mix(12,16,u);
        double shut=19;
        double bend=shut-5.2*smile;
        double start=Mix(lid,shut,close);
        double arch=Mix(lift,bend,close);
        double corner=Mix(outside,shut+1.5,close);
        double width=Mix(79,70,u);
        Point a=P(Mix(15,18,u),start), b=P(width,corner);
        Point c1=P(Mix(28,27,u),arch);
        Point c2=P(51,Mix(Mix(-3,-38,u),bend-.9,close));
        if(close<.79){
            // The iris stays opaque. Close the inner aperture under the
            // lashes, keeping the lower rim in place until contact.
            double seal=sealLid?Smooth((close-.39)/.40):0;
            var aperturePath=new StreamGeometry();
            using(var g=aperturePath.Open()){
                g.BeginFigure(a,true,true);
                C(g,c1,c2,b);
                C(g,Mix(P(Mix(83,82,u),Mix(9,-13,u)+close*6),b,seal),
                    Mix(P(84,16),b,seal),Mix(P(72,outY),b,seal));
                C(g,Mix(P(59,Mix(23,34,u)),c2,seal),Mix(P(40,Mix(21,35,u)),c1,seal),Mix(P(28,low),a,seal));
                Q(g,Mix(P(end,Mix(22,16,u)),a,seal),a);
            }
            aperturePath.Freeze();
            dc.DrawGeometry(ColorOf(0xc2b6b7),null,aperturePath);
            dc.PushClip(aperturePath);
            Pupil420(side,iris,u,look,squash);
            dc.Pop();
            if(sealLid)dc.PushOpacity(1-seal);
            Paint(-1,ink,2.15,P(31,low),g=>C(g,P(40,Mix(21,33,u)),P(57,Mix(22,33,u)),P(66,Mix(23,28,u))));
        }
        if(sealLid && close<.79)dc.Pop();
        // Interpolate both edges of the lash. The tips merge at contact,
        // eliminating the loose hooks that a scaled open lash leaves behind.
        double tail=Mix(u,0,close);
        double join=Mix(outY+2,shut+4,close);
        double wing=Mix(0,16,tail);
        double apex=Mix(corner+1+wing,shut-4,close);
        Paint(ink,-1,0,a+new Vector(0,-1),g=>{
            C(g,P(22,arch-4),P(47,c2.Y-4.4),P(width-4,corner-5.1));
            C(g,P(width+3,corner-.9),P(76,corner+6*tail),P(82,corner+5*tail));
            To(g,P(80,corner+3+6*tail));
            Q(g,P(83,corner+3+10*tail),P(84,corner+3+14*tail));
            To(g,P(94,apex));
            C(g,P(89,Mix(5+tail,23,close)),P(86,20),P(74,join));
            To(g,P(68,join));
            C(g,P(80,join-3),P(82,Mix(corner+7+9*tail,shut+2,close)),b+new Vector(-3,2));
            C(g,c2+new Vector(1,2.4),c1+new Vector(-1,1.6),a+new Vector(3,1));});
        if(close>.56){
            if(sealLid)dc.PushOpacity(Smooth((close-.56)/.23));
            // Join the inner fold and both outer tips into one tapered lid.
            Paint(ink,-1,0,P(15,start),g=>{
                C(g,P(29,arch-4),P(57,arch-4),P(80,corner-1));
                Q(g,P(87,corner+1),P(93,corner-4));
                Q(g,P(87,join+1),P(74,join));
                C(g,P(57,arch+3),P(33,arch+2),P(15,start+1));});
        }
        if(sealLid&&close>.56)dc.Pop();
        double crease=Mix(arch-9+6*u,arch-9,close);
        Arc(0x482331,1.9,P(28,crease),P(37,crease-2),P(49,crease));
        dc.Pop();
    }
    void Pupil420(int side,Iris420 kind,double u,double look,double squash){
        if(kind==Iris420.ShyWide){
            WideIris525(side,u,look,squash);return;
        }
        if(kind==Iris420.Classic){
            dc.PushTransform(new TranslateTransform(look*side,10.1*(1-u)+(m.RestWide>0?pitch414*3.1:0)));
            Classic418(side>0,1-u);
            dc.Pop();
            if(ring424<=0)return;
            // Darken the original marks completely before red lines appear.
            dc.PushOpacity(Cue(ring424,0,.28));
            Pupil420(side,Iris420.RedRings,u,look,squash);
            dc.Pop();return;
        }
        bool red=side>0;
        dc.PushTransform(new TranslateTransform(42.4+side*look,.2+10.1*(1-u)));
        if(kind==Iris420.RedRings){
            dc.PushTransform(new RotateTransform(red?6:-15));
            dc.PushTransform(new ScaleTransform(1,1-.1*squash));
            Dot(0x160b15,P(0,0),18.9,22.7);
            if(ring424>0){
                // Carry the red pin light through the darkening, then reveal
                // the rings when the cross and normal highlight are covered.
                Dot(0xff4463,P(0,0),2.36,3.28);
                dc.PushOpacity(Cue(ring424,.28,.82));
            }
            for(int j=1;j<=2;j++)dc.DrawEllipse(null,Edge(0xe4315d,1.67),P(0,0),6.65*j,8.22*j);
            Dot(0xff4463,P(0,0),2.36,3.28);
            if(ring424>0)dc.Pop();
        }else{
            dc.PushTransform(new RotateTransform(-side*look*2.65));
            dc.PushTransform(new ScaleTransform(1,1-.36*squash));
            Shape(red?0xf4507e:0x28222f,0x100d12,3.25,IrisPath418);
            int white=0xfff4f3;
            dc.DrawEllipse(null,Edge(white,red?2.7:2.15),P(0,0),14.1,18.85);
            if(!red)dc.DrawEllipse(null,Edge(white,2.05),P(0,0),9.17,12.47);
            Dot(white,P(0,0),3.62,5);
        }
        dc.Pop();dc.Pop();dc.Pop();
    }
}

