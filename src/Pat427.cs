using System;
using System.Windows;
using System.Windows.Media;

// All times are on the action clock. The player glove is drawn in the
// same space as the hair, after the portrait, before the head pivot is popped.
internal sealed partial class Ink {
    void Bashful427(double pitch,double heat,bool light=true){
        // Standby_A12 has a tiny highlight in the middle of the nose.
        // Keep this away from the eyes: a low cheek dot reads as a tear.
        if(heat<=0)return;
        dc.PushOpacity(light?.81*heat:0);
        Dot(0xffe0db,P(154,119.7-pitch),1.03,1.36);
        dc.Pop();
        // Warm, short vertical hatches inside the cheek bloom.
        dc.PushOpacity(.75*heat);
        for(int side=-1;side<=1;side+=2){
            for(int i=0;i<4;i++){
                double x=153+side*(25.9+i*3.2);
                double h=(2.3-.34*Math.Abs(i-1.5))*heat;
                Line(0xffadb0,.93,P(x-.6,120.7-pitch-h),P(x+.65,120.7-pitch+h));
            }
        }
        dc.Pop();
    }

#if PET_AUDIT
    internal static bool OmitPlayer427;
    internal static int PlayerHands427;
#endif
    void Darling427(double clock){
#if PET_AUDIT
        if(OmitPlayer427)return;
#endif
        // One hand enters from screen right. Reach over the part so that
        // the palm, rather than the cuff, bears on the round crown.
        double t=clock;
        double visible=Window(t,155,450,3360,3725);
        if(visible<=0)return;
        double near=Window(t,410,841,3080,3460);
        double contact=Window(t,725,871,3090,3310);
        double press=Track(t,742,0,1030,1,1390,.21,1710,.97,2070,.19,
                               2380,1,2750,.23,3050,.72,3290,0);
        double travel=Track(t,155,52,423,30,675,-3,840,-16,
                               1110,-29,1440,-9,1770,-27,2120,-8,2440,-29,
                               2790,-10,3080,-23,3270,-12,3470,20,3725,55);
        double y=Track(t,155,-107,427,-125,654,-134,875,-125,3070,-125,
                         3300,-134,3500,-123,3725,-108);
        y+=contact*(.012*travel*travel+1.15*press);
        double roll=Track(t,155,37,468,15,697,4,846,-3,1090,-12.5,1450,1.8,
                            1750,-11,2120,2.8,2430,-13,2770,1.5,3080,-8,
                            3280,3,3510,17,3725,35);
        dc.PushOpacity(visible);
        dc.PushTransform(new TranslateTransform(travel,y));
        dc.PushTransform(new RotateTransform(roll));
        dc.PushTransform(new ScaleTransform(1.14,1.14));
        Mitten427(press,contact,near);
        dc.Pop();dc.Pop();dc.Pop();dc.Pop();
    }

    // Darling_Standby and Darling_Trick_TwoHand: floating cuff, cool
    // violet planes, short seams over the joints, soft white back of hand.
    void Mitten427(double pressure,double contact,double near){
        #if PET_AUDIT
        PlayerHands427++;
#endif
        const int seam=0x2e202f,ivory=0xfff6fb,shade=0xb2a2b5,fold=0x88778b;
        double bend=2.15*(1-pressure)+1.7*(1-near);
        if(contact>0){
            dc.PushOpacity(.19*contact);
            Paint(0x78273f,-1,0,P(2,1),g=>{
                Q(g,P(0,7),P(10,9));Q(g,P(16,9),P(22,14.6));
                Q(g,P(25,17),P(33,9));To(g,P(34,0));});
            dc.Pop();
        }
        // Wrist opening, front lip and back panel.
        Shape(shade,seam,1.12,"M28,-11 Q33,-13 37,-11.8 L46,-13.2 Q50,-7 47,3.6 L32,4 Q29,4 28,1Z");
        Shape(ivory,-1,0,"M32,-10.7 L45,-12.4 Q47,-10 46,-7 L37,-5.5 L38,-8 L32,-5Z");
        Shape(fold,seam,.92,"M46,-13.2 C50,-13.4 50,3.4 47,3.6 C44.6,3.5 43.6,-12.8 46,-13.2Z");
        Arc(0xdbcbd8,.76,P(46.7,-11.6),P(48.5,-6),P(47.1,1.9));
        // Thumb is a separate short, curved digit on the near side.
        double thumb=1.25*pressure-.66*bend;
        // A single contour avoids black doubled seams between adjacent
        // fingers. Each tip flexes from its own proximal joint.
        Paint(ivory,seam,1.17,P(35,-10.8),g=>{
            C(g,P(31,-13.3),P(25,-15.5),P(20,-15.1));
            Q(g,P(14,-14.9),P(8,-12+bend*.5));
            C(g,P(6,-11+bend*.5),P(5.8,-9+bend*.6),P(6.8,-8+bend*.66));
            C(g,P(2.2,-7.2+bend*.7),P(-.3,-5+bend*.82),P(2.1,-2.6+bend*.84));
            C(g,P(-1.5,-.8+bend),P(-.15,3.05+bend),P(3.68,2.1+bend));
            C(g,P(2,5+bend),P(4.6,7.2+bend),P(8.1,6.05+bend));
            Q(g,P(14,4.7+bend*.52),P(20,4.2));
            C(g,P(25,5.1),P(31,3.3),P(34,1.6));});
        Paint(shade,-1,0,P(3.3,1.2+bend),g=>{
            Q(g,P(12,.5+bend),P(17,-2.3));To(g,P(15,.6));To(g,P(22,-.74));
            Q(g,P(28,-.5),P(32,-6.6));To(g,P(34,1.22));
            Q(g,P(25,4.7),P(20,3.5));Q(g,P(14,3.9+bend*.5),P(8,5.46+bend));
            Q(g,P(3.2,6.5+bend),P(4,2+bend));});
        Arc(seam,.85,P(6.8,-8+bend*.66),P(11,-9.7+bend*.4),P(16,-10));
        Arc(seam,.89,P(2,-2.48+bend*.84),P(7.6,-5+bend*.72),P(15.2,-5.95));
        Arc(seam,.8,P(3.7,2+bend),P(8.8,.1+bend*.84),P(15,-.82));
        // The thumb rolls out of the palm, hiding the lower boundary of
        // the metacarpal rather than forming a floating fifth fingertip.
        Paint(shade,-1,0,P(33.9,-.1),g=>{
            Q(g,P(27.5,1.1),P(22.1,.4));
            C(g,P(21,4.2),P(15.6+thumb,5.7),P(14.2+thumb,9.6));
            C(g,P(13.1+thumb,13.2),P(17.2+thumb,13.7),P(21+thumb,11.4));
            Q(g,P(30,8.8),P(33.9,1.6));});
        Paint(-1,seam,1.1,P(19.9,3.9),g=>{
            Q(g,P(15.6+thumb,5.7),P(14.2+thumb,9.6));
            C(g,P(13.1+thumb,13.2),P(17.2+thumb,13.7),P(21+thumb,11.4));
            Q(g,P(30,8.8),P(33.9,1.6));});
        Paint(ivory,-1,0,P(15.5+thumb,10.2),g=>{
            C(g,P(16+thumb,7),P(21.5,5.7),P(23.6,2.2));
            Q(g,P(23,6.1),P(28,4.8));
            Q(g,P(23,9),P(19.7+thumb,9));Q(g,P(16.3+thumb,11.3),P(15.5+thumb,10.2));});
        Arc(fold,.87,P(18,-9),P(18,-7.7),P(18.9,-7.05));
        Arc(fold,.78,P(19.6,-4.7),P(19.5,-3.5),P(20.5,-3.1));
        Arc(0x675468,.9,P(33,-9.1),P(36,-6.4),P(35,-2.1));
        Arc(0x675468,.8,P(35,-9.5),P(37.2,-8.6),P(37.6,-6.2));
    }
}
