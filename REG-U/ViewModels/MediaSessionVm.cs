using System.Collections.ObjectModel;
using REG_U.MVVM;
using Windows.Media.Control;

namespace REG_U.ViewModels;

public class MediaSessionVm : ViewModelBase
{
    
    public ObservableCollection<MediaCardVm> Cards
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged();
        }
    }
    
    public MediaSessionVm()
    {
        RequestSessions();
        
    }

    private async void LoadSessions()
    {
        var manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
        var sessions = manager.GetSessions();
        if (sessions is null) return;
        
        Cards = new ObservableCollection<MediaCardVm>(
            sessions
                .Select(c => new MediaCardVm(c)));
    }
    private void RequestSessions()
    {
        
        /*if (thumbnailRef != null)
        {
            using IRandomAccessStream stream = await thumbnailRef.OpenReadAsync();

            if (stream.Size > uint.MaxValue)
                throw new InvalidOperationException("Stream is too large.");

            using var reader = new DataReader(stream);
            await reader.LoadAsync((uint)stream.Size);


            cover = new byte[(int)stream.Size];
            reader.ReadBytes(cover);
        }*/

    }
    

}