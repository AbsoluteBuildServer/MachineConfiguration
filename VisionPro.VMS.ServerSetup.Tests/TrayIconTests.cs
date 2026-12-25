using System;
using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace VisionPro.VMS.ServerSetup.Tests
{
    /// <summary>
    /// Choosing an option must not take away a tray icon: only the uninstaller removes them.
    /// </summary>
    public class TrayIconTests
    {
        [Theory]
        [InlineData(@"TaskSchedular\.Delete\(")]
        [InlineData(@"ProcessUtil\.Kill\(systray")]
        public void No_option_removes_a_tray_icon(string removal)
        {
            var code = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ServerConfig.cs.txt"));
            Assert.Contains("TaskSchedular.Create(", code);
            Assert.DoesNotMatch(new Regex(removal), code);
        }
    }
}
