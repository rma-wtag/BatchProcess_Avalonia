using AngelSix.Data;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class ProcessPageViewModel : PageViewModel
{
    [ObservableProperty]
    private string _test = "Process";

    public ProcessPageViewModel()
    {
        PageName = ApplicationPageNames.Process;
    }
}