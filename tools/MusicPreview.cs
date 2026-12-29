using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static class MusicPreview {
    [STAThread]
    public static int Main(){
        Directory.CreateDirectory("preview");
        var stage=new Stage();
        var m=new Motion();m.Update(null,0,0,false,false);
        m.RestWide=1;
        var card=new MusicCard();
        card.ShowTrack(new MusicState{Title="月光落在杯沿",Artist="梵醺儿 · 夜航",Cover=PetWindow.CoverSample(),Available=true,
            Playing=true,CanPrevious=true,CanNext=true,CanToggle=true});
        card.SetTime(new TimeSpan(12,36,5),new TimeSpan(0,18,24),true);
        card.Measure(new Size(card.Width,card.Height));card.Arrange(new Rect(0,0,card.Width,card.Height));card.UpdateLayout();
        var brush=new VisualBrush(card){Stretch=Stretch.Fill,ViewboxUnits=BrushMappingMode.Absolute,Viewbox=new Rect(0,0,card.Width,card.Height)};
        var background=new LinearGradientBrush(Color.FromRgb(248,237,232),Color.FromRgb(211,200,221),32);
        var picture=Stage.Render(602,268,d=>{
            d.DrawRectangle(background,null,new Rect(0,0,602,268));
            d.PushTransform(new TranslateTransform(16,12));
            stage.Draw(d,"idle1",m);d.Pop();
            d.DrawRectangle(brush,null,new Rect(257,17,card.Width,card.Height));
        });
        Stage.Save(picture,"preview/music-demo.png");
        return 0;
    }
}
