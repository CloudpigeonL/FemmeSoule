using System;
using System.Windows;
using System.Windows.Media;
using System.Runtime.InteropServices;

// Draw straight into the retained visual. The visual changes its transform
// on resize only. A new pose does not invalidate the window's layout.
internal sealed class PetView : FrameworkElement {
    readonly DrawingVisual scene=new DrawingVisual();
    internal PetView(Stage stage){
        AddVisualChild(scene);
        RenderOptions.SetBitmapScalingMode(scene,BitmapScalingMode.HighQuality);
        stage.Attach(scene);
    }
    protected override int VisualChildrenCount{get{return 1;}}
    protected override Visual GetVisualChild(int index){
        if(index!=0)throw new ArgumentOutOfRangeException("index");
        return scene;
    }
    protected override Size ArrangeOverride(Size area){
        scene.Transform=new ScaleTransform(area.Width/Stage.Width,area.Height/Stage.Height);
        return area;
    }
}
internal sealed partial class PetWindow {
    [DllImport("user32.dll",EntryPoint="WindowFromPoint")]static extern IntPtr TopWindow(System.Drawing.Point position);
    bool PointerOnPet(Point p){
        // Windows already hit-tests the alpha channel of this layered HWND.
        // Only the locked triple click (click-through HWND) needs a pixel probe.
        return TopWindow(new System.Drawing.Point((int)p.X,(int)p.Y))==petHandle;
    }
    FrameClock clock;
    int RenderFrame(){
        Run();
        if(Actor.Busy||dragging||stage.Live.Turning||stage.Live.RestBlink>0||Actor.Look>=0)return 60;
        if(Actor.Paused)return 20;
        return 30;
    }
}
