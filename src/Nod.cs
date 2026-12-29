using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal sealed partial class Ink
{
    // Result_A2: exposures 0,2,4,6,9,11 match the six frames of the
    // supplied crop. Take the relative offsets from the original art,
    // but keep the Q-version head size, short neck and eye spacing.
    void HopSmile(){
        double t=m.Elapsed;
        double shut=Window(t,43,136,Hops.End+204,Hops.End+322);
        double wide=Beat(0,.34,.59,.84,1,.87,.65);
        double eyes=1.35+Beat(0,1.3,5.15,-1.5,-1.15,-3.7,-1.25);
        double nose=Beat(0,1.95,5.5,-1.12,-2.85,-5.7,-.52);
        double mouth=-.85+Beat(0,2.38,4.67,-1.9,-4.1,-6.5,-.94);
        double alpha=Window(t,0,28,Hops.End+323,Hops.End+354);
        if(alpha<=0)return;
        dc.PushOpacity(alpha);
        // Cover the rest expression in face space. Only the landmarks
        // move over this plane. There is no second set of lashes or lips.
        Shape(complexion,-1,0,"M97.4,99.5 Q102,100.7 106,97.8 Q124,89.7 145,96.3 L153,98 L162,96.3 Q181,89.7 201,97.8 L210,99.2 L201,109 L196.2,114 L185,122 L121,122 L110.3,114 L106,110Z");
        Shape(complexion,-1,0,"M109.7,106.5 Q130,99.4 153.9,102.5 Q177,99 197,106 L195,114.3 L189.5,117 L182,123 L176,125 Q174,130 179,134.5 Q153,151.2 127,134.5 L130,128 L121,123 L111.5,115Z");
        BlendCheek(153.5,131.4,17,7.9);
        dc.PushOpacity(.5*shut);
        for(int side=-1;side<=1;side+=2){
            double x=153.6+29.45*side,y=117+eyes*.77;
            dc.DrawEllipse(bloom,null,P(x,y),16.7,7.65);
            for(int i=-1;i<=1;i++){
                Line(0xc76279,.81,P(x+i*3.15+.66,y-1.45),P(x+i*3.15-.65,y+1.84));
            }
        }
        dc.Pop();
        dc.PushTransform(new TranslateTransform(0,eyes));
        double bend=Beat(0,1.2,.41,4.4,5.9,4.1,2.8);
        for(int side=-1;side<=1;side+=2)Lid417(side,105,4.45+.5*bend,1);
        double expression=shut*(.7+.3*wide);
        dc.PushOpacity(expression);
        for(int side=-1;side<=1;side+=2){
            dc.PushTransform(new MatrixTransform(side,0,0,1,153,0));
            Arc(0x45212f,1.56,P(15.6,94.4),P(23,89.8-1.1*wide),P(32.5,92.5));
            dc.Pop();
        }
        dc.Pop();dc.Pop();
        Dot(0xffe6e8,P(153.7,117+nose),1.07,1.32);
        double height=Beat(2.7,3.2,4.9,6.2,6.7,4.2,3.4);
        dc.PushTransform(new TranslateTransform(0,mouth));
        Paint(0x391823,-1,0,P(141,128.4),g=>{
            Q(g,P(153.3,128.8+height),P(165.6,128.4));
            Q(g,P(164.8,130.4),P(161.5,130.7+.29*height));
            Q(g,P(153.3,130.3+.78*height),P(145,130.7+.29*height));
            Q(g,P(141.5,130.4),P(141,128.4));});
        dc.Pop();
        dc.Pop();
    }
    // The shoulder caps rise as the head dips. They relax at push-off.
    // Place the collar independently so its rim stays just under the jaw.
    void HopShoulders(BitmapSource image,Rect area,double nod){
        double shrug=Dazed?Bob(0,-7.86,-.6,2.85,5.21):Beat(0,-1.2,-7.55,4.55,3.8,1.3,-.25);
        double chest=Dazed?Bob(0,-1.05,-.25,-.45,-1.6):Beat(0,-.35,-1.2,-3.46,-.85,.55,.35);
        if(Sway!=null){
            shrug=-4.5*Sway.Dip+2*Sway.Rise;
            chest=1.9*Sway.Dip-1.2*Sway.Rise;
        }
        Shape(0x291f28,Black,1.74,"M123.5,222 H182.5 L182.8,245 H123.2Z");
        for(int side=-1;side<=1;side+=2){
            dc.PushTransform(new MatrixTransform(side,0,0,1,153,0));
            // The wrists stay behind the belt. Only the upper arm lifts.
            bool behind=(Sway==null||Sway.On==0)&&!sheet.StartsWith("offer")&&(!sheet.StartsWith("sip")||side>0)&&
                !sheet.StartsWith("drag")&&!sheet.StartsWith("winning")&&
                !Forward411(side)&&!(acting&&armSide==side&&raise>.18);
            if(behind){
            Shape(0x2a242d,Black,1.79,"M24,171 L46,178 Q51,191 50,206 Q46,225 34,238 L23,241Z");
            Shape(0x3b333b,-1,0,"M46,193 Q53,211 36,234 L33,228Z");
            Arc(0x7d626c,.91,P(49,207),P(45,222),P(35,234));
            }
            dc.PushTransform(new TranslateTransform(0,-2.3+shrug*.8+(Dazed?side*Across(-2,.23,.85,1.5):0)));
            dc.PushTransform(new RotateTransform(shrug*.44,34,177));
            Shape(0x2c262f,Black,1.89,"M20,161 Q38,154 51,163 C60,168 62,177 61,187 Q60,196 51,203 Q52,208 47,210 Q36,210 29,192Z");
            Shape(0x40353e,-1,0,"M26,161 Q54,156 59,181 Q48,171 39,173Z");
            Shape(0x211b24,-1,0,"M37,173 Q46,187 57,192 L49,201 50,205 Q36,201 30,188Z");
            Arc(0x917a84,1.22,P(59,185),P(55,196),P(44,201));
            Arc(0x6d565f,1.11,P(49,203),P(52,206),P(46,207));
            Line(0xa28f98,1.68,P(51.5,170.5),P(46.6,178.6));
            Line(0xa28f98,1.54,P(45.5,172.7),P(52.8,177));
            Line(0x877681,1.47,P(42.8,175),P(39,183));
            Line(0x877681,1.42,P(37,177.4),P(44.2,181.1));
            dc.Pop();dc.Pop();dc.Pop();
        }
        dc.PushTransform(new ScaleTransform(1,1-chest/78,153,226));
        dc.PushClip(torso);dc.DrawImage(image,area);dc.Pop();
        HopBell();
        dc.Pop();
        double chin=148+nod;
        double rim=chin+(Dazed?Bob(3.3,1.65,2.7,3.65,4.33):Beat(3.3,2.7,1.35,4.42,4.18,3.66,3.29));
        Paint(0x241e26,Black,1.61,P(134.2,rim-3.5),g=>{
            Q(g,P(153,rim-10),P(171.8,rim-3.5));
            To(g,P(173.6,154+chest));Q(g,P(153,165+chest),P(132.4,154+chest));});
        Paint(0xb9667e,-1,0,P(140,chin-4.8),g=>{
            To(g,P(166,chin-4.8));To(g,P(164,rim-1));
            Q(g,P(153,rim+1.32),P(142,rim-1));});
        Arc(0x110c12,1.32,P(137,rim-3.55),P(153,rim+3.65),P(169,rim-3.55));
        for(int side=-1;side<=1;side+=2){
            for(int j=0;j<=2;j++){
                double x=153+side*(9+3.5*j);
                double y=rim+2-j*1.18;
                Line(0x81737b,1.16,P(x-.52*side,y-1.01),P(x+.52*side,y+1.38));
            }
        }
    }
}
