using System;
using AngelSix.Data;
using AngelSix.Factories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AngelSix.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private PageFactory _pageFactory;
        [ObservableProperty]
        private bool _sideMenuExpanded = true;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HomeButtonIsActive))]
        [NotifyPropertyChangedFor(nameof(ProcessButtonIsActive))]
        [NotifyPropertyChangedFor(nameof(ActionButtonIsActive))]
        [NotifyPropertyChangedFor(nameof(HistoryButtonIsActive))]
        [NotifyPropertyChangedFor(nameof(MacrosButtonIsActive))]
        [NotifyPropertyChangedFor(nameof(ReporterButtonIsActive))]
        [NotifyPropertyChangedFor(nameof(SettingsButtonIsActive))]
        private PageViewModel _currentPage;

        public bool HomeButtonIsActive => CurrentPage.PageName == ApplicationPageNames.Home;
        public bool ProcessButtonIsActive =>  CurrentPage.PageName == ApplicationPageNames.Process;
        public bool ActionButtonIsActive =>  CurrentPage.PageName == ApplicationPageNames.Action;
        public bool HistoryButtonIsActive =>  CurrentPage.PageName == ApplicationPageNames.History;
        public bool MacrosButtonIsActive =>  CurrentPage.PageName == ApplicationPageNames.Macros;
        public bool ReporterButtonIsActive =>  CurrentPage.PageName == ApplicationPageNames.Reporter;
        public bool SettingsButtonIsActive =>  CurrentPage.PageName == ApplicationPageNames.Settings;

        public MainWindowViewModel(PageFactory pageFactory)
        {
            _pageFactory = pageFactory; 
            
            GoToHome();
        }
        
        [RelayCommand]
        private void SideMenuToggle()
        {
            SideMenuExpanded = !SideMenuExpanded;
        }
        
        [RelayCommand]
        private void GoToHome()
        {
            CurrentPage = _pageFactory.GetPageViewModel(ApplicationPageNames.Home);
        }
        [RelayCommand]
        private void GoToProcess()
        {
            CurrentPage = _pageFactory.GetPageViewModel(ApplicationPageNames.Process);
        }
        [RelayCommand]
        private void GoToAction()
        {
            CurrentPage = _pageFactory.GetPageViewModel(ApplicationPageNames.Action);
        }
        [RelayCommand]
        private void GoToHistory()
        {
            CurrentPage = _pageFactory.GetPageViewModel(ApplicationPageNames.History);
        }
        [RelayCommand]
        private void GoToMacros()
        {
            CurrentPage = _pageFactory.GetPageViewModel(ApplicationPageNames.Macros);
        }
        [RelayCommand]
        private void GoToReporter()
        {
            CurrentPage = _pageFactory.GetPageViewModel(ApplicationPageNames.Reporter);
        }
        
        [RelayCommand]
        private void GoToSettings()
        {
            CurrentPage = _pageFactory.GetPageViewModel(ApplicationPageNames.Settings);
        }
    }
}
