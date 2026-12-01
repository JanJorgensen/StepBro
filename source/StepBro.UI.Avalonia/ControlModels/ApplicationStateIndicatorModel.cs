using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using static StepBro.Core.Host.IHostTaskHandler;

namespace StepBro.UI.ControlModels
{
    public partial class ApplicationStateIndicatorModel : ObservableObject
    {
        private readonly DispatcherTimer m_timer = new() { Interval = new TimeSpan(0, 0, 0, 1, 0) };
        private string m_taskWorkingText = "Ready";
        private int m_animationIndex = 0;
        private const int ANIMATION_STEPS = 4;

        public ApplicationStateIndicatorModel()
        {
            this.Text = "Just designing \u25D3";
        }

        public ApplicationStateIndicatorModel(StepBro.Core.Host.IHostTaskHandler taskHandler)
        {
            taskHandler.StateChangeEvent += TaskHandler_StateChangeEvent;
        }

        private void TaskHandler_StateChangeEvent(object sender, Core.Host.IHostTaskHandler.StateChangedEventArgs e)
        {
            switch (e.State)
            {
                case StateChange.Idle:
                    this.Text = "Ready";
                    m_taskWorkingText = "Ready";
                    this.TaskWorkingState = StateChange.Idle;
                    this.UpdateTaskWorkingState();
                    if (m_timer != null && m_timer.IsEnabled)
                    {
                        m_timer.Stop();
                    }
                    break;
                case StateChange.StartingNew:
                    m_taskWorkingText = e.WorkingText;
                    if (m_timer != null)
                    {
                        if (!m_timer.IsEnabled)
                        {
                            m_animationIndex = 0;
                            m_timer.Start();
                        }
                    }
                    if (this.TaskWorkingState == StateChange.Idle)
                    {
                        this.TaskWorkingState = StateChange.StartingNew;
                        this.UpdateTaskWorkingState();
                    }
                    break;
                case StateChange.StillWorking:
                    // Will never be sent from the HostApplicationTaskHandler.
                    break;
                default:
                    break;
            }
        }

        private void UpdateTaskWorkingState()
        {
            string text = m_taskWorkingText;
            if (m_timer != null && this.TaskWorkingState != StateChange.Idle)
            {
                switch (m_animationIndex)
                {
                    case 0:
                        text += " \u25D0";
                        break;
                    case 1:
                        text += " \u25D3";
                        break;
                    case 2:
                        text += " \u25D1";
                        break;
                    case 3:
                        text += " \u25D2";
                        break;
                    default:
                        break;
                }
            }
            this.Text = text;
            System.Diagnostics.Debug.WriteLine("TaskWorkingState: " + this.TaskWorkingState.ToString() + " - " + text);
        }

        [ObservableProperty]
        private string m_text = "";

        [ObservableProperty]
        private StateChange m_taskWorkingState = StateChange.Idle;
    }
}
