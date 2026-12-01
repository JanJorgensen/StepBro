using StepBro.Core;
using StepBro.Core.General;
using StepBro.Core.Logging;
using StepBro.HostSupport.Models;
using System.Linq;
using StepBroMain = StepBro.Core.Main;

namespace StepBro.HostSupport.Test;

[TestClass]
public class TestLogViewer
{
    private HostAppModel m_app = null;

    [TestInitialize]
    public void Setup()
    {
        m_app = new HostAppModel();
        IService testFileSystemService = null;
        var mockFileSystem = new StepBro.Core.Test.Mocks.TextFileSystemMock(out testFileSystemService);
        IService hostAccessService = null;
        var host = new HostAccess(out hostAccessService);
        m_app.Initialize(testFileSystemService, hostAccessService);
        //Assert.AreEqual(0, m_app.Views.Where(v => v.IsOpen).Count());
    }

    [TestCleanup]
    public void Cleanup()
    {
        StepBroMain.DeinitializeInternal(true);
    }

    [TestMethod]
    public void TestInitialization()
    {
        var listView = m_app.LogViewerModel.ListViewModel;
        var viewPort = listView.ViewPort;
        viewPort.Height = 105;
        viewPort.LineHeight = 10;
        Assert.AreEqual(10, viewPort.MaxLinesVisible);
        Assert.AreEqual(11, viewPort.MaxLinesPartlyVisible);
        Assert.IsFalse(viewPort.IsViewFilled());
        Assert.IsTrue(viewPort.IsInvalidated);      // Invalidated during setup.

        listView.RequestUpdate();
        Assert.IsTrue(viewPort.IsInvalidated);
        var viewPortEntries = viewPort.Refresh();
        Assert.IsFalse(viewPort.IsInvalidated);
        var entryCount = viewPortEntries.Count;
        Assert.AreEqual(2, entryCount);

        // Checking again with no changes; expecting no update.
        listView.RequestUpdate();
        Assert.IsFalse(viewPort.IsInvalidated);
    }

    [TestMethod]
    public void TestAddingEntriesInTailMode()
    {
        var listView = m_app.LogViewerModel.ListViewModel;
        var viewPort = listView.ViewPort;
        viewPort.Height = 105;
        viewPort.LineHeight = 10;
        Assert.IsTrue(viewPort.IsInvalidated);      // Invalidated during setup.

        var initialLogEntryCount = listView.Source.GetState().EffectiveCount;

        listView.RequestUpdate();
        Assert.IsTrue(viewPort.IsInvalidated);
        var viewPortEntries = viewPort.Refresh();
        Assert.IsFalse(viewPort.IsInvalidated);
        var entryCount = viewPortEntries.Count;
        Assert.AreEqual(initialLogEntryCount, entryCount);

        m_app.RootLogger.Log("Activity A");
        Assert.IsFalse(viewPort.IsInvalidated);
        listView.RequestUpdate();
        Assert.IsTrue(viewPort.IsInvalidated);
        viewPortEntries = viewPort.Refresh();
        Assert.IsFalse(viewPort.IsInvalidated);
        entryCount = viewPortEntries.Count;
        Assert.AreEqual(initialLogEntryCount + 1, entryCount);
        Assert.AreEqual("Activity A", (viewPortEntries[(int)initialLogEntryCount].DataObject as LogEntry).Text);
        Assert.IsFalse(viewPort.IsViewFilled());

        for (int i = 0; i < 7; i++)
        {
            m_app.RootLogger.Log("Activity B " + i);
        }
        listView.RequestUpdate();
        Assert.IsTrue(viewPort.IsInvalidated);
        viewPortEntries = viewPort.Refresh();
        Assert.IsFalse(viewPort.IsInvalidated);
        entryCount = viewPortEntries.Count;
        Assert.AreEqual(10, entryCount);
        Assert.IsFalse(viewPort.IsViewFilled());
        Assert.AreEqual("Activity B 0", (viewPortEntries[3] as LogViewTestEntry).LogEntry.Text);
        Assert.AreEqual("Activity B 1", (viewPortEntries[4] as LogViewTestEntry).LogEntry.Text);
        Assert.AreEqual("Activity B 2", (viewPortEntries[5] as LogViewTestEntry).LogEntry.Text);
        Assert.AreEqual("Activity B 3", (viewPortEntries[6] as LogViewTestEntry).LogEntry.Text);
        Assert.AreEqual("Activity B 4", (viewPortEntries[7] as LogViewTestEntry).LogEntry.Text);
        Assert.AreEqual("Activity B 5", (viewPortEntries[8] as LogViewTestEntry).LogEntry.Text);
        Assert.AreEqual("Activity B 6", (viewPortEntries[9] as LogViewTestEntry).LogEntry.Text);

        m_app.RootLogger.Log("Activity C");
        Assert.IsFalse(viewPort.IsInvalidated);
        listView.RequestUpdate();
        Assert.IsTrue(viewPort.IsInvalidated);
        viewPortEntries = viewPort.Refresh();
        Assert.IsFalse(viewPort.IsInvalidated);
        entryCount = viewPortEntries.Count;
        Assert.AreEqual(10, entryCount);
        Assert.IsFalse(viewPort.IsViewFilled());
        Assert.AreEqual("Activity A", (viewPortEntries[1] as LogViewTestEntry).LogEntry.Text);    // Now scrolled one line up.
        Assert.AreEqual("Activity B 0", (viewPortEntries[2] as LogViewTestEntry).LogEntry.Text);
        Assert.AreEqual("Activity B 1", (viewPortEntries[3] as LogViewTestEntry).LogEntry.Text);
        Assert.AreEqual("Activity B 2", (viewPortEntries[4] as LogViewTestEntry).LogEntry.Text);
        Assert.AreEqual("Activity B 3", (viewPortEntries[5] as LogViewTestEntry).LogEntry.Text);
        Assert.AreEqual("Activity B 4", (viewPortEntries[6] as LogViewTestEntry).LogEntry.Text);
        Assert.AreEqual("Activity B 5", (viewPortEntries[7] as LogViewTestEntry).LogEntry.Text);
        Assert.AreEqual("Activity B 6", (viewPortEntries[8] as LogViewTestEntry).LogEntry.Text);
        Assert.AreEqual("Activity C", (viewPortEntries[9] as LogViewTestEntry).LogEntry.Text);
        listView.RequestUpdate();
        Assert.IsFalse(viewPort.IsInvalidated);
    }

}
