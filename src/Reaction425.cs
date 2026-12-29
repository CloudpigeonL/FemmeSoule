using System;
internal static class Reaction425 {
    // Real time from the end of the silhouette. B2 frames 43,49,51,59,61,69
    // drive the gesture. Only the last 328 ms blend back into the pet's rest.
    internal static long Key(long t){
        return (long)Math.Round(Ink.Track(t,0,2430,84,2510,210,2580,250,2640,
            360,2810,525,2850,657,2900,770,3020,970,3130,1140,3210,
            1280,3320,1410,3460,1468,3538));
    }
    internal static Pose Taste(long t,Pose p){
        double mix=Ink.Track(t,0,0,64,1,668,1,841,0);
        double u=Math.Max(0,Math.Min(1,(t-300)/340.0));
        p.Air=12*4*u*(1-u);
        double grounded=Ink.Track(t,0,0,95,8.6,190,9,233,9.6,300,0,640,0,708,5.8,809,.55,841,1);
        p.Y+=(grounded-p.Air-p.Y)*mix;
        p.X*=1-.48*mix;
        p.Twist*=1-.42*mix;
        p.L*=1-mix;p.R*=1-mix;
        return p;
    }
}
