using System;
using AngelSix.Data;
using AngelSix.ViewModels;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AngelSix.Views;

public partial class ActionPageView : UserControl
{
    public ActionPageView()
    {
        InitializeComponent();
    }

    private void ActionTab_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Equals(e.Source, ActionsTabControl)) OnTabChanged();
    }

    private void OnTabChanged()
    {
        var selectedPage = (ActionsTabControl?.SelectedItem as TabItem)?.Content as Control;

        if (selectedPage == null)
            return;

        var actionsPage = selectedPage switch
        {   
            ActionPrintView => ActionsPageName.Print,
            _ => ActionsPageName.Unknown,
        };
        
        var viewModel = selectedPage.DataContext as ActionPageViewModel;
        
        viewModel?.RefreshActionsPage(actionsPage);
    }

    protected override void OnInitialized()
    {
        OnTabChanged();
        base.OnInitialized();
    }
}