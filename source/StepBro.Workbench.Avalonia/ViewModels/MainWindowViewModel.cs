using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StepBro.Core.Data;
using StepBro.Core.General;
using StepBro.Core.Logging;
using StepBro.Core.ScriptData;
using StepBro.HostSupport.Models;
using StepBro.UI.Controls;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using static StepBro.Core.Data.PropertyBlockDecoder;

namespace StepBro.Workbench.ViewModels
{
    public partial class MainWindowViewModel : HostAppModel
    {
        public static readonly string WG_PRIMARY = "PRIMARY";       // The Primary Window Group is only for the selected "Tool" in the side bar (like in VS Code).
        public static readonly string WG_SECONDARY = "SECONDARY";
        public static readonly string WG_DOCUMENT = "DOCUMENT";
        public static readonly string WG_BOTTOM = "BOTTOM";
        
        private HostAccess m_hostAccess = null;
        private ObservableCollection<ItemViewModel> m_documentViews = new ObservableCollection<ItemViewModel>();
        private ObservableCollection<ItemViewModel> m_secondaryPanelViews = new ObservableCollection<ItemViewModel>();
        private ObservableCollection<ItemViewModel> m_bottomPanelViews = new ObservableCollection<ItemViewModel>();

        public MainWindowViewModel() : this(null)
        {
        }

        internal MainWindowViewModel(HostAccess hostAccess): base()
        {
            //if (hostAppModel != null)
            //{
            //    m_hostAppModel = hostAppModel;
            //    m_hostAppModel.Views.CollectionChanged += Views_CollectionChanged;
            //}
            if (hostAccess != null)
            {
                m_hostAccess = hostAccess;
            }
            this.PrimaryFileExplorerCommand = new RelayCommand(() => { this.PrimaryFileExplorerSelected = !this.PrimaryFileExplorerSelected; });
            this.PrimarySettingsCommand = new RelayCommand(() => { this.PrimarySettingsSelected = !this.PrimarySettingsSelected; });
        }

        internal HostAccess StepBroHostAccess
        {
            get { return m_hostAccess; }
        }

        //private void Views_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        //{
        //    m_documentViews.Synchronize(this.Views.Where(vm => vm != null && vm.WindowGroupName == WG_DOCUMENT && vm.IsOpen), keepTheOrder: true);
        //}

        #region LogViewer Entry Factory

        public override void CreatePresentationEntry(ITimestampedData entry, long sourceIndex, Action<ITimestampedViewEntry> adder)
        {
            adder(new LogViewEntry(entry as LogEntry, sourceIndex));
        }

        #endregion

        public ObservableCollection<ItemViewModel> MainDocumentViews { get { return m_documentViews; } }
        //{
        //    new ItemViewModel(ItemViewModel.ViewType.FileDocument, "File1") { Title = "File1.txt" },
        //    new ItemViewModel(ItemViewModel.ViewType.FileDocument, "File2") { Title = "File2.txt" },
        //    new ItemViewModel(ItemViewModel.ViewType.FileDocument, "File3") { Title = "File3.txt" },
        //    new ItemViewModel(ItemViewModel.ViewType.FileDocument, "File4") { Title = "File4.txt" },
        //};

        [ObservableProperty]
        private ItemViewModel m_selectedTab;

        #region Dynamic Properties

        //public string ApplicationStateMessage
        //{
        //    get { return m_applicationStateMessage; }
        //    set => SetProperty(ref m_applicationStateMessage, value, nameof(ApplicationStateMessage));
        //}

        ///<summary>
        /// Gets the document (main) view models.
        /// </summary>
        /// <value>The view entries.</value>
        public ObservableCollection<ItemViewModel> DocumentViews    // TODO: Return en read-only collection.
        {
            get
            {
                return m_documentViews;
            }
        }

        /// <summary>
        /// Allow the application to add its own views.
        /// </summary>
        /// <param name="viewModel">The model for the view to add.</param>
        //public void AddApplicationViewItem(ItemViewModel viewModel)
        //{
        //    m_staticItemViews.Add(viewModel);
        //}

        /// <summary>
        /// Gets the tool items associated with this view-model.
        /// </summary>
        /// <value>The tool items associated with this view-model.</value>
        //public IList<ToolItemViewModel> ToolItems
        //{
        //    get
        //    {
        //        return m_toolItems;
        //    }
        //}

        //public IList<CreateCustomPanelMenuItemViewModel> CreateableCustomPanelMenuItems
        //{
        //    get
        //    {
        //        return m_creatableCustomPanels;
        //    }
        //}

        //public string ExecutionTarget
        //{
        //    get { return m_executionTarget; }
        //    set
        //    {
        //        if (!value.Equals(m_executionTarget))
        //        {
        //            m_executionTarget = value;
        //            m_executionTargetResolved = null;
        //            this.NotifyPropertyChanged(nameof(ExecutionTarget));
        //        }
        //    }
        //}

        //public string LastCalculatorResult
        //{
        //    get { return StringUtils.ObjectToString(StepBro.Core.Main.GetService<UICalculator>().LastResult); }
        //    set
        //    {
        //        this.NotifyPropertyChanged(nameof(LastCalculatorResult));
        //    }
        //}

        //public string CaretLine
        //{
        //    get
        //    {
        //        return m_caretLine;
        //    }
        //    set
        //    {
        //        if (m_caretLine != value)
        //        {
        //            m_caretLine = value;
        //            this.NotifyPropertyChanged(nameof(CaretLine));
        //        }
        //    }
        //}


        //public string CaretCharacter
        //{
        //    get
        //    {
        //        return m_caretCharacter;
        //    }
        //    set
        //    {
        //        if (m_caretCharacter != value)
        //        {
        //            m_caretCharacter = value;
        //            this.NotifyPropertyChanged(nameof(CaretCharacter));
        //        }
        //    }
        //}

        //public string CaretDisplayCharColumn
        //{
        //    get
        //    {
        //        return m_caretDisplayCharColumn;
        //    }
        //    set
        //    {
        //        if (m_caretDisplayCharColumn != value)
        //        {
        //            m_caretDisplayCharColumn = value;
        //            this.NotifyPropertyChanged(nameof(CaretDisplayCharColumn));
        //        }
        //    }
        //}

        #endregion


        #region PRIMARY SIDE PANEL

        public RelayCommand PrimaryFileExplorerCommand { get; }
        public RelayCommand PrimarySettingsCommand { get; }

        private bool m_isPrimarySelectionSlave = false;
        [ObservableProperty]
        private bool m_primaryPanelVisible = true;      // Indicates to Primary Panel properties that their value is being reset by another property.

        private bool m_primaryFileExplorerSelected = false;
        public bool PrimaryFileExplorerSelected
        {
            get { return m_primaryFileExplorerSelected; }
            set
            {
                if (value == true)
                {
                    m_isPrimarySelectionSlave = true;
                    this.PrimarySettingsSelected = false;
                    m_isPrimarySelectionSlave = false;
                    this.PrimaryFileExplorerButtonBackground = Brushes.LightSkyBlue;
                }
                else
                {
                    this.PrimaryFileExplorerButtonBackground = Brushes.Transparent;
                }
                this.SetPrimaryPanelSettingProperty(ref m_primaryFileExplorerSelected, value);
            }
        }
        [ObservableProperty]
        private IBrush m_primaryFileExplorerButtonBackground = Brushes.Transparent;

        private bool m_primarySettingsSelected = false;
        public bool PrimarySettingsSelected
        {
            get { return m_primarySettingsSelected; }
            set
            {
                if (value == true)
                {
                    m_isPrimarySelectionSlave = true;
                    this.PrimaryFileExplorerSelected = false;
                    m_isPrimarySelectionSlave = false;
                    this.PrimarySettingsButtonBackground = Brushes.LightSkyBlue;
                }
                else
                {
                    this.PrimarySettingsButtonBackground = Brushes.Transparent;
                }
                SetPrimaryPanelSettingProperty(ref m_primarySettingsSelected, value);
            }
        }
        [ObservableProperty]
        private IBrush m_primarySettingsButtonBackground = Brushes.Transparent;

        private bool SetPrimaryPanelSettingProperty(ref bool field, bool value, [CallerMemberName] string? propertyName = null)
        {
            System.Diagnostics.Debug.WriteLine($"Primary Panel Prop: {propertyName} -> {value}");
            if (value == false && !m_isPrimarySelectionSlave)
            {
                this.PrimaryPanelVisible = false;
            }
            var wasChanged = this.SetProperty(ref field, value, propertyName);
            if (!m_isPrimarySelectionSlave && value == true)
            {
                this.PrimaryPanelVisible = true;
            }
            return wasChanged;
        }

        #endregion
    }
}
