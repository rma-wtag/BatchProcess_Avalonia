using System.Collections.ObjectModel;
using AngelSix.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AngelSix.ViewModels;

public partial class ActionPageViewModel() : PageViewModel(ApplicationPageNames.Action)
{
    [ObservableProperty]
    private string _test = "Action";
    
    private ObservableCollection<ActionPrintViewModel> _printList;

    [RelayCommand]
    public void RefreshActionsPage(ActionsPageName actionsPageName)
    {
        switch (actionsPageName)
        {
            case ActionsPageName.Print : FetchPrintList(); break;
        }
    }

    [RelayCommand]
    private void FetchPrintList()
    {
        _printList = [
            new ActionPrintViewModel {Id = "1" , JobName = "Print Only Drawings"},
            new ActionPrintViewModel {Id = "2" , JobName = "Print All Drawings Scale to Fit"},
            new ActionPrintViewModel {Id = "3" , JobName = "Print 3D Models A3"}
        ];
    }
}