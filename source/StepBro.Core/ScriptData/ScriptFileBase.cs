using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using StepBro.Core.Api;
using StepBro.Core.Data;
using StepBro.Core.DocCreation;
using StepBro.Core.Execution;
using StepBro.Core.File;
using StepBro.Core.General;
using StepBro.Core.Logging;
using StepBro.Core.Parser;

namespace StepBro.Core.ScriptData
{
    internal class ScriptFileBase : LoadedFileBase
    {
        protected StreamReader m_fileStream = null;
        private DateTime m_lastFileChange = DateTime.MinValue;

        internal ScriptFileBase(string filepath, LoadedFileType type) : base(filepath, type)
        {
            m_lastFileChange = DateTime.UtcNow;   // TODO: take this from file timestamp.
            //m_parserFileStream = filestream;
        }

        protected override void DoDispose()
        {
        }

        public override string ToString()
        {
            return $"File: {this.FileName}";
        }

        //public string Namespace { get { return m_namespace; } }

        //public IErrorCollector Errors { get { return m_errors; } }
        //public ErrorCollector ErrorsInternal { get { return m_errors; } }

        public bool HasFileChanged(bool alsoIfFileNotFound = false)
        {
            var path = this.GetFullPath();
            var exist = System.IO.File.Exists(path);
            if (!exist) return alsoIfFileNotFound ? true : false;
            //if (m_parserFileStream == null) return true;
            var lastWrite = System.IO.File.GetLastWriteTime(path);
            return (lastWrite != m_lastFileChange);
        }

        //internal StreamReader GetFileStream(ITextFileSystem fileSystem)
        //{
        //    if (m_fileStream != null)
        //    {
        //        return m_fileStream;
        //    }
        //    var path = this.GetFullPath();
        //    var exist = fileSystem.FileExists(path);
        //    if (m_fileStream != null)
        //    {
        //        if (exist)
        //        {
        //            var lastWrite = fileSystem.GetFileChangeTime(path);
        //            if (lastWrite == m_lastFileChange)
        //            {
        //                return m_fileStream;
        //            }
        //        }
        //        else
        //        {
        //            throw new System.IO.FileNotFoundException($"Script file '{path}' has been deleted.");
        //        }
        //    }
        //    if (exist)
        //    {
        //        m_lastFileChange = fileSystem.GetFileChangeTime(path);
        //        m_fileStream = fileSystem.OpenFileStream(path);
        //        return m_parserFileStream;
        //    }
        //    else
        //    {
        //        throw new System.IO.FileNotFoundException($"Script file '{path}' not found.");
        //    }
        //}

        public DateTime LastFileChange { get; internal set; }
        public DateTime LastParsing { get; internal set; }
        public DateTime LastSuccessfulParsing { get; internal set; }

    }
}
