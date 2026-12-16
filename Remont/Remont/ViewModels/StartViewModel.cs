using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MsBox.Avalonia;
using Remont.Services.Api;
using Remont.Services.Interfaces;
using RemontShared.Models;

namespace Remont.ViewModels;

public partial class StartViewModel : ViewModelBase
{
    private MainViewModel mainViewModel;
    private IEquipmentService _apiEquip;

    public ObservableCollection<Role> GettedRoles {get;} = new();
    public StartViewModel(MainViewModel _mainViewModel)
    {
        mainViewModel = _mainViewModel; 
        _apiEquip = new EquipmentApi();
    }

    [ObservableProperty]
    private string? _login;

    [ObservableProperty]
    private string? _password;

    [RelayCommand]
    public async Task GetAllRolesAsync()
    {
        var result = await _apiEquip.GetAllRolesAsync();
        if(result == null)
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка", "массив был пуст", MsBox.Avalonia.Enums.ButtonEnum.Ok).ShowAsync();
            return;
        }
        GettedRoles.Clear();
        foreach(var rol in result)
        {
            GettedRoles.Add(rol);
        }
    }
}
