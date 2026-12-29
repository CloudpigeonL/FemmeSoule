using System;
using System.Windows;
using System.Windows.Media;

internal sealed partial class Ink
{
    public void Locks(string key)
    {
        double drift=0;
        bool pulling=(key.StartsWith("drag")&&key!="drag8"&&key!="drag9")||
                     (key=="winning7"&&(m.Action=="left"||m.Action=="right"));
        // Follow the pelvis continuously through zero, including the
        // centre drawing at a reversal. Static exports have no motion.
        if(pulling){
            double push=p.Push;
            if(m.Time==0&&key!="drag7")push=key[4]<'4'?9:-9;
            drift=(key=="winning7"?16:23)*Limit(-1,1,push/9);
        }
        if(key=="wild2")drift=10;
        if(key=="wild3"||key=="wild4"||key=="wild5"||key=="wild6")drift=16;
        for(int side=-1;side<=1;side+=2){
            double wave=1.8*Math.Sin(2.46*m.Time-.8+side*.8)+m.Trail*.74;
            double bend=side*wave-.62*m.Flare;
            double width=pulling?1-(key=="winning7"?.17:.46)*Limit(0,1,-side*drift/23):1;
            if(m.Action=="hops"){
                width*=Beat(1,1.045,1.022,.94,.978,1.048,1.059);
                bend+=Beat(0,3.3,2.6,-4.2,-1.8,3.4,4.5);
            }
            if(Dazed){
                width*=Bob(1,1.04,1.018,.983,.954);
                bend+=Bob(0,3.1,-.82,-1.8,-2.1);
                drift=Across(-1.3,-1.8,-2.4,-1.2);
            }
            var lockPose=new MatrixTransform(side*width*.942,0,bend/58.0*side,.558,10*bend/58.0*side+drift,-3.8);
            dc.PushTransform(lockPose);
            // The roots cross behind the body. Only ink the outside, so a
            // turning lock never shows a vertical seam through its neighbour.
            const string contour="M-16,-8 Q48,-31 54,-12 C60,-5 54,7 63,10 Q68,12 71,8 Q71,17 61,17 C68,24 63,33 58,34 Q60,30 56,24 Q56,40 39,37 C36,37 31,34 30,31 Q13,34 -16,23";
            // The windward lock folds behind the hip. Roll its point
            // inward instead of leaving a tiny spike above the moving skirt.
            string outer=width<.96?contour.Replace("Q68,12 71,8 Q71,17 61,17","Q66,12 65,14 Q64,16 61,17"):contour;
            Shape(0xffdae2,-1,0,outer+"Z");
            Shape(-1,Black,1.18,outer);
            Shape(0xf4afc0,-1,0,"M10,-6 Q17,-3 21,0 Q23,8 31,10 Q27,10 26,9 Q36,18 43,14 Q41,20 48,23 Q43,24 40,22 C43,29 23,31 14,24Z");
            Shape(0xf9c1ce,-1,0,"M28,16 Q35,24 45,25 Q44,23 45,21 Q50,28 53,26 Q49,35 39,34 L26,23Z");
            Shape(-1,Black,1.07,"M56,24 Q54,21 55,20 M60,17 Q57,16 55,14 M39,37 Q44,35 44,31");
            dc.Pop();
        }
    }
}
