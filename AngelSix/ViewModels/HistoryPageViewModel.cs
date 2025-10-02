using AngelSix.Data;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class HistoryPageViewModel() : PageViewModel(ApplicationPageNames.History)
{
    [ObservableProperty]
    private string _test = "History";
}