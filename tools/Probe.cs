using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Globalization;
using System.Threading;
using System.Linq;
using System.Collections.Generic;
internal static class Probe {
    internal static readonly double[] Sock=new double[2];
    static readonly Brush bg=new SolidColorBrush(Color.FromRgb(250,242,239));
    static readonly Typeface font=new Typeface("Segoe UI");
    static void Label(DrawingContext dc,string text,int x,int y){
        dc.DrawText(new FormattedText(text,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,font,6.7,Brushes.Black,1),new Point(x,y));
    }
    static Matrix head;
    static readonly byte[] solo=new byte[504*488*4];
    // Compare two renders on exactly the same body clock. Measure contact
    // against the actual pink hair excluding the horns, and test that the
    // player layer is clear of the face, rather than testing a static box.
    static string Contact427(Stage stage,Motion motion,string key,byte[] full,int t,int frame){
        Ink.OmitPlayer427=true;
        try{stage.Snapshot(key,motion).CopyPixels(solo,2016,0);}
        finally{Ink.OmitPlayer427=false;}
        int a=0,b=0,changed=0,lowest=0,onSkin=0,face=0;
        for(int j=0;j<full.Length;j+=4){
            if(full[j]==solo[j]&&full[j+1]==solo[j+1]&&full[j+2]==solo[j+2]&&full[j+3]==solo[j+3])continue;
            int x=j/4%504,y=j/4/504;
            changed++;lowest=Math.Max(lowest,y);
            if(y>=166&&Math.Abs(x-252)<=84)face++;
            if(solo[j+2]==233&&solo[j+1]==157&&solo[j]==165)onSkin++;
            if(solo[j+3]==255 && solo[j+2]>155 && solo[j+2]>solo[j+1]+52 && full[j+1]>=182 && full[j+3]==255){
                if(x<252)a++;else b++;
            }
        }
        if(onSkin!=0||face>0)throw new Exception("Gloves approach face at "+t+" skin="+onSkin+" face="+face+" lowest="+lowest);
        if(t>=940&&t<=3080&&a+b<120)throw new Exception("No crown contact at "+t+" "+a+" "+b);
        if((t<=155||t>=3725)&&changed!=0)throw new Exception("Stray hand ink "+t);
        return String.Join(",",frame,t,Ink.PlayerHands427,a+b,changed,lowest,onSkin);
    }
    static int jawCount;
    internal static string RegisterLook(Stage stage,Motion motion,string key,int frame){
        var group=new DrawingGroup();
        using(var dc=group.Open())stage.Draw(dc,key,motion);
        jawCount=0;Register(group,Matrix.Identity);
        if(jawCount!=1)throw new Exception("Expected one jaw in "+key);
        var socket=head.Transform(new Point(0,148));
        var waist=new Point(Stage.Center+motion.Body.X,Stage.Belt+motion.Body.Y);
        var expected=new RotateTransform(motion.Body.Lean,waist.X,waist.Y).Transform(waist+new Vector(0,-135.452+.726*148));
        if((socket-expected).Length>.001)throw new Exception("Displaced chin "+(socket-expected).Length);
        var data=new byte[504*488*4];var pic=stage.Snapshot(key,motion);
        pic.CopyPixels(data,504*4,0);
        int first=3;while(first<data.Length&&data[first]<40)first+=4;
        return AuditAlpha(data,frame,key,(first/4)/504,(int)Math.Round(2*waist.X),(int)Math.Round(2*waist.Y));
    }
    static void Register(Drawing drawing,Matrix world){
        var group=drawing as DrawingGroup;
        if(group!=null){
            if(group.Transform!=null)world.Prepend(group.Transform.Value);
            foreach(var child in group.Children)Register(child,world);
            return;
        }
        var ink=drawing as GeometryDrawing;
        if(ink==null||ink.Pen==null||Math.Abs(ink.Pen.Thickness-1.66)>.001)return;
        var b=ink.Geometry.Bounds;
        if(Math.Abs(b.Left+63)>.01||Math.Abs(b.Top-99)>.01||Math.Abs(b.Width-126)>.01||Math.Abs(b.Height-49)>.01)return;
        head=world;jawCount++;
    }
    static int[] queue=new int[504*488];
    static bool[] solid=new bool[504*488];
    static int[] neighbors={1,-1,504,-504,505,503,-503,-505};
    static string AuditAlpha(byte[] data,int frame,string cel,int top,int cx,int cy){
        int largest=0,sum=0,holes=0,px=0,py=0;
        for(int i=0;i<solid.Length;i++){
            solid[i]=data[4*i+3]>=40;
            if(solid[i])sum++;
        }
        for(int j=0;j<solid.Length;j++)if(solid[j]){
            int n=1;queue[0]=j;solid[j]=false;
            for(int k=0;k<n;k++)foreach(int d in neighbors){
                int a=queue[k]+d;
                if(a>=0&&a<solid.Length&&solid[a]){solid[a]=false;queue[n++]=a;}
            }
            largest=Math.Max(n,largest);
        }
        // Follow the actual jaw drawing in the retained scene, not the
        // waist axis or the tip of a lifted glass. Keep the old count too.
        int offAxis=0;
        for(int y=top+58;y<=top+153;y++)for(int x=cx-47;x<=cx+47;x++)
            if(data[(y*504+x)*4+3]<100)offAxis++;
        double w=2*head.Transform(new Vector(1,0)).Length,h=2*head.Transform(new Vector(0,1)).Length;
        Point chin=head.Transform(new Point(0,148));
        int skin=0,patch=0,matched=0;
        bool alert=cel=="idle2"||cel=="idle3"||cel=="drag7";
        var inverse=head;inverse.Invert();
        for(int y=(int)(2*chin.Y)-220;y<2*chin.Y+4;y++)for(int x=(int)(2*chin.X)-165;x<=2*chin.X+165;x++){
            Point q=inverse.Transform(new Point((x+.5)/2,(y+.5)/2));
            if(Math.Abs(q.X)>48||q.Y<36||q.Y>129)continue;
            if(x<0||x>=504||y<0||y>=488)throw new Exception("Face cropped "+frame);
            int j=(y*504+x)*4;
            if(q.Y>82&&data[j]==165&&data[j+1]==157&&data[j+2]==233&&data[j+3]==255)skin++;
            if(alert||cel=="idle1"){
                bool bridge=Math.Abs(q.X)<3 && q.Y>=107&&q.Y<=114;
                bool cheeks=Math.Abs(q.X)>15&&Math.Abs(q.X)<20&&q.Y>124&&q.Y<129;
                if(bridge||cheeks){
                    patch++;
                    if(data[j]==165&&data[j+1]==157&&data[j+2]==233&&data[j+3]==255)matched++;
                }
            }
            if(data[j+3]<100){holes++;px=x;py=y;}
        }
        int belt=0;
        for(int y=cy-5;y<=cy+18;y++)for(int x=cx-29;x<=cx+29;x++)if(data[(y*504+x)*4+3]<100)belt++;
        return String.Join(",",frame,cel,sum-largest,holes,px,py,belt,offAxis,jawCount,w.ToString("F5"),h.ToString("F5"),(2*chin.X).ToString("F2"),(2*chin.Y).ToString("F2"),skin,patch,matched);
    }
    [STAThread] static void Main(string[] args){
        try{Run(args);}catch(Exception e){
            for(;e!=null;e=e.InnerException){Console.Error.WriteLine(e.GetType().Name);try{Console.Error.WriteLine(e.Message);}catch{} Console.Error.WriteLine(e.StackTrace);}
            Environment.ExitCode=1;
        }
    }
    static void Run(string[] args){
        Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
        string tag="qa/"+args[0];bool full=args[3]=="1";int step=int.Parse(args[2]);
        Directory.CreateDirectory(tag);
        var names=args[1]=="all"?new[]{"rest","blink","smile","notice","eyes"}.Concat(Choreography.Demo.Where(k=>k!="pat")).Concat(new[]{"left","hang","right","land","pat"}).ToArray():args[1].Split(',');
        var meta=new List<string>{"frame,action,ms,key,cel,left,top,right,bottom,air,x,y,lean,sockL,sockR"};
        var clips=new List<string>();
        var touch=new List<string>();
        var alpha=new List<string>{"frame,cel,detached,inner,x,y,belt,offAxis,jaws,scaleX,scaleY,chinX,chinY,skin,sampled,matched,action,sha256"};
        int from=args.Length>4?int.Parse(args[4]):0,until=args.Length>5?int.Parse(args[5]):int.MaxValue;
        var stage=new Stage();var m=new Motion();int i=0,now=0;
        var list=new List<BitmapSource>();var labels=new List<string>();
        var data=new byte[504*488*4];
        string lastSaved=null;
        foreach(var name in names){
            string act=name=="rest"||name=="eyes"?null:name=="hang"?"right":name;
            int g=0;
            var seq=name=="eyes"?new[]{"eyes5","eyes1","eyes2","eyes3","eyes6","eyes9","eyes8","eyes7","eyes4","eyes5"}.Select(k=>new Beat(k,260)).ToArray():
                name=="hang"?new[]{new Beat("drag7",620)}:name=="rest"?new[]{new Beat("idle1",1520)}:Choreography.Clips[act];
            int start=i,len=seq.Sum(k=>k.Duration);
            int prev=-500;string last=null;
            for(int t=0;t<len;t+=20,now+=20){
                while(g+1<seq.Length&&t>=seq.Take(g+1).Sum(k=>k.Duration))g++;
                string key=seq[g].Frame;
                m.Update(act,t,now,false,name=="hang");
                var ink=new Ink(null,m);string cel=ink.PoseFor(key);
                string mark=cel+"-"+ink.Take;
                if(!full&&last==mark&&t-prev<step)continue;
                prev=t;last=mark;
                if(i<from||i>=until){i++;continue;}
                if(full&&i%60==0){GC.Collect();GC.WaitForPendingFinalizers();}
                if(tag=="qa/alpha"||tag=="qa/local"){
                    var group=new DrawingGroup();
                    using(var dc=group.Open())stage.Draw(dc,key,m);
                    jawCount=0;Register(group,Matrix.Identity);
                    if(jawCount!=1)throw new Exception("Expected one jaw in "+cel+" frame "+i+", got "+jawCount);
                }
                Ink.ResetLayers429();Ink.PlayerHands427=0;
                var pic=stage.Snapshot(key,m);
                if(Ink.AuditFringes429!=1 || Ink.AuditBuilds429!=1 || Ink.AuditHair429==null || Ink.AuditHead429==null ||
                   !Ink.AuditLock429.IsFrozen || !Ink.AuditHair429.IsFrozen || !Ink.AuditHead429.IsFrozen ||
                   !Ink.AuditHair429.Children.OfType<DrawingGroup>().Any() || ReferenceEquals(Ink.AuditHead429,Ink.AuditHair429))
                    throw new Exception("Hair pass "+name+" "+t+" "+Ink.AuditFringes429);
                if(tag=="qa/alpha" && (i==0 || i==79 || i==101 || i==147 || i==224 || i==357 || i==424 || i==511 || i==602 || i==697 || i==951 || i==1159 || i==1347 || i==1615 || i==1688 || i==1803 || i==1948 || i==2062 || i==2355 || i==2834 || i==2856 || i==2885 || i==2910 || i==3013))
                    Stage.Save(pic,tag+"/"+i.ToString("D4")+".png");
                if(tag=="qa/samples" || (tag=="qa/alpha" && (i==0 || (name=="pat" && t==1660) || (name=="eyes" && t==840) || (name=="hops" && t==680)))){
                    string basename=tag+"/"+i.ToString("D4")+"-"+name+"-"+Ink.AuditCel429;
                    foreach(string layer in new[]{"head","hair","lock","both"}){
                        var separated=Stage.Render(208,162,d=>{
                            d.PushTransform(new TranslateTransform(-49,1));
                            if(layer=="head"||layer=="both")d.DrawDrawing(Ink.AuditHead429);
                            if(layer=="hair"||layer=="both")d.DrawDrawing(Ink.AuditHair429);
                            if(layer=="lock")d.DrawDrawing(Ink.AuditLock429);
                            d.Pop();
                        });
                        Stage.Save(separated,basename+"-"+layer+".png");
                    }
                }
                Ink.AuditVector430(Ink.AuditHead429,name=="hush");
                Ink.AuditVector430(Ink.AuditHair429,false);
                int expectedHands=name=="pat"&&t>155&&t<3725?1:0;
                if(Ink.PlayerHands427!=expectedHands)throw new Exception("Incorrect hand count "+name+" "+t);
                pic.CopyPixels(data,2016,0);
                if(tag=="qa/local"){
                    var inv=head;inv.Invert();
                    var crop=Stage.Render(132,100,dc=>{dc.PushTransform(new TranslateTransform(66,-50));dc.PushTransform(new MatrixTransform(inv));dc.DrawImage(pic,new Rect(0,0,252,244));dc.Pop();dc.Pop();});
                    Stage.Save(crop,tag+"/"+i.ToString("D4")+".png");meta.Add(i+","+name+","+t+","+key+","+cel);i++;continue;
                }
                int x0=504,y0=488,x1=0,y1=0;
                for(int j=3;j<data.Length;j+=4)if(data[j]>=40){
                    int x=(j/4)%504,y=(j/4)/504;
                    x0=Math.Min(x,x0);x1=Math.Max(x,x1);y0=Math.Min(y,y0);y1=Math.Max(y,y1);
                }
                if(x0<2||x1>501||y0<2||y1>485)Console.WriteLine("EDGE "+i+" "+name+" "+t+" "+cel+" "+x0+","+y0+"-"+x1+","+y1);
                if(tag=="qa/alpha"){
                    if(x0<2||x1>501||y0<2||y1>485)throw new Exception("edge "+i);
                    if(name=="pat")touch.Add(Contact427(stage,m,key,data,t,i));
                    string stats=AuditAlpha(data,i,cel,y0,(int)Math.Round(252+2*m.Body.X),(int)Math.Round(324+2*m.Body.Y));
                    string hash;
                    using(var sha=System.Security.Cryptography.SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(data)).Replace("-","");
                    alpha.Add(stats+","+name+","+hash);
                    if(name=="hush"||name=="watch"||name=="eyes"||name=="bow"||name=="notice"||name=="hops"||name=="deal"||name=="pistols"||name=="dance"||name=="pat"||i%7==0||lastSaved!=cel||name=="wild"||name=="sip"||name=="tipsy"||(name=="dizzy"&&(t<1300||t>9720))){
                        Stage.Save(pic,tag+"/"+i.ToString("D4")+".png");
                    }
                    lastSaved=cel;
                }else{
                    var flat=Stage.Render(252,244,dc=>{dc.DrawRectangle(bg,null,new Rect(0,0,252,244));dc.DrawImage(pic,new Rect(0,0,252,244));});
                    Stage.Save(flat,tag+"/"+i.ToString("0000")+".png");
                    if(!full){list.Add(flat);labels.Add(i.ToString("0000")+"  "+cel+" "+t);}
                }
                meta.Add(String.Format("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9:F3},{10:F2},{11:F2},{12:F2},{13:F3},{14:F3}",i,name,t,key,cel,x0,y0,x1,y1,m.Body.Air,m.Body.X,m.Body.Y,m.Body.Lean,Sock[0],Sock[1]));
                
                i++;
            }
            clips.Add(name+","+start+","+(i-start));Console.WriteLine(clips.Last());
        }
        if(tag=="qa/alpha"){
            if(from==0)File.WriteAllText(tag+"/contact.csv","frame,ms,hands,crownPixels,changed,lowest,onSkin"+Environment.NewLine);
            if(touch.Count>0)File.AppendAllLines(tag+"/contact.csv",touch);
            if(from==0)File.WriteAllLines(tag+"/transparency.csv",alpha);
            else File.AppendAllLines(tag+"/transparency.csv",alpha.Skip(1));
        }
        if(from==0)File.WriteAllLines(tag+"/frames.csv",meta);
        else File.AppendAllLines(tag+"/frames.csv",meta.Skip(1));
        File.WriteAllLines(tag+"/clips.csv",clips);
        if(!full&&list.Count>0){
            int cols=Math.Min(6,list.Count),rows=(list.Count+cols-1)/cols;
            Stage.Save(Stage.Render(126*cols,135*rows,dc=>{
                dc.DrawRectangle(bg,null,new Rect(0,0,126*cols,135*rows));
                for(int k=0;k<list.Count;k++){
                    int x=126*(k%cols),y=135*(k/cols);
                    dc.DrawImage(list[k],new Rect(x,y,126,122));
                    Label(dc,labels[k],x+16,y+123);
                }
            }),tag+".png");
        }
    }
}
