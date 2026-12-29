using System;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

internal sealed class MusicCard : Grid {
    readonly FrameworkElement body,titleSlot;
    readonly TranslateTransform scroll=new TranslateTransform();
    readonly TextBlock dateText,dayText,clockText;
    DateTime shownTime;
    readonly TextBlock song, singer, status, total, session, totalLabel;
    readonly FrameworkElement record;
    readonly Border art;
    readonly Path signal,playIcon;
    internal readonly Button Previous, Toggle, Next;
    static readonly Geometry play=Geometry.Parse("M2,0 Q0,-1 0,1.4 V14.6 Q0,17 2,16 L14,9 Q16,8 14,7 Z");
    static readonly Geometry pause=Geometry.Parse("M0,0 H5 V15 H0 Z M9,0 H14 V15 H9 Z");
    static readonly Brush accent=new SolidColorBrush(Color.FromRgb(184,52,87));
    static readonly Brush quiet=new SolidColorBrush(Color.FromRgb(129,97,112));
    internal event Action<int> Transport;
    bool sending;
    MusicState last;
    internal MusicCard(){
        using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("MusicCard.xaml"))
            body=(FrameworkElement)XamlReader.Load(input);
        Children.Add(body);
        using(var source=Assembly.GetExecutingAssembly().GetManifestResourceStream("netease.png")){
            var logo=new BitmapImage();
            logo.BeginInit();logo.CacheOption=BitmapCacheOption.OnLoad;logo.StreamSource=source;logo.EndInit();logo.Freeze();
            Find<Image>("PlayerLogo").Source=logo;
        }
        dateText=Find<TextBlock>("LocalDate");dayText=Find<TextBlock>("Weekday");clockText=Find<TextBlock>("LocalClock");
        SetLocalTime(DateTime.Now);
        Width=body.Width;Height=body.Height;
        song=Find<TextBlock>("Song");singer=Find<TextBlock>("Singer");status=Find<TextBlock>("Status");
        titleSlot=Find<FrameworkElement>("TitleSlot");
        song.RenderTransform=scroll;
        song.SizeChanged+=delegate{FitTitle();};
        titleSlot.SizeChanged+=delegate{FitTitle();};
        song.IsVisibleChanged+=delegate{FitTitle();};
        session=Find<TextBlock>("Session");total=Find<TextBlock>("Total");totalLabel=Find<TextBlock>("TotalLabel");
        art=Find<Border>("Art");record=Find<FrameworkElement>("Record");signal=Find<Path>("Signal");playIcon=Find<Path>("PlayIcon");
        Previous=Find<Button>("Previous");Toggle=Find<Button>("Switch");Next=Find<Button>("Next");
        Previous.Click+=delegate{Send(-1);};Toggle.Click+=delegate{Send(0);};Next.Click+=delegate{Send(1);};
        SetTime(TimeSpan.Zero,TimeSpan.Zero,true);
        ShowTrack(null);
    }
    T Find<T>(string name) where T:class {return (T)body.FindName(name);}
    void Send(int key){if(!sending && Transport!=null)Transport(key);}
    internal static string Duration(TimeSpan span){
        return String.Format(CultureInfo.InvariantCulture,"{0:00}:{1:00}:{2:00}",span.Ticks/TimeSpan.TicksPerHour,span.Minutes,span.Seconds);
    }
    internal void SetLocalTime(DateTime now){
        if(shownTime.Date!=now.Date){
            dateText.Text=now.ToString("yyyy年M月d日",CultureInfo.InvariantCulture);
            dayText.Text="星期"+"日一二三四五六"[(int)now.DayOfWeek];
        }
        if(shownTime.Ticks/TimeSpan.TicksPerSecond!=now.Ticks/TimeSpan.TicksPerSecond)
            clockText.Text=now.ToString("HH:mm:ss",CultureInfo.InvariantCulture);
        shownTime=now;
    }
    long previousTotal=-1,previousSession=-1;
    bool previousSaved;
    internal void SetTime(TimeSpan accumulated,TimeSpan current,bool saved){
        long totalSeconds=accumulated.Ticks/TimeSpan.TicksPerSecond;
        long sessionSeconds=current.Ticks/TimeSpan.TicksPerSecond;
        if(totalSeconds==previousTotal&&sessionSeconds==previousSession&&saved==previousSaved)return;
        previousTotal=totalSeconds;previousSession=sessionSeconds;previousSaved=saved;
        total.Text=Duration(accumulated);session.Text=Duration(current);
        totalLabel.Text=saved?"累计陪伴":"未保存";
        totalLabel.ToolTip=saved?"桌宠累计运行时长，休眠不计时":"时长文件暂时无法保存，将自动重试";
        total.FontSize=session.FontSize=accumulated.TotalHours>=10000?11.5:13.5;
    }
    internal void Busy(bool busy){
        sending=busy;

        Previous.IsEnabled=!busy && last!=null && last.CanPrevious;
        Toggle.IsEnabled=!busy && last!=null && last.CanToggle;
        Next.IsEnabled=!busy && last!=null && last.CanNext;
    }
    static string Clean(string value){
        return String.IsNullOrWhiteSpace(value)?"":value.Replace('\r',' ').Replace('\n',' ').Replace('\t',' ').Trim();
    }
    void FitTitle(){
        scroll.BeginAnimation(TranslateTransform.XProperty,null);
        double over=song.ActualWidth-(titleSlot.ActualWidth-14);
        if(!song.IsVisible||over<1||titleSlot.ActualWidth<1||!SystemParameters.ClientAreaAnimation)return;
        double travel=Math.Max(1.2,over/29.0);
        var path=new DoubleAnimationUsingKeyFrames{RepeatBehavior=RepeatBehavior.Forever,AutoReverse=true};
        path.KeyFrames.Add(new DiscreteDoubleKeyFrame(0,KeyTime.FromTimeSpan(TimeSpan.Zero)));
        path.KeyFrames.Add(new DiscreteDoubleKeyFrame(0,KeyTime.FromTimeSpan(TimeSpan.FromSeconds(1.25))));
        path.KeyFrames.Add(new LinearDoubleKeyFrame(-over,KeyTime.FromTimeSpan(TimeSpan.FromSeconds(travel+1.25))));
        path.KeyFrames.Add(new DiscreteDoubleKeyFrame(-over,KeyTime.FromTimeSpan(TimeSpan.FromSeconds(travel+2.1))));
        scroll.BeginAnimation(TranslateTransform.XProperty,path);
    }
    internal void ShowTrack(MusicState value){
        bool exists=value!=null && value.Available;
        bool playing=exists&&value.Playing;
        bool controls=exists&&(value.CanNext||value.CanPrevious||value.CanToggle);
        string hint=value==null?"":Clean(value.Message);
        string title=exists?Clean(value.Title):"";
        string artist=exists?Clean(value.Artist):"";
        string display=title!=""?title:(value==null?"正在读取…":exists?"未提供歌名":"等待播放");
        if(song.Text!=display){song.Text=display;FitTitle();}
        singer.Text=artist!=""?artist:(hint!=""?hint:(exists?"网易云音乐":"请在网易云音乐中播放歌曲"));
        song.ToolTip=title!=""?title:null;
        singer.ToolTip=hint!=""&&artist!=""?artist+Environment.NewLine+hint:singer.Text;
        status.Text=value==null?"连接中":!exists?"未连接":!controls?"仅显示":playing?"播放中":"已暂停";
        status.ToolTip=hint==""?null:hint;
        status.Foreground=playing?accent:quiet;
        signal.Visibility=playing?Visibility.Visible:Visibility.Collapsed;
        var image=exists?value.Cover:null;
        art.Margin=new Thickness(exists&&value.Vinyl?6:0);
        if(image==null)art.Background=null;
        else if(last==null||last.Cover!=image||art.Background==null)
            art.Background=new ImageBrush(image){Stretch=Stretch.UniformToFill};
        record.Visibility=image==null?Visibility.Visible:Visibility.Collapsed;
        playIcon.Data=playing?pause:play;
        playIcon.Margin=playing?new Thickness(0):new Thickness(3,1,0,0);
        string label=playing?"暂停":"播放";
        Toggle.ToolTip=label;AutomationProperties.SetName(Toggle,label);
        last=exists?value:null;
        Busy(sending);
    }
    internal void ApplyCover(MusicState state,System.Windows.Media.Imaging.BitmapSource image){
        if(last!=state)return;
        art.Margin=new Thickness(0);
        art.Background=new ImageBrush(image){Stretch=Stretch.UniformToFill};
        record.Visibility=Visibility.Collapsed;
    }
    internal void ReportFailure(){
        status.Text="操作未生效";signal.Visibility=Visibility.Collapsed;
        status.ToolTip="请确认网易云音乐主窗口可用后重试";
    }
}
