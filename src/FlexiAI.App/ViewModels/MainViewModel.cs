using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FlexiAI.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "FlexiAI - Intelligent Document Processing";

    [ObservableProperty]
    private string _statusMessage = "Sistema listo.";

    public MainViewModel()
    {
    }

    [RelayCommand]
    private void UpdateStatus(string message)
    {
        StatusMessage = message;
    }
}
