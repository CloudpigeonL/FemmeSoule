using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal sealed partial class Ink {
    bool LiveFace424 {get{return m.Action=="deal"||m.Action=="pistols"||m.Action=="wild"||(m.Action=="pat"&&!m.PatLead525);}}
    // All hand cels use a single jaw socket and the same facial coordinate
    // system. Time is measured from the start of the action, never the cel.
    // Confine the hand-off to the ink. No opacity animation is applied
    // to the forehead, cheek, bridge, hair mass or jaw.
    Point lip424;
    double ring424;
    void Head424(){
        double t=m.Elapsed;
        double tilt,nod,pitch,shut,smile,wide=0,wink=0,joy,heat,focus=0;
        double spread=0,drip=0,pout=0,rest;
        if(m.Action=="pat"){
            // Player approaches, first contact, two returning strokes and a small sideways look.
            rest=Window(t,155,306,4410,4660);
            tilt=Track(t,255,0,653,-1.2,915,-.7,1410,-5.6,1740,-3.3,2130,4.2,2450,2.9,2810,-4.6,3190,-3.6,3470,-1.9,3810,4.4,4010,4.15,4510,0);
            nod=Track(t,333,0,710,-.62,844,-.45,1070,3.65,1430,.8,1750,3.85,2100,1,2410,3.6,2780,.65,3120,2.75,3430,-.44,3750,1.58,4080,.62,4410,0);
            pitch=Track(t,342,0,720,3.6,876,3.1,1110,-1.34,1410,-.85,1720,-1.7,2120,-.85,2420,-1.6,2770,-.54,3080,-1,3480,1.8,3720,-.85,4100,.25,4390,0);
            wide=Track(t,338,0,680,.91,891,.96,1100,.09,1200,0,3210,0,3520,.22,3700,0,4060,.06,4310,0);
            if(t<680)wide=Mix(wide,1-.09*Cue(t,155,680),m.PatOpening525);
            shut=Cue(t,1240,1370);
            heat=Track(t,803,0,1330,.88,1830,1,2570,.94,3140,1,3830,.87,4120,.66,4450,0);
            smile=Window(t,1140,1540,3140,3610);
            joy=.16*Window(t,460,690,847,1020)+.067*Window(t,1580,1780,2730,3080);
            focus=Track(t,320,0,586,3.1,840,0,1120,-3,1380,0,3180,0,3480,3,3680,-5,3950,-5,4160,0);
        }else if(m.Action=="deal"){
            // Proposal_B: the chin dips before the hands turn over.
            rest=Window(t,56,176,1440,1580);
            tilt=Track(t,95,0,366,-3,476,-2,658,9.7,850,8.15,1080,9.2,1310,-1.7,1500,0);
            nod=Track(t,120,0,396,2.65,500,2.1,636,-1.65,902,-.21,1110,-.77,1310,1.55,1480,0);
            pitch=Track(t,165,0,423,-1.2,684,4.3,950,3.2,1130,3.7,1310,-.55,1440,0);
            shut=Window(t,356,532,1104,1325);
            smile=Window(t,422,634,1090,1320);
            joy=Window(t,481,677,1068,1286);
            heat=.43*Window(t,238,646,1110,1430);
            focus=1.1*Window(t,163,256,391,472);
        }else if(m.Action=="pistols"){
            // ProposalAccepted_A: both lids settle, then the red eye
            // opens into the point. It settles again before the hands drop.
            rest=Window(t,20,139,1490,1630);
            tilt=Track(t,100,0,240,-1.2,388,9.8,490,8.8,625,12.8,838,11.1,1030,12,1220,8.8,1370,4.1,1535,0);
            nod=Track(t,125,0,392,2.3,485,1.85,613,-1.7,854,-.3,1060,-1.3,1295,1.95,1490,0);
            pitch=Track(t,140,0,438,-1.1,644,2.1,1030,1.4,1280,-1,1475,0);
            shut=Window(t,180,335,1260,1450);
            wink=Window(t,463,631,999,1168);
            wide=Window(t,520,671,965,1108);
            smile=Window(t,419,603,1112,1298);
            joy=Window(t,464,640,998,1205);
            heat=.38*Window(t,228,573,1030,1460);
            focus=-1.05*wink;
        }else{
            // Drink_C2: wind-up, overhead pour, swallow, held breath,
            // arms open, little bow, dark-ring laugh and recovery.
            rest=Window(t,12,132,3595,3775);
            tilt=Track(t,103,0,313,-5,532,-15,640,-13,846,9,932,16.6,1250,17,1450,15.2,1660,14.5,1880,2.5,2015,4,2190,1,2320,-3.1,2490,-6,2650,-4,2810,-7.8,2990,-5,3160,-1,3360,1.4,3590,0);
            nod=Track(t,160,0,532,1.25,842,-.7,1120,-2,1430,-1.4,1760,-.3,2010,5.9,2190,.6,2340,-1.7,2450,6,2570,2.4,2730,-1.6,3030,-.65,3230,1.9,3470,-.5,3650,0);
            pitch=Track(t,232,0,515,-1,881,5,1040,10,1300,10,1440,9,1700,5.7,2010,-4,2140,0,2320,4.8,2450,-4,2570,-.8,2720,6.9,2980,5.4,3130,3.2,3270,.6,3510,1.6,3590,0);
            shut=Window(t,739,900,2440,2540)+Window(t,3000,3150,3420,3565);
            wide=Window(t,2555,2715,2970,3100);
            joy=Track(t,230,0,528,.26,702,.48,978,.99,1270,1,1478,1,1572,0,2110,0,2290,.96,2400,.54,2460,.01,2580,.16,2740,1,2920,.95,3070,.77,3230,.2,3330,.06,3460,.33,3590,0);
            smile=Window(t,670,896,1478,1560)+Window(t,2110,2280,2450,2580)+Window(t,2970,3110,3220,3380);
            spread=Window(t,769,928,1478,1558)+Window(t,2600,2760,2980,3140);
            heat=Window(t,325,1270,2980,3560);
            pout=Window(t,1520,1580,1970,2130);
            #if PET_AUDIT
            if(t>=928 && t<=1720 && (shut<.99999 || wide>0))
                throw new InvalidOperationException("Unexpected open eyes during C2 swallow");
            if(t>=1292 && t<=1478 && (spread<.99999 || pout>0))
                throw new InvalidOperationException("C2 mouth closed before glass cleared");
#endif
            double recline=Window(t,665,941,1478,1845);
            tilt=Mix(tilt,76-p.Lean-10*Cue(t,1478,1572),recline);
            pitch=Mix(pitch,9-5.8*Cue(t,1478,1572),recline);
            nod=Mix(nod,-.8+2.1*Cue(t,1478,1572),recline);
            // The chin follows the pitched shoulder line. Lift the gaze into
            // the lens after the head dips. Perspective is applied in Third425.
            double dive=DrinkC2.Lean(m.C2Time);
            nod+=((1-DrinkC2.Fold(m.C2Time))*27+2*dive)/.726;
            pitch+=1.8*dive;
            tilt+=2.4*dive;
            // A quick look up from the crouch precedes the waist bend.
            double anticipation=Window(m.C2Time,4010,4140,4140,4260);
            double near=DrinkC2.FaceNear(m.C2Time);
            double coil=Window(m.C2Time,3710,3830,3860,4050);
            nod+=5*coil-3*anticipation+5.5*near;
            // Keep the crown inside the same desktop footprint during lift.
            nod+=8*Window(m.C2Time,4070,4180,4200,4300);
            pitch+=2.5*near-3.2*coil;
            tilt+=near*(3.5-4*Cue(m.C2Time,4270,4570));
            pitch+=1.4*anticipation;
            tilt+=6*anticipation;
            wide*=1-.26*near;
            ring424=Window(t,2560,2645,3100,3160);
            drip=Window(t,2670,2790,2930,3070);
        }
        double y=128-pitch-9.35*joy-.75*spread;
        double h=2.4+16.1*joy+6.3*spread;
        double w=9.7-1.45*joy+6.8*spread+1.5*smile;
        if(m.Action=="pat"){
            double shy=Window(t,892,1090,1230,1490)+Window(t,3230,3530,3820,4190);
            w-=5.4*Window(t,435,673,840,1040)+2.25*shy;
            y-=.6*shy;
            pout=.19*shy;
        }
        if(m.Action=="wild"){
            double swallow=Window(t,781,946,1478,1560);
            w+=2.8*swallow;h+=1.6*swallow;y+=1.9*swallow;
            double laugh=DrinkC2.FaceNear(m.C2Time)*joy;
            w+=2.9*laugh;h+=6.1*laugh;y+=2.3*laugh;
        }
        nodC2=nod*.726;tiltC2=tilt;pitchC2=pitch;
        var roll=new RotateTransform(tilt,0,-28);
        lip424=roll.Transform(P(.27,-135.452+.726*(y+.47*h)))+new Vector(0,nod*.726);
        string saved=sheet;sheet="idle1";
        dc.PushTransform(new TranslateTransform(0,nod*.726));
        dc.PushTransform(roll);
        dc.PushTransform(new MatrixTransform(.641,0,0,.726,-153*.641,-135.452));
        HopEars(0);model=true;StartHead();Frame414();
        if(m.Action=="pat" && t<460){
            dc.PushTransform(new TranslateTransform(0,-pitch));
            PatStart525(t,focus,rest,wide,y+pitch,w,h,joy);
            dc.Pop();
            lift429=pitch*.88;
            drift429=-.18*tilt;
        }else if(m.Action=="pat" && t>=1240){
            dc.PushTransform(new TranslateTransform(0,-pitch));
            PatFace524(t,focus,y+pitch,w,h,joy,pout);
            dc.Pop();
            lift429=pitch*.88;
            drift429=-.18*tilt;
        }else if(rest<1){
            dc.PushTransform(new TranslateTransform(0,-pitch));
            if(SpecialRest52)IdleFace52(focus,0,rest);
            else {
                for(int side=-1;side<=1;side+=2)SoftLid430(side,.5,focus,0,0,rest);
                Lip430(rest,false);
            }
            dc.Pop();
            dc.PushOpacity(1-Math.Max(m.RestShy,m.RestWide));
            Rose419(120-pitch,.06+.8*heat);
            dc.Pop();
            lift429=pitch*.88;
            drift429=-.18*tilt;
        }else{
            Shape(complexion,-1,0,"M101,96 Q106,58 153,58 Q200,58 205,96 L203,113 183,126 171,140 Q153,145 135,140 L116,124 103,114Z");
            Rose419(120-pitch,.06+.8*heat);
            for(int side=-1;side<=1;side+=2){
                double open=side<0&&m.Action=="pistols"?0:wide;
                double blink=shut*(side>0?1-wink:1);
                if(m.Action=="wild" && m.C2Time>3410 && m.C2Time<4880)
                    LaughEyeC2(side,m.C2Time,pitch,.18+.78*smile);
                else
                    Eye420(side,153.4,102.9-pitch-3.6*blink,open,blink,Iris420.Classic,focus,0,.18+.78*smile);
            }
            double press=m.Action=="wild"?Window(t,1490,1570,1750,1950):0;
            if(m.Action=="wild" && m.C2Time>3390 && m.C2Time<4910)
                LaughMouthC2(m.C2Time,pitch,y,w,h,3.8-4.8*joy);
            else Smile419(y,w-2*press,Mix(Mix(h,1.05,pout),1.2,press),
                Mix(3.8-4.8*joy-9.7*pout,1.35,press),drip);
            if(m.Action=="pat")Bashful427(pitch,heat);
            lift429=pitch*.88;
            drift429=-.18*tilt;
        }
        EndHead();dc.Pop();
        if(m.Action=="pat")Darling427(t);
        dc.Pop();dc.Pop();
        sheet=saved;
    }
}
