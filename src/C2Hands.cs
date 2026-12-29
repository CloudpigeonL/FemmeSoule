using System;
using System.Windows;
using System.Windows.Media;

internal sealed partial class Ink {
    // Artbook Drink_C2 100..103. Coordinates in each palm's local space,
    // +X towards the face. Finger order is little, ring, middle, index, thumb.
    // On screen left the middle and ring curl; on screen right ring and little.
    struct FingerC2 {
        internal Point a,b,c;
        internal FingerC2(double x,double y,double bx,double by,double tx,double ty){
            a=P(x,y);b=P(bx,by);c=P(tx,ty);
        }
        internal Point At(double t){return Mix(Mix(a,b,t),Mix(b,c,t),t);}
    }
    static readonly FingerC2[][] C2Signs={
        new[]{
            new FingerC2(-4,4,-9,10,-16,7),
            new FingerC2(-4.9,1.5,-3.3,.4,.1,4.2),
            new FingerC2(-4.8,-2,-2.9,-3.1,2,1.7),
            new FingerC2(-2,-4,-5.5,-13,-10.5,-17.1),
            new FingerC2(4,-1,5.5,-8.2,10.7,-7.4)
        },
        new[]{
            new FingerC2(-2.7,5.1,-.6,5.4,1.8,4.1),
            new FingerC2(-3.7,1.9,-1.4,2.6,3.1,.1),
            new FingerC2(-4,-1,-11,.7,-16.8,-.8),
            new FingerC2(-1.5,-4,-7,-10,-13.4,-14.7),
            new FingerC2(4,-3,2.1,-10.6,6.4,-15.4)
        }
    };
    static bool CurledC2(int side,int j){
        return side<0?(j==1||j==2):(j==0||j==1);
    }
    static FingerC2 PlaceC2(int side,int j,Point root,Point tip,double pose){
        FingerC2 f=C2Signs[side<0?0:1][j];
        double u=CurledC2(side,j)?1-(1-pose)*(1-pose):pose;
        Point pivot=Mix(root,tip,.5);
        f.a=Mix(root,f.a,u);f.b=Mix(pivot,f.b,u);f.c=Mix(tip,f.c,u);
        // Sweep the outside fingers around the edge instead of through the fist.
        double arc=4*u*(1-u);
        if(j==(side<0?0:2)){
            f.c.X-=6*arc;f.b.X-=2.8*arc;
        }
        if(j==4){f.c.X+=arc*2;f.b.X+=arc;}
        return f;
    }
    void FinishC2(int side,FingerC2[] fingers,double pose){
        double fold=Cue(pose,.26,.78);
        if(fold<=0)return;
        dc.PushOpacity(fold);
        // The folded fingers overlap the palm, with the upper knuckle drawn last.
        for(int j=0;j<5;j++){
            FingerC2 f=fingers[j];
            if(CurledC2(side,j)){
                int mark=side<0?0x443744:0xb84f6d;
                Point mid=f.At(.65);
                Arc(Black,5.75,f.a,f.b,f.c);
                Arc(0xc5b9d1,4.4,f.a,f.b,f.c);
                Arc(0xd1cadc,3.3,f.a,f.b,f.c);
                // Join the base of each curled digit to the palm.
                Point baseOfFold=Mix(f.a,P(0,-1),.42);
                Line(0xd1cadc,3.5,baseOfFold,f.a);
                Arc(0xffeced,.78,mid+new Vector(-.4,1),Mix(mid,f.c,.55)+new Vector(0,1.4),f.c+new Vector(.6,1));
                Point tag=side<0?f.c:Mix(f.c,f.a,.1);
                Blob(mark,tag+new Vector(.8,.95),tag+new Vector(-.9,-.2),tag+new Vector(1,-.85));
            }else{
                Point hi=f.At(.62);
                Vector d=f.c-hi;
                if(d.Length>.05){
                    d.Normalize();
                    Vector n=new Vector(-d.Y,d.X)*(j==4?-1.12:1.12);
                    Arc(0xffedee,.85,hi+n*.7,Mix(hi,f.c,.65)+n*1.4,f.c+n*.84);
                }
            }
        }
        dc.Pop();
    }
}
