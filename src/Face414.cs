using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal sealed partial class Ink {
    // Head-space coordinates. The jaw rests on the collar at (153,148).
    // Roll is about that point. The central lock, lids and mouth can travel
    // further than the lower cheeks, including on the two upward diagonals.
    bool model;
    double yaw414,pitch414;
    const int rim414=0x24141e;
    const string jaw414 = "M-63,99 C-62,123 -55,135 -36,140 C-25,143 -10,148 0,148 C10,148 25,143 36,140 C55,135 62,123 63,99";
    bool registered;
    void StartHead(double x,double y,double sx,double sy){
        LocateCrown();
        double a=Math.Atan2(crown.M12,crown.M11)*180/Math.PI;
        var pose=Matrix.Identity;
        pose.Translate(-153,-148);
        pose.Scale(.641*1.078,.726);
        pose.Rotate(a);
        pose.Scale(1/sx,1/sy);
        pose.Translate(x,y);
        dc.PushTransform(new MatrixTransform(pose));
        registered=model=true;
        StartHead(); Frame414();
        if(sheet=="idle7")drop=14;
        if(sheet=="winning2"||sheet=="winning3"||sheet=="drag9"||sheet=="winning7")lift429=6;
        if(sheet=="idle6"||sheet=="idle7")lift429=sheet=="idle7"?4.9:2;
    }
    void PourExpression(){
        // The high pour foreshortens the fringe. Keep the eyes clear of
        // the falling glass, with no baked stream or second mouth below it.
        lift429=22;
        Shape(SkinTone(),-1,0,"M99,90 Q102,43 153,42 Q204,43 207,90 L197,121 179,130 127,130 109,121Z");
        if(sheet=="wild5"||sheet=="wild6")for(int s=-1;s<=1;s+=2)Eye420(s,153.4,78,1,0,Iris420.Classic);
        for(int side=-1;side<=1;side+=2){
            dc.PushTransform(new MatrixTransform(side,0,0,1,153,0));
            dc.PushOpacity(.47);dc.DrawEllipse(bloom,null,P(32,100),15,7);dc.Pop();
            for(int k=0;k<4;k++)Line(0xd17081,.88,P(28+k*3,98),P(27+k*3,102));
            if(sheet=="wild3"||sheet=="wild4"){
                Shape(0x1c0e16,-1,0,"M9,81 Q26,74 49,71 L45,74 51,75 18,82 Q34,86 50,94 L43,93 Q24,87 9,85Z");
                Shape(-1,0x743544,1.3,"M18,70 Q32,65 39,69");
            }
            dc.Pop();
        }
        if(sheet=="wild6"){
            Shape(0x431e29,-1,0,"M134,109 Q153,101 172,109 Q153,104 134,111Z");
            Arc(0xb9606d,1.12,P(130,106),P(128,110),P(130,114));
            Arc(0xb9606d,1.12,P(176,106),P(178,110),P(176,114));
        }else{
            Shape(0x1d1018,0x190c14,1.4,"M131,96 Q153,93 175,96 C174,117 166,140 153,140 C140,140 132,117 131,96Z");
        }
    }
    void Frame414(){
        dc.PushTransform(new TranslateTransform(153,0));
        Shape(0xcd7d92,-1,0,"M-79,91 C-79,-12 79,-12 79,91 L66,124 Q0,141 -66,124Z");
        dc.Pop();
        BeginHead429();
        dc.PushTransform(new TranslateTransform(153,0));
        Shape(SkinTone(),-1,0,jaw414+" C62,63 45,33 0,33 C-45,33 -62,63 -63,99Z");
        Shape(0xd88493,-1,0,"M-50,131 Q-19,146 0,146 Q19,146 50,131 Q32,141 4,147.6 H-4 Q-32,141 -50,131Z");
        Shape(-1,rim414,1.66,jaw414);
        dc.Pop();
    }
    // Lower locks turn under the cheeks and back out over the rear hair.
    void Curl414(int side,double turn,double pitch){
        double h=turn*side;
        dc.PushTransform(new ScaleTransform(side,1));
        dc.PushTransform(new TranslateTransform(h*5,pitch*1.5));
        const string wing="M67,101 C75,114 63,124 77,140 Q69,139 64,133 Q62,146 45,151 Q51,144 49,140 Q38,145 27,136 Q39,135 44,124";
        Shape(0xce7b91,-1,0,wing+" L58,99Z");
        Shape(0xad516b,-1,0,"M50,108 Q72,114 66,130 L73,137 Q65,134 61,126 Q58,142 48,148 Q54,141 51,132 Q41,141 31,137 Q51,129 50,108Z");
        Shape(0xffdce4,-1,0,"M29,136 Q44,138 51,131 Q51,142 46,149 Q51,140 48,139 Q39,144 29,136Z");
        Shape(-1,rim414,1.58,wing);
        dc.Pop();
        dc.PushTransform(new TranslateTransform(h*6,pitch*4));
        // One continuous contour from the crown through the temple to the
        // cheek. A shallow forward sweep hides the cel's old side lock.
        const string tress="M74,85 C79,108 66,128 35,126 C44,122 49,117 51,108 C56,77 46,50 25,35";
        Shape(0xcd7c91,-1,0,tress+" C43,25 71,47 74,85Z");
        Shape(0xb8617b,-1,0,"M70,86 C70,106 60,120 42,124 C54,117 58,102 55,81 C54,70 49,57 46,52 C60,63 65,86 61,105 Q69,98 70,86Z");
        Shape(0xffdce4,-1,0,"M39,125 Q66,122 73,100 Q69,125 39,125Z");
        Shape(-1,rim414,1.64,"M74,85 C79,108 66,128 35,126 C44,122 49,117 51,108");
        Shape(0xe394a6,-1,0,"M56,63 Q64,70 65,83 Q62,74 56,70Z");
        dc.Pop();dc.Pop();
    }
    void Finish414(){
        if(Crazy419)AfterGlass419();
        else if(registered){Eyes417();Mouth430();}
        if(registered&&(sheet=="tipsy8"||sheet=="tipsy9")){
            // Replace the baked, hard-edged flush on the bridge of the nose.
            dc.PushOpacity(sheet=="tipsy9"?.38:.19);
            dc.DrawEllipse(bloom,null,P(153,116),36,8);dc.Pop();
        }
        if(!LiveFace424&&!Toast419&&!Crazy419)WarmCheeks();
        if(sheet=="offer4"){
            double high=sheet=="wild8"?97:sheet=="wild9"?104:107;
            for(int side=-1;side<=1;side+=2){
                dc.PushOpacity(.68);
                dc.DrawEllipse(bloom,null,P(153+side*36,high),18,9);
                dc.Pop();
            }
        }
        if(sheet=="idle6"||sheet=="idle7"){
            Close417(sheet=="idle6"?112:119,-.25,1.3,0,103,124);
            dc.PushTransform(new TranslateTransform(153,sheet=="idle6"?129:134));
            Shape(-1,0x542534,1.38,"M-10,-2 Q-6,1 -2,0 M2,0 Q6,1 10,-2");
            dc.Pop();
        }
        dc.PushTransform(new TranslateTransform(153,0));
        if(!LiveFace424&&!Dazed&&!Toast419&&!Crazy419&&m.Action!="hops"){
            for(int side=-1;side<=1;side+=2){
                double x=side*33+yaw414*6,y=121+pitch414*5.2;
                dc.PushOpacity(.32);
                dc.DrawEllipse(bloom,null,P(x,y),13,5.85);
                for(int j=-1;j<=1;j++)Line(0xc35e74,.87,P(x+3*j+1,y-1.9),P(x+3*j-.94,y+1.84));
                dc.Pop();
            }
        }
        dc.Pop();
        BeginHair429();
        dc.PushTransform(new TranslateTransform(153,0));
        Curl414(-1,yaw414,pitch414);
        Curl414(1,yaw414,pitch414);
        dc.Pop();
    }
    void Rest414(BitmapSource image,Rect area){
        model=true;
        StartHead();Frame414();
        if(Dazed || m.Action=="hops" || acting)return;
        RestInk430(sheet);
    }
    void Gaze415(string key,BitmapSource idle){
        int d=key[4]-'1';
        bool following=m.Action==null||m.PatLead525;
        yaw414=m.Turning?m.AimX:d%3-1;pitch414=m.Turning?m.AimY:d/3-1;
        // Foreshorten diagonal turns. The chin is the pivot. Do not add
        // vertical translation to the jaw to simulate looking up.
        if(following){
            double x=yaw414,y=pitch414;
            yaw414=x*(.89-.10*Math.Abs(y));
            pitch414=y*((y<0?.84:.68)-.065*Math.Abs(x));
        }
        Suit411(idle);
        double tilt=following?-yaw414*(1.54-2.36*pitch414):
            -yaw414*(pitch414<0?3.2:pitch414>0?-1.8:1.35);
        dc.PushTransform(new MatrixTransform(.641,0,0,.726,-153*.641,-134-2*.726));
        dc.PushTransform(new RotateTransform(tilt,153,148));
        HopEars(pitch414*1.3);
        model=true;
        StartHead();Frame414();
        dc.PushTransform(new TranslateTransform(yaw414*6,pitch414*5.2));
        drift429=(following?-.54:-1.85)*yaw414;
        if(following)lift429=-1.18*pitch414;
        if(SpecialRest52)IdleFace52(yaw414*6.35,pitch414*(m.RestShy>0?2.06:1.68));
        else {Lip430(0,false);FollowEye(-1);FollowEye(1);}
        dc.Pop();
        EndHead();dc.Pop();dc.Pop();
    }
}

