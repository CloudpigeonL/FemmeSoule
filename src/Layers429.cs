using System;
using System.Windows;
using System.Windows.Media;

// Trace the parting, crescent forelock and asymmetrical tips in the supplied
// Standby_A_Blink, in the existing chibi head's local coordinate system.
internal sealed class Fringe429 {
    internal readonly DrawingGroup Image;
    static Brush Tint(int n){
        var b=new SolidColorBrush(Color.FromRgb((byte)(n>>16),(byte)(n>>8),(byte)n));
        b.Freeze();return b;
    }
    static void Fill(DrawingContext g,int color,string path){g.DrawGeometry(Tint(color),null,Geometry.Parse(path));}
    static void Stroke(DrawingContext g,int color,double width,string path){
        var p=new Pen(Tint(color),width){StartLineCap=PenLineCap.Round, EndLineCap=PenLineCap.Round, LineJoin=PenLineJoin.Round};
        g.DrawGeometry(null,p,Geometry.Parse(path));
    }
    internal Fringe429(){
        const string tips="M101.8,93 C103,78 108,69 118.2,57.8 C115,69.8 113.3,82.6 117.6,94.2 "+
          "C118.8,80 126.3,63.2 139.7,47.8 Q133,71 140.1,93.8 Q139,84.3 141,76.8 Q141.8,91.6 145.8,100.4 "+
          "Q153.6,101.1 163.6,100.6 Q166.3,83.4 164.1,66.8 Q168.6,78 169.1,92.7 "+
          "C172,79.5 171.4,59.1 169.9,50.2 C182.4,64.3 190,80.6 189.7,94.4 "+
          "Q195,76.8 189.6,61.2 Q201.7,77.3 204.2,94";
        const int rim=0x321724;
        Image=new DrawingGroup();
        using(var g=Image.Open()){
            var cut=Geometry.Parse(tips+" L211,87 Q207,28 153,25 Q99,28 96,87Z");
            g.DrawGeometry(Tint(0xcd7c91),null,cut);
            g.PushClip(cut);
            Fill(g,0xb96079,"M139.8,46 C133,72 141,91 148,101 L137,99 Q128,66 139.8,46Z "+
                "M117,97 Q113,64 146,35 Q126,59 118,99Z M166.7,44 Q172,62 168,98 L162,102 Q167,78 161,56Z "+
                "M176,55 C189,78 188,87 190,100 L195,81Z M101,95 Q103,67 130,44 Q112,65 109,89Z");
            Fill(g,0xe093a6,"M137,46 Q120,63 118.5,82 Q123,64 137,46Z M155,34 Q164,41 165.6,62 Q161,44 155,34Z "+
                "M171,45 Q186,58 188,76 Q184,60 171,45Z M149,88 Q154,95 161.6,96 L161.3,98 Q154,97 149,88Z");
            Fill(g,0xb45b74,"M151,31 C139,57 141,77 161.7,91 Q144,85 141.3,64 Q140.3,49 151,31Z");
            const string white="M152.1,30.6 C144.1,43.3 136.7,70.5 159.3,87.3 C153.1,74.6 147.9,54.1 152.1,30.6Z";
            Fill(g,0xeadce0,white);
            Fill(g,0xffeff1,"M150.4,39.7 Q144.6,55 150.9,70.7 Q147.3,52.3 150.4,39.7Z");
            Fill(g,0xc6b7c2,"M144.7,59.2 Q146.3,75.8 157.8,85.3 Q148.2,70.9 144.7,59.2Z");
            Stroke(g,rim,1.37,white);
            g.Pop();
            Stroke(g,rim,1.46,tips);
            Stroke(g,rim,1.55,"M117.9,58.8 Q124.7,43.9 133.4,34.4 M139.3,49 Q142.1,40.6 145.8,34.1 "+
                "M169.9,50.2 Q166.3,40.3 162.2,33 M189.6,61.2 Q185.9,50.2 181.8,43");
            Fill(g,rim,"M163.6,70 C162.6,65.2 161.2,57 160.7,55 Q160.4,53.2 162.2,54.3 Q164.7,59 165,72Z "+
                "M101.6,87 Q102,65 112.4,50 Q113.7,49.6 113.4,51.5 Q103,72 101.6,87Z "+
                "M204.5,89 Q203,62 193.9,49 Q192.6,48.7 192.9,50.6 Q201.7,66 204.5,89Z");
        }
        Image.Freeze();
#if PET_AUDIT
        Ink.AuditBuilds429++;
#endif
    }
}


internal sealed partial class Ink {
    // Contexts are local to the head pivot. Horns and long back hair precede
    // the head. The front-hair group is closed before any hands or props.
#if PET_AUDIT
    DrawingContext headParent429;
    DrawingGroup head429,hair429;
#endif
    double lift429,drift429;
#if PET_AUDIT
    internal static DrawingGroup AuditHead429,AuditHair429,AuditLock429;
    internal static int AuditBuilds429;
    internal static string AuditCel429;
    internal static int AuditFringes429;
    internal static void ResetLayers429(){AuditHead429=AuditHair429=null;AuditFringes429=0;}
    // Every draw operation in both groups must stay resolution independent.
    // The veil may appear only in the explicitly shaded expressions.
    internal static void AuditVector430(Drawing d,bool light){
        if(d is ImageDrawing)throw new InvalidOperationException("Raster source in portrait");
        var shape=d as GeometryDrawing;
        if(light&&shape!=null&&ReferenceEquals(shape.Brush,veil))
            throw new InvalidOperationException("Hush borrowed the stare shadow");
        var group=d as DrawingGroup;
        if(group!=null)foreach(var x in group.Children)AuditVector430(x,light);
    }
#endif
    void BeginHead429(){
#if PET_AUDIT
        if(headParent429!=null)throw new InvalidOperationException("Nested portrait");
        headParent429=dc;
        head429=new DrawingGroup();
        dc=head429.Open();
#endif
    }
    void BeginHair429(){
        // These brows belong to the face. They remain behind the fringe even
        // when a glance, a jump or a swallow moves the hair differently.
        double by=74.2+drop-lift429*.83;
        for(int s=-1;s<=1;s+=2){
            double xx=153+yaw414*6;
            double shy=bashfulBrow;
            double browY=by+shy*7.6;
            double gleeful=patBrow524;
            Arc(0x774152,1.14,P(xx+s*13,browY+1+6*shy-6*gleeful),P(xx+s*27,browY-4.2+8.5*shy+gleeful),P(xx+s*46,browY+6.3-5.9*shy-4*gleeful));
        }
#if PET_AUDIT
        dc.Close();
        head429.Freeze();
        headParent429.DrawDrawing(head429);
        hair429=new DrawingGroup();
        dc=hair429.Open();
#endif
        if((m.Action==null||m.PatLead525) && pitch414>0){
            // Underpaint the crown before the fringe moves down over the forehead.
            dc.PushTransform(new TranslateTransform(153+part,drop));
            Shape(0xcd7c91,-1,0,"M-39,25 Q0,14 39,25 L36,45 Q0,40 -36,45Z");
            dc.Pop();
        }
        // Lock the root to the parting and allow only the tips to trail.
        double rootX=153+part,rootY=29+drop;
        double bend=Limit(-3.75,3.75,drift429-.69*m.Trail);
        double rise=Limit(-6,23,lift429);
        double sy=1-rise/72;
        dc.PushTransform(new MatrixTransform(1,0,bend/72,sy,rootX-153-bend*29/72,rootY-sy*29));
        dc.DrawDrawing(Portrait.Fringe.Image);
        dc.Pop();
#if PET_AUDIT
        AuditFringes429++;
        AuditLock429=Portrait.Fringe.Image;
        AuditCel429=sheet;
#endif
    }
    void EndHair429(){
#if PET_AUDIT
        dc.Close();
        hair429.Freeze();
        dc=headParent429;headParent429=null;
        dc.DrawDrawing(hair429);
        AuditHead429=head429;AuditHair429=hair429;
#endif
    }
}
