using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal sealed class Stage
{
    internal const int Width=252,Height=244,Center=126,Belt=162,Floor=235;
    readonly Portrait412 portrait;
    readonly Dictionary<string,BitmapSource> parts=new Dictionary<string,BitmapSource>();
    internal readonly Motion Live=new Motion();
    readonly DrawingGroup active=new DrawingGroup();
    internal readonly DrawingImage Picture;
    static Stream Open(string name){
        var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
        if(stream==null)throw new FileNotFoundException(name);
        return stream;
    }
    internal Stage(){
#if PET_BAKE
        using(var csv=new StreamReader(Open("anchors.csv"))){
            string line;
            while((line=csv.ReadLine())!=null){
                if(line.Length==0)continue;
                string key=line.Split(',')[0];
                using(var s=Open(key+".png")){
                    var bitmap=BitmapFrame.Create(s,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
                    parts.Add(key,Features411.Register(key,Gloves.Bind(key,bitmap)));
                }
            }
        }
#else
        // Entries with no texture use the common vector head and body rig.
        // Pieces are already registered, with glove colours baked in.
        using(var csv=new StreamReader(Open("parts.csv"))){
            string row;
            while((row=csv.ReadLine())!=null){
                if(row.Length==0)continue;
                string[] f=row.Split(',');
                int w=int.Parse(f[1]),h=int.Parse(f[2]);
                BitmapSource tile;
                if(f[3].Length==0){
                    tile=BitmapSource.Create(w,h,96,96,PixelFormats.Pbgra32,null,new byte[w*h*4],w*4);
                }else using(var s=Open(f[3])){
                    var png=BitmapFrame.Create(s,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
                    if(png.PixelWidth!=w||png.PixelHeight!=h)throw new InvalidDataException(f[0]+" texture size");
                    tile=new FormatConvertedBitmap(png,PixelFormats.Pbgra32,null,0);
                }
                tile.Freeze();
                parts.Add(f[0],tile);
            }
        }
#endif
        portrait=new Portrait412();
        Picture=new DrawingImage(active);
        Present("idle1");
    }
    internal IEnumerable<string> Names {get{return parts.Keys;}}
    static readonly Rect canvas=new Rect(0,0,Width,Height);
    static readonly RectangleGeometry edge=CanvasEdge();
    static RectangleGeometry CanvasEdge(){var rect=new RectangleGeometry(canvas);rect.Freeze();return rect;}
    internal void Draw(DrawingContext dc,string key,Motion motion){
        key=motion.HeldPose525??key;
        if(motion.SilhouetteMs>=0 || motion.C2Shadow){
            var pose=new DrawingGroup();
            Ink ink;
            using(var pass=pose.Open())ink=DrawPose(pass,key,motion);
            dc.PushClip(edge);dc.DrawDrawing(pose);
            var mask=new DrawingBrush(pose){ViewboxUnits=BrushMappingMode.Absolute,Viewbox=canvas,ViewportUnits=BrushMappingMode.Absolute,Viewport=canvas,Stretch=Stretch.Fill};
            mask.Freeze();
            if(motion.C2Shadow){
                // Fixed-width outline around the raised hand too, even at the centre.
                for(int i=0;i<4;i++){
                    dc.PushTransform(new TranslateTransform(i==0?1:i==1?-1:0,i==2?1:i==3?-1:0));
                    dc.PushOpacityMask(mask);dc.DrawRectangle(Brushes.Black,null,canvas);
                    dc.Pop();dc.Pop();
                }
            }else{
                dc.PushTransform(new ScaleTransform(1.009,1.009,126,123));
                dc.PushOpacityMask(mask);dc.DrawRectangle(Brushes.Black,null,canvas);
                dc.Pop();dc.Pop();
            }
            dc.PushOpacityMask(mask);
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(205,123,145)),null,canvas);
            dc.Pop();
            if(motion.C2Shadow)new Ink(dc,motion).ShadowC2(ink);else new Ink(dc,motion).Still419();
            dc.Pop();
        }else DrawPose(dc,key,motion);
    }
    Ink DrawPose(DrawingContext dc,string key,Motion motion){
        Pose p=motion.Body;
        dc.PushClip(edge);
        dc.DrawRectangle(Brushes.Transparent,null,canvas);
        dc.PushTransform(new TranslateTransform(Center+p.X,Belt+p.Y));
        var art=new Ink(dc,motion){Portrait=portrait};
        key=art.PoseFor(key);
        // Keep the same cheek, hairline and shoulder while pouring.
        // The glass, tilt and stream are animated in their source plane.
        var source=parts[key=="tipsy6"?"tipsy5":key];
        art.Tail();
        art.Leg(1);art.Leg(-1);
        dc.PushTransform(new RotateTransform(p.Lean));
        art.Costume(key,source,parts["idle1"]);
        dc.Pop();dc.Pop();dc.Pop();return art;
    }
    DrawingVisual surface;
    internal void Attach(DrawingVisual visual){surface=visual;Present("idle1");}
    internal void Present(string key){
        if(surface!=null){
            using(var target=surface.RenderOpen())Draw(target,key,Live);
            return;
        }
        using(var dc=active.Open())Draw(dc,key,Live);
    }
    internal static BitmapSource Render(int width,int height,Action<DrawingContext> draw){
        var v=new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.HighQuality);
        using(var dc=v.RenderOpen())draw(dc);
        var b=new RenderTargetBitmap(width*2,height*2,192,192,PixelFormats.Pbgra32);
        b.Render(v);b.Freeze();return b;
    }
    internal BitmapSource Snapshot(string key,Motion motion){
        return Render(Width,Height,dc=>Draw(dc,key,motion));
    }
    internal static void Save(BitmapSource image,string file){
        var png=new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(image));
        using(var stream=File.Create(file))png.Save(stream);
    }
    // Per-pixel alpha at the actual current pointer. Use the complete live
    // vector/raster drawing so a curled tail and the space under a heel differ.
    internal bool Hit(string key,double x,double y){
        if(x<0||y<0||x>=Width||y>=Height)return false;
        if(key==null)return Alpha(surface==null?active:surface.Drawing,x,y);
        var group=new DrawingGroup();using(var dc=group.Open())Draw(dc,key,Live);
        return Alpha(group,x,y);
    }
    static bool Alpha(Drawing g,double x,double y){
        var probe=Render(1,1,dc=>{dc.PushTransform(new TranslateTransform(-x,-y));dc.DrawDrawing(g);dc.Pop();});
        var sample=new byte[4];probe.CopyPixels(new Int32Rect(0,0,1,1),sample,4,0);return sample[3]>=48;
    }
    internal void Export(string dir){
        Directory.CreateDirectory(dir);
        foreach(var tag in parts.Keys)Save(Snapshot(tag,new Motion()),Path.Combine(dir,tag+".png"));
    }
}

