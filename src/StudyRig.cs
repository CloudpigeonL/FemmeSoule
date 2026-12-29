using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
internal sealed partial class Ink {
    // Register the original head on the fixed chin. Body coordinates are
    // independent of the head, so the shoulders can be brought in without
    // clipping the side locks or narrowing the eyes.
    internal void Costume(string key,BitmapSource image,BitmapSource idle){
        if(Sway!=null && Sway.On>0){Dance423(idle);return;}
        if(Pour425){Third425(idle);return;}
        if(LiveFace424 && arc==0 && (key.StartsWith("idle") || key.StartsWith("winning"))){
            Suit411(idle);Skirt(0);Sash();Head424();
            if(key.StartsWith("winning"))CaperArms411(key,image);
            return;
        }
        if(Toast419){PlayToast(idle);return;}
        if(arc!=0||key.StartsWith("tipsy")||key.StartsWith("wild")){Pour411(key,image,idle);return;}
        if(key.StartsWith("drag")||key.StartsWith("winning")){Caper411(key,image,idle);return;}
        if(acting||(key.StartsWith("offer") && key[5]>='5')){Sign411(key,image,idle);return;}
        if(key.StartsWith("idle")||key.StartsWith("eyes")){
            Look411(key,image,idle);
            Skirt(0);Sash();return;
        }
        if((key.StartsWith("offer") && key.Length==6 && key[5]>='1' && key[5]<='4')||key.StartsWith("sip")){
            Suit411(idle);
            Skirt(0);Sash();
            Visitor(key,image);
            return;
        }
        throw new InvalidOperationException("Missing costume pose: "+key);
    }
    void Suit411(BitmapSource idle){
        dc.PushTransform(new MatrixTransform(.641,0,0,.726,-153*.641,-134.0-2*.726));
        PetiteSuit(idle,new Rect(0,0,idle.PixelWidth,idle.PixelHeight),0,1,1);
        dc.Pop();
    }
    void Ears411(double degrees){
        dc.PushTransform(new MatrixTransform(.641,0,0,.726,-153*.641,-134.0-2*.726));
        dc.PushTransform(new RotateTransform(degrees,153,137));
        HopEars(0);
        dc.Pop();dc.Pop();
    }
    void PetiteSuit(BitmapSource image,Rect area,double nod,double fan,double length){
        double lag=1.8*Math.Sin(m.Time*2.46)+m.Trail*.69;
        double fall=m.Action=="wild"?Window(m.Elapsed,712,1000,1500,1890):0;
        if(fall>0)dc.PushTransform(new RotateTransform(29*fall,153,148));
        if(m.Action=="wild"){
            double swept=Window(m.C2Time,1430,1760,2990,3260);
            double trail=Window(m.C2Time,4080,4340,4470,5120);
            dc.PushTransform(new TranslateTransform(36*swept,9*trail));
            fan+=.13*trail;length-=.11*trail;
        }
        dc.PushTransform(new ScaleTransform(fan*.955,.722*length,153,106));
        for(int i=-1;i<=1;i+=2){
            dc.PushTransform(new MatrixTransform(i,0,lag*.009,1,153-lag*1.05,0));
            RearCurl();
            dc.Pop();
        }
        dc.Pop();
        if(m.Action=="wild")dc.Pop();
        if(fall>0)dc.Pop();
        if(rearArms419!=null){
            dc.PushTransform(new MatrixTransform(1/.641,0,0,1/.726,153,2+134/.726));
            rearArms419();dc.Pop();
        }
        if(sheet.StartsWith("sip")){
            dc.PushTransform(new MatrixTransform(1/.641,0,0,1/.726,153,2+134/.726));
            SleeveBase();
            dc.Pop();
        }
        if(m.Action=="wild")dc.PushTransform(new ScaleTransform(1,DrinkC2.Fold(m.C2Time),153,135.452/.726));
        dc.PushTransform(new ScaleTransform(.738,.502,153,148));
        HopShoulders(image,area,nod*1.87);
        if(m.Action=="wild")dc.Pop();
        dc.Pop();
    }
    void Sash(){
        Shape(0x332a34,Black,1.08,"M-16.9,-5.5 Q0,-3.86 16.9,-5.5 C16.2,-2.3 16.3,1.8 17.42,4.15 Q0,6.9 -17.42,4.15 C-16.3,1.8 -16.2,-2.3 -16.9,-5.5Z");
        Shape(0x443945,-1,0,"M-8,-4 Q-2,-3.53 6.9,-4 L7.2,4.08 Q0,4.76 -8,4.02Z");
        Shape(-1,0x6e5660,.64,"M-15.4,-4 Q0,-2.93 15.38,-4");
        for(int i=-1;i<=1;i+=2){
            Line(0x211923,.9,P(i*9.5,-3.7),P(i*9.7,4.1));
            for(int k=-1;k<=1;k++)Dot(0x1d1420,P(i*11.5,k*2.3),.68,.68);
        }
        Line(0x241723,2.03,P(0,-3.4),P(0,3.6));
        Line(0xc4b3bc,1.4,P(0,-3.4),P(0,3.6));
        Line(0xd1bdc6,1.28,P(-3.11,.03),P(3.11,.03));
    }
}
