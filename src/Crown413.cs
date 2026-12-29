using System;
using System.Windows;
using System.Windows.Media;

// Head space is defined by the parting and the line between the horn roots.
// The curls, ear joints, jaw and eyes keep their own original coordinates.
internal sealed partial class Ink {
    Matrix crown;
    double part,drop;
    void Skull(double x,double y=0,double angle=0,double offset=0,double pitch=0,double size=1,double height=1){
        crown=Matrix.Identity;crown.Scale(size,height);crown.Rotate(angle);crown.Translate(x,y);
        part=offset;drop=pitch;
    }
    void LocateCrown(){
        if(model){Skull(153,0,0,yaw414*6,pitch414*5.2);return;}
        switch(sheet){
        case "eyes5":case "idle1":case "idle4":case "idle5":Skull(153);break;
        case "idle2":case "idle9":Skull(155);break;
        case "idle3":Skull(177);break;
        case "idle6":Skull(140,1,0,0,10);break;
        case "idle7":Skull(130,2,0,0,29,1.02,1.17);break;
        case "idle8":Skull(157);break;
        case "eyes1":Skull(167,2,6,-11,0);break;
        case "eyes2":Skull(158,1,0,0,-2,1.04);break;
        case "eyes3":Skull(150,2,-7,12,0);break;
        case "eyes4":Skull(145,1,1,-19,0);break;
        case "eyes6":Skull(165,1,-2,19,0);break;
        case "eyes7":Skull(125,3,-5,-13,11);break;
        case "eyes8":Skull(164,2,0,0,12);break;
        case "eyes9":Skull(177,2,3,17,11);break;
        case "sip1":Skull(158,1);break;
        case "sip2":Skull(158,1);break;
        case "sip3":Skull(157,1);break;
        case "sip4":Skull(153,2,-6,2,1,1.03);break;
        case "sip5":Skull(162,1);break;
        case "sip6":Skull(164,1);break;
        case "sip7":Skull(167,1,0,0,-2);break;
        case "sip8":case "sip9":Skull(159,1);break;
        case "tipsy1":Skull(144,3,-6,5,-2);break;
        case "tipsy2":Skull(169,9,11,3,4,1.01,1.02);break;
        case "tipsy3":Skull(153,2);break;
        case "tipsy4":Skull(153,1);break;
        case "tipsy5":case "tipsy6":Skull(156,1,0,0,-2);break;
        case "tipsy7":Skull(154);break;
        case "tipsy8":Skull(152);break;
        case "tipsy9":Skull(154);break;
        case "offer1":Skull(154,1);break;
        case "offer2":Skull(138,1);break;
        case "offer3":Skull(155,1);break;
        case "offer4":Skull(187,7,12,2);break;
        case "offer5":Skull(174,8,12,4,2);break;
        case "offer6":Skull(179,5,9,4,0);break;
        case "offer7":Skull(187,15,17,8,-3);break;
        case "offer8":Skull(180,15,17,8,-3);break;
        case "offer9":Skull(176,13,16,6,-2);break;
        case "winning2":Skull(101,16,-19,-4);break;
        case "winning3":Skull(173,11,15,2);break;
        case "winning7":Skull(154,1);break;
        case "wild1":Skull(79,28,-23,2,0,1,1.02);break;
        case "wild2":Skull(177,8,19,0);break;
        case "wild3":Skull(225,37,34,0,0,.99,.94);break;
        case "wild4":Skull(224,42,34,0,0,.99,.94);break;
        case "wild5":Skull(216,26,32,0,0,1,.94);break;
        case "wild6":Skull(206,21,32,0,0,1,.94);break;
        case "wild7":Skull(132,2,0,0,1,1.04);break;
        case "wild8":Skull(175,2,0,0,-1,1.05);break;
        case "wild9":Skull(128,7,-13,0,-2,1.04);break;
        case "drag1":case "drag2":Skull(149,1,2,-4,3);break;
        case "drag3":Skull(145,1,2,-4,3);break;
        case "drag4":case "drag5":Skull(169,1,-4,5,1);break;
        case "drag6":Skull(165,1,-4,5,1);break;
        case "drag7":Skull(160,1);break;
        case "drag8":Skull(163,3,0,0,5);break;
        case "drag9":Skull(162,1,-2);break;
        default:throw new InvalidOperationException("Crown "+sheet);
        }
    }
    // Horn shapes never deform. The animated transforms are applied by StartHead.
    static readonly DrawingGroup[] horns=new DrawingGroup[2];
    static readonly System.Collections.Generic.Dictionary<string,Geometry> earCuts=
        new System.Collections.Generic.Dictionary<string,Geometry>();
    void Horn413(bool white){
        int side=white?1:0;
        var cached=horns[side];
        if(cached==null){
            cached=new DrawingGroup();
            var parent=dc;
            try{using(var pass=cached.Open()){dc=pass;BuildHorn413(white);}}
            finally{dc=parent;}
            cached.Freeze();horns[side]=cached;
        }
        dc.DrawDrawing(cached);
    }
    void BuildHorn413(bool white){
        int ink=0x22151f;
        Shape(white?0x968997:0x39313c,ink,1.94,"M38,18 C53,1 75,-5 88,9 C98,20 98,37 89,46 Q87,31 77,30 Q69,28 61,45Z");
        Shape(white?0x796e81:0x27202b,-1,0,"M42,17 Q53,9 63,8 Q50,16 61,25 Q81,17 89,31 Q92,34 94,32 Q93,39 89.8,42 C86,26 73,22 61,42Z");
        Shape(white?0xb3a6b6:0x544956,-1,0,"M50,12 Q75,-8 88,13 Q74,2 62,10Z");
        Arc(white?0xc7b7c6:0x766473,1.21,P(67,4),P(82,11),P(84,29));
        Arc(white?0x716174:0x211b25,1.14,P(55,9),P(69,14),P(72,30));
        Arc(white?0xb8aaba:0x5c505d,1.28,P(88,13),P(90,18),P(94,21));
        Arc(white?0x584657:0x1f1620,1.21,P(86,31),P(90,32),P(94,29));
    }
    void StartHead(){
        LocateCrown();
        dc.PushTransform(new ScaleTransform(registered?1:1.078,1,crown.OffsetX,0));
        dc.PushTransform(new MatrixTransform(crown));
        for(int side=-1;side<=1;side+=2){
            dc.PushTransform(new ScaleTransform(side*.925,1));
            Horn413(side>0);
            dc.Pop();
        }
        dc.Pop();
        // Underpaint the temples so a turn cannot expose the desktop
        // between the receding fringe and the new silhouette.
        dc.PushTransform(new MatrixTransform(crown));
        Shape(0xcd7c91,-1,0,"M-74,84 C-77,-13 77,-13 74,84 Q0,50 -74,84Z");
        dc.Pop();
    }
    void EarCut(){
        LocateCrown();
        // LocateCrown sets a fixed matrix per source pose or the common
        // model registration. The animated parts are outside this clip.
        string id=model?"model:"+sheet:sheet;
        Geometry stored;
        if(earCuts.TryGetValue(id,out stored)){dc.PushClip(stored);return;}
        bool bank=Overhead;
        Geometry cut=Geometry.Parse(bank?"M-97,91 L-71,62 -59,45 -46,31 -24,19 H35 L56,47 67,77 84,116 V330 H-97Z":
            "M-400,70 H-70 L-58,46 -34,20 H34 L58,46 70,70 H400 V460 H-400Z").Clone();
        cut.Transform=new MatrixTransform(crown);
        string ears=null;
        switch(sheet){
        case "winning2":ears="M156,40 H207 V0 H340 V121 H177Z";break;
        case "drag8":ears="M-4,-6 H66 V48 H266 V-6 H335 V135 H-4Z";break;
        }
        if(sheet=="winning3"){
            cut=Geometry.Parse("M-6,46 H115 L147,29 173,28 193,41 214,82 246,79 V55 H342 V231 H-6Z");
        }else if(ears!=null)cut=new CombinedGeometry(GeometryCombineMode.Union,cut,Geometry.Parse(ears));
        cut.Freeze();earCuts.Add(id,cut);dc.PushClip(cut);
    }
    bool Overhead{get{return sheet=="wild3"||sheet=="wild4"||sheet=="wild5"||sheet=="wild6";}}
    void EndHead(){
        if(registered&&Overhead)PourExpression();
        Finish414();
        dc.PushTransform(new MatrixTransform(crown));
        const int ink=0x24141e;
        // The top is one continuous arc. The split starts inside that arc.
        for(int side=-1;side<=1;side+=2){
            dc.PushTransform(new ScaleTransform(side,1));
            double a=part*side;
            Point center=P(a,26+drop);
            Paint(0xcd7c91,-1,0,P(-.65,4),g=>{
                C(g,P(46,4),P(79,34),P(83,76));
                Q(g,P(85,91),P(98,98));
                Q(g,P(78,106),P(68,87));
                C(g,P(52,69),P(65,47),P(29+.7*a,40+drop*.67));
                Q(g,P(12+a,34+drop),center);To(g,P(-.65,21));});
            Shape(0xb8617b,-1,0,"M75,58 Q84,90 95,97 Q75,102 66,77Z");
            Shape(0xf9d4df,-1,0,"M74,82 Q80,95 94,98 Q81,101 74,92Z");
            Paint(-1,ink,1.92,P(0,4),g=>{
                C(g,P(46,4),P(79,34),P(83,76));
                Q(g,P(85,91),P(98,98));Q(g,P(78,106),P(68,87));});
            Shape(0xd98599,-1,0,"M31,13 Q53,19 65,41 Q53,29 43,28Z");
            Shape(0xe89eac,-1,0,"M50,26 Q56,29 58,33 Q53,32 50,26Z M59,35 Q63,37 64,41 Q60,40 59,35Z");
            dc.Pop();
        }
        for(int side=-1;side<=1;side+=2){
            dc.PushTransform(new ScaleTransform(side,1));
            double a=part*side;
            Point center=P(a,26+drop);
            Paint(0xcd7c91,-1,0,P(a-.8,30+drop),g=>{
                Q(g,P(24+a,33+drop),P(41+.7*a,49+drop*.75));
                To(g,P(58,48+drop*.6));To(g,P(35,22+drop*.6));To(g,P(a-.8,18+drop));});
            Paint(0xb65f77,-1,0,center,g=>{
                C(g,P(6+a,8+drop),P(21+a,13+drop),P(40+a*.7,44+drop*.76));
                Q(g,P(25+a,28+drop),center);});
            Paint(0xdb899b,ink,1.37,P(a+1,26+drop),g=>{
                Q(g,P(4+a,4+drop),P(17+a,16+drop));
                Q(g,P(28+a*.8,24+drop),P(38+.69*a,44+drop*.8));
                Q(g,P(24+.9*a,25+drop),P(a+1,26+drop));});
            Paint(0x95495e,-1,0,P(a+2,26+drop),g=>{Q(g,P(a+8,12+drop),P(31+.77*a,34+drop*.9));Q(g,P(15+a,24+drop),P(a+2,26+drop));});
            if((m.Action==null||m.PatLead525) && pitch414>0){
                dc.PushOpacity(Math.Min(1,2*pitch414));
                Arc(ink,1.28,P(38+.69*a,44+drop*.8),P(24+.9*a,25+drop),P(a+1,26+drop));
                dc.Pop();
            }
            Arc(0x341924,1.3,P(a+3,25+drop),P(a+9,12+drop),P(27+.81*a,29+drop));
            dc.Pop();
        }
        dc.Pop();
        // Close the overlap with a tapered lock on top of the cap. Its
        // shared root and cheek endpoints turn together with the face.
        for(int side=-1;side<=1;side+=2){
            dc.PushTransform(new MatrixTransform(side,0,0,1,153+yaw414*6,pitch414*4));
            double lift=sheet=="idle7"?10:sheet=="idle6"?4:0;
            Paint(0xcd7c91,-1,0,P(19,32+lift),g=>{
                C(g,P(38,43+lift),P(50,61),P(52,82));
                To(g,P(57,72));Q(g,P(47,39+lift),P(20,30+lift));});
            Paint(-1,0x47202e,1.38,P(51,108),g=>{
                C(g,P(56,77),P(46,50+lift*.55),P(25,35+lift));});
            dc.Pop();
        }
        EndHair429();
        dc.Pop();
        if(registered)dc.Pop();
        registered=model=false;
        yaw414=pitch414=0;
    }
}
