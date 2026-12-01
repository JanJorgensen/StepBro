using StepBro.Core;
using StepBro.Core.Host;
using StepBro.Core.Tasks;
using StepBro.HostSupport.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static StepBro.Core.Host.HostApplicationTaskHandler;

namespace StepBro.HostSupport.Test
{
    [TestClass]
    public class TestHostApplicationTaskHandler
    {
        HostApplicationTaskHandler handler;

        [TestInitialize]
        public void Setup()
        {
            //handler = new HostApplicationTaskHandler();     // Single threaded version.
        }

        [TestCleanup]
        public void Cleanup()
        {
        }

        [TestMethod]
        public void TestInitialization()
        {
            //handler.AddTask(
            //    (ref TaskState state, ref int index, ITaskStateReporting reporting) =>
            //    {
            //        switch (state)
            //        {
            //            case TaskState.Init:
            //                System.Diagnostics.Debug.WriteLine("Task Init");
            //                state = TaskState.Work;
            //                return TaskHandlingAction.ContinueOnWorkerThreadDomain;
            //            case TaskState.Work:
            //                System.Diagnostics.Debug.WriteLine("Task Run");
            //                state = TaskState.Finish;
            //                return TaskHandlingAction.ContinueOnHostDomain;
            //            case TaskState.Finish:
            //                System.Diagnostics.Debug.WriteLine("Task Cleanup");
            //                return TaskHandlingAction.Finish;
            //        }
            //        return TaskHandlingAction.Continue;
            //    }, HostApplicationTaskHandler.Priority.Normal, "", "");
        }
    }
}
