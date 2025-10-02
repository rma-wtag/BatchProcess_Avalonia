using CommunityToolkit.Mvvm.ComponentModel;

namespace AngelSix.ViewModels;

public partial class ActionPrintViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _id;
    [ObservableProperty]
    private string _jobName;
    [ObservableProperty]
    private bool _isSelected;

}