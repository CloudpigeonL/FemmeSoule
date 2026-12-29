using System;
using System.Windows;
using System.Windows.Media;
using System.Collections.Generic;

// Drawing primitives shared by the articulated lower body. Every outline is
// rebuilt at the current joint positions, including the stitching and spots.
internal sealed partial class Ink
{
    DrawingContext dc;
    readonly Motion m;
    readonly Pose p;
    readonly double floor;
    internal Ink(DrawingContext dc,Motion m){
        this.dc=dc;this.m=m;p=m.Body;floor=Stage.Floor-Stage.Belt-p.Y;
    }
    static readonly Dictionary<int,Brush> colors=new Dictionary<int,Brush>();
    static readonly Dictionary<long,Pen> pens=new Dictionary<long,Pen>();
    static readonly Dictionary<string,Geometry> paths=new Dictionary<string,Geometry>();
    const int Black=0x130d13,Plum=0x241a21;
    static Brush ColorOf(int c){
        if(c<0)return null;
        Brush brush;
        if(!colors.TryGetValue(c,out brush)){
            brush=new SolidColorBrush(Color.FromRgb((byte)(c>>16),(byte)(c>>8),(byte)c));
            brush.Freeze();colors.Add(c,brush);
        }
        return brush;
    }
    static Pen Edge(int c,double w){
        if(c<0)return null;
        long k=(long)c*1000+(int)Math.Round(w*100);
        Pen pen;
        if(!pens.TryGetValue(k,out pen)){
            pen=new Pen(ColorOf(c),w){LineJoin=PenLineJoin.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};pen.Freeze();
            pens.Add(k,pen);
        }
        return pen;
    }
    static Point P(double x,double y){return new Point(x,y);}
    static double Mix(double a,double b,double u){return a+(b-a)*u;}
    static double Limit(double a,double b,double v){return Math.Max(a,Math.Min(b,v));}
    static Point Mix(Point a,Point b,double t){return a+(b-a)*t;}
    void Shape(int c,int edge,double w,string s){
        Geometry g;
        if(!paths.TryGetValue(s,out g)){g=Geometry.Parse(s);g.Freeze();paths.Add(s,g);}
        dc.DrawGeometry(ColorOf(c),Edge(edge,w),g);
    }
    void Paint(int c,int edge,double w,Point start,Action<StreamGeometryContext> rest)
    {
        var g=new StreamGeometry();
        using(var b=g.Open()){b.BeginFigure(start,c>=0,c>=0);rest(b);}
        g.Freeze();dc.DrawGeometry(ColorOf(c),Edge(edge,w),g);
    }
    static void C(StreamGeometryContext b,Point a,Point d,Point e){b.BezierTo(a,d,e,true,true);}
    static void Q(StreamGeometryContext b,Point a,Point d){b.QuadraticBezierTo(a,d,true,true);}
    static void To(StreamGeometryContext b,Point v){b.LineTo(v,true,true);}
    void Blob(int c,params Point[] v){
        Paint(c,-1,0,v[0],b=>{for(int i=1;i<v.Length;i++) To(b,v[i]);});
    }
    void Dot(int c,Point o,double a,double b){dc.DrawEllipse(ColorOf(c),null,o,a,b);}
    void Line(int c,double w,Point a,Point b){dc.DrawLine(Edge(c,w),a,b);}
    void Arc(int c,double w,Point a,Point b,Point e){Paint(-1,c,w,a,s=>Q(s,b,e));}

    // Four C1-continuous sections. Following the same material coordinate when
    // the tail moves keeps the mottling attached to the surface.
    struct Spine {
        public Point[] axis;
        public double[] rad;
        public Point At(double u,double v) {
            int k=Math.Min(3,(int)u);
            double t=u-k;
            Point a=axis[3*k],b=axis[3*k+1],c=axis[3*k+2],d=axis[3*k+3];
            Point r=Mix(a,b,t),s=Mix(b,c,t),z=Mix(c,d,t);
            Point l=Mix(r,s,t),h=Mix(s,z,t);
            Vector tangent=h-l;tangent.Normalize();
            double offset=Mix(rad[k],rad[k+1],t)*v;
            return Mix(l,h,t)+new Vector(-tangent.Y*offset,tangent.X*offset);
        }
    }
    public void Tail(){
        double time=m.Time, curl=Limit(-.24,1.19,m.Wave);
        if(m.Action=="hops"){
            // Carry the tip clear of the floor, then catch up to the hips
            // just after the peak and soften the last sweep.
            double emphasis=Hops.Weight(m.Elapsed);
            double tip=Beat(0,.33,.48,.25,.12,.39,.50);
            curl=Limit(-.24,1.19,Mix(curl,.32*curl+tip,emphasis));
        }
        double u=Math.Sin(1.94*time+.74);
        double v=Math.Sin(1.94*time-.12);
        double sway=Math.Sin(1.94*time-1.87);
        // Fold the root behind the pelvis as the hem gathers over a bent
        // knee. The free end keeps its own wave and its clearance above floor.
        double tuck=.86*Math.Max(0,p.Y)+.5*m.Flare+2.35*(p.L+p.R);
        // Keep the root inside the pelvis even when the apron turns away.
        // Only the outer two sections are free to swing past the silhouette.
        double l=-10.7+1.05*u+.12*m.Cloth.Wind;
        double b=Math.Max(14.4,17.6+1.6*u-1.5*m.Float-.48*tuck);
        double j=27.2+1.55*v+.31*m.Trail-3.9*curl-.79*tuck;
        double x=73+8*sway+17*curl-p.X*.67;
        double y=Limit(14,floor-16,58-33*curl+2.4*v);
        double tx=x-25+9.3*Math.Sin(time*2.4-2.2);
        double ty=Limit(12,floor-3.5,y+17-5*curl+3.4*sway);
        double rise=10.1+curl*1.55;
        var path=new Spine{axis=new[]{
            P(1,10),P(-6,11),P(l,b-6),P(l,b),
            P(l,b+6),P(-9,j-3.5+4.64*curl),P(1,j),
            P(15,j+4.9-6.5*curl),P(x-6.4,y-rise),P(x,y),
            P(x+6.4,y+rise),P(tx+12,ty+2+8.6*curl-5.8*Math.Sin(3.37*time)),P(tx,ty)
        },rad=new[]{8.6,8.1,7.85,5.45,.07}};
        Func<double,double,Point> a=path.At;
        Action<StreamGeometryContext,double,double,double> run=(ctx,from,to,edge)=>{
            int n=(int)Math.Ceiling(Math.Abs(to-from)*13);
            for(int i=1;i<=n;i++)To(ctx,a(Mix(from,to,i/(double)n),edge));
        };
        Paint(0x564550,Black,1.23,a(0,-1),ctx=>{run(ctx,0,4,-1);run(ctx,4,0,1);});
        Paint(0x3d313b,-1,0,a(.05,.935),ctx=>{
            run(ctx,.05,3.58,.93);
            Q(ctx,a(3.12,.25),a(2.92,.26));
            C(ctx,a(2.71,.49),a(2.65,-.4),a(2.22,-.12));
            C(ctx,a(1.88,.22),a(1.63,.09),a(1.39,-.17));
            Q(ctx,a(1.04,-.46),a(.05,.1));
        });
        Paint(0xaf919f,-1,0,a(3.09,-.86),ctx=>{
            run(ctx,3.09,3.9,-.81);run(ctx,3.9,3.43,.65);
            Q(ctx,a(3.27,.62),a(3.32,-.05));To(ctx,a(3.22,.22));To(ctx,a(3.16,-.47));
            Q(ctx,a(3.11,-.1),a(3.09,-.86));
        });
        Paint(0x856d7e,-1,0,a(.66,-.88),ctx=>{
            run(ctx,.66,1.37,-.89);
            Q(ctx,a(1.26,-.15),a(1.21,-.5));To(ctx,a(1.12,-.43));To(ctx,a(1.06,-.65));
            Q(ctx,a(.91,-.14),a(.91,-.49));To(ctx,a(.81,-.3));
        });
        Paint(0x887282,-1,0,a(2.41,-.85),ctx=>{
            run(ctx,2.41,2.97,-.89);
            To(ctx,a(2.94,-.1));Q(ctx,a(2.76,.04),a(2.75,-.47));
            Q(ctx,a(2.71,-.16),a(2.62,-.53));To(ctx,a(2.49,-.42));
        });
        Blob(0x947d8b,a(1.22,-.24),a(1.16,.19),a(1.08,.18),a(1.12,-.08));
        Blob(0xad90a0,a(1.38,-.68),a(1.47,-.51),a(1.43,-.2),a(1.37,-.3));
        Blob(0xa38695,a(2.94,.15),a(3.04,.04),a(3.09,.46),a(3,.56));
        Blob(0xd3b1bc,a(3.12,-.84),a(3.22,-.64),a(3.18,-.04),a(3.10,-.42));
        Dot(0x927888,a(.97,.09),1.45,1.87);
    }
}
