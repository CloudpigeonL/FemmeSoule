using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal sealed partial class Ink
{
    const string frameBox="M-1,-1 H420 V430 H-1Z ";
    void ClipCel(string path){
        Geometry g;
        if(!paths.TryGetValue(path,out g)){g=Geometry.Parse(path);g.Freeze();paths.Add(path,g);}
        dc.PushClip(g);
    }
    // Draw the whole cel in its original coordinate system. The seams,
    // stitches and palm symbols use the same local transform as the cuff.
    public void Cel(BitmapSource image){
        var area=new Rect(0,0,image.PixelWidth,image.PixelHeight);
        if((m.Action=="hops"||Dazed)&&sheet=="idle1"){HopCel(image,area);return;}
        if(sheet=="offer4"||sheet=="wild8"||sheet=="drag9"){
            OpenSleeves(image,area);return;
        }
        dc.DrawImage(image,area);Details();
    }
    void Restore(BitmapSource image,Rect area,string cut){
        ClipCel(frameBox+cut);dc.DrawImage(image,area);dc.Pop();
    }
    // Shorten the forearm from the shoulder out, keeping the hand in the
    // same plane as its cuff. A small rotation relaxes the landing pose.
    void OpenSleeves(BitmapSource image,Rect area){
        bool land=sheet=="drag9",invite=sheet=="offer4";
        string left=land?"M2,165 H76 L118,166 L123,201 L67,217 L2,216Z":
            invite?"M0,150 H56 Q73,155 104,167 L126,207 L92,219 L42,206 H0Z":
            "M0,110 L50,110 L121,145 L129,190 L45,191 H0Z";
        string right=land?"M230,167 H279 L340,159 V219 H264 L223,198Z":
            invite?"M213,171 L251,162 L307,158 L327,159 V208 L230,219 L203,207Z":
            "M230,145 L290,119 L352,113 V191 H225Z";

        if(land){
            Shape(0xd27f95,-1,0,"M68,156 L120,164 L130,194 L102,211 L66,219 Q54,200 68,156Z M221,171 L281,154 Q291,166 287,202 L274,221 L240,209 L216,195Z");
            Shape(-1,Black,1.5,"M68,158 Q54,196 66,219 M280,156 Q291,166 287,197");
        }else if(invite){
            Shape(0xd17b91,-1,0,"M53,141 Q80,146 120,161 L128,214 L56,222 Q45,176 53,141Z M193,133 L250,142 Q272,179 259,217 L206,217Z");
            Shape(-1,Black,1.6,"M53,146 Q54,196 69,216 M252,163 Q275,196 259,211");
            Shape(0xe296a7,Black,1.6,"M267,131 Q287,144 304,151 Q309,159 294,161 Q272,162 244,144");
            Shape(0xffeff6,-1,0,"M256,150 Q288,162 303,155 Q299,167 256,150Z");
        }else{
            Shape(0xd27b92,-1,0,"M90,110 L127,130 L131,191 L79,195 Q90,163 90,110Z M222,131 L260,110 Q271,150 265,194 L216,191Z");
        }
        for(int i=0;i<2;i++){
            double x=land?(i==0?118:230):invite?(i==0?109:216):(i==0?118:230);
            double y=land?185:invite?185:169;
            var mat=Matrix.Identity;
            mat.ScaleAt(land?.80:invite?.85:.78,1,x,y);
            mat.RotateAt((i==0?-1:1)*(land?8:invite?7:-3),x,y);
            dc.PushTransform(new MatrixTransform(mat));
            ClipCel(i==0?left:right);
            dc.DrawImage(image,area);Details();
            dc.Pop();dc.Pop();
        }
        string leftGap=land?"M2,165 H77 L104,170 L109,204 L66,217 L2,216Z":
            invite?"M0,150 H56 L92,166 L110,208 L86,219 L42,206 H0Z":
            "M0,111 H43 L105,139 L115,181 L45,181 H0Z";
        string rightGap=land?"M241,170 L280,163 L340,159 V219 H263 L235,201Z":
            invite?"M228,167 L254,156 L304,153 L327,158 V205 L267,204 L252,213 L234,216 L220,208Z":
            "M245,144 L291,124 L352,111 V180 H240Z";
        Restore(image,area,leftGap+" "+rightGap);
        if(land){
            Shape(0x332933,-1,0,"M66,213 Q75,214 108,201 L109,204 Q75,220 66,216Z M243,201 Q263,210 278,209 L276,215 Q267,217 243,203Z");
            Shape(-1,Black,1.6,"M63,215 Q72,220 108,203 M242,202 Q258,214 276,215");
        }else if(invite){
            Shape(0xe293a6,-1,0,"M239,139 Q269,151 292,151 L302,154 Q286,168 252,155Z");
            Shape(0xffebf1,-1,0,"M240,145 Q268,159 304,151 Q294,165 264,156Z");
            Shape(-1,Black,1.6,"M239,146 Q264,161 296,157 Q306,155 304,150");
            Shape(-1,Black,1.3,"M243,209 Q250,211 263,203 M52,144 Q50,152 53,161");
        }else{
            Shape(0x332933,-1,0,"M223,157 Q241,157 261,140 L261,151 L247,169 L234,174Z");
            Shape(-1,Black,1.6,"M230,156 Q249,152 262,139.6 M237,156 Q238,170 229,179");
            Shape(0xd48297,-1,0,"M68,175 Q76,178 92,181 L92,186 L69,186Z M247,182 Q266,180 282,175 L275,186 L252,187Z");
            Shape(-1,Black,1.45,"M68,175 Q76,183 85,184 M263,184 Q274,184 281,175");
        }
        SoftFeatures();
    }
}
