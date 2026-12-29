#if PET_BAKE
using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// Rest-pose facial rig. Keep the hairline, jaw and chin fixed. Landmarks
// follow the projected eye line on a turn, including the intermediate blinks.
// Never move a hand-held prop or a cup sitting over the mouth.
internal static class Features411 {
    static double Ramp(double u){
        u=Math.Max(0,Math.Min(u,1));return u*u*(3-2*u);
    }
    internal static BitmapSource Register(string id,BitmapSource source){
        double x=153.5,y=105,lip=130,slope=0,width=1;
        switch(id){
            case "idle1":case "idle4":case "idle5":break;
            case "idle2":x=155;y=102;break;
            case "idle3":x=177;y=102;lip=134;break;
            case "idle8":x=157;y=109;lip=0;break;
            case "idle9":x=155;y=109;lip=133;break;
            case "idle6":x=140;y=122;lip=0;break;
            case "eyes1":x=129;y=91;slope=.19;lip=0;break;
            case "eyes2":x=158;y=81;lip=0;break;
            case "eyes3":x=197;y=85;slope=-.21;lip=0;break;
            case "eyes4":x=108;y=103;width=.75;lip=130;break;
            case "eyes6":x=213;y=99;width=.75;lip=125;break;
            case "eyes7":x=119;y=126;width=.78;lip=0;break;
            case "eyes8":x=165;y=130;lip=0;break;
            case "eyes9":x=194;y=126;width=.78;lip=0;break;
            case "offer1":case "offer3":x=155;y=id=="offer1"?116:109;lip=138;break;
            case "offer2":x=138;y=124;lip=144;break;
            case "offer4":x=166;y=94;lip=0;slope=.34;break;
            case "sip1":x=161;y=108;lip=137;break;
            case "sip9":x=160;y=118;lip=139;break;
            default:return source;
        }
        var s=new FormatConvertedBitmap(source,PixelFormats.Pbgra32,null,0);
        int w=s.PixelWidth,h=s.PixelHeight;
        var pixels=new byte[4*w*h];s.CopyPixels(pixels,w*4,0);
        var dst=(byte[])pixels.Clone();
        for(int j=48;j<Math.Min(157,h-2);j++)for(int i=(int)x-62;i<x+62;i++){
            double delta=i-x,dx=Math.Abs(delta)/width;
            double band=Ramp((58-dx)/17)*Ramp((22-Math.Abs(j-y-delta*slope))/12);
            double smile=lip==0?0:Ramp((25-dx)/11)*Ramp((11-Math.Abs(j-lip))/6);
            if(band+smile==0)continue;
            double drop=id=="eyes2"?5:id=="eyes1"||id=="eyes3"?3:y>121?0:2;
            double a=i+Math.Max(-1,Math.Min(1,delta*.105))*band, b=j-drop*band+smile;
            int l=(int)a,r=(int)b,at=(r*w+l)*4;
            double u=a-l,v=b-r;
            for(int z=0;z<4;z++,at++){
                double c=pixels[at]*(1-u)+pixels[at+4]*u;
                double d=pixels[at+4*w]*(1-u)+pixels[at+4*w+4]*u;
                dst[(j*w+i)*4+z]=(byte)(c+(d-c)*v+.5);
            }
        }
        var res=BitmapSource.Create(w,h,96,96,PixelFormats.Pbgra32,null,dst,4*w);
        res.Freeze();return res;
    }
}

#endif