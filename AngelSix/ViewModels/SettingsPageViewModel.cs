using System.Collections.Generic;
using AngelSix.Data;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class SettingsPageViewModel : PageViewModel
{
    [ObservableProperty]
    private string _test = "Settings";

    [ObservableProperty]
    private List<string> _locationPaths;

    public SettingsPageViewModel()
    {
        PageName = ApplicationPageNames.Settings;
        LocationPaths = [
            @"C:\Users\Mahin\Downloads\TestActions",
            @"C:\Users\Mahin\Downloads\BatchProcess",
            @"X:\Users\Mahin\Downloads\Templates",
        ];
    }
    
}