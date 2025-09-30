using AngelSix.Data;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class ReporterPageViewModel : PageViewModel
{
    [ObservableProperty]
    private string _test = "Reporter";

    public ReporterPageViewModel()
    {
        PageName = ApplicationPageNames.Reporter;
    }
    
}