using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia_1.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _greeting = "Welcome to Avalonia!";
}
