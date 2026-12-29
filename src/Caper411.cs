using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal sealed partial class Ink {
    // Heads are registered on the chin, never on the centre of the source
    // rectangle. Keep the drawn, asymmetric ears on the broad dance beats
    // and let both ears trail changes of direction in flight.
    void Caper411(string key,BitmapSource image,BitmapSource idle){
        Suit411(idle);
        Skirt(0);Sash();
        double cx=0,chin=0,sx=.615,top=3,roll=0;
        string line,continuation=" H356 V-4 H-3 Z";
        bool runner=key.StartsWith("drag") && key[4]<='6';
        switch(key){
            case "winning2":
                cx=143;chin=151;sx=.659;
                line="M-3,195 H21 C48,184 58,164 63,136 Q68,133 72,129 Q84,142 114,139 Q109,146 99,147 Q127,155 145,149 Q170,142 182,116 Q178,128 169,130 Q188,126 194,102 Q194,87 190,82 Q197,87 208,81 L220,81 234,70 H290";break;
            case "winning3":
                cx=143;chin=151;sx=.659;
                line="M-3,190 H18 C40,176 53,153 56,133 Q60,118 67,110 Q73,105 79,91 Q78,123 109,121 Q103,125 96,123 Q103,127 108,127 Q120,149 149,151 Q173,152 188,138 Q176,140 171,135 Q202,141 212,119 Q217,128 229,125 Q222,121 224,111 L250,116 280,128 H330";break;
            case "winning7":
                cx=155;chin=148;sx=.636;
                line="M-3,147 H52 L84,100 Q98,126 122,129 Q118,134 111,134 Q134,148 155,148 Q180,148 199,134 Q191,134 187,129 Q213,126 225,100 L259,146 H310";break;
            case "drag7":
                cx=164;chin=152;sx=.601;
                line="M-3,172 H35 Q67,154 89,112 Q99,133 132,131 Q128,137 120,138 Q144,152 164,152 Q188,152 206,135 Q199,136 195,129 Q224,131 233,108 L275,174 H340";break;
            case "drag8":
                cx=165;chin=157;sx=.601;
                line="M-3,102 H69 L82,85 Q68,110 54,109 Q64,123 87,118 Q99,143 132,137 Q127,146 119,145 Q140,157 165,157 Q190,157 207,144 Q201,144 198,137 Q225,139 237,110 Q248,114 260,105 Q244,100 238,86 L291,97 H340";break;
            case "drag9":
                cx=171;chin=153;sx=.598;
                line="M-3,167 H47 L95,113 Q107,138 145,131 Q138,142 126,141 Q145,154 169,153 Q194,153 212,133 Q203,137 199,134 Q233,124 240,99 L278,159 H340";break;
            default:
                int n=key[4]-'0';
                if(n<4){
                    cx=n==3?126:n==2?129:132;chin=159;sx=.61;roll=-5;
                    line="M85,44 Q71,68 63,81 Q55,91 46,94 Q56,104 70,104 Q69,129 101,128 Q98,135 88,135 Q106,159 132,159 Q161,159 182,146 Q167,148 160,137 Q208,145 216,116 Q225,125 240,118 C216,108 228,74 206,44";
                    if(n==3){
                        line="M82,44 Q68,68 60,81 Q52,91 43,94 Q53,104 67,104 Q66,129 98,128 Q95,135 85,135 Q103,159 129,159 Q158,159 179,146 Q164,148 157,137 Q205,145 213,116 Q222,125 237,118 C213,108 225,74 203,44";
                    }
                    continuation=" L230,57 H348 V-4 H-3 V56 H65 Z";
                }else{
                    cx=n==6?198:n==5?186:190;chin=154;sx=.603;roll=5;
                    line="M114,44 C106,73 103,98 84,111 Q96,118 111,115 Q120,142 161,134 Q155,145 142,142 Q159,154 191,154 Q211,154 226,139 Q220,138 214,134 Q256,124 253,95 Q264,96 271,85 C259,81 248,57 235,44";
                    if(n>=5){
                        line="M111,44 C103,73 100,98 81,111 Q93,118 108,115 Q117,142 158,134 Q152,145 139,142 Q156,154 188,154 Q208,154 223,139 Q217,138 211,134 Q253,124 250,95 Q261,96 270,84 C259,81 248,57 235,44";
                    }
                    continuation=" L253,57 H348 V-4 H-3 V66 H90 Z";
                }
                break;
        }
        double sy=106/(chin-top),ox=-cx*sx,oy=-27.45-chin*sy;
        if(runner){
            dc.PushTransform(new TranslateTransform(roll<0?4:-11,roll<0?-.75:4));
            dc.PushTransform(new ScaleTransform(.958,1));
            Ears411(roll);
            dc.Pop();dc.Pop();
        }
        // The moving side lock and jaw touch the fixed under-hair. The
        // outlines are limited to actual hair seams, leaving alpha at both tips.
        dc.PushTransform(new MatrixTransform(sx,0,0,sy,ox,oy));
        if(!runner){
            // The curling ears are cel-specific. Only composite the lateral
            // strips behind the shared skull, excluding the source chin.
            EarCut();
            dc.PushClip(new CombinedGeometry(GeometryCombineMode.Exclude,
                new RectangleGeometry(new Rect(-5,-5,365,240)),
                new RectangleGeometry(new Rect(cx-54,0,108,220))));
            Piece(image,line+continuation,1,1,0,0);
        dc.PushClip(new RectangleGeometry(runner?new Rect(-1,45,343,164):new Rect(cx-54,64,108,104)));
        Shape(-1,0x281621,1.56,line);
        dc.Pop();
        // Re-ink the pale rims where the hair has been separated from
        // the moving ears. Close the original notch against the new curls.
        if(key=="drag7"){
            Shape(0xd38399,-1,0,"M48,115 Q56,110 61,103 L63,121 60,130 56,130 Q59,117 48,115Z");
            Shape(-1,Black,1.48,"M48,115 Q58,113 56.5,125 Q56.2,128 54.6,129.3");
            Shape(0xd28297,-1,0,"M59,132 L84,114 73,137 63,143Z");
            Shape(0xffdce4,-1,0,"M29,164 Q67,146 80,116 L89,112 Q61,164 29,164Z");
            Shape(-1,0x251521,1.28,"M29,164 Q61,164 89,112");
        }
        if(key=="winning2"){
            Shape(0xffdce2,-1,0,"M24,189 Q50,174 65,123 Q67,155 50,173 Q41,184 24,189Z");
            Shape(-1,0x26151e,1.63,"M24,189 Q59,184 66,131");
            Shape(0xcd7d92,-1,0,"M193,76 Q205,81 218,65 Q210,80 200,82Z");
            Shape(-1,0x26151e,1.42,"M190,81 Q199,88 210,80");
            Shape(-1,0x26151e,1.47,"M201,84 Q225,79 233,60");
        }
        if(key=="winning3"){
            Shape(0xd18297,-1,0,"M46,108 L72,95 L69,113 62,120 50,133Z");
            Shape(0xffdce2,-1,0,"M19,183 Q50,165 55,120 L77,96 Q67,115 61,137 Q53,177 19,183Z");
            Shape(-1,0x26151e,1.59,"M19,183 Q54,176 61,137 Q67,114 78,95");
        }
            dc.Pop();dc.Pop();
        }
        StartHead(cx,chin,sx,sy);
        EndHead();dc.Pop();
        CaperArms411(key,image);
    }
    // Arm bends are built between a shoulder socket, elbow and cuff.
    // Rounding every joint avoids sharp hinges at the smock seam.
    void SoftArm411(int side,double ex,double ey,double wx,double wy){
        Point a=P(side*21,-12.2),b=P(ex,ey),c=P(wx,wy);
        Point p1=Mix(a,b,.66),p2=Mix(b,c,.34);
        Paint(-1,Black,16.8,a,g=>{To(g,p1);Q(g,b,p2);To(g,c);});
        Paint(-1,0x302830,14.65,a,g=>{To(g,p1);Q(g,b,p2);To(g,c);});
        Vector v=new Vector(side*3.1,1.6);
        Paint(-1,0x40353f,3.1,p1+v,g=>Q(g,b+v,p2+v));
        Vector d=b-a;
        if(d.Length>1){
            d.Normalize();
            var n=new Vector(d.Y,-d.X);
            Arc(0x806b75,.77,a+n*6,a+d*2.54,a-n*6);
            Line(0xafa3a8,.8,a-d*1.18+n*3.4,a-d*4.5+n*.34);
            Line(0xafa3a8,.77,a-d*1.26+n*.31,a-d*4.7+n*3.1);
        }
    }
    void Cuff411(double x,double y,double angle,double size){
        dc.PushTransform(new TranslateTransform(x,y));
        dc.PushTransform(new RotateTransform(angle));
        dc.PushTransform(new ScaleTransform(size,size));
        Shape(0x302932,Black,1.05,"M-10,-4 Q-7,-7 0,-7 Q8,-7 10,-4 L9.7,4 Q8,8 0,8 Q-9,8 -9.7,4Z");
        Shape(0x483c45,-1,0,"M6,-4 L9,-3 8.5,3 Q7,6 5,6Z");
        Arc(0x9d8893,.85,P(-9,1),P(-1,8.5),P(9,1));
        for(int i=-3;i<=3;i++){
            double u=i*2.44,yy=4.6-u*u*.04;
            Line(0xd7bfcc,.65,P(u*.95,yy-1.2),P(u*1.05,yy+1.1));
        }
        dc.DrawEllipse(ColorOf(0x19121b),Edge(Black,.87),P(0,-4.5),9.9,3.81);
        dc.Pop();dc.Pop();dc.Pop();
    }
    void BeatHand411(int side,double ex,double ey,double wx,double wy,double angle){
        SoftArm411(side,ex,ey,wx,wy);
        DanceGlove423(side,wx,wy,angle);
    }
    void DanceGlove423(int side,double wx,double wy,double angle){
        Cuff411(wx,wy,angle,1.065);
        dc.PushTransform(new TranslateTransform(wx,wy));
        dc.PushTransform(new RotateTransform(angle));
        dc.PushTransform(new ScaleTransform(-side,1));
        {
            Shape(0xcfc7db,Black,1.24,"M-7,-3.4 C-10,-7 -9,-13 -6.5,-16 Q-3,-20 1,-19 Q3,-19 3.7,-17.7 Q7,-17.2 7,-14 Q10,-11 8,-8 Q9,-4 4,-2.4 Q-1,-.6 -7,-3.4Z");
            Shape(0xaba0bb,-1,0,"M-7.4,-13 Q-5,-8 4,-5 L5,-3 Q-4,-.6 -7,-5 Q-8,-9 -7.4,-13Z");
            Shape(-1,0x3d283a,.87,"M3.7,-17.7 Q1,-17.6 -2.3,-14 M7,-14.1 Q4,-14 1.2,-11 M8,-8 Q7,-10 4,-8");
            Arc(0xfff9fc,.65,P(-5.5,-14.8),P(-4,-17),P(-1.5,-17.2));
        }
        dc.Pop();dc.Pop();dc.Pop();
    }
    void CaperArms411(string key,BitmapSource im){
        switch(key){
        case "winning7":
            for(int i=-1;i<=1;i+=2)BeatHand411(i,24*i,1,20.5*i,-12,-i*17);
            break;
        case "winning2":case "winning3":
            bool high=key=="winning2";
            BeatHand411(-1,-19,2,high?-24:-28,high?-4:-2,high?-25:-14);
            BeatHand411(1,high?32:37,high?-20:-12,high?37:43,high?-30:-18,high?27:32);
            break;
        case "drag7":
            Piece(im,"M120,192 Q128,199 140,205 L142,252 Q139,260 130,263 L131,276 Q127,289 106,279 Q102,273 104,262 L99,258 101,238Z M190,204 Q202,201 211,191 L229,240 228,259 225,264 225,277 Q215,286 201,283 L199,264 189,257Z",.489,.487,-165*.489,-218*.487);
            break;
        case "drag8":
            Piece(im,"M117,190 L132,198 150,222 Q161,237 154,254 Q136,265 125,253 Q111,245 113,226Z M200,198 L216,190 220,227 Q219,251 207,252 Q190,270 179,253 L178,229Z",.492,.506,-166*.492,-214*.506);
            break;
        case "drag9":
            Piece(im,"M10,168 L43,178 Q54,165 70,173 L117,171 128,197 68,215 Q59,218 49,207 L12,213Z M222,198 L228,171 271,172 Q287,167 293,175 L327,158 327,203 293,205 Q287,217 270,211Z",.447,.482,-171*.447,-222*.482);
            break;
        default:
            int n=key[4]-'1',dir=n>=3?1:-1;
            n%=3;
            BeatHand411(dir,35*dir,-8,(n==2?43:35)*dir,n==0?-13:n==1?-10:-25,dir*(n==2?22:28));
            BeatHand411(-dir,-28*dir,0,(n==2?-39:-29)*dir,n==0?-2:n==1?2:9,-dir*23);
            break;
        }
    }
}
