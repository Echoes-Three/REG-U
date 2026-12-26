using REG_U.ViewModels;
using System.Windows;
using REG_U.MVVM;

namespace REG_U.View;

public partial class MainWindow
{
    public MainWindow()
    {
        InitializeComponent();
  
        var mainWindowVm = new MainWindowVm();
        mainWindowVm.RequestToggle += (s, e) => ChangeVisibility();
        DataContext = mainWindowVm;
        
    }
    
    private void ChangeVisibility()
    {
        
        switch (WindowState)
        {
                case WindowState.Normal:
                    Hide();
                    WindowState = WindowState.Minimized;
                    break;
                case WindowState.Minimized:
                    Show();
                    WindowState = WindowState.Normal;
                    Activate();
                    break;
        }
    }
    
}