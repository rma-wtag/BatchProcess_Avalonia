using System.Collections.ObjectModel;
using AngelSix.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Linq;

namespace AngelSix.ViewModels;

public partial class ActionPageViewModel() : PageViewModel(ApplicationPageNames.Action)
{
    [ObservableProperty]
    private string _test = "Action";
    
    [ObservableProperty]
    private ObservableCollection<ActionPrintViewModel> _printList;

    [ObservableProperty]
    private ActionPrintViewModel _selectedPrintListItem;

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
        PrintList = [
            new ActionPrintViewModel {Id = "1" , JobName = "Print Only Drawings", Description = "Print only drawing files", PrintDrawingRange = "0,5,7-8" , PrintDrawings = true, DrawingExclusionList = $"Some Item 1{System.Environment.NewLine}Some Item 2{System.Environment.NewLine}Some Item3"},
            new ActionPrintViewModel {Id = "2" , JobName = "Print All Drawings Scale to Fit", Description = "Orubts drawing sxaled to fit the paper", PrintDrawings = true},
            new ActionPrintViewModel {Id = "3" , JobName = "Print 3D Models A3",Description = "Prints models as 3D visuals" , PrintDrawings = true},
        ];
    }

    protected override void OnDesignTimeConstructor()
    {
        FetchPrintList();
    }

    [RelayCommand]
    private void DeletePrintItem(string id)
    {
        if (PrintList.Count(x => x.Id == id) != 1)
        {
            
        }
        
        PrintList.Remove(PrintList.First(x => x.Id == id));
    }
}