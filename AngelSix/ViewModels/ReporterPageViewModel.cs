using AngelSix.Data;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class ReporterPageViewModel() : PageViewModel(ApplicationPageNames.Reporter)
{
    [ObservableProperty]
    private string _test = "Reporter";
    
}