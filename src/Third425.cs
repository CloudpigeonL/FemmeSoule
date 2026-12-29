using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal sealed partial class Ink {
    bool Pour425 {get{return m.Action=="wild" && m.Elapsed>=45 && m.Elapsed<3660;}}
    void Third425(BitmapSource idle){
        double t=m.Elapsed;
        double enter=Cue(t,45,202);
        string old=sheet;double previous=follow;
        sheet="wild3";follow=0;
        if(enter<1)rearArms419=()=>Left425(t,enter);
        if(t<666)rearArms419+=()=>Right425(t);
        if(t>=3300)rearArms419=()=>{Flourish425(t,1);Flourish425(t,-1);};
        Suit411(idle);Skirt(0);Sash();
        // Split at the elbow when the chin passes in front of the shoulders.
        // During the pour the whole pouring arm stays above the hair.
        if(t>=2150 && t<3300){Flourish425(t,1,true);Flourish425(t,-1,true);}
        double depth=DrinkC2.HeadScale(m.C2Time);
        // Project the face, horns, bangs and eyes together about the neckline.
        if(depth>1)dc.PushTransform(new ScaleTransform(depth,depth,0,-14));
        Head424();
        if(depth>1)dc.Pop();
        // The entire limb moves over the near lock together. Only change
        // depth while the wrist is clear of the edge of the costume.
        if(t>=2150 && t<3300){
            Flourish425(t,1);Flourish425(t,-1);
        }else if(t>=666 && t<2150)Right425(t);
        if(enter>=1 && t<2150)Left425(t,enter);
        sheet=old;follow=previous;
    }
    void Cover425(double t,int side,ref Point elbow,ref Point grip){
        double cover=Cue(t,1800,1916);
        if(cover<=0)return;
        double bank=Math.Max(-16,Math.Min(7,rock*.8));
        var tilt=new RotateTransform(bank,0,-28);
        elbow=Mix(elbow,tilt.Transform(P(side*19.5,-7)),cover);
        grip=Mix(grip,tilt.Transform(P(side*9.5,-29+Track(t,1916,0,2020,-.35,2170,-1.3,2278,1.4))),cover);
    }
    void Flourish425(double t,int side,bool upperPass=false){
        // Move from covered lips through the two fists to the asymmetric C2 signs.
        Point elbow=new Point(),grip=new Point();
        Cover425(t,side,ref elbow,ref grip);
        double open=Cue(t,2150,2230);
        double v=Window(t,2610,2720,2960,3150);
        double x=Track(t,2150,9.5,2230,48,2290,67,2340,68,2450,35,2580,33,2740,58,2860,61,2980,59,3180,49,3300,43,3500,10,3660,4);
        double y=Track(t,2150,-29,2230,-24,2290,-44,2340,-47,2450,-22,2580,-24,2740,-49,2860,-51,2980,-48,3180,-15,3300,10,3500,4,3660,2);
        double ex=Track(t,2150,19.5,2290,44,2330,45,2450,31,2580,30,2760,40,2970,41,3180,35,3300,34,3500,23,3660,19);
        double ey=Track(t,2150,-7,2290,-24,2350,-23,2450,-5,2580,-7,2760,-16,2970,-15,3180,1,3300,2,3500,0,3660,0);
        double turn=Track(t,2150,-18,2290,57,2340,50,2450,18,2580,12,2770,32,2950,27,3180,80,3300,136,3500,160);
        elbow=Mix(elbow,P(side*ex,ey),open);
        grip=Mix(grip,P(side*x,y+side*3.1*v),open);
        double towards=DrinkC2.Reach(m.C2Time);
        double hinge=DrinkC2.Fold(m.C2Time);
        double drop=13*(1-hinge);
        double closeUp=DrinkC2.GloveNear(m.C2Time,side);
        elbow=Mix(elbow,P(side*(43+5*closeUp),-11),towards);
        grip=Mix(grip,P(side*51,-24+side*1.4),towards);
        elbow.Y+=drop;grip.Y+=drop*.35;
        // A bent elbow supports each near cuff. The palms separate around
        // the cheeks rather than covering the eyes when the fingers unfold.
        grip=Mix(grip,P(side*62,-17+side*3+3*Cue(m.C2Time,4300,4500)),closeUp);
        turn=Mix(turn,43,towards);
        double turnBack=Cue(m.C2Time,4300,4550);
        turn=Mix(turn,side<0?35+6*turnBack:47-7*turnBack,closeUp);
        // Keep the inner thumbs beside the cheeks even before the wrists
        // have finished moving out from the raised fists.
        grip.X+=side*(8.5-3*closeUp)*v;
        grip.Y+=v*(4.7-2.4*closeUp);
        double roll=Mix(side*turn+8*v,side<0?-2+7*turnBack:4-6*turnBack,v);
        Point shoulder=P(side*21.5,-13*hinge);
        if(t>=3300 || upperPass)UpperSleeve(shoulder,elbow);
        if(upperPass)return;
        LowerSleeve(shoulder,elbow,grip);
        if(towards>0)CuffC2(grip,elbow,towards,closeUp);
        double fan=Window(t,2180,2290,2350,2450)+.42*Window(t,2970,3140,3180,3300);
        double reach=1-Window(t,2350,2450,2580,2720)-Cue(t,3150,3340);
        Fingers425(grip,side,roll,fan,reach,v);
    }
    void CuffC2(Point grip,Point elbow,double reach,double near){
        // The cuff turns towards the viewer, exposing its opening and stitches.
        Vector d=grip-elbow;d.Normalize();
        dc.PushTransform(new TranslateTransform(grip.X-5*d.X,grip.Y-5*d.Y));
        dc.PushTransform(new RotateTransform(Math.Atan2(d.Y,d.X)*180/Math.PI));
        double a=3+10*reach+6.4*near,b=11.4+3*reach+6.5*near;
        dc.DrawEllipse(ColorOf(0x352a36),Edge(Black,1.05),P(0,0),a,b);
        dc.DrawEllipse(ColorOf(0x1d1720),Edge(0xaa92a6,.78),P(0,0),a-2,b-2);
        for(int i=0;i<22;i++){
            double phi=2*Math.PI*i/22;
            Line(0xc7aabe,.6,P((a-3)*Math.Cos(phi),(b-3)*Math.Sin(phi)),P((a-1)*Math.Cos(phi),(b-1)*Math.Sin(phi)));
        }
        dc.Pop();dc.Pop();
    }
    void Left425(double t,double enter){
        Point elbow=P(Track(t,45,-22,228,-34,369,-35,562,-39,669,-42,786,-54,929,-60,1130,-58,1300,-56,1420,-59,1620,-55,1760,-46,1916,-19),
                      Track(t,45,0,212,4,340,0,550,5,655,2,799,-27,946,-60,1100,-62,1292,-61,1410,-55,1610,-53,1710,-47,1830,-14,1916,-6));
        Point grip=P(Track(t,0,-38,210,-39,330,-35,558,-54,671,-54,795,-45,914,-47,1100,-44,1292,-43,1390,-56,1530,-53,1655,-51,1780,-40,1916,-10),
                     Track(t,0,4,201,-4,320,-19,554,1,662,-14,817,-76,930,-103,1130,-104,1292,-99,1390,-93,1520,-90,1630,-91,1710,-84,1850,-35,1916,-32));
        grip=Mix(P(-4,4),grip,enter);
        Cover425(t,-1,ref elbow,ref grip);
        double angle=Track(t,0,-6,320,2,552,-12,670,4,797,25,870,56,960,104,1110,130,1292,141);
        HighPour426(t,elbow,grip,angle);
    }
    void Right425(double t){
        if(t<430)return;
        double enter=Cue(t,430,666);
        Point grip=P(Track(t,430,6,666,44,863,49,1154,51,1460,49,1660,48,1795,37,1916,10),
                     Track(t,430,3,666,15,885,10,1120,8,1520,12,1675,11,1790,-6,1916,-32));
        Point elbow=P(Track(t,430,22,666,34,1130,37,1630,36,1770,40,1916,19),
                      Track(t,430,2,666,4,1220,-2,1630,1,1790,5,1916,-6));
        double balance=Window(t,775,995,1590,1850);
        elbow=Mix(elbow,P(37,2),balance);
        grip=Mix(grip,P(52,16),balance);
        Cover425(t,1,ref elbow,ref grip);
        Sleeve(P(21.5,-13),elbow,grip);
        Fingers425(grip,1,Track(t,430,176,666,140,932,107,1530,105,1640,108,1770,61,1916,-18),enter*(1-Cue(t,1660,1880))*.7,enter);
    }
    void Fingers425(Point grip,int side,double degrees,double spread,double reach,double pose=0){
        dc.PushTransform(new TranslateTransform(grip.X,grip.Y));
        dc.PushTransform(new RotateTransform(degrees));
        double front=DrinkC2.Reach(m.C2Time);
        double near=DrinkC2.GloveNear(m.C2Time,side);
        double magnify=1+.44*near;
        dc.PushTransform(new ScaleTransform(-side*(1+.37*pose+.19*front)*magnify,(1+.33*pose+.16*front)*magnify));
        // Thumb on the inside. Stroke all the silhouettes before filling
        // the palm so the knuckles meet without gaps or onion-skin copies.
        Point[] tips=new Point[5];
        var fingers=pose>0?new FingerC2[5]:null;
        double[] dx={-7.2,-3.7,1.2,6.4,6},dy={5.4,.5,-.9,.8,3.5};
        double t=m.Elapsed,close=side<0?Window(t,1410,1560,1690,1845):0;
        double flick=Window(m.C2Time,2150,2220,2400,2860);
        close*=1-flick;
        double[] bend={3,5.2,6.1,5.7,4}, height={-6.8,-10.4,-14.2,-17,-7.5};
        double cover=Window(t,1760,1905,2150,2250);
        double[] round={3,.65,0,.65,0};
        for(int j=0;j<5;j++){
            Point root=P(j==4?4:-5.4+j*3.55,j==4?1:-2);
            Point tip=P(root.X+spread*dx[j]+(j==4?3:1),
                root.Y-(j==4?4.5:5.6)-reach*(j==4?2:6.3)+dy[j]*spread);
            tip.Y+=round[j]*cover;
            double fold=close==0?0:Window(t,1410+12*j,1510+12*j,1680+9*j,1800+9*j);
            tips[j]=Mix(tip,P(root.X+bend[j],height[j]),fold*(1-flick));
            if(pose>0){
                FingerC2 f=PlaceC2(side,j,root,tips[j],pose);
                fingers[j]=f;tips[j]=f.c;
                Arc(Black,6.1,f.a,f.b,f.c);
                continue;
            }
            tip=tips[j];
            if(close>0 && j<4)Arc(Black,6.1,root,P(root.X-2*close,tip.Y-4*close),tip);
            else Line(Black,6.1,root,tip);
        }
        dc.DrawEllipse(ColorOf(0xb3a8c2),Edge(Black,1.04),P(0,.1),7.8,7.1);
        for(int j=0;j<5;j++){
            Point root=P(j==4?4:-5.4+j*3.55,j==4?1:-2);
            if(pose>0){
                FingerC2 f=fingers[j];
                Arc(0xd1cadc,4.2,f.a,f.b,f.c);
            }
            else if(close>0 && j<4)Arc(0xd1cadc,4.2,root,P(root.X-2*close,tips[j].Y-4*close),tips[j]);
            else Line(0xd1cadc,4.2,root,tips[j]);
            if(j>0&&j<4 && pose<.08){
                Point seam=Mix(tips[j],tips[j-1],.5);
                Arc(0x655268,.75,seam,P(root.X-1.7,seam.Y+1),P(root.X-1.7,-3-2*j*close));
            }
        }
        Dot(0xd1cadc,P(-.4,.4),6.8,4.4);
        if(pose>0)FinishC2(side,fingers,pose);
        if(cover<1){
            dc.PushOpacity((1-cover)*(1-pose));
            Arc(0x91849d,.73,P(4,-2),P(1,-1),P(1,2));
            dc.Pop();
        }
        dc.Pop();dc.Pop();dc.Pop();
    }
}
