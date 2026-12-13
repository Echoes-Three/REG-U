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
        
        foreach (var session in sessions)
        {
            var props = await session.TryGetMediaPropertiesAsync();
            var playback = session.GetPlaybackInfo();

            sb.AppendLine($"App:    {session.SourceAppUserModelId}");
            sb.AppendLine($"Title:  {props.Title}");
            sb.AppendLine($"Artist: {props.Artist}");
            sb.AppendLine($"Status: {playback.PlaybackStatus}");
            sb.AppendLine($"Controls: {playback.Controls}");
            sb.AppendLine($"TrackNumb: {props.TrackNumber}");
            sb.AppendLine();
        }

        Console.WriteLine(sb.ToString());
        
    }
}