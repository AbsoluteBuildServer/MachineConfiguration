using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Xunit;

namespace VisionPro.VMS.ServerSetup.Tests
{
    /// <summary>
    /// After an install the window waits for a choice. Closing it without one must change nothing:
    /// it used to configure the machine as "NVR only", which disabled the application server.
    /// </summary>
    public class CloseWithoutChoiceTests
    {
        private const int WM_QUERYENDSESSION = 0x0011;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

        // Records what the form asks for instead of configuring this machine.
        private class RecordingActions : ISetupActions
        {
            public readonly List<Options> Executed = new List<Options>();

            public Saved ReadSavedFile()
            {
                return new Saved { Option = Options.Unknown };
            }

            public void ExecuteUserSelection(Saved saved, bool markComplete, bool restartWhenDone, bool executePreviousOption)
            {
                Executed.Add(saved.Option);
            }
        }

        [Fact]
        public void Closing_the_window_changes_nothing()
        {
            var closed = CloseReason.None;
            var actions = OpenAfterInstall(form =>
            {
                form.FormClosing += (s, e) => closed = e.CloseReason;
                form.Close();
            });

            Assert.Equal(CloseReason.UserClosing, closed);
            Assert.Empty(actions.Executed);
        }

        [Fact]
        public void Restarting_Windows_changes_nothing()
        {
            var closed = CloseReason.None;
            var actions = OpenAfterInstall(form =>
            {
                form.FormClosing += (s, e) => closed = e.CloseReason;
                SendMessage(form.Handle, WM_QUERYENDSESSION, IntPtr.Zero, IntPtr.Zero);
            });

            Assert.Equal(CloseReason.WindowsShutDown, closed);
            Assert.Empty(actions.Executed);
        }

        private static RecordingActions OpenAfterInstall(Action<Form> test)
        {
            var actions = new RecordingActions();
            Exception failure = null;
            var thread = new Thread(() =>
            {
                try
                {
                    using (var form = new MainForm(Arguments.Parse(new[] { "origin=setup" }), actions))
                    {
                        form.Opacity = 0;
                        form.ShowInTaskbar = false;
                        form.Show();
                        test(form);
                    }
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "The form did not close.");
            if (failure != null)
            {
                throw new Exception("The form failed.", failure);
            }
            return actions;
        }
    }
}
