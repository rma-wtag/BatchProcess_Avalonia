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

    [ObservableProperty]
    private string _description;
    [ObservableProperty]
    private string _printDrawingRange;
    [ObservableProperty]
    private string _drawingExclusionList;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DrawingExclusionListTitle))]
    private bool _drawingExclusionIsWhiteList;
    
    public string DrawingExclusionListTitle => DrawingExclusionIsWhiteList  ? "White List" : "Black List";
    
    [ObservableProperty]
    private bool _printModels = false;
    [ObservableProperty]
    private bool _printDrawings = false;

}