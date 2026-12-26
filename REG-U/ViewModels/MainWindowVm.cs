using System.Windows;
using REG_U.MVVM;

namespace REG_U.ViewModels;

public class MainWindowVm : ViewModelBase
{
    public MediaSessionVm MediaSession
    {
        get;
        set => field = value;
    }

    public event EventHandler? RequestToggle;
    public RelayCommand ToggleVisibility { get; }
    
    public MainWindowVm()
    {
        MediaSession = new MediaSessionVm();
        HasSessions = MediaSession.Cards != null;
        ToggleVisibility = new RelayCommand(_ => RequestToggle?.Invoke(this, EventArgs.Empty));
    }

    private bool _hasSessions;

    public bool HasSessions
    {
        get => _hasSessions;
        set
        {
            _hasSessions = value;
            OnPropertyChanged();
        }
    }

    
}