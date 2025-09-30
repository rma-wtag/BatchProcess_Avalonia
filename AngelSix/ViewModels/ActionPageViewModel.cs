using AngelSix.Data;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class ActionPageViewModel : PageViewModel
{
    [ObservableProperty]
    private string _test = "Action";

    public ActionPageViewModel()
    {
        PageName = ApplicationPageNames.Action;
    }
    
}