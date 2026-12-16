using CommunityToolkit.Mvvm.ComponentModel;

namespace Remont.ViewModels;

public partial class MainViewModel : ViewModelBase
{   
    [ObservableProperty]
    private object _currentPage;

    public MainViewModel()
    {
        CurrentPage = new StartViewModel(this);
    }

    
}
