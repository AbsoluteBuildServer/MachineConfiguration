using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionPro.VMS.ServerSetup
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            WaitForInstallToQuit();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            LogFile.Info(new string('*', 150));
            LogFile.Info($"{new string(' ', 15)}VMS Server Setup is running. args='{string.Join(" ", args)}'");
            LogFile.Info(new string('*', 150));

            if (args.Length == 0)
            {
                if (!SingleInstance())
                {
                    return;
                }
                LogFile.Verbose($"Running Application.Run showing the main form (args.Length == 0)...");
                Application.Run(new MainForm());
                LogFile.Verbose($"Running Application.Run showing the main form (args.Length == 0). Done.");
            }
            else
            {
                var arguments = Arguments.Parse(args);
                if (arguments.Silent)
                {
                    LogFile.Verbose($"Running ServerConfig.ExecutePreviousOption without showing the form...");
                    ServerConfig.ExecutePreviousUserSelection(ServerMode.Silent);
                    LogFile.Verbose($"Running ServerConfig.ExecutePreviousOption without showing the form. Done.");
                }
                else
                {
                    LogFile.Verbose($"Running Application.Run showing the main form (args.Length != 0)...");
                    Application.Run(new MainForm(arguments));
                    LogFile.Verbose($"Running Application.Run showing the main form (args.Length != 0). Done.");
                }
            }

            LogFile.Info(new string('*', 150));
            LogFile.Info($"{new string(' ', 15)}VMS Server Setup is exiting. args='{string.Join(" ", args)}'");
            LogFile.Info(new string('*', 150));
        }

        static bool SingleInstance()
        {
            var mutex = new Mutex(false, "ABSln.VMS.ServerSetup");
            if (!mutex.WaitOne(0, false))
            {
                mutex.Close();
                mutex = null;
                return false;
            }
            return true;
        }

        static void WaitForInstallToQuit()
        {
            LogFile.Info($"Waiting for the VMS installation to finish...");

            Process[] processes = null;

            try
            {
                processes = Process.GetProcesses();
            }
            catch (Exception ex)
            {
                LogFile.Warn($"Waiting for the VMS installation to finish failed. Failed to get processes list. {ex.Message}");
            }

            //
            // The VMS installation has two running processes. This is how Advanced Installer works.
            // So we need to wait for both processes to finish.
            //
            var currentProcessId = Process.GetCurrentProcess().Id;
            var processesToWaitFor = new List<Process>();
            foreach (var p in processes)
            {
                if (p.Id == currentProcessId)
                {
                    continue;
                }

                try
                {
                    var m = p.Modules[0];
                    var fileInfo = FileVersionInfo.GetVersionInfo(m.FileName);
                    var productName = (fileInfo.ProductName ?? string.Empty)?.ToLower() ?? string.Empty;
                    var fileDescription = (fileInfo.FileDescription ?? string.Empty)?.ToLower() ?? string.Empty;
                    var companyName = (fileInfo.CompanyName ?? string.Empty)?.ToLower() ?? string.Empty;
                    if (productName.Contains("visionpro vms") &&
                        fileDescription.Contains("visionpro vms installer") &&
                        companyName.Contains("absln"))
                    {
                        processesToWaitFor.Add(p);
                    }
                }
                catch { }
            }

            foreach (var p in processesToWaitFor)
            {
                LogFile.Info($"Waiting for the VMS installation to finish... Waiting on process id: {p.Id}.");
                p.WaitForExit();
            }

            LogFile.Info($"Waiting for the VMS installation to finish. Done.");
        }
    }
}
