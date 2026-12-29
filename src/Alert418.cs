using System.Windows;
using System.Windows.Media;

internal sealed partial class Ink {
    bool Wide418 {get{return sheet=="idle2"||sheet=="idle3"||sheet=="drag7";}}

    void Alert418(){
        if(sheet=="idle2")Lip430(0,false);
        // Keep the lip in place while the alert eyes open below the hair.
        dc.DrawRectangle(ColorOf(complexion),null,new Rect(96,92,116,27));
        // The 1280 x 720 reference has its eye axis at (640,232). Carry both
        // eyes through a single transform so gaze and separation stay fixed.
        dc.PushTransform(new MatrixTransform(.552,0,0,.508,153.4,102.9));
        for(int s=-1;s<=1;s+=2){
            dc.PushTransform(new ScaleTransform(s,1));
            AlertEye418(s>0);
            dc.Pop();
        }
        dc.Pop();
        Dot(0xffe6e7,P(153.9,119.55),.96,1.13);
        if(sheet=="idle2")return;
        // The round intake of breath and the dangling gasp are different
        // expressions. Neither one moves the shared nose or the eye axis.
        dc.DrawRectangle(ColorOf(complexion),null,new Rect(138,124,31,13));
        if(sheet=="idle3"){
            dc.DrawEllipse(ColorOf(0xd47783),Edge(0x492130,1.22),P(153.55,131.5),4.45,4.93);
            Dot(0xf1959e,P(153.55,133.3),3.15,2.21);
        }else{
            Dot(0x1d1018,P(153.55,131),4.17,7.12);
        }
    }

    // Coordinates relative to the bridge of the nose in the supplied GIF.
    // The light grey sclera ends in a short lower arc. Keep the iris whole
    // and let the lashes, not a straight clipping edge, define the aperture.
    void AlertEye418(bool red){Rim418();Classic418(red);}
    const string EyeWhite418="M18,-19 C27,-37 51,-38 70,-23 C82,-13 84,10 72,23 C59,34 40,35 28,27 Q12,16 18,-19Z";
    void Rim418(){
        const int ink=0x160e16;
        Shape(0xc2b6b7,-1,0,EyeWhite418);
        Shape(-1,ink,2.15,"M31,27 C40,33 57,33 66,28");
        Shape(ink,-1,0,"M18,-20 C22,-40 47,-42 66,-28 C73,-23 76,-17 82,-18 L80,-14 Q83,-10 84,-6 L94,-7 C89,6 86,20 74,25 L68,25 C80,21 82,-7 67,-20 C52,-35 26,-38 21,-19Z");
        Shape(-1,0x482331,1.9,"M28,-40 Q37,-42 49,-40");
    }
    const string IrisPath418="M0,-25 C13,-25 19,-12 19,2 C19,18 12,25 0,25 C-14,25 -19,16 -19,2 C-19,-12 -13,-25 0,-25Z";
    void Classic418(bool red,double relaxed=0){
        dc.PushTransform(new TranslateTransform(42.4,.2));
        
        Shape(red?0xf46185:0x252226,0x100d12,3.25,IrisPath418);
        if(!red){
            Line(0xf1ebed,3.45,P(0,-15),P(0,15));
            Line(0xf1ebed,3.45,P(-10,0),P(10,0));
            foreach(int sign in new[]{-1,1}){
                Dot(0xf1ebed,P(0,15*sign),2.05,2.24);
                Dot(0xf1ebed,P(10*sign,0),2.05,2.04);
            }
        }else{
            if(relaxed>0)dc.PushTransform(new MatrixTransform(1,0,0,1-.44*relaxed,-3.4*relaxed,.35*relaxed));
            Shape(0xf7f5f6,0x21151b,1.1,"M-10,-18 Q-9,-23 0,-23 Q7,-23 10,-16 C10,-7 -11,-7 -10,-18Z");
            Shape(0xffd8e1,-1,0,"M-13,18 C-10,10 10,10 13,18 Q8,23 0,23 Q-9,23 -13,18Z");
            if(relaxed>0)dc.Pop();
            Dot(0x331923,P(0,1.4),2.62,5.05);
            Dot(0xffeef0,P(0,-.2),1.56,3.11);
            Dot(0xfff5f5,P(10,10.7),1.42,1.64);
        }
        dc.Pop();
    }
}


