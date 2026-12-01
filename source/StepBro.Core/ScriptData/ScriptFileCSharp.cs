using CSScriptLib;
using StepBro.Core.General;
using StepBro.Core.Logging;

namespace StepBro.Core.ScriptData
{
    internal class ScriptFileCSharp : ScriptFileBase
    {
        internal ScriptFileCSharp(string filepath) : base(filepath, LoadedFileType.CSharp)
        {
        }

        protected override void DoDispose()
        {
        }

        public void ToBeDeleted()
        {
            var info = new CompileInfo { AssemblyFile = "script.dll" };
            //var info = new CompileInfo { RootClass = "CSScript", AssemblyFile = "script.dll" };
            string code = @"
                using System;
                using StepBro.Core;

                namespace MySharpThing;
                
                //System.Diagnostics.Debug.WriteLine($""User: {user()}"");

                enum Things { Pencil, Banana, Rubberband };

                public class ScriptClass
                {
                    public static int Sum(int a, int b)
                    {
                        return a + b;
                    }
                }
                
                //string user() => Environment.UserName;
                ";


            var scriptAssembly = CSScript.Evaluator
                                 .ReferenceAssemblyByName("StepBro.Core")
                                 .ReferenceDomainAssemblies() //.CompileFile
                                 .CompileCode(code, info);
            var types = scriptAssembly.GetTypes();
            var t = scriptAssembly.GetType("MySharpThing.ScriptClass");
            var m = t.GetMethod("Sum");
            var res = m.Invoke(null, new object[] { 45, 92 });
            System.Diagnostics.Debug.WriteLine($"Script Result: {res.ToString()}");
        }
    }
}
