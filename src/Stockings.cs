using System;
using System.Windows;
using System.Windows.Media;

// A single tapered volume from the hidden thigh to the painted toe.
// The two medial contours share a path, even during the crouch.
internal sealed partial class Ink
{
    public void Leg(int side){
        bool pair=(m.Action=="pat"||m.Action=="hops"||m.Action=="jump"||m.Action=="blink"||m.Action=="smile"||m.Action=="notice"||string.IsNullOrEmpty(m.Action));
        double lift=pair?0:Smooth(((side<0?p.L:p.R)-.055)/.9);
        double fold=Limit(0,1,p.Y/6.25),flight=Limit(0,1,p.Air/10.9);
        double back=0;
        if(side>0 && m.Action=="deal")
            back=Hops.Ease((m.Elapsed-394)/228)*(1-Hops.Ease((m.Elapsed-1070)/203));
        double elevate=lift*(Dazed?6.5:8.2)+back*2.2;
        double stance=0;
        if(m.C2Time>=0){
            stance=DrinkC2.Spread(m.C2Time,side);
            double step=DrinkC2.PickUp(m.C2Time,side);
            elevate=Mix(elevate,4.35*step,DrinkC2.FeetWeight(m.C2Time));
        }
        double floorY=floor-p.Air-elevate;
        double reach=m.Action=="sip"?lift*5.2:0;
        double pressed=side*fold*.35;
        double stanceWeight=DrinkC2.FeetWeight(m.C2Time);
        // Positive s walks from the hip to the toe. Each material seam
        // is anchored to that same local coordinate, never to the skirt.
        Func<double,double,Point> leg=(u,x)=>{
            double s=Limit(0,1,(u-18)/54.0);
            double sweep=s*(1-s);
            double mid=-p.X*s*(2-s)+sweep*(p.Lean*.44+.34*m.Cloth.Wind);
            double offset=(reach-3.25*back)*s*s + pressed*sweep;
            // One smooth axis for the stocking, seams and lacquered toe.
            // Fan from under the hem; do not hinge or widen the calf.
            offset+=stance*(.15+.85*s);
            double y=Mix(16,floorY,(u-16)/57.0);
            // Reduce the pitch near the knee: the stitches stay normal
            // to the shin even through the deepest dance lean.
            double foot=Smooth((s-.47)/.51);
            double pitch=Limit(-.085,.085,side*.024*p.Lean)*s + (lift*.095+flight*.057)*foot;
            // Keep the planted cap level; give just the airborne toes a tilt.
            pitch=Mix(pitch,(.05*flight+.045*lift)*foot,stanceWeight);
            return P(mid+side*(offset+x),y-(x-6.2)*pitch);
        };
        // Hold the inner edge nearly vertical. A quarter-round transition
        // into the instep keeps the dark cap flush with the light sock.
        var outline=new StreamGeometry();
        using(var g=outline.Open()){
            g.BeginFigure(leg(15,.32),true,true);
            C(g,leg(31,.42),leg(53,.64),leg(66.4,.91));
            C(g,leg(71.2,1.12),leg(73.06,2.52),leg(73,5.66));
            C(g,leg(72.95,9.1),leg(71.7,11.58),leg(67.1,12.16));
            C(g,leg(51,14.66),leg(35,17.92),leg(15,18.76));
        }
        outline.Freeze();
        dc.PushClip(outline);
        var tint=new LinearGradientBrush(){MappingMode=BrushMappingMode.Absolute,StartPoint=leg(50,0),EndPoint=leg(50,15.8)};
        tint.GradientStops.Add(new GradientStop(Color.FromRgb(65,52,63),0));
        tint.GradientStops.Add(new GradientStop(Color.FromRgb(91,74,86),.54));
        tint.GradientStops.Add(new GradientStop(Color.FromRgb(100,83,96),1));
        dc.DrawGeometry(tint,null,outline);
        Paint(0x443641,-1,0,leg(29,-5),g=>{
            To(g,leg(29,5));Q(g,leg(52,2.65),leg(64,2.24));To(g,leg(75,-6));
        });
        Paint(0x705966,-1,0,leg(38,14.5),g=>{
            Q(g,leg(45,13.6),leg(56,12.6));To(g,leg(57,23));To(g,leg(29,22));
        });
        double edge=42.5-2.6*lift-.7*back-fold*.5;
        double angle=Limit(-.041,.041,side*p.X*.0053)-Limit(-.025,.025,side*p.Lean*.006);
        Func<double,double,Point> band=(x,z)=>leg(edge+z+(8-x)*(.033+angle)-.006*(x-8)*(x-8),x);
#if PET_AUDIT
        Vector tangent=band(13,3.2)-band(3,3.2);
        Probe.Sock[side<0?0:1]=Math.Atan2(tangent.Y,Math.Abs(tangent.X))*180/Math.PI;
#endif
        Paint(0xf1acb4,Plum,.9,band(-7,0),g=>{
            Q(g,leg(edge+1.95,8),band(23,0));
            To(g,leg(9,27));To(g,leg(9,-9));
        });
        Paint(0xd18492,-1,0,band(-7,-2.8),g=>{
            Q(g,leg(edge-2.25,8),band(23,-2.8));To(g,leg(9,27));To(g,leg(9,-9));
        });
        Arc(0xc0a7b5,.7,band(-5,3.2),leg(edge+4.54,8),band(21,3.2));
        for(int j=0;j<5;j++){
            double x=2+3.1*j;
            Line(0xc9b1bc,.68,band(x,1.85),band(x-.12,4.27));
        }
        // Light knit, narrow horizontal strap and lacquered tip. They
        // are pigments within the contour, with no inserted foot sprite.
        Paint(0xcebfca,Plum,.65,leg(53,-2),g=>{
            Q(g,leg(58.3,8.25),leg(52.2,20));To(g,leg(78,24));To(g,leg(80,-4));
        });
        Paint(0x9e8898,-1,0,leg(53,-1),g=>{
            To(g,leg(54.7,3.48));Q(g,leg(64,1.93),leg(69.1,5.46));To(g,leg(73,-4));
        });
        Paint(0xe5d6dc,-1,0,leg(55,12),g=>{
            Q(g,leg(56,11.2),leg(65,10.58));To(g,leg(65,19));To(g,leg(54,19));
        });
        Paint(0x40323f,Plum,.69,leg(56.6,-2),g=>{
            Q(g,leg(62,8.25),leg(55.9,20));To(g,leg(59.5,20));Q(g,leg(65.2,8),leg(60.1,-2));
        });
        Arc(0x826c7b,.54,leg(58.75,2.7),leg(60.4,7.2),leg(58.4,13.6));
        Paint(0x291d2a,Black,.78,leg(66.35,-1),g=>{
            C(g,leg(69.95,4.9),leg(69.9,10),leg(62.4,15.2));
            To(g,leg(76.1,19));To(g,leg(80,-4));
        });
        Paint(0x58424e,-1,0,leg(69.48,4.4),g=>{
            Q(g,leg(70.1,7.5),leg(67.1,11.22));Q(g,leg(71.68,10),leg(70.7,4.4));
        });
        Arc(0xe2bec9,.68,leg(69.43,7),leg(69.27,8.09),leg(68.57,9.1));
        if(back>0)dc.DrawGeometry(new SolidColorBrush(Color.FromArgb((byte)(44*back),38,20,32)),null,outline);
        dc.Pop();
        dc.DrawGeometry(null,Edge(Black,1.13),outline);
    }
}
