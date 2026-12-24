using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionPro.VMS.ServerSetup
{
    public static class TaskSchedular
    {
        public static void Create(string taskName, string filePath)
        {
            try
            {
                LogFile.Info($"Creating a scheduled task. Task name: {taskName}. File path: '{filePath}'...");

                // Same definition as the installer's TaskSchedular_Create custom action: any user's
                // logon, highest privileges, no battery limits. Passing the path in XML keeps the
                // space in "Program Files" (with /TR it was cut to "C:\Program").
                var xmlFile = Path.Combine(Path.GetTempPath(), "ABS-task-" + Guid.NewGuid().ToString("N") + ".xml");
                try
                {
                    File.WriteAllText(xmlFile, BuildLogonTaskXml(filePath), Encoding.Unicode);
                    var args = string.Format("/Create /F /TN \"{0}\" /XML \"{1}\"", taskName, xmlFile);
                    using (var p = Process.Start(new ProcessStartInfo("schtasks.exe", args) { CreateNoWindow = true, UseShellExecute = false }))
                    {
                        p.WaitForExit();
                        if (p.ExitCode != 0)
                            throw new ApplicationException($"schtasks exit code {p.ExitCode}.");
                    }
                }
                finally
                {
                    try { File.Delete(xmlFile); } catch { }
                }

                LogFile.Info($"Creating a scheduled task. Task name: {taskName}. File path: '{filePath}'. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Warn($"Creating a scheduled task. Task name: {taskName}. File path: '{filePath}'. Failed. {ex.Message}");
                LogFile.Verbose($"Creating a scheduled task. Task name: {taskName}. File path: '{filePath}'. Failed. {Environment.NewLine}{ex}");
                throw new ApplicationException($"Failed to create a scheduled task. Task name: {taskName}. File path: '{filePath}'.", ex);
            }
        }

        public static void Delete(string taskName)
        {
            try
            {
                LogFile.Info($"Deleting a scheduled task. Task name: {taskName}...");

                var fileName = "schtasks.exe";
                var args = string.Format("/Delete /F /TN \"{0}\"", taskName);
                Process.Start(new ProcessStartInfo(fileName, args) { CreateNoWindow = true, UseShellExecute = false }).WaitForExit();

                LogFile.Info($"Deleting a scheduled task. Task name: {taskName}. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Warn($"Deleting a scheduled task. Task name: {taskName}. Failed. {ex.Message}");
                LogFile.Verbose($"Deleting a scheduled task. Task name: {taskName}. Failed. {Environment.NewLine}{ex}");
            }
        }

        private static string BuildLogonTaskXml(string filePath)
        {
            var command = SecurityElement.Escape(filePath);
            var workingDirectory = SecurityElement.Escape(Path.GetDirectoryName(filePath) ?? "");
            return
"<?xml version=\"1.0\" encoding=\"UTF-16\"?>\r\n" +
"<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">\r\n" +
"  <RegistrationInfo><Description>Shows the VisionPro service status icon in the notification area.</Description></RegistrationInfo>\r\n" +
"  <Triggers><LogonTrigger><Enabled>true</Enabled></LogonTrigger></Triggers>\r\n" +
"  <Principals><Principal id=\"Author\"><GroupId>S-1-5-32-545</GroupId><RunLevel>HighestAvailable</RunLevel></Principal></Principals>\r\n" +
"  <Settings><MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>" +
"<StopIfGoingOnBatteries>false</StopIfGoingOnBatteries><AllowHardTerminate>true</AllowHardTerminate><StartWhenAvailable>false</StartWhenAvailable>" +
"<AllowStartOnDemand>true</AllowStartOnDemand><Enabled>true</Enabled><ExecutionTimeLimit>PT0S</ExecutionTimeLimit><Priority>7</Priority></Settings>\r\n" +
"  <Actions Context=\"Author\"><Exec><Command>" + command + "</Command><WorkingDirectory>" + workingDirectory + "</WorkingDirectory></Exec></Actions>\r\n" +
"</Task>\r\n";
        }
    }
}
