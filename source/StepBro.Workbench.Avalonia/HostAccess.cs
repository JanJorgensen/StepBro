using StepBro.Core;
using StepBro.Core.Execution;
using StepBro.Core.Host;
using StepBro.Workbench.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepBro.Workbench
{
    internal class HostAccess : StepBro.Core.Host.HostAccessBase<HostAccess>
    {
        MainWindowViewModel m_main = null;

        public HostAccess(out IService serviceAccess) : base("Host", out serviceAccess)
        {
        }

        internal void SetMainModel(MainWindowViewModel main)
        {
            m_main = main;
        }

        public override HostType Type { get { return HostType.Avalonia; } }

        public override IEnumerable<Type> ListHostCodeModuleTypes()
        {
            yield break;
        }

        public override bool SupportsUserInteraction { get { return true; } }

        public override UserInteraction SetupUserInteraction(ICallContext context, string header)
        {
            // TODO
            //var interaction = new UserInteraction();
            //interaction.HeaderText = header;
            //m_mainForm.OpenUserInteraction(interaction);
            //return interaction;
            return null;
        }
    }
}
