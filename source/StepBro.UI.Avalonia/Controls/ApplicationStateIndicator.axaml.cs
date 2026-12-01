using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using StepBro.UI.ControlModels;
using System;

namespace StepBro.UI.Controls;

public partial class ApplicationStateIndicator : UserControl
{
    public ApplicationStateIndicator()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
    }
}