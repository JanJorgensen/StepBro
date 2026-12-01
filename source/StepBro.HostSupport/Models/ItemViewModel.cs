using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace StepBro.HostSupport.Models
{
    public partial class ItemViewModel : ObservableObject, IEquatable<ItemViewModel>
    {
        public enum ViewType
        {
            FileDocument,               // A file (not script file). Default placed in the documents panel, but can be moved to the secondary panel.
            ExecutionLog,               // Can be placed in either the documents, the secondary or the bottom panel.
            StepBroView,                // Problems, Calculator, Object Command view
            ObjectToolPanel             // Custom panel created by a plugin/addon.
        }

        private string m_title = null;
        private bool m_isModified = false;
        private RelayCommand m_closeCommand;
        private ViewType m_type;
        //private ImageSource imageSource;
        public ItemViewModel(ViewType type, string serializationID)
        {
            m_type = type;
            m_serializationID = serializationID;
            m_closeCommand = new RelayCommand(() => { this.IsOpen = false; });
        }

        /// <summary>
        /// Gets or sets the name that uniquely identifies the view-model for layout serialization.
        /// </summary>
        /// <value>The name that uniquely identifies the view-model for layout serialization.</value>
        [ObservableProperty]
        private string m_serializationID;

        /// <summary>
        /// Gets or sets the description associated with the view-model.
        /// </summary>
        /// <value>The description associated with the view-model.</value>
        [ObservableProperty]
        private string m_description = null;

        [ObservableProperty]
        private object m_dataContext = null;

        [ObservableProperty]
        private bool m_isDocument = false;

        /// <summary>
        /// Gets or sets whether the view is currently active.
        /// </summary>
        /// <value>
        /// <c>true</c> if the view is currently active; otherwise, <c>false</c>.
        /// </value>
        [ObservableProperty]
        private bool m_isActive = false;

        /// <summary>
        /// Gets or sets whether the view is currently open.
        /// </summary>
        /// <value>
        /// <c>true</c> if the view is currently open; otherwise, <c>false</c>.
        /// </value>
        [ObservableProperty]
        private bool m_isOpen = false;

        public ICommand CloseCommand { get { return m_closeCommand; } }

        /// <summary>
        /// Gets or sets whether the view is currently selected in its parent container.
        /// </summary>
        /// <value>
        /// <c>true</c> if the view is currently selected in its parent container; otherwise, <c>false</c>.
        /// </value>
        [ObservableProperty]
        private bool m_isSelected = false;

        /// <summary>
        /// Gets or sets the index of the item in its parent container.
        /// </summary>
        [ObservableProperty]
        private int m_tabIndex = -1;


        ///// <summary>
        ///// Gets or sets the image associated with the view-model.
        ///// </summary>
        ///// <value>The image associated with the view-model.</value>
        //public ImageSource ImageSource
        //{
        //    get
        //    {
        //        return imageSource;
        //    }
        //    set
        //    {
        //        if (imageSource != value)
        //        {
        //            imageSource = value;
        //            NotifyPropertyChanged("ImageSource");
        //        }
        //    }
        //}


        /// <summary>
        /// Gets or sets the title associated with the view-model.
        /// </summary>
        /// <value>The title associated with the view-model.</value>
        public string Title
        {
            get
            {
                return this.m_isModified ? (m_title + "*") : m_title;
            }
            set => SetProperty(ref m_title, value);
        }

        /// <summary>
        /// Whether the information for the view has changed from its origin value (e.g. data in file).
        /// </summary>
        public bool IsModified
        {
            get
            {
                return m_isModified;
            }
            set
            {
                if (SetProperty(ref m_isModified, value))
                {
                    this.OnPropertyChanged(nameof(Title));
                }
            }
        }

        /// <summary>
        /// Gets or sets the window group name associated with the view-model.
        /// </summary>
        /// <value>The window group name associated with the view-model.</value>
        [ObservableProperty]
        private string m_windowGroupName = null;
        /// <summary>
        /// The list of window group options for the view.
        /// </summary>
        [ObservableProperty]
        private string[] m_supportedWindowGroups = null;

        public bool Equals(ItemViewModel other)
        {
            // NOTE: When loading application, view items can be created from the serialized project data, and the view item data will therefore be lazy loaded.
            return Object.ReferenceEquals(this, other) || Object.ReferenceEquals(this.DataContext, other.DataContext) || (!String.IsNullOrEmpty(this.SerializationID) && !String.IsNullOrEmpty(other.SerializationID) && this.SerializationID == other.SerializationID);
        }
    }


    //public static class ItemViewModelSupport
    //{
    //    public static bool IsShownInDocuments(this ItemViewModel view)
    //    {
    //        return view.WindowGroupName == HostAppModel.WG_DOCUMENT;
    //    }
    //    public static bool IsShownInPrimary(this ItemViewModel view)
    //    {
    //        return view.WindowGroupName == HostAppModel.WG_PRIMARY;
    //    }
    //    public static bool IsShownInSecondary(this ItemViewModel view)
    //    {
    //        return view.WindowGroupName == HostAppModel.WG_SECONDARY;
    //    }
    //    public static bool IsShownInBottom(this ItemViewModel view)
    //    {
    //        return view.WindowGroupName == HostAppModel.WG_BOTTOM;
    //    }
    //}
}
