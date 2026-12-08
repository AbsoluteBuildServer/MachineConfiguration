using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace VisionPro.VMS.ServerSetup
{
    public static class ProcessUtil
    {
        public static void Start(string fileName)
        {
            try
            {
                LogFile.Info($"Starting process '{fileName}' (not waiting)...");
                System.Diagnostics.Process.Start(fileName);
                LogFile.Info($"Starting process '{fileName}' (not waiting). Done.");
            }
            catch (Exception ex)
            {
                LogFile.Error($"Starting process '{fileName}' (not waiting). Failed. {ex.Message}");
                LogFile.Verbose($"Starting process '{fileName}' (not waiting). Failed. {Environment.NewLine}{ex}");
                throw new ApplicationException($"Failed to start process '{fileName}'.", ex);
            }
        }

        public static void Kill(string processName)
        {
            try
            {
                LogFile.Info($"Killing process '{processName}'...");
                var processes = System.Diagnostics.Process.GetProcessesByName(processName);
                foreach (var p in processes)
                {
                    LogFile.Info($"Killing process '{processName}' (waiting for 500 milliseconds)...");
                    p.Kill();
                    p.WaitForExit(500);
                    LogFile.Info($"Killing process '{processName}' (waiting for 500 milliseconds). Done.");
                }
                LogFile.Info($"Killing process '{processName}'. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Error($"Killing process '{processName}'. Failed. {ex.Message}");
                LogFile.Verbose($"Killing process '{processName}'. Failed. {Environment.NewLine}{ex}");
                throw new ApplicationException($"Failed to kill process '{processName}'.", ex);
            }
        }
    }
}
