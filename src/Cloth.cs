using System;
using System.Windows;
using System.Windows.Media;

internal sealed partial class Ink
{
    // All skirt panels have a common centre seam. The turn of the waist is
    // transferred outwards, while the underskirt trails the top layer.
    public void Waist()
    {
        Shape(0x352d33,Black,1.0,"M-14,-2 Q-21,2 -22,13 L22,13 Q21,2 14,-2Z");
    }
    // In the crouch and both drag directions the source petticoat rises
    // into the ends of the hair. Complete those curls behind the new hem.
    public void Fringe(string key)
    {
        if((key.StartsWith("tipsy")&&key!="tipsy2"&&key!="tipsy3")||key=="wild1"){
            // The receding cuff disappears behind this lock before the
            // upper arm reaches the old petticoat.
            Shape(0xffdae2,-1,0,"M19,5 C28,-7 38,-6 43,-5 C48,-2 45,7 42,12 Q38,16 29,16 L20,11Z");
            Shape(0xf7becb,-1,0,"M19,5 C28,-7 38,-6 43,-5 C38,1 34,4 30,3 Q31,5 33,6 Q27,6 24,11 L19,8Z");
            Shape(Black,-1,0,"M18,5 C28,-8 38,-6 43,-5 C35,-5 31,-4 28,1 Q28,-1 29,-2 Q24,0 19,6Z M41,1 C45,7 40,13 35,14 Q43,9 41,1Z");
            return;
        }
        // Blend the source ends into curls behind the active hip. Keep the
        // hand and sleeve masks above these strokes.
        if(key=="winning2"||key=="winning3"||key=="offer4"){
            for(int side=-1;side<=1;side+=2){
                if(side<0&&(key=="winning2"))continue;
                dc.PushTransform(new ScaleTransform(side,1));
                Shape(0xffdae2,-1,0,"M28,4 Q32,-1 37,1 Q43,3 44,10 L41,13 Q36,8 27,9Z");
                Shape(0xf9c1ce,-1,0,"M28,4 Q31,1 34,2 Q33,3 33,4 Q35,3 37,4 Q31,5 30,8Z");
                Shape(Black,-1,0,"M37,1 C41,2 42,7 41,10 Q41,4 37,1Z");
                dc.Pop();
            }
        }
        bool back=key.StartsWith("idle")||key.StartsWith("eyes")||key=="winning7";
        if(!back&&!key.StartsWith("sip")&&(!key.StartsWith("drag")||key=="drag9"))return;
        // A raised cup can rotate the shoulders independently of the belt.
        // Keep the upper curls registered with that drawing.
        if(follow!=0){
            var pose=new Matrix(1.135,0,0,1.05,0,0);
            pose.RotateAt(follow,0,-12);pose.Scale(1/1.135,1/1.05);
            dc.PushTransform(new MatrixTransform(pose));
        }
        for(int side=-1;side<=1;side+=2){
            if(key.StartsWith("sip")&&side<0)continue;
            if((key=="drag1"||key=="drag2"||key=="drag3")&&side<0)continue;
            if((key=="drag4"||key=="drag5"||key=="drag6")&&side>0)continue;
            dc.PushTransform(new ScaleTransform(side,1));
            if(back||key.StartsWith("sip")){
                // Once both arms come forward, reveal the inner locks
                // between the airborne sleeves and the sides of the belt.
                if(arc==2||(armSide==side&&raise>.19)){
                    Shape(0xffdae2,-1,0,"M14.8,7 L15.9,-6 Q21,-7.6 27.7,-14 L29.3,-6 Q24,1 28.3,5 L23,9Z");
                    Shape(0xf8bdca,-1,0,"M16,1 L15.9,-6 Q21,-7.6 27.7,-14 L29.3,-6 Q25.8,-4 26.4,-.7 Q22.3,-1.5 22.2,-5 Q19.4,-.3 16,1Z");
                    Shape(-1,Black,.9,"M15,3.6 Q15.7,.7 15.8,-6 Q21,-7.6 27.7,-14");
                }
                if(key=="winning7"){
                    Shape(0xffdae2,-1,0,"M31,1 Q40,-7 46,-5 Q50,4 44,10 L32,12Z");
                    Shape(Black,-1,0,"M46,-4 C48,3 47,7 44,10 Q47,2 46,-4Z");
                }
                Shape(0xffdae2,-1,0,"M30,4 C33,2 33,-4 38,-3 Q43,-2 43,9 L34,15 Q29,11 30,4Z");
                Shape(Black,-1,0,"M38,-2 C39,5 36,8 31,9 Q37,6 38,-2Z");
                Shape(0xf9c1ce,-1,0,"M26,2 Q29,6 34,5 Q32,8 28,8 Q30,9 32,9 Q30,12 26,11Z");
            }else if(key=="drag3"||key=="drag6"){
                Shape(0xffdae2,-1,0,"M23,1 Q32,0 36,6 Q46,12 55,9 Q53,20 43,20 Q33,17 26,11Z");
                Shape(0xf8bac8,-1,0,"M23,1 Q32,0 36,6 L39,10 Q37,10 35,10 Q38,14 44,15 Q39,18 33,15 L26,10Z");
                if(key=="drag3")Shape(0xd88398,-1,0,"M21,-2 Q25,-1 29,-6 Q31,-3 33,2 Q28,-1 25,4 L21,2Z");
                Shape(-1,Black,.93,"M55.5,9 Q53,17.5 46,18.5 Q45,15.7 43.5,13.5 Q43,23 34,17");
            }else if(key=="drag8"){
                Shape(0xffdce2,-1,0,"M26,-9 C31,-5 29,-3 39,-5 L45,-4 L44,8 Q40,13 37,14 Q30,9 26,5Z");
                Shape(-1,Black,1.1,"M44,7 Q40,13 35,14 Q31,11 27,10");
                Shape(0xf7c0ca,-1,0,"M26,-10 Q31,-4 36,-4 Q33,-2 30,-3 Q30,-.4 32,.4 Q28,.5 26,-2Z");
            }else if(key=="drag7"){
                Shape(0xfdd9e0,-1,0,"M32,5 Q43,-4 48,0 Q47,8 49.5,11 Q47,16 39,16 L32,13Z");
                Shape(Black,-1,0,"M46,2 Q45,13 38,16 Q35,15 32,12 L38,14.7 Q43,12 46,2Z M47,6 Q48,13 47,14 Q49,12 47,6Z");
            }else{
                Shape(0xffdae2,-1,0,"M23,3 Q36,10 44,-.2 L51,4 Q52,15 45,18 L41,19 Q32,17 26,11Z");
                Shape(0xf8bac8,-1,0,"M23,3 Q29,7 36,5 Q34,8 31,8 Q34,11 38,11 Q30,14 26,11Z");
                Shape(-1,Black,1.02,"M51,11 Q49,17 41,19 Q39,15 34,14");
            }
            dc.Pop();
        }
        if(follow!=0)dc.Pop();
    }
    // The hem is sampled along its own arc. Each band stays sewn into
    // the waist, but the lining and the apron have separate free edges.
    Point Draped(double x,double y,double tilt,double tier)
    {
        Drape d=m.Cloth;
        double u=x/42,depth=Limit(0,1,(y-3)/(46-9.5*u*u));
        double dx,dy;
        d.Sample(u,out dx,out dy,Math.Max(0,tier));
        double lower=depth*(.34+.66*depth),curvature=depth*(.62+.38*depth);
        double ripple=depth*depth*(.39*Math.Sin(m.Time*2.8+x*.079)+.28*Math.Sin(m.Time*3.3-u*5));
        // Recut the original dress from the waist down. Keep the two
        // ruffles full, and shorten the panels between belt and piping.
        // Match the fitted belt at the root, taper the overshoot of
        // the outer folds on a turn, and leave the frill free to bob.
        double radius=1.057-.084*depth;
        double swing=1-.095*Math.Min(1,Math.Abs(d.Spin));
        double px=x*radius+dx*lower*.80*swing;
        double fitted=y+3.91*Math.Max(0,1-y/13);
        double py=fitted-.401*Limit(0,43.5,fitted-6.8)-1.55*depth*depth+1.6*u*u*depth
            +x*tilt*(1-.89*depth)+curvature*dy*.505+ripple*.91;
        if(m.Action=="hops"||Dazed){
            // When both knees bend, lift the centre of the ruffle clear
            // of both ankle straps, without disturbing the fitted waist.
            double gather=Smooth(Math.Max(0,p.Y)/6.25);
            double lift=Dazed?1.47:1.26;
            py-=depth*depth*(lift-.84*u*u)*gather;
            px+=lower*u*gather*1.26;
        }
        // Waist to hip gets a small counter-fold. A turn changes the width
        // of the visible front and sends the free corner across the pleats.
        px+=depth*(1-depth)*(x*.022*d.Compression-8.5*d.Spin);
        if(m.Action=="wild"){
            // Keep the fitted seam; let the skirt hang down as the torso arches.
            double a=Window(m.Elapsed,665,945,1500,1830)*p.Lean*Math.PI/180;
            px+=a*lower*31;
            py-=a*x*depth*.84;
            if(m.C2Time>=3700){
                double fan=DrinkC2.Spread(m.C2Time,u<0?-1:1)/DrinkC2.Stance;
                double gather=DrinkC2.FeetWeight(m.C2Time)*Smooth(p.Y/8);
                px+=lower*u*(1.5*fan+1.2*gather);
                py-=depth*depth*(1.6*gather+.75*fan*u*u);
            }
        }
        if(tier<0){
            double edge=x/23.5;
            px+=lower*(d.Panel+3*d.Spin-2.6*edge*d.Spin*d.Spin);
            py+=curvature*.64*(edge*(d.Skew*2.9-1.9*d.Spin)-Math.Abs(d.Panel)*.54);
        }
        return P(px,py);
    }
    public void Skirt(double tilt)
    {
        Drape d=m.Cloth;
        double yaw=d.Spin,skew=d.Skew;
        Func<double,double,Point> cloth=(x,y)=>Draped(x,y,tilt,0);
        Func<double,double,Point> hem=(x,y)=>Draped(x,49-9.5*x*x/1764+y,tilt,0);
        Func<double,double,Point> trim=(x,y)=>Draped(x,49.5-9.5*x*x/1764+y,tilt,1);
        Func<double,double,Point> apron=(x,y)=>Draped(x,y,tilt,-1);
        // First the underside. Its dark rim can be seen between the loops.
        Paint(0x241a22,Black,1.12,cloth(-15,-2),g=>{
            C(g,cloth(-16,6),cloth(-23,14),hem(-41,-2));
            for(int i=-4;i<=4;i++){
                double x=i*9.1;
                Q(g,trim(x,6.18),trim(x+4.55,4.82));
            }
            C(g,cloth(23,14),cloth(16,6),cloth(15,-2));Q(g,cloth(0,4.3),cloth(-15,-2));
        });
        double[] low={-40,-32,-22.7,-12.4,-1,10,20,30.5,40};
        for(int k=0;k<low.Length-1;k++){
            double a=low[k],e=low[k+1],h=(a+e)*.5;
            double w=Math.Sin(k*1.87+.77+skew*1.7+yaw*.8);
            double flip=1.8*w+.75*skew;
            Point r=trim(a+.82*flip,4.4+.87*w),s=trim(e+.72*flip,4.85-.87*w);
            Paint(k%2==0?0x4b3943:0x3c2e38,Black,.9,hem(a+1,-3.3),g=>{
                Q(g,trim(a+2+flip,2.64),r);
                C(g,trim(a-.2+flip,6.41+w),trim(h+.83*flip,7.91+.81*w),s);
                Q(g,trim(e-1.7,2),hem(e-.3,-3.2));});
            Paint(0x291e28,-1,0,hem(a,-2),g=>{
                Q(g,trim(h+flip,2.51),trim(h+flip,5.89));Q(g,r,trim(a-.4,4));});
            Arc(0x70535e,.67,trim(a+flip+1.27,5.17),trim(h+.5*flip,7.15+.34*w),trim(e+flip-1.19,5.12-.13*w));
        }
        // A smoothly curved outer shell. Clip the moving shadow wedges and
        // highlights to this shell so they never protrude at extreme poses.
        var shell=new StreamGeometry();
        using(var g=shell.Open()){
            g.BeginFigure(cloth(-15.8,-2),true,true);
            C(g,cloth(-16.65,5.6),cloth(-20.4,7),cloth(-25,16));
            C(g,cloth(-32,29),cloth(-34.9,37),hem(-40.8,-4.4));
            Q(g,hem(-44.4,-.1),hem(-42,1.45));
            for(int k=0;k<12;k++){
                double a=-42+k*7;
                double up=1.32*Math.Sin(k*1.38+.62+1.28*skew+.91*yaw);
                double before=1.32*Math.Sin((k-1)*1.38+.62+1.28*skew+.91*yaw);
                Q(g,hem(a+3.5,2.26+(before+up)*.62),hem(a+7,2.08+up));
            }
            Q(g,hem(44.7,1.8),hem(40.7,-4.28));
            C(g,cloth(34.9,37),cloth(32,29),cloth(25,16));
            C(g,cloth(20.4,7),cloth(16.65,5.6),cloth(15.8,-2));
            Q(g,cloth(0,1.4),cloth(-15.8,-2));
        }
        shell.Freeze();
        dc.DrawGeometry(ColorOf(0x3f343d),null,shell);
        dc.PushClip(shell);
        for(int side=-1;side<=1;side+=2){
            // As one side opens, the folds on the opposite side bunch up.
            double pull=side*yaw,light=side*skew;
            double f=side*(31.7+pull*1.55+light*.69);
            double vein=side*(23.42+2.53*pull);
            Paint(0x2a1f29,-1,0,cloth(16*side,2.1),g=>{
                C(g,cloth(29*side,12),hem(36*side,-7),hem(44*side,-1.7));
                To(g,hem(48*side,4)); To(g,cloth(39*side,4));
            });
            Paint(0x584550,-1,0,cloth(18.3*side,3.4),g=>{
                Q(g,cloth((26.1+pull*2)*side,12.6),hem(f+side*3.3,-.65));
                Q(g,hem(f,-4),hem(f-side*(3.56-pull*1.5),-.22));
                Q(g,cloth(24*side,12),cloth(18.3*side,3.4));});
            Arc(0x705662,.76,cloth(side*21.7,9),cloth(side*(26.4+pull*2),15),hem(f+1.3*side,-7));
            Paint(0x251b24,-1,0,cloth(14*side,2.6),g=>{
                Q(g,cloth((19.4+pull*2)*side,20),hem(vein+side*4.8,-.08));
                Q(g,hem(vein+side,1),hem(vein-side*(4+pull*2),.2));
            });
            Paint(0x31262e,-1,0,hem(side*17,-1.46),g=>{
                Q(g,hem(side*16,-7),hem(side*20,-11-light*2.5));
                To(g,hem(side*(22.3+pull),.42));});
        }
        // Upper flounce. The alternating peaks and returns roll around the
        // body with the turning waist; each lower curl can lag independently.
        double[] folds={-42,-33.6,-20.5,-10.8,2.8,16.4,28,36,42};
        Func<int,double> crest=k=>folds[k]+(k==0||k==8?0:1.18*Math.Sin(k*1.56+skew*1.3+yaw));
        Func<int,double> ridge=k=>-3.39+.89*Math.Sin(k*2.3+.65+yaw+skew*1.2);
        Paint(0x493842,Plum,.91,hem(-44,-2.8),g=>{
            for(int k=0;k<8;k++){
                double a=crest(k),b=crest(k+1),h=(a+b)*.5;
                double z=Math.Sin(k*1.64-.91*skew+.46*yaw+.7);
                C(g,hem(a+1.92,ridge(k)-1.64*z),hem(h+1.74,ridge(k+1)+1.51*z),hem(b,ridge(k+1)));
            }
            To(g,hem(45,10));
            for(int j=6;j>=-6;j--)To(g,hem(j*7,9));
            To(g,hem(-45,10));});
        for(int k=1;k<8;k++){
            double a=crest(k);
            double flip=Limit(-1,1,a*.067+.34*skew-.28*yaw);
            double cone=.88+.34*Math.Sin(k*2.41+skew+yaw);
            double along=3.8*flip*cone;
            Paint(0x281e25,-1,0,hem(a,ridge(k)),g=>{
                Q(g,hem(a+1.26*flip,-.67),hem(a-along,1.84));
                Q(g,hem(a-.86*along,1.47),hem(a-1.4*along,4.1));
                Q(g,hem(a+.35*along,.93),hem(a,ridge(k)));});
            Arc(0x795863,.82,hem(a-.15*along,ridge(k)+.28),hem(a-.08*along,-1),hem(a-.95*along,1.35));
            Arc(0x745461,.71,hem(a+.14*along,ridge(k)+.25),hem(a+.81*along,ridge(k)+.16),hem(a+along*1.35,ridge(k)+.88));
        }
        dc.Pop();
        dc.DrawGeometry(null,Edge(Black,1.15),shell);
        // The front panel is attached only at the waistband. Its seams
        // follow several samples along the bottom, including the raised knee.
        double bow=2.4*yaw+1.45*skew;
        Func<double,double,Point> edge=(v,off)=>apron(v*23.2,41.2-5.35*v*v+off+v*bow*.35);
        Action<StreamGeometryContext,double,double> bottom=(g,width,off)=>{
            for(int i=0;i<8;i++){
                double x=(i-4)*.25*width;
                Q(g,edge(x+.125*width,off+.12),edge(x+.25*width,off));
            }
        };
        Action<StreamGeometryContext> bib=g=>{
            C(g,apron(-17.8,7),apron(-18.8+bow*.42,22),edge(-1,0));
            bottom(g,1,0);
            C(g,apron(19.6+bow*.32,21),apron(17.4,8),apron(13.6,1));
            Q(g,apron(0,7.5),apron(-13.6,1));};
        dc.PushTransform(new TranslateTransform(1.2+.65*skew,1.32));
        Paint(0x221922,-1,0,apron(-13.6,1),bib);
        dc.Pop();
        Paint(0x362b33,Black,1.04,apron(-13.6,1),bib);
        Paint(0x291f28,-1,0,apron(-12,4.1),g=>{
            Q(g,apron(-15.9+bow,25),edge(-.87,-2.3));
            Q(g,apron(-11+bow,25),apron(-9.3,8.3));});
        Paint(0x493841,-1,0,apron(11.8,5),g=>{
            Q(g,apron(16.9+bow*.65,18.4),edge(.88,-2.2));
            Q(g,apron(11.9+bow,30),apron(11.8,5));});
        // Folds fall from the curved sash and follow the inertia of the panel.
        Paint(0x271e28,-1,0,apron(-13.4,3.6),g=>{
            Q(g,apron(0,6),apron(13.4,3.6));
            C(g,apron(10,13),apron(-10,13),apron(-13.4,3.6));});
        double glint=3.85*yaw+1.26*skew;
        Paint(0x483844,-1,0,apron(-7,8.1),g=>{
            Q(g,apron(-6+glint,21),apron(-11+glint,33));
            Q(g,apron(-3.3+glint,23),apron(-7,8.1));});
        Paint(0x42343e,-1,0,apron(4,9),g=>{
            Q(g,apron(4+bow,29),apron(9.7+glint,35-yaw*3));
            Q(g,apron(4.7+bow,22),apron(4,9));});
        Paint(-1,0x795e6c,.78,apron(-11.85,3.8),g=>{
            C(g,apron(-15.75,10),apron(-16.6+bow*.45,22),edge(-.882,-2.5));
            bottom(g,.882,-2.5);
            C(g,apron(17.4+bow*.3,21),apron(15.46,9.4),apron(11.85,3.8));});
    }
}
