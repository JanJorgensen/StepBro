using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace StepBro.UI.Controls;

public partial class ProjectExplorerView : UserControl
{
    public ProjectExplorerView()
    {
        InitializeComponent();

        var model = new StepBro.HostSupport.Models.ProjectExplorerViewModel();
        model.RootNodes.Add(new StepBro.HostSupport.Models.TreeFolderNode("Anders", ""));
        var bent = new StepBro.HostSupport.Models.TreeFolderNode("Bent", "");
        bent.ChildNodes.Add(new StepBro.HostSupport.Models.TreeFolderNode("Bodil", ""));
        bent.ChildNodes.Add(new StepBro.HostSupport.Models.TreeFolderNode("Britta", ""));
        bent.ChildNodes.Add(new StepBro.HostSupport.Models.TreeFolderNode("Berit", ""));
        model.RootNodes.Add(bent);
        model.RootNodes.Add(new StepBro.HostSupport.Models.TreeFolderNode("Christian", ""));

        this.DataContext = model;
    }
}