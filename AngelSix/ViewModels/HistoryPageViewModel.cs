using AngelSix.Data;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class HistoryPageViewModel : PageViewModel
{
    [ObservableProperty]
    private string _test = "History";

    public HistoryPageViewModel()
    {
        PageName = ApplicationPageNames.History;
    }
}