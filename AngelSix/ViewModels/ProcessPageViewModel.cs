using AngelSix.Data;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class ProcessPageViewModel() : PageViewModel(ApplicationPageNames.Process)
{
    [ObservableProperty]
    private string _test = "Process";
}