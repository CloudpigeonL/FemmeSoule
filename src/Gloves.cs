#if PET_BAKE
using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// Glove material bindings in the atlas' local coordinates. Decode a
// material once per costume pose, before bow, cuff and foreground passes.
// Original art stays embedded unchanged. No whole-character palette swaps.
internal static class Gloves {
    // x1,y1,x2,y2 for each visible hand. Dark sleeves, wine and specular
    // highlights are separate materials even in a shared hand rectangle.
    static readonly Dictionary<string,int[]> hands=new Dictionary<string,int[]>{
        {"offer1",new[]{27,240,71,285, 236,240,281,285}},
        {"offer2",new[]{94,180,133,211, 143,180,182,211}},
        {"offer3",new[]{22,212,79,245, 231,212,288,245}},
        {"offer4",new[]{1,152,69,194, 256,156,314,199}},
        {"offer5",new[]{61,139,99,183, 194,139,232,184}},
        {"offer6",new[]{63,122,104,184, 208,123,247,186}},
        {"offer7",new[]{75,122,122,195, 181,152,238,209}},
        {"offer8",new[]{26,136,94,214, 195,155,262,226}},
        {"offer9",new[]{62,134,110,200, 190,150,237,211}},
        {"sip1",new[]{69,244,106,279}},{"sip2",new[]{102,196,139,230}},
        {"sip3",new[]{71,141,108,181}},{"sip4",new[]{91,183,127,225}},
        {"sip5",new[]{114,149,154,186}},{"sip6",new[]{105,109,148,148}},
        {"sip7",new[]{111,93,152,132}},{"sip8",new[]{103,177,136,214}},
        {"sip9",new[]{103,190,142,227}},
        {"tipsy1",new[]{82,171,118,207}},{"tipsy2",new[]{63,170,98,209, 216,238,272,297}},
        {"tipsy3",new[]{28,40,68,86, 260,178,294,216}},{"tipsy4",new[]{122,176,156,209}},
        {"tipsy5",new[]{93,24,136,59}},{"tipsy6",new[]{86,3,127,37}},
        {"tipsy7",new[]{87,86,126,120}},{"tipsy8",new[]{120,177,152,210}},
        {"tipsy9",new[]{123,178,154,210}},
        {"wild1",new[]{48,215,86,248}},{"wild2",new[]{61,48,102,88, 213,240,260,272}},
        {"wild3",new[]{32,2,82,50, 179,245,226,283}},
        {"wild4",new[]{46,4,97,39, 183,251,229,287}},
        {"wild5",new[]{17,2,93,67, 187,240,237,278}},
        {"wild6",new[]{20,3,79,65, 184,240,230,278}},
        {"wild7",new[]{103,125,138,160, 138,125,172,159}},
        {"wild8",new[]{1,114,49,169, 300,119,349,175}},
        {"wild9",new[]{60,114,121,183, 190,110,250,179}},
        {"winning2",new[]{87,183,121,218, 202,91,243,130}},
        {"winning3",new[]{60,186,93,222, 204,129,242,166}},
        {"winning7",new[]{100,155,132,191, 179,155,210,189}},
        {"drag1",new[]{37,165,76,200, 186,188,219,224}},
        {"drag2",new[]{36,168,75,204, 170,197,208,232}},
        {"drag3",new[]{27,129,68,164, 192,218,223,255}},
        {"drag4",new[]{110,181,145,218, 244,152,285,188}},
        {"drag5",new[]{113,183,145,219, 243,160,281,195}},
        {"drag6",new[]{99,215,133,251, 254,117,295,154}},
        {"drag7",new[]{102,259,135,285, 196,259,228,286}},
        {"drag8",new[]{123,233,158,260, 176,233,211,260}},
        {"drag9",new[]{14,171,51,209, 291,165,325,204}}
    };
    // During the invitation the old palms have exactly the same colour
    // as the face. Follow the thumb and the gap at the bell independently.
    static bool Palm(string id,int x,int y,int side){
        if(id=="offer1") {
            if(side==1)x=308-x;
            return y>=243 && (x<=65 || y>=252) && (y<266 || x<62);
        }
        if(id=="offer2") {
            if(side==1)x=276-x;
            return y>=182 && y<209 && x<132 && y<=215-(x-106)*.54 &&
                (y<190||x<=119) && (y<202||x<=116) && (y>184||x>107);
        }
        if(id=="offer3"){
            if(side==1)x=311-x;
            return (y>=219||x<=49) && y>=215 && (y<241||x<56) && x<77;
        }
        return false;
    }
    static byte Byte(double v){return (byte)Math.Max(0,Math.Min(255,Math.Round(v)));}
    internal static BitmapSource Bind(string key,BitmapSource image){
        int[] regions;
        if(!hands.TryGetValue(key,out regions))return image;
        var source=new FormatConvertedBitmap(image,PixelFormats.Bgra32,null,0);
        int w=source.PixelWidth,h=source.PixelHeight;
        var data=new byte[w*h*4];source.CopyPixels(data,4*w,0);
        bool bare=key=="offer1"||key=="offer2"||key=="offer3";
        for(int region=0;region<regions.Length;region+=4){
            // These spread fingertips have only transparent space behind
            // them. Bind even the warm reflected highlights at their edges.
            bool openHand=(key=="wild5"||key=="wild6"||key=="wild8")&&region==0;
            var ids=new List<int>();
            var levels=new List<int>();
            for(int y=regions[region+1];y<Math.Min(h,regions[region+3]);y++)
            for(int x=regions[region];x<Math.Min(w,regions[region+2]);x++){
                int i=4*(y*w+x);
                int b=data[i],g=data[i+1],r=data[i+2];
                if(data[i+3]<60||g<58)continue;
                if(bare){
                    if(!Palm(key,x,y,region/4))continue;
                }else if(!openHand){
                    // Preserve dark contour lines and pink/white hair, lips
                    // and glass. Include shadow at the base of each finger.
                    bool knuckle=region==0&&(key=="wild2"||key=="wild3"||key=="wild4")
                        &&r<228&&r-g<48&&r-b<36&&b-g>=-3&&r-g>=4;
                    if(!knuckle&&(r-b>28||b-g<2||r-g<5||r>=237||r-g>42))continue;
                    if(key.StartsWith("sip")&&r>213)continue;
                    if(key.StartsWith("tipsy")&&r>205)continue;
                    if(key.StartsWith("wild")&&r>230)continue;
                }
                ids.Add(i);
                if(g>118)levels.Add((r+b+2*g)/4);
            }
            if(levels.Count==0)throw new InvalidOperationException("Unbound hand "+key);
            levels.Sort();
            double shade=levels[levels.Count/2];
            double light=key.StartsWith("tipsy")?195:key.StartsWith("sip")?200:207;
            foreach(int i in ids){
                double v=(data[i]+data[i+2]+2*data[i+1])*.25;
                double tone=v<shade?v*light/shade:light+(v-shade)*.93;
                double alpha=Math.Min(1,Math.Max(0,(v-56)/47));
                data[i]=Byte(data[i]*(1-alpha)+(tone+12)*alpha);
                data[i+1]=Byte(data[i+1]*(1-alpha)+(tone-7)*alpha);
                data[i+2]=Byte(data[i+2]*(1-alpha)+tone*alpha);
            }
        }
        var pass=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,data,4*w);
        pass.Freeze();return pass;
    }
}

#endif
