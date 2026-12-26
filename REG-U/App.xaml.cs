using System.Configuration;
using System.Data;
using System.Windows;
using REG_U.View;

namespace REG_U;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private MainWindow? _mainWindow;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _mainWindow = new MainWindow
        {
            WindowState = WindowState.Minimized,
            ShowInTaskbar = false,
            ShowActivated = false,
            Topmost = true,
        };

        _mainWindow.Show();
        _mainWindow.Hide();
    }
}