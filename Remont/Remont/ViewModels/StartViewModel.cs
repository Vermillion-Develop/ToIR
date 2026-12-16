using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Remont.ViewModels;

public partial class StartViewModel : ViewModelBase
{
    private MainViewModel mainViewModel;
    public StartViewModel(MainViewModel _mainViewModel)
    {
        mainViewModel = _mainViewModel; 
    }

    [ObservableProperty]
    private string? _login;

    [ObservableProperty]
    private string? _password;
}
