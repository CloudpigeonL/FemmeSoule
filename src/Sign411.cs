using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal sealed partial class Ink {
    void Sign411(string key,BitmapSource image,BitmapSource idle){
        Suit411(idle);
        if(acting){
            // Roll at the jaw. The chin rests against the collar even when
            // the pupils and forelock travel the full width of the stare.
            dc.PushTransform(new RotateTransform(rock,0,-28));
            dc.PushTransform(new MatrixTransform(.641,0,0,.726,-153*.641,-134-2*.726));
            HopEars(0);
            Rest414(idle,new Rect(0,0,idle.PixelWidth,idle.PixelHeight));
            GestureFace();
            EndHead();dc.Pop();dc.Pop();
            if(UnderSkirt)GestureArm();
            Skirt(0);Sash();
            if(!UnderSkirt&&armSide!=0)GestureArm();
        }else{
            Skirt(0);Sash();
            DoublePistol411(key,image);
        }
    }
    // Separate the head at the cheek and the two arms at the puffed
    // sleeves. Retain the different forearm perspectives and glove poses.
    void DoublePistol411(string key,BitmapSource im){
        string arms;
        double chin,cx,roll,belt,body;
        switch(key){
        case "offer5":
            cx=151;chin=152;roll=10;belt=235;body=146;
            arms="M61,166 Q63,157 76,151 C74,138 97,139 97,165 L95,176 100,197 109,212 116,223 Q89,259 71,234 L58,187 Q56,179 63,175Z M198,166 C197,143 212,136 216,147 L216,151 Q235,166 229,176 Q237,180 220,228 Q206,260 178,225 L191,199 196,176Z";
            break;
        case "offer6":
            cx=157;chin=148;roll=7.3;belt=228;body=153;
            arms="M64,169 Q66,158 79,150 L75,131 Q76,121 85,126 Q88,128 91,153 C101,141 109,158 98,167 L94,174 Q103,175 103,197 L114,216 121,221 Q88,259 71,219 L62,184 67,176Z M210,168 Q206,147 218,150 Q223,121 233,127 Q238,128 230,149 Q249,162 243,177 Q247,181 231,221 Q216,255 184,220 L200,201 Q202,176 212,172Z";
            break;
        case "offer7":
            cx=150;chin=158;roll=12.3;belt=238;body=147;
            arms="M80,160 Q71,134 81,132 Q89,128 105,154 C112,136 124,141 116,157 L108,181 113,214 Q109,248 83,246 Q55,244 68,185 L80,174Z M184,166 Q183,156 190,157 Q198,156 201,173 Q221,146 235,156 C240,163 226,168 216,174 Q232,183 225,204 Q221,234 203,244 Q192,250 178,230 L189,201 Q187,189 191,179Z";
            break;
        case "offer8":
            cx=148;chin=158;roll=12.3;belt=236;body=144;
            arms="M50,171 Q18,154 31,145 C40,139 58,155 71,163 Q64,137 76,138 Q85,135 85,166 Q117,197 101,222 Q81,244 55,218 Q40,192 50,171Z M183,210 Q183,192 201,181 C201,177 197,153 206,156 Q217,154 214,182 Q242,163 254,169 C270,179 238,185 231,191 Q239,206 229,223 Q211,251 189,233 Q182,226 183,210Z";
            break;
        default:
            cx=142;chin=154;roll=10;belt=234;body=141;
            arms="M64,176 Q67,168 76,159 C51,133 78,123 89,159 L94,162 Q106,170 95,181 L107,203 105,222 Q70,259 59,209 Q55,191 64,176Z M175,208 Q177,190 188,179 Q183,151 193,154 Q201,152 199,171 C218,141 245,155 226,167 L214,177 Q223,181 217,203 Q218,225 203,236 Q187,247 172,229Z";
            break;
        }
        if(LiveFace424)Head424();else{
            Ears411(roll);
            double sy=105.96/(chin-3),sx=.653,dx=-cx*sx,dy=-134-3*sy;
            dc.PushTransform(new MatrixTransform(sx,0,0,sy,dx,dy));
            StartHead(cx,chin,sx,sy);
            EndHead();
            dc.Pop();
        }
        dc.PushTransform(new MatrixTransform(.493,0,0,.446,-body*.493,-belt*.446));
        // The foreground gloves cover the cheek fringe; trace their
        // moving silhouettes as a unit so the thumbs never lose their rim.
        ClipCel(arms);
        dc.DrawImage(im,new Rect(0,0,im.PixelWidth,im.PixelHeight));
        dc.Pop();
        Shape(-1,0x22131f,1.59,arms);
        dc.Pop();
    }
}
