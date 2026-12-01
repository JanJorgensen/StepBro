using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using StepBro.Core;
using StepBro.Core.General;
using StepBro.Core.Logging;
using StepBro.HostSupport.Models;
using StepBro.UI.Controls;
using StepBro.UI.Panels;
using StepBro.Workbench.ViewModels;
using StepBro.Workbench.Views;
using System.Linq;
using System.Threading;

namespace StepBro.Workbench
{
    public partial class App : Application
    {
        private ILogger threadLogger = null;
        private bool m_closing = false;
        private CustomPanelManager m_panelManager = null;

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                IService hostService = null;
                var hostAccess = new HostAccess(out hostService);

                var mainViewModel = new MainWindowViewModel(hostAccess)
                {
                    DocumentDefaultWindowGroup = MainWindowViewModel.WG_DOCUMENT,
                    DocumentSupportedWindowGroups = [MainWindowViewModel.WG_DOCUMENT, MainWindowViewModel.WG_SECONDARY, MainWindowViewModel.WG_BOTTOM]
                };
                hostAccess.SetMainModel(mainViewModel);
                IService m_textFileSystemService = null;
                new TextFileSystem(out m_textFileSystemService);

                IService panelManagerService;
                m_panelManager = new CustomPanelManager(out panelManagerService);

                mainViewModel.Initialize(m_textFileSystemService, panelManagerService);

                mainViewModel.LogViewerModel.SupportedWindowGroups = [MainWindowViewModel.WG_DOCUMENT, MainWindowViewModel.WG_SECONDARY, MainWindowViewModel.WG_BOTTOM];
                mainViewModel.LogViewerModel.WindowGroupName = MainWindowViewModel.WG_DOCUMENT;   // Default Window Group.


                desktop.MainWindow = new MainWindow
                {
                    DataContext = mainViewModel
                };
                ((MainWindow)desktop.MainWindow).StartLogging();
            }

            base.OnFrameworkInitializationCompleted();
        }

        void LoggerThread()
        {
            System.Random rnd = new System.Random();
            while (!m_closing)
            {
                Thread.Sleep(50);

                for (int i = 0; i < 10; i++)
                {
                    threadLogger.Log("Spunk " + StepBro.Core.Data.AlphaID.Create((uint)rnd.Next(2000000000), 5));
                }
            }
        }

    }
}