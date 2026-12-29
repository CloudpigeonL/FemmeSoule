using System;
using System.Windows;
using System.Windows.Media;

internal sealed partial class Ink {
    // Palm motifs are only present in the invitation performance. The
    // foreshortened palm and its mark turn together as the fingers open.
    void Mark(double x,double y,double angle,double sx,double sy,bool eye){
        dc.PushTransform(new TranslateTransform(x,y));
        dc.PushTransform(new RotateTransform(angle));
        dc.PushTransform(new ScaleTransform(sx,sy));
        if(eye){
            Dot(0x201824,P(0,0),7.6,6.32);
            Shape(0xd6738f,-1,0,"M-5.65,3.07 Q-3.4,-2.5 0,-4.6 Q3.25,-2.4 5.67,3 Q0,1.38 -5.65,3.07Z");
            Dot(0xffecf0,P(0,.14),3.19,3.28);
            Dot(0x291420,P(.55,-.45),1.42,1.5);
        }else{
            Shape(0x372332,-1,0,"M-8,.4 Q-4,-3.3 0,-3.9 Q4,-1.9 8,.7 Q3,.1 .3,4.2 Q-3.5,.04 -8,.4Z");
            Shape(0xffedf1,-1,0,"M-5.2,-.55 L-4.2,-1.3 -3.95,.4Z M-3.3,-1.75 L-1.6,-2.5 -1.9,.24Z M-.6,-2.75 L1,-2.67 .4,.7Z M2,-2.32 L3.61,-1.46 2.52,.22Z M-1.5,2 L-.7,.41 .4,3Z M.7,2.49 L2,.2 2.4,1.24Z");
        }
        dc.Pop();dc.Pop();dc.Pop();
    }
    const int Seam=0x71647e, Stitch=0xf6f2fc, Shade=0xaaa2ba;
    void GloveDetails(){
        switch(sheet){
        case "offer1":
            for(int i=0;i<2;i++){
                dc.PushTransform(new MatrixTransform(i==0?1:-1,0,0,1,i==0?0:308,0));
                Shape(Shade,-1,0,"M53,244 Q62,247 66,257 L62,261 Q62,251 53,244Z");
                Arc(Stitch,1.4,P(51,245.1),P(60,247.9),P(63,257));
                Arc(Seam,1.05,P(52,251),P(56,252),P(58,257));
                dc.Pop();
            }
            break;
        case "offer2":
            for(int i=0;i<2;i++){
                dc.PushTransform(new MatrixTransform(i==0?1:-1,0,0,1,i==0?0:276,0));
                Shape(Shade,-1,0,"M96,191 L101,188 Q102,198 110,204 L107,207Z");
                Arc(Stitch,1.12,P(99.7,189.7),P(103,198),P(109,204));
                Line(Seam,.95,P(109,187),P(111.1,188.7));
                dc.Pop();
            }
            break;
        case "offer3":
            Mark(64,232.2,-9,.85,.52,true);
            Mark(247.1,232.1,8,.92,.65,false);
            break;
        case "offer4":
            Mark(49.2,175,-12,1,.92,true);
            Mark(272.6,178,14,1.1,1.07,false);
            Arc(Seam,1.27,P(58.4,165),P(63,170),P(62,180.4));
            Arc(Stitch,1.25,P(56.7,165.4),P(61.1,171),P(60.3,180.8));
            Arc(Seam,1.18,P(264,167.1),P(260.1,173),P(262,183.5));
            break;
        case "wild3":
            Arc(Seam,1.21,P(40,30),P(47,40.1),P(57,40.7));
            Arc(Stitch,1.08,P(41,29.2),P(48,39),P(58,39.2));
            break;
        case "wild4":
            Arc(Seam,1.25,P(55,14.2),P(57.4,22.8),P(66,30));
            Arc(Stitch,1.25,P(57,13.8),P(59,22),P(67.4,28.6));
            break;
        case "wild5":
            Shape(Shade,-1,0,"M40,54 Q50,58 62,55 L58,63 Q45,62 40,59Z");
            Arc(Seam,1.2,P(39.9,54),P(51,59.2),P(62.1,55.3));
            Arc(Stitch,1.5,P(41.6,52.6),P(51,57),P(62,53.4));
            Arc(Shade,1.6,P(45.7,43.5),P(56.8,46.7),P(65.2,38));
            Arc(Shade,1.3,P(52.8,31.2),P(58.2,33),P(64,32));
            break;
        case "wild6":
            Arc(Seam,1.12,P(33,53.4),P(43.8,55.9),P(52,52));
            Arc(Stitch,1.36,P(32,51.4),P(44,54),P(52,50.2));
            Arc(Shade,1.33,P(43.2,43.1),P(49,45.4),P(54.8,39));
            break;
        case "wild7":
            Arc(Seam,1.2,P(109,150),P(122.4,152.7),P(133.4,154.2));
            Arc(Seam,1.2,P(143,154.4),P(156.5,151.7),P(165.4,150));
            break;
        case "wild8":
            Arc(Seam,1.26,P(39.8,133),P(37.8,142),P(38.9,151));
            Arc(Stitch,1.65,P(37.8,133.4),P(35.8,143),P(36.9,151));
            Arc(Seam,1.26,P(309,134),P(307.9,146),P(310.2,158));
            Arc(Stitch,1.65,P(311,135),P(310.2,147),P(312.3,158));
            Arc(Shade,1.3,P(32,137.3),P(26.2,139.2),P(24.2,146));
            Arc(Shade,1.3,P(316,142),P(321.5,144),P(324.6,151));
            break;
        case "drag9":
            // On the landing the hands are nearly edge on. Separate the
            // four folded fingers without extending the silhouette.
            Shape(Shade,-1,0,"M40,182 Q44,191 42,204 L47,203 Q48,192 45,184Z");
            Arc(Seam,1.12,P(21,179),P(27,182),P(33,185));
            Arc(Seam,1.08,P(23,184.9),P(27,187.6),P(32.3,189.2));
            Arc(Seam,1.1,P(26.4,189.9),P(29.6,192),P(35.1,192.5));
            Shape(Shade,-1,0,"M296,181 Q294,189 296,201 L301,200 Q299,190 301,177Z");
            Arc(Seam,1.12,P(316,172.6),P(311,176.4),P(304,180.5));
            Arc(Seam,1.08,P(315,178.6),P(310,182),P(305.1,184.7));
            Arc(Seam,1.1,P(311.2,184.8),P(308,187.5),P(303.6,188.3));
            break;
        }
    }
}
