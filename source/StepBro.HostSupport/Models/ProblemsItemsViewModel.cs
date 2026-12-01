using System;
using System.Collections.Generic;
using System.Text;

namespace StepBro.HostSupport.Models
{
    public class ProblemsItemsViewModel : ItemViewModel
    {
        public ProblemsItemsViewModel() : base(ViewType.StepBroView, "Problems")
        {
            //this.SupportedWindowGroups = [HostAppModel.WG_DOCUMENT, HostAppModel.WG_SECONDARY, HostAppModel.WG_BOTTOM];
            this.DataContext = this;
        }
    }
}
