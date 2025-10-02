using AngelSix.Data;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class PageViewModel(ApplicationPageNames pageName) : ViewModelBase
{
    [ObservableProperty]
    private ApplicationPageNames _pageName = pageName;
}