using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Xunit;

namespace VisionPro.VMS.ServerSetup.Tests
{
    /// <summary>The Analytics Server can be chosen on its own and is part of All-In-One.</summary>
    public class AnalyticsOptionTests
    {
        private static readonly string Code = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ServerConfig.cs.txt"));

        [Theory]
        [InlineData("AllInOne")]
        [InlineData("Analytics")]
        public void These_options_run_analytics_with_its_icon(string option)
        {
            var steps = StepsOf(option);
            Assert.Contains("TaskSchedular.Create(taskSchedularName_Analytics", steps);
            Assert.Contains("Service.SetAutomatic(serviceName_Analytics)", steps);
            Assert.Contains("Service.Start(serviceName_Analytics)", steps);
            Assert.Contains("ProcessUtil.Start(systrayFilePath_Analytics)", steps);
        }

        [Theory]
        [InlineData("AS")]
        [InlineData("NVR")]
        public void These_options_switch_analytics_off(string option)
        {
            var steps = StepsOf(option);
            Assert.Contains("Service.Stop(serviceName_Analytics)", steps);
            Assert.Contains("Service.Disable(serviceName_Analytics)", steps);
        }

        [Fact]
        public void Analytics_alone_switches_the_other_servers_off()
        {
            var steps = StepsOf("Analytics");
            foreach (var service in new[] { "AS", "RAS", "NVR" })
                Assert.Contains($"Service.Disable(serviceName_{service})", steps);
        }

        [Fact]
        public void Choosing_analytics_in_the_window_configures_it()
        {
            var executed = new List<Options>();
            Exception failure = null;
            var thread = new Thread(() =>
            {
                try
                {
                    using (var form = new MainForm(Arguments.Parse(new[] { "origin=self", "option=Analytics" }), new Recorder(executed)) { Opacity = 0, ShowInTaskbar = false })
                    {
                        form.Show();
                        var end = DateTime.Now.AddSeconds(10);
                        while (executed.Count == 0 && DateTime.Now < end)
                        {
                            Application.DoEvents();
                            Thread.Sleep(20);
                        }
                    }
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            Assert.True(thread.Join(TimeSpan.FromSeconds(30)));
            Assert.Null(failure);
            Assert.Equal(Options.Analytics, Assert.Single(executed));
        }

        private static string StepsOf(string option)
        {
            var match = Regex.Match(Code, $@"case Options\.{option}:(.*?)\bbreak;", RegexOptions.Singleline);
            Assert.True(match.Success);
            return match.Groups[1].Value;
        }

        private class Recorder : ISetupActions
        {
            private readonly List<Options> executed;

            public Recorder(List<Options> executed)
            {
                this.executed = executed;
            }

            public Saved ReadSavedFile()
            {
                return new Saved();
            }

            public void ExecuteUserSelection(Saved saved, bool markComplete, bool restartWhenDone, bool executePreviousOption)
            {
                lock (executed)
                    executed.Add(saved.Option);
            }
        }
    }
}
