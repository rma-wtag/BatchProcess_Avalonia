using AngelSix.Data;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class PageViewModel: ViewModelBase
{
    [ObservableProperty] private ApplicationPageNames _pageName;

    protected PageViewModel(ApplicationPageNames pageName)
    {
        _pageName = pageName;

        if (Avalonia.Controls.Design.IsDesignMode)
        {
            OnDesignTimeConstructor();
        }
    }

    protected virtual void OnDesignTimeConstructor()
    {
    }
}