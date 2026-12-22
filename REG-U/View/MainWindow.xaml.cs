using System.Text;
using System.Windows;using System.Windows.Controls;
using Windows.Media.Control;
using Windows.Storage.Streams;
using DataReader = Windows.Storage.Streams.DataReader;

namespace REG_U.View;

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
        
        Byte[] cover;
        
        Console.WriteLine(sb.ToString());
        
        foreach (var session in sessions)
        {
            var info = await session.TryGetMediaPropertiesAsync();
            var thumbnailRef =  info?.Thumbnail;

            sb.AppendLine($"App:    {session.SourceAppUserModelId}");
            //Get Title Cover
            sb.AppendLine($"Title:  {info.Title}");
            sb.AppendLine($"Artist: {info.Artist}");
            //Get availability of media controls for controlling which UI will be used
            sb.AppendLine();

            if (thumbnailRef != null)
            {
                using IRandomAccessStream stream = await thumbnailRef.OpenReadAsync();

                if (stream.Size > uint.MaxValue)
                    throw new InvalidOperationException("Stream is too large.");
                
                using var reader = new DataReader(stream);
                await reader.LoadAsync((uint)stream.Size);
                
                
                cover = new byte[(int)stream.Size];
                reader.ReadBytes(cover);
            }
            
        }
        
        Console.WriteLine(sb.ToString());
        
    }
}