using StepBro.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace StepBro.HostSupport.Models
{
    public class FileViewModel : ItemViewModel
    {
        public FileViewModel(ILoadedFile file) : base(ViewType.FileDocument, "LoadedFile_" + file.FilePath.Replace(' ', '_'))
        {
            this.DataContext = this;
        }
    }
}
