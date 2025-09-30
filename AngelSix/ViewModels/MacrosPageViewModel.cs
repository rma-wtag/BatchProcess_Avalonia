using AngelSix.Data;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class MacrosPageViewModel : PageViewModel
{
    [ObservableProperty]
    private string _test = "Macros";

    public MacrosPageViewModel()
    {
        PageName = ApplicationPageNames.Macros;
    }
}