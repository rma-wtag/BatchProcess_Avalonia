using System;
using System.Linq;
using AngelSix.Data;
using AngelSix.Factories;
using AngelSix.ViewModels;
using AngelSix.Views;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Avalonia.Metadata;
using Microsoft.Extensions.DependencyInjection;
[assembly: XmlnsDefinition("https://github.com/avaloniaui", "AngelSix.Controls")]

namespace AngelSix
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            var collection = new ServiceCollection();
            collection.AddSingleton<MainWindowViewModel>();
            collection.AddTransient<HomePageViewModel>();
            collection.AddTransient<ActionPageViewModel>();
            collection.AddTransient<HistoryPageViewModel>();
            collection.AddTransient<MacrosPageViewModel>();
            collection.AddTransient<ProcessPageViewModel>();
            collection.AddTransient<ReporterPageViewModel>();
            collection.AddTransient<SettingsPageViewModel>();

            collection.AddSingleton<Func<ApplicationPageNames, PageViewModel>>(x => name => name switch
            {
                ApplicationPageNames.Home => x.GetRequiredService<HomePageViewModel>(),
                ApplicationPageNames.Process => x.GetRequiredService<ProcessPageViewModel>(),
                ApplicationPageNames.Macros => x.GetRequiredService<MacrosPageViewModel>(),
                ApplicationPageNames.Action => x.GetRequiredService<ActionPageViewModel>(),
                ApplicationPageNames.Reporter => x.GetRequiredService<ReporterPageViewModel>(),
                ApplicationPageNames.History => x.GetRequiredService<HistoryPageViewModel>(),
                ApplicationPageNames.Settings => x.GetRequiredService<SettingsPageViewModel>(),
                _ => throw new InvalidOperationException(),
            });
            

            collection.AddSingleton<PageFactory>();
            
            var services = collection.BuildServiceProvider();
            
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
                // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
                DisableAvaloniaDataAnnotationValidation();
                desktop.MainWindow = new MainWindow
                {
                    DataContext = services.GetRequiredService<MainWindowViewModel>()
                };
            }
            else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
            {
                singleViewPlatform.MainView = new MainView()
                {
                    DataContext = services.GetRequiredService<MainWindowViewModel>()
                };
            }

            base.OnFrameworkInitializationCompleted();
        }

        private void DisableAvaloniaDataAnnotationValidation()
        {
            // Get an array of plugins to remove
            var dataValidationPluginsToRemove =
                BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

            // remove each entry found
            foreach (var plugin in dataValidationPluginsToRemove)
            {
                BindingPlugins.DataValidators.Remove(plugin);
            }
        }
    }
}