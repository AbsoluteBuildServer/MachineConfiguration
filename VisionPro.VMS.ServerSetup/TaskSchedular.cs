using System;
using System.Collections.Generic;
using System.Diagnostics;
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

                var fileName = "schtasks.exe";
                var args = string.Format("/Create /F /TN \"{0}\" /SC ONLOGON /TR \"{1}\" /RL HIGHEST", taskName, filePath);
                Process.Start(new ProcessStartInfo(fileName, args) { CreateNoWindow = true, UseShellExecute = false }).WaitForExit();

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
    }
}
