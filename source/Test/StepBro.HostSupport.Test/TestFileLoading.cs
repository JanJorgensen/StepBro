using StepBro.Core;
using StepBro.Core.General;
using StepBro.HostSupport.Models;
using System.Linq;
using StepBroMain = StepBro.Core.Main;

namespace StepBro.HostSupport.Test
{
    [TestClass]
    public class TestFileLoading
    {
        HostAppModel appModel;

        [TestInitialize]
        public void Setup()
        {
            IService testFileSystemService = null;
            var mockFileSystem = new StepBro.Core.Test.Mocks.TextFileSystemMock(out testFileSystemService);
            mockFileSystem.AddSomeScriptFiles();
            appModel = new HostAppModel();
            IService hostAccessService = null;
            var host = new HostAccess(out hostAccessService);
            appModel.Initialize(testFileSystemService, hostAccessService);
        }

        [TestCleanup]
        public void Cleanup()
        {
            StepBroMain.DeinitializeInternal(true);
        }

        [TestMethod]
        public void TestInitialization()
        {
            
            Assert.AreEqual(0, StepBroMain.GetLoadedFilesManager().ListFiles<ILoadedFile>().Count());
        }

        [TestMethod]
        public void LoadOneScriptfile()
        {
            var file = appModel.LoadScriptFile("c:/examples/scripts/Demo Procedure.sbs", openView: true);
            Assert.IsNotNull(file);

            appModel.ParseAllFilesCommand.Execute(null);

            System.Threading.Thread.Sleep(200);

            //Assert.AreEqual(InitialViewCount + 1, appModel.Views.Count);
            //Assert.IsTrue(appModel.Views[0].IsOpen);
        }

        [TestMethod]
        public void LoadOneScriptfileBehind()
        {
            //var hostAppModel = new HostAppModel();
            //hostAppModel.Initialize();
            //Assert.AreEqual(0, hostAppModel.Views.Count);

            var file = StepBroMain.LoadScriptFile(new object(), "c:/examples/scripts/Demo Procedure.sbs");
            Assert.IsNotNull(file);
            //Assert.AreEqual(1, appModel.Views.Count);
            //Assert.IsFalse(appModel.Views[0].IsOpen);
        }

        [TestMethod]
        public void LoadOneScriptfileDeleteDocItem()
        {
            //var hostAppModel = new HostAppModel();
            //hostAppModel.Initialize();
            //Assert.AreEqual(0, hostAppModel.Views.Count);

            var file = appModel.LoadScriptFile("c:/examples/scripts/Demo Procedure.sbs", openView: true);
            Assert.IsNotNull(file);
            //Assert.AreEqual(1, appModel.Views.Count);

            //appModel.Views.Remove(appModel.Views.First(v => v.Title == "Demo Procedure.sbs"));    // What happens when user closes the document view.
            //Assert.AreEqual(0, appModel.Views.Count);
            Assert.AreEqual(1, StepBroMain.GetLoadedFilesManager().ListFiles<ILoadedFile>().ToList().Count());
        }
    }
}
