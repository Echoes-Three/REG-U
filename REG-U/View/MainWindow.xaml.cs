using System.Text;
using System.Windows;
using Windows.Media.Control;

namespace REG_U.View;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        RequestSessions();
    }

    private async void RequestSessions()
    {
        var manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
        var sessions = manager.GetSessions();
        
        var sb = new StringBuilder();
        sb.AppendLine($"Active sessions: {sessions.Count}");
        sb.AppendLine();
        
        Console.WriteLine(sb.ToString());
        
        foreach (var session in sessions)
        {
            var info = await session.TryGetMediaPropertiesAsync();
            var playback = session.GetPlaybackInfo();

            sb.AppendLine($"App:    {session.SourceAppUserModelId}");
            //Get Title Cover
            sb.AppendLine($"Title:  {info.Title}");
            sb.AppendLine($"Artist: {info.Artist}");
            //Get availability of media controls for controlling which UI will be used
            sb.AppendLine();
        }
        
        Console.WriteLine(sb.ToString());
        
    }
}