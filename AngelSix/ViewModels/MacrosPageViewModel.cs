using AngelSix.Data;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class MacrosPageViewModel() : PageViewModel(ApplicationPageNames.Macros)
{
    [ObservableProperty]
    private string _test = "Macros";
}