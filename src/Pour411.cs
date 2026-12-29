using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
internal sealed partial class Ink {
    bool Forward411(int side){
        if(Pour425)return true;
        if(Toast419)return side<0||m.Action=="tipsy";
        if(arc!=0)return side<0||arc!=1;
        if(sheet.StartsWith("wild"))return side<0||sheet!="wild1";
        return sheet.StartsWith("tipsy")&&(side<0||sheet=="tipsy2"||sheet=="tipsy3");
    }
    // The upper pose is registered at the mandible. The drinking arm
    // and the rim use this exact same transform if they touch the face.
    void Pour411(string key,BitmapSource image,BitmapSource idle){
        Suit411(idle);Skirt(0);Sash();
        double x=158,y=152,sx=.61,sy=.704,roll=0;
        string grip=null;
        switch(key){
            case "idle1":
                x=153;y=148;sx=.641;sy=.726;roll=follow*.67;
                break;
            case "idle8":
                x=157;y=151;sx=.615;sy=.715;roll=follow*.78;
                break;
            case "tipsy1":
                x=160;y=150;roll=-4;sy=.722;
                break;
            case "tipsy2":
                x=152;y=158;roll=4;sx=.624;sy=.68;
                break;
            case "tipsy3":
                x=159;y=149;sx=.607;sy=.715;
                grip="M12,2 H69 L76,86 Q55,121 23,98Z";break;
            case "tipsy5":case "tipsy6":
                x=158;y=146;sx=.616;sy=.724;roll=rock*.65;
                grip="M60,61 L66,54 Q77,35 92,36 L110,26 123,26 136,34 148,36 155,43 151,62 129,58 107,59 88,86 Q70,78 60,61Z";break;
            case "tipsy7":
                x=155;y=154;sx=.612;sy=.701;
                grip="M61,104 Q81,88 104,90 Q115,78 132,98 L144,105 137,124 115,117 106,120 82,139 Q68,130 61,104Z";break;
            case "tipsy4":case "tipsy8":case "tipsy9":
                x=key=="tipsy8"?156:158;y=key=="tipsy4"?151:153;sy=.712;
                break;
            case "wild1":
                x=128;y=169;roll=-14;sx=.639;sy=.666;
                break;
            case "wild2":
                x=140;y=150;roll=8;sy=.715;
                grip="M43,95 L48,78 58,64 76,50 87,49 111,24 Q128,30 130,49 L99,69 82,102 Q59,110 43,95Z";break;
            case "wild3":case "wild4":case "wild5":case "wild6":
                bool later=key=="wild5"||key=="wild6";
                x=key=="wild3"?134:key=="wild4"?133:key=="wild5"?134:128;
                y=key=="wild6"?146:later?150:158;
                sx=.607;sy=.716;roll=17;
                if(!later){
                    grip=key=="wild3"?"M8,-6 H117 L107,53 90,49 68,48 65,79 Q38,84 23,66Z":
                        "M7,-8 H114 L126,35 108,55 78,30 66,74 Q36,75 21,54Z";
                }else{
                    grip=key=="wild5"?"M6,-6 H94 V60 H69 L63,92 Q26,96 19,79Z":"M6,-6 H81 V48 H64 L58,90 Q23,98 11,71Z";
                }
                break;
            case "wild7":
                x=136;y=154;sx=.623;sy=.7;
                grip="M91,171 L96,150 104,151 Q114,119 135,131 Q154,120 171,149 L177,149 183,170 Q165,190 143,182 L139,161 L135,161 130,181 Q106,187 91,171Z";break;
            case "wild8":
                x=176;y=153;sx=.613;sy=.712;
                break;
            default:
                x=154;y=158;sx=.61;sy=.685;roll=-6;
                grip="M59,136 C59,128 73,133 84,138 C77,116 85,110 96,122 L112,144 121,156 129,178 Q130,202 111,207 Q91,210 76,186 L77,153 Q59,142 59,136Z M188,151 L201,137 C209,128 213,106 225,111 Q230,112 220,136 C229,128 243,116 249,126 Q249,132 230,154 L244,172 Q237,201 216,201 Q197,202 191,174Z";break;
        }
        double bank=Math.Max(-16,Math.Min(7,rock*.8))+(arc==2?follow*.42:0);
        dc.PushTransform(new RotateTransform(bank,0,-28));
        if(!LiveFace424)Ears411(roll);
        double left=-x*sx, up=-27.25-y*sy;
        Func<double,double,Point> q=(a,b)=>P(a*sx+left,b*sy+up);
        Point raised=new RotateTransform(-bank,0,-28).Transform(P(-21,-13));
        Point socket;
        switch(key){
        case "tipsy3":PourJoint(raised,q(82,125),q(53,89));break;
        case "tipsy5":case "tipsy6":PourJoint(raised,q(56,102),q(82,59));break;
        case "tipsy7":PourJoint(raised,q(59,140),q(82,117));break;
        case "wild7":
            PourJoint(raised,q(106,185),q(114,157));
            PourJoint(new RotateTransform(-bank,0,-28).Transform(P(21,-13)),q(166,185),q(158,157));
            break;
        case "wild9":
            PourJoint(raised,q(105,190),q(97,169));
            PourJoint(new RotateTransform(-bank,0,-28).Transform(P(21,-13)),q(199,190),q(215,169));
            break;
        case "wild2":PourJoint(raised,q(60,119),q(69,88));break;
        case "wild3":case "wild4":PourJoint(raised,q(55,107),q(44,55));break;
        case "wild5":case "wild6":
            socket=key=="wild5"?q(44,74):q(36,73);
            PourJoint(raised,q(45,108),socket);break;
        }
        dc.PushTransform(new MatrixTransform(sx,0,0,sy,left,up));
        if(LiveFace424){
            dc.Pop();dc.Pop();
            Head424();
            dc.PushTransform(new RotateTransform(bank,0,-28));
            dc.PushTransform(new MatrixTransform(sx,0,0,sy,left,up));
        }else{
            StartHead(x,y,sx,sy);
            EndHead();
        }
        if(grip!=null){
            ClipCel(grip);
            dc.DrawImage(image,new Rect(0,0,image.PixelWidth,image.PixelHeight));
            dc.Pop();
        }
        if(LiveFace424){
            GloveDetails();
            Point mouth=new RotateTransform(-bank,0,-28).Transform(lip424);
            Point target=P((mouth.X-left)/sx,(mouth.Y-up)/sy);
            if(key=="wild3"||key=="wild4"){
                Point start=key=="wild3"?P(102,43):P(108,47);
                Point bend=P(Mix(start.X,target.X,.39),Mix(start.Y,target.Y,.61));
                Arc(0xe95578,5.4,start,bend,target);
                Arc(0xff91ab,1.22,start,bend,target);
            }
            if(key=="wild5")FallingGlass424(target);
        }else if(key=="wild8"||key=="wild9"||key=="wild6")GloveDetails();
        else if(key!="tipsy8"&&key!="tipsy9")Details();
        if(!LiveFace424&&key=="wild4")Shape(0xe95578,-1,0,"M108,47 Q123,68 146,119 Q146,124 142,121 Q117,66 105,49Z");
        dc.Pop();
        dc.Pop();
        if(arc!=0){
            dc.PushTransform(new MatrixTransform(.785,0,0,.87,0,3.9));
            Reach();
            dc.Pop();
            return;
        }
        switch(key){
            case "tipsy1":case "tipsy2":
                PourSleeve(-1,-34,-9,-34,-18);
                if(key=="tipsy2") Piece(image,"M61,185 L73,170 69,150 Q81,146 94,151 L93,172 96,185 Q92,216 70,207Z",.578,.578,-81.2,-127.9);
                else Piece(image,"M82,182 L91,170 87,150 Q99,146 111,150 L109,170 116,180 107,206 Q96,214 84,202Z",.578,.578,-91.22,-127.9);
                if(key=="tipsy2"){
                    PourSleeve(1,32,-2,39,7);
                    Piece(image,"M214,263 L221,247 241,236 277,235 V286 L247,295 240,288 234,297 219,297 217,272Z",.496,.49,-68,-122);
                }
                break;
            case "tipsy3":
                PourSleeve(1,31,-1,53,-13);
                Piece(image,"M257,197 Q259,175 274,175 H298 V224 L274,218 258,209Z",.521,.52,-86,-119);break;
            case "tipsy4":case "tipsy8":case "tipsy9":
                PourSleeve(-1,-31,-3,-14,-11);
                Piece(image,"M121,194 L123,182 136,177 136,159 Q147,155 159,159 L154,181 153,200 Q148,212 124,206Z",.543,.529,-86.9,-116.4);break;
            case "wild1":
                PourSleeve(-1,-36,6,-50,1);
                Piece(image,"M48,191 L77,188 78,217 Q90,229 76,246 Q51,252 49,223Z",.56,.56,-90,-130);break;
            case "wild2":case "wild3":case "wild4":case "wild5":case "wild6":
                // Palm faces down over the tail. End the cuff at the
                // heel of the glove, leaving a clean outline on each digit.
                PourSleeve(1,34,-.5,46,10.8);
                dc.PushTransform(new TranslateTransform(48.1,11));
                dc.PushTransform(new RotateTransform(8+bank*.25));
                Shape(0xd0c6d9,Black,1.08,"M0,1 Q1,-4 5,-6 L16,-7 Q19,-7 18,-5 L12,-3.5 L19,-2.5 Q21,-1 19,.1 L12,-.3 L17,2.6 Q18,4.7 15.6,4.4 L10,2.1 L13,5.1 Q13.6,7.4 11,6.7 L6.7,3.7 L7.5,6.3 Q7.5,8.2 5.8,7.4 L1,4.3Z");
                Shape(0xaea0bd,-1,0,"M.7,1.2 Q5.4,-1 7.6,-5.5 L10,-5.4 Q7,0 4,5Z");
                Arc(0xfef5fb,.85,P(10.7,-5.3),P(12.4,-5.7),P(15.3,-5.8));
                dc.Pop();dc.Pop();break;
            case "wild8":
                Piece(image,"M0,113 H27 L63,126 74,143 120,155 128,184 70,181 24,177 0,169Z M227,155 L277,144 304,126 335,114 354,124 354,174 277,185 223,184Z",.485,.48,-176*.485,-98);break;
        }
    }
    void PourJoint(Point shoulder,Point elbow,Point socket){
        Vector across=elbow-shoulder;
        across.Normalize();
        Vector n=new Vector(across.Y,-across.X);
        Vector wrist=socket-elbow;
        wrist.Normalize();
        Vector r=new Vector(wrist.Y,-wrist.X);
        Point bend=Mix(shoulder,elbow,.81),roll=Mix(elbow,socket,.28);
        Paint(-1,Black,18.3,shoulder,g=>{To(g,bend);Q(g,elbow,roll);To(g,socket);});
        Paint(-1,0x2a242a,16.3,shoulder,g=>{To(g,bend);Q(g,elbow,roll);To(g,socket);});
        Arc(0x42353c,2,shoulder+n*5,elbow+n*6,elbow+r*5+wrist*6);
        Arc(0x1f171f,.93,elbow-n*6.6,elbow-n*3.25,elbow-across*3);
        Arc(0x63525c,.75,shoulder+n*6+across*5.2,shoulder+across*8,shoulder-n*7+across*5.2);
        Line(0xa1939d,.89,shoulder+n*3.5,shoulder-n*2.1+across*1.8);
        Line(0xa1939d,.89,shoulder+across*3.5,shoulder+n*1.4-across*1.8);
    }
    void PourSleeve(int side,double ex,double ey,double wx,double wy) {
        Point s=P(22*side,-12),e=P(ex,ey),w=P(wx,wy);
        Paint(-1,Black,16.86,s,g=>{To(g,e);To(g,w);});
        Paint(-1,0x332a33,14.85,s,g=>{To(g,e);To(g,w);});
        Arc(0x483b43,2.32,s+new Vector(3.5*side,1),e+new Vector(3*side,0),Mix(e,w,.43));
        Arm(wx,wy);
    }
}
