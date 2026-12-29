using System;
using System.Windows;
using System.Windows.Media;

internal sealed partial class Ink
{
    // Lower lip, cheeks and tongue follow the expression in cel coordinates.
    // Preserve the slanted smiles, but keep a continuous cheek below them.
    void SoftFeatures(){
        switch(sheet){
        case "wild6":
            Shape(complexion,-1,0,"M125,76 Q151,72 171,100 L164,108 Q145,87 124,86Z");
            Shape(0x451e28,-1,0,"M117.4,98 C124.3,96.3 140,103.1 148.4,114.2 C138.2,105.5 126.3,100.1 117.4,99.8Z");
            Arc(0xb9606d,1.17,P(112,93),P(108,96),P(108,100));
            Arc(0xb9606d,1.17,P(154,117),P(154,121),P(150,125));
            break;
        case "wild8":
            Shape(complexion,-1,0,"M152,101 L202,98 L196,141 Q190,153 175,152 Q160,152 152,127Z");
            Shape(0x1d0e18,-1,0,"M154.6,103.3 Q177,101 198.6,99.2 Q199,136 178.6,138.5 Q162,139.4 154.6,103.3Z");
            Shape(0xbf5265,-1,0,"M165.8,131.2 Q174.2,120.9 189.1,131.5 Q178.5,144.4 165.8,131.2Z");
            Shape(-1,0x28131d,1.67,"M148,148.6 Q176.5,157.5 203,148.2");
            break;
        case "wild9":
            Shape(complexion,-1,0,"M129,116 L179,100 Q185,123 179.8,144 L174,152.5 Q157.3,161.1 144,155 Q134,140 129,116Z");
            Shape(0x200e18,-1,0,"M132.5,118.5 Q153,108 176.3,102.7 C178.5,126 173.7,142.6 161.5,144 Q144.8,145.4 132.5,118.5Z");
            Shape(0xc1556b,-1,0,"M149.3,138 Q158.5,126 172,134.8 Q165.8,150.2 149.3,138Z");
            Shape(-1,0x26131c,1.62,"M124,155.9 Q154,162.3 181,149.3");
            break;
        case "offer4":
            Shape(complexion,-1,0,"M153,102 L179,112 L164,134 Q156,141 150,137Z");
            Shape(0x200e18,-1,0,"M154.8,101 Q167.8,106.6 178.7,111.6 Q164,136 156.9,130.6 Q151.4,127.4 154.8,101Z");
            Shape(0xc45569,-1,0,"M155.9,127.2 Q158.2,121.5 166.9,126.2 Q159.8,134.5 155.9,127.2Z");
            break;
        case "offer7":
        case "offer8":
            double d=sheet=="offer7"?1:0;
            dc.PushTransform(new TranslateTransform(d,0));
            Shape(complexion,-1,0,"M152,118 L173,127 L154,151 L142,154 Q141,145 152,118Z");
            Shape(0x1e1019,-1,0,"M152.2,117.8 Q162,122.6 173,126.4 C156,151.4 136.7,158.5 152.2,117.8Z");
            Shape(0xc15567,-1,0,"M147.8,143.9 Q150.1,136.7 158.3,141.1 Q151,149.2 147.8,143.9Z");
            dc.Pop();
            break;
        }
    }
}
