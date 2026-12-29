using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal sealed partial class Ink
{
    static Geometry Trace(string s){var o=Geometry.Parse(s);o.Freeze();return o;}
    static readonly Geometry torso=Trace("M134,150 Q153,154 172,150 Q181,154 185,158 L190,170 Q187,174 186,179 C201,200 187,209 181,211 L181,236 H125 L125,211 C119,209 105,200 120,179 Q119,174 116,170 L121,158 Q129,154 134,150 Z");
    DrawingGroup hopDrawing;
    void HopCel(BitmapSource image,Rect area){
        // The three registered bands of the atlas share one drawing.
        if(hopDrawing==null){
            hopDrawing=new DrawingGroup();
            using(var local=hopDrawing.Open()){
                var ink=new Ink(local,m){Portrait=Portrait,sheet="idle1"};
                ink.HopPortrait(image,area);
            }
        }
        dc.DrawDrawing(hopDrawing);
    }
    void HopPortrait(BitmapSource image,Rect area){
        // Forward nod at contact. The head then leads the waist on the
        // upward stroke, while the ears are still trailing below it.
        double nod=Dazed?Bob(0,2.45,-.41,-3.2,-5.25):Beat(0,.55,2.85,-7.95,-3.35,-.6,-.05);
        double fan=Dazed?Bob(1,1.055,.99,.953,.927):Beat(1,1.047,1.024,.93,.978,1.054,1.068);
        double length=Dazed?Bob(1,.968,1.011,1.069,1.094):Beat(1,.966,1.04,1.095,1.07,.974,.96);
        // The tips keep travelling when the head reverses direction.
        PetiteSuit(image,area,nod,fan,length);
        if(Dazed){
            // Roll from the jaw socket. The horn and both ear roots follow
            // this rotation; the bell and corset stay in the chest plane.
            dc.PushTransform(new TranslateTransform(Across(2.94,2.55,1.93,1.8),0));
            dc.PushTransform(new RotateTransform(Across(-3.55,-3.1,-.45,.67),153,146+nod));
        }
        HopEars(nod);
        dc.PushTransform(new TranslateTransform(0,nod));
        Rest414(image,area);
        if(Dazed){
            DizzyFace();EndHead();dc.Pop();dc.Pop();dc.Pop();return;
        }
        if(m.Action!="hops"){EndHead();dc.Pop();return;}
        double shut=Window(m.Elapsed,29,118,Hops.End+209,Hops.End+323);
        if(shut<.84){
            Express430(.5*(1-shut),.5*(1-shut),0,0,0);
            EndHead();dc.Pop();return;
        }
        HopSmile();
        lift429=Beat(0,10.5,-4.1,-3.2,1.8,5.9,6.8)*shut;
        drift429=Beat(0,1.6,-.8,-1.1,.2,1.2,1.6)*shut;
        EndHead();dc.Pop();
    }
    void RearCurl(){
        // Separate continuous contour behind the ears. There is no copy
        // of the temple, shoulder or old skirt under a swinging curl.
        const string outline="M46,91 Q69,91 76,111 C80,123 95,129 89.8,149 Q101,157 109,151 Q106,164 88,164 C104,171 105,188 97.5,198 Q106,205 116,199 Q112,214 90,211 Q100,225 80.8,236 Q83,224 76.5,220 Q73,247 49,243";
        Shape(0xcd7d92,-1,0,outline+" L-1,239 -1,117Z");
        Shape(0xffdce4,-1,0,"M42,197 C57,213 72,201 72,194 Q76,202 73,206 Q80,202 81,199 C91,207 108,211 115,200 Q111,214 90,211 Q100,225 80.8,236 Q83,224 76.5,220 Q73,247 49,243 H27 L32,212 Q48,218 42,197Z");
        Shape(0xf8bfcc,-1,0,"M44,201 C65,217 75,211 75,203 Q80,212 70,216 Q69,213 68,210 Q64,222 48,222 Q48,214 34,216 Q49,212 44,201Z");
        Shape(0xe891a6,-1,0,"M85,168 C98,175 101,194 87,203 Q96,182 85,168Z");
        Shape(0x9a506d,-1,0,"M22,127 Q60,118 71,121 Q56,125 61,145 Q46,150 49,161 Q47,157 32,151Z");
        Shape(0xffdce6,Black,1.65,"M41,115 Q56,121 66,108 Q69,122 81,124 Q74,131 63,127 C65,138 54,149 41,150 Q47,143 41,133Z");
        Shape(0xe791a5,-1,0,"M44,119 Q58,123 59,120 Q57,139 44,147 Q48,131 44,119Z");
        Shape(0xcb748b,Black,1.56,"M48,116 Q67,110 71,99 Q74,120 81,124 Q69,123 66,111 Q63,119 48,116Z");
        Shape(0xd67e95,Black,1.62,"M11,116 Q37,118 57,122 Q49,128 34,128 C41,138 34,148 45,154 Q30,154 29,144 Q29,153 32,156 Q21,152 11,146Z");
        Shape(0xffd7e1,-1,0,"M39,129 Q46,126 52,124 Q46,130 39,129Z");
        Shape(-1,Black,1.78,outline);
        Shape(-1,Black,1.61,"M90,149 Q86,156 78,159 Q85,144 73,133 Q73,148 58,154 Q66,146 63,135 M73,133 Q77,139 75,145 M86,164 Q91,165 96,163 M98,198 Q95,202 87,204 Q96,187 79,178 M90,211 Q87,208 86,207 M76.5,220 Q74,216 71,215");
    }
    void HopBell(){
        double angle=Dazed?Bob(0,43,8,-3,-6):Beat(0,6,49,-4,-9,3,4);
        double t=m.Elapsed;
        if(Sway!=null)angle=22*Sway.Dip-5*Sway.Rise;
        dc.PushOpacity(Sway!=null?Sway.On:Dazed?Window(t,0,170,Dizzy.End+227,Dizzy.Duration-5):Window(t,0,152,Hops.End+263,Hops.End+395));
        Shape(0x1c161e,-1,0,"M140,165 Q153,157 166,165 L166,181 141,182Z");
        if(Sway!=null)dc.PushTransform(new RotateTransform(Sway.Aim*(5*Sway.Dip-8*Sway.Rise),153,163));
        if(Dazed)dc.PushTransform(new RotateTransform(Across(-6.3,4.2,3.6,-.2),153,163));
        dc.PushTransform(new ScaleTransform(1,1-.0095*angle,153,163));
        Shape(0xa6a0a2,Black,1.87,"M142,180 Q147,175 147,168 Q148,162 153.5,162 Q160,162 160,169 Q160,175 165,180Z");
        Shape(0xd5cdd0,-1,0,"M145,178 Q148,176 148,169 Q148,165 152,164 Q149,169 151,179Z");
        Arc(0xe2dce1,1.15,P(144,178.5),P(153,177.5),P(163,178.5));
        Dot(0x726870,P(153,182),2.51,2.32);
        double h=1.1+Math.Max(0,.119*angle);
        dc.DrawEllipse(ColorOf(0x211a22),Edge(Black,1.1),P(153.5,180),11.06,h);
        if(angle>7){
            dc.PushOpacity(Smooth((angle-7)/25));
            Dot(0xafabad,P(153.4,180.7),2.01,2.71);dc.Pop();
        }
        if(Dazed||Sway!=null)dc.Pop();
        dc.Pop();dc.Pop();
    }
}
