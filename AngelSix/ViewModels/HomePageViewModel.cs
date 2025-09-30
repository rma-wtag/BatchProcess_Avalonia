using AngelSix.Data;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class HomePageViewModel : PageViewModel
{
    [ObservableProperty]
    private string _test = "Home";

    public HomePageViewModel()
    {
        PageName = ApplicationPageNames.Home;
    }

}