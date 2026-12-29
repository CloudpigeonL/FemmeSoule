using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
internal sealed partial class Ink{
    // Each outline separates an arm or prop at a garment seam. Preserve
    // the original hand paint, palm markings, stitches and glass details.
    void Piece(BitmapSource im,string path,double sx,double sy,double x,double y){
        dc.PushTransform(new MatrixTransform(sx,0,0,sy,x,y));
        ClipCel(path);
        dc.DrawImage(im,new Rect(0,0,im.PixelWidth,im.PixelHeight));
        Details();
        dc.Pop();dc.Pop();
    }
    // Draw the two ears under a continuous hairline. The bottom of
    // the outline follows each particular cel, including the turned head.
    void Visitor(string key,BitmapSource im){
        double x=160,chin=155,crown=3,roll=0,wide=.609;
        switch(key){
            case "offer1":
                x=154;chin=157;wide=.625;
                break;
            case "offer2":
                x=138;chin=157;wide=.633;
                break;
            case "offer3":
                x=155;chin=154;wide=.625;
                break;
            case "offer4":
                x=161;chin=146;crown=4;wide=.635;roll=8.1;
                break;
            case "sip4":
                x=166;chin=162;roll=-5;wide=.603;
                break;
            case "sip5":
                x=162;chin=155;
                break;
            case "sip6":
                x=165;chin=153;
                break;
            case "sip7":
                x=167;chin=151;
                break;
            default:
                x=key=="sip1"?161:key=="sip3"?159:160;
                break;
        }
        double scale=105.96/(chin-crown),left=-x*wide,up=-134-crown*scale;
        if(LiveFace424)Head424();else{
            dc.PushTransform(new MatrixTransform(.641,0,0,.726,-153*.641,-134.0-2*.726));
            dc.PushTransform(new RotateTransform(roll,153,133));
            HopEars(0);
            dc.Pop();dc.Pop();
            dc.PushTransform(new MatrixTransform(wide,0,0,scale,left,up));
            StartHead(x,chin,wide,scale);
            EndHead();dc.Pop();
        }
        switch(key){
        case "offer1":
            Piece(im,"M29,264 L48,239 91,202 114,218 122,230 85,259 71,267 55,290 19,289Z M189,230 L200,208 216,201 261,237 284,262 282,286 255,286 235,264 216,256Z",.476,.408,-154*.476,-239*.408);break;
        case "offer2":
            Piece(im,"M59,219 Q63,195 85,181 L106,185 133,179 131,191 113,199 113,209 107,222 Q80,259 62,245Z M144,179 L169,185 Q197,174 214,212 Q221,242 200,251 Q178,251 159,213 L163,196 147,191Z",.485,.443,-138*.485,-235*.443);break;
        case "offer3":
            Piece(im,"M22,214 L68,214 99,211 Q118,211 126,230 L124,241 94,254 66,249 23,245Z M187,221 L210,205 238,215 289,213 V245 L259,244 Q213,263 187,241Z",.50,.436,-156*.50,-244*.436);break;
        case "offer4":
            Piece(im,"M0,152 H48 Q80,154 107,171 L128,208 119,219 55,206 H-1Z M196,207 L219,172 258,159 305,159 319,161 320,203 264,204 202,218Z",.475,.465,-162*.475,-226*.465);break;
        case "sip1":
            Arm(-39,7);
            Piece(im,"M66,266 Q65,253 78,250 L75,229 Q89,224 104,228 L102,250 Q111,258 100,273 Q97,289 79,285 Q68,280 66,266Z",.535,.51,-162*.535,-249*.51);break;
        case "sip2":
            Arm(-26,-8);
            Piece(im,"M97,207 Q97,201 113,195 L111,172 Q124,168 137,171 L135,196 Q141,204 131,210 Q131,230 116,232 Q99,233 97,207Z",.55,.531,-160*.55,-236*.531);break;
        case "sip3":
            Arm(-42,-19);
            Piece(im,"M70,155 Q70,146 85,141 L84,117 Q97,113 111,117 L109,144 Q116,153 106,160 Q107,178 92,181 Q71,182 70,155Z",wide,scale,left,up);break;
        case "sip4":
            Arm(-32,-13);
            Piece(im,"M91,200 Q90,190 109,184 L107,159 Q122,154 138,159 L134,188 Q137,201 126,207 Q125,226 109,226 Q93,226 91,200Z",.56,.538,-172*.56,-239*.538);break;
        case "sip5":
            Arm(-24,-7);
            Piece(im,"M106,178 Q109,152 132,150 L141,149 L143,135 Q154,130 169,139 L161,162 Q159,171 149,171 Q138,188 130,193 Q114,199 106,178Z",wide,scale,left,up);break;
        case "sip6":
            dc.PushTransform(new MatrixTransform(wide,0,0,scale,left,up));
            Arc(0x692c41,1.43,P(167,118.5),P(169.6,120),P(172.1,118.5));
            dc.Pop();
            Arm(-31,-34);
            Piece(im,"M96,144 Q105,98 144,114 Q160,108 166,118 Q172,129 155,133 L145,133 L130,141 Q130,159 115,160 Q104,160 96,144Z",wide,scale,left,up);break;
        case "sip7":
            dc.PushTransform(new MatrixTransform(wide,0,0,scale,left,up));
            Arc(0x692c41,1.43,P(170.6,107.5),P(172.8,108.9),P(174.3,107.5));
            dc.Pop();
            Arm(-30,-44);
            Piece(im,"M103,125 Q109,83 148,99 Q166,94 171,104 Q175,117 159,119 L149,119 L133,126 Q131,145 119,143 Q108,141 103,125Z",wide,scale,left,up);break;
        case "sip8":
            Arm(-27,-14);
            Piece(im,"M97,194 Q100,182 114,178 L113,155 Q127,150 141,156 L138,182 Q139,193 131,197 Q130,218 115,218 Q103,218 97,194Z",.55,.526,-161*.55,-230*.526);break;
        case "sip9":
            Arm(-27,-10);
            Piece(im,"M96,207 Q97,197 115,192 L113,170 Q126,166 140,170 L137,195 Q141,203 132,209 Q132,227 116,229 Q99,229 96,207Z",.55,.526,-160*.55,-236*.526);break;
        }
    }
    void SleeveBase(){
        switch(sheet){
        case "sip1":Shape(0x302931,Black,1.19,"M-16,-14 Q-24,-16 -29,-13 Q-36,-10 -43,3 Q-45,12 -35,14 Q-30,15 -24,5 L-17,-5Z");
            Shape(0x453a43,-1,0,"M-29,-11 Q-36,-6 -39,1 Q-36,-2 -29,-3Z");break;
        case "sip3":Shape(0x302931,Black,1.19,"M-18,-16 C-26,-17 -32,-18 -34,-23 L-50,-21 Q-51,-10 -42,-7 Q-32,-1 -19,-6Z");
            Shape(0x443841,-1,0,"M-44,-12 Q-36,-12 -29,-9 L-26,-7 Q-37,-7 -44,-12Z");break;
        case "sip6":case "sip7":
            Shape(0x2f2730,Black,1.16,"M-15,-11 L-19,-20 Q-27,-24 -28,-32 L-42,-40 C-53,-28 -42,-17 -34,-11 Q-29,-8 -26,-6Z");
            Shape(0x443841,-1,0,"M-44,-28 Q-40,-20 -30,-17 L-33,-12 Q-46,-21 -44,-28Z");
            Shape(-1,0x1e141d,1.04,"M-42,-31 Q-36,-25 -30,-27");break;
        default:if(sheet.StartsWith("sip")){
            Shape(0x302931,Black,1.22,"M-19,-16 Q-34,-13 -38,-7 Q-42,0 -37,5 C-33,10 -25,7 -21,1 Q-17,-2 -17,-9Z");
            Shape(0x423840,-1,0,"M-39,-3 Q-35,5 -28,5 Q-37,9 -39,-3Z");
        }break;
        }
    }
    void Arm(double wx,double wy){
        Point wrist=P(wx,wy);
        // A closed wrist opening, so turning up the glass never exposes
        // either the underlying hair or the old elbow.
        dc.DrawEllipse(ColorOf(0x292129),Edge(Black,1.06),wrist,10.1,9.72);
        dc.DrawEllipse(null,Edge(0x88727d,.8),wrist,8.66,8.26);
        for(int i=0;i<20;i++){
            double a=i*Math.PI/10;
            Line(0xa5959b,.65,P(wx+7.77*Math.Cos(a),wy+7.42*Math.Sin(a)),P(wx+9.36*Math.Cos(a),wy+9.03*Math.Sin(a)));
        }
    }
}
