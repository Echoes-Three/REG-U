using Windows.Media.Control;
using REG_U.MVVM;

namespace REG_U.ViewModels;

public class MediaCardVm : ViewModelBase
{
    private GlobalSystemMediaTransportControlsSession session;
    public MediaCardVm(GlobalSystemMediaTransportControlsSession session)
    {
        this.session = session;
    }

    public async void GetInfo()
    {
        var info = await session.TryGetMediaPropertiesAsync();
        
        MediaTitle = info.Title;
        ArtistName = info.Artist;
    }

    private byte[] _thumbnail;

    public byte[] Thumbnail
    {
        get => _thumbnail;
        set
        {
            _thumbnail = value;
            OnPropertyChanged();
        }
    }

    
    private string _mediaTitle;

    public string MediaTitle
    {
        get => _mediaTitle;
        set
        {
            _mediaTitle = value;
            OnPropertyChanged();
        }
    }

    
    private string _artistName;

    public string ArtistName
    {
        get => _artistName;
        set
        {
            _artistName = value;
            OnPropertyChanged();
        }
    }
    
}