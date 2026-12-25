using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Xml.XPath;

namespace VisionPro.VMS.ServerSetup
{
    public enum ServerMode { User, Silent }

    internal static class ServerConfig
    {
        public static void ExecutePreviousUserSelection(ServerMode mode)
        {
            LogFile.Info($"Executing previous user's selection. mode={mode}...");

            var saved = ReadSavedFile();
            if (saved.Option == Options.Unknown)
            {
                saved.Option = Options.NVR;
            }

            var restartWhenDone = mode == ServerMode.Silent;

            ExecuteUserSelection(saved, true, restartWhenDone, true);

            if (restartWhenDone)
            {
                //
                // Restart the machine.
                //
                LogFile.Info($"Restarting the machine.");
                Process.Start(new ProcessStartInfo("shutdown", "/r /f /t 5")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
            }

            LogFile.Info($"Executing previous user's selection. mode={mode}. Done.");
        }

        public static void ExecuteUserSelection(Saved saved, bool markComplete, bool restartWhenDone, bool executePreviousOption)
        {
            LogFile.Info($"Executing user's selection. option={saved.Option}, SetRNVR={saved.SetRNVR}, markComplete={markComplete}, restarting={restartWhenDone}...");

            var exceptions = new List<Exception>();

            var serviceName_AS = "ABS AppServer";
            var serviceName_RAS = "ABS RAS";
            var serviceName_NVR = "ABS NVR";
            var serviceName_Analytics = "ABS Analytics";

            var taskSchedularName_AS = "VisionPro Application Server's Systray";
            var taskSchedularName_NVR = "VisionPro NVR's Systray";
            var taskSchedularName_Analytics = "VisionPro Analytics Server's Systray";


            var systrayFilePath_AS = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"ABSolutions\AppServer\SysTrayApp\ABS.AppServer.Systray.exe");
            var systrayFilePath_NVR = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"ABSolutions\NVR\SysTrayApp\ABS.NVR.Systray.exe");
            var systrayFilePath_Analytics = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"ABSolutions\Analytics\SysTrayApp\ABS.Analytics.Systray.exe");

            var redundancyFilePath_NVR = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"ABSolutions\NVR\Data\redundancy.xml");

            try
            {
                //
                // The NVR looks for a 'redundancy.xml' file to determine if it is a NVR or RNVR.
                // At the moment the file is expected to be an empty file.
                //
                if (saved.SetRNVR)
                {
                    if (!File.Exists(redundancyFilePath_NVR))
                    {
                        //
                        // Make sure the directory exists before creating the file.
                        //
                        var parentDirectory = Path.GetDirectoryName(redundancyFilePath_NVR);
                        if (!Directory.Exists(parentDirectory))
                        {
                            Directory.CreateDirectory(parentDirectory);
                        }

                        LogFile.Info($"Creating '{Path.GetFileName(redundancyFilePath_NVR)}'...");
                        File.Create(redundancyFilePath_NVR);
                        LogFile.Info($"Creating '{Path.GetFileName(redundancyFilePath_NVR)}'. Done.");
                    }
                }
                else
                {
                    if (File.Exists(redundancyFilePath_NVR))
                    {
                        LogFile.Info($"Deleting '{Path.GetFileName(redundancyFilePath_NVR)}'...");
                        File.Delete(redundancyFilePath_NVR);
                        LogFile.Info($"Deleting '{Path.GetFileName(redundancyFilePath_NVR)}'. Done.");
                    }
                }


                //
                // Determine which services to start.
                // Tray icons are only ever added here: the uninstaller alone removes them.
                //
                switch (saved.Option)
                {
                    case Options.AllInOne:
                        RunAndCatchException(exceptions, () => { WebSite.Start(); });
                        // The installer now creates the all-users ABSLogo.lnk desktop shortcut;
                        // remove the per-user one older versions made so there is only one.
                        RunAndCatchException(exceptions, () => { Shortcut.Delete(); });
                        RunAndCatchException(exceptions, () => { TaskSchedular.Create(taskSchedularName_AS, systrayFilePath_AS); });
                        RunAndCatchException(exceptions, () => { TaskSchedular.Create(taskSchedularName_NVR, systrayFilePath_NVR); });
                        RunAndCatchException(exceptions, () => { TaskSchedular.Create(taskSchedularName_Analytics, systrayFilePath_Analytics); });
                        RunAndCatchException(exceptions, () => { Service.SetAutomatic(serviceName_NVR); });
                        RunAndCatchException(exceptions, () => { Service.SetAutomatic(serviceName_Analytics); });
                        if (!executePreviousOption)
                        {
                            RunAndCatchException(exceptions, () => { Service.SetAutomatic(serviceName_AS); });
                            RunAndCatchException(exceptions, () => { Service.SetAutomatic(serviceName_RAS); });
                        }
                        if (!restartWhenDone)
                        {
                            //
                            // The AS service MUST run before the RAS service to allow the AS to
                            // run its application migration.
                            //
                            RunAndCatchException(exceptions, () => { Service.Start(serviceName_AS); });
                            RunAndCatchException(exceptions, () => { Service.Start(serviceName_RAS); });
                            RunAndCatchException(exceptions, () => { Service.Start(serviceName_NVR); });
                            RunAndCatchException(exceptions, () => { Service.Start(serviceName_Analytics); });
                            RunAndCatchException(exceptions, () => { ProcessUtil.Start(systrayFilePath_AS); });
                            RunAndCatchException(exceptions, () => { ProcessUtil.Start(systrayFilePath_NVR); });
                            RunAndCatchException(exceptions, () => { ProcessUtil.Start(systrayFilePath_Analytics); });
                        }
                        break;

                    case Options.AS:
                        RunAndCatchException(exceptions, () => { WebSite.Start(); });
                        // See AllInOne: the installer owns the desktop shortcut now.
                        RunAndCatchException(exceptions, () => { Shortcut.Delete(); });
                        RunAndCatchException(exceptions, () => { TaskSchedular.Create(taskSchedularName_AS, systrayFilePath_AS); });
                        RunAndCatchException(exceptions, () => { Service.Stop(serviceName_NVR); });
                        RunAndCatchException(exceptions, () => { Service.Disable(serviceName_NVR); });
                        RunAndCatchException(exceptions, () => { Service.Stop(serviceName_Analytics); });
                        RunAndCatchException(exceptions, () => { Service.Disable(serviceName_Analytics); });
                        if (!executePreviousOption)
                        {
                            RunAndCatchException(exceptions, () => { Service.SetAutomatic(serviceName_AS); });
                            RunAndCatchException(exceptions, () => { Service.SetAutomatic(serviceName_RAS); });
                        }

                        if (!restartWhenDone)
                        {
                            //
                            // The AS service MUST run before the RAS service to allow the AS to
                            // run its application migration.
                            //
                            RunAndCatchException(exceptions, () => { Service.Start(serviceName_AS); });
                            RunAndCatchException(exceptions, () => { Service.Start(serviceName_RAS); });
                            RunAndCatchException(exceptions, () => { ProcessUtil.Start(systrayFilePath_AS); });
                        }
                        break;

                    case Options.NVR:
                        RunAndCatchException(exceptions, () => { WebSite.Stop(); });
                        RunAndCatchException(exceptions, () => { Shortcut.Delete(); });
                        RunAndCatchException(exceptions, () => { TaskSchedular.Create(taskSchedularName_NVR, systrayFilePath_NVR); });
                        RunAndCatchException(exceptions, () => { Service.Stop(serviceName_AS); });
                        RunAndCatchException(exceptions, () => { Service.Stop(serviceName_RAS); });
                        RunAndCatchException(exceptions, () => { Service.Disable(serviceName_AS); });
                        RunAndCatchException(exceptions, () => { Service.Disable(serviceName_RAS); });
                        RunAndCatchException(exceptions, () => { Service.Stop(serviceName_Analytics); });
                        RunAndCatchException(exceptions, () => { Service.Disable(serviceName_Analytics); });
                        RunAndCatchException(exceptions, () => { Service.SetAutomatic(serviceName_NVR); });
                        if (!restartWhenDone)
                        {
                            RunAndCatchException(exceptions, () => { Service.Start(serviceName_NVR); });
                            RunAndCatchException(exceptions, () => { ProcessUtil.Start(systrayFilePath_NVR); });
                        }
                        break;

                    case Options.Analytics:
                        RunAndCatchException(exceptions, () => { WebSite.Stop(); });
                        RunAndCatchException(exceptions, () => { Shortcut.Delete(); });
                        RunAndCatchException(exceptions, () => { TaskSchedular.Create(taskSchedularName_Analytics, systrayFilePath_Analytics); });
                        RunAndCatchException(exceptions, () => { Service.Stop(serviceName_NVR); });
                        RunAndCatchException(exceptions, () => { Service.Stop(serviceName_AS); });
                        RunAndCatchException(exceptions, () => { Service.Stop(serviceName_RAS); });
                        RunAndCatchException(exceptions, () => { Service.Disable(serviceName_NVR); });
                        RunAndCatchException(exceptions, () => { Service.Disable(serviceName_AS); });
                        RunAndCatchException(exceptions, () => { Service.Disable(serviceName_RAS); });
                        RunAndCatchException(exceptions, () => { Service.SetAutomatic(serviceName_Analytics); });
                        if (!restartWhenDone)
                        {
                            RunAndCatchException(exceptions, () => { Service.Start(serviceName_Analytics); });
                            RunAndCatchException(exceptions, () => { ProcessUtil.Start(systrayFilePath_Analytics); });
                        }
                        break;
                }

                if (markComplete)
                {
                    MarkComplete(saved);
                }

                LogFile.Info($"Executing user's selection. option={saved.Option}, SetRNVR={saved.SetRNVR}, markComplete={markComplete}, restarting={restartWhenDone}. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Error($"Executing user's selection. Failed. {ex.Message}");
                LogFile.Verbose($"Executing user's selection. Failed. {Environment.NewLine}{ex}");
                exceptions.Add(ex);
            }

            if (exceptions.Any())
            {
                throw new AggregateException(exceptions);
            }
        }

        private static void RunAndCatchException(List<Exception> exceptions, Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                exceptions.Add(ex);
            }
        }

        public static Saved ReadSavedFile()
        {
            Saved saved = null;

            try
            {
                LogFile.Info($"Reading the 'saved' file...");

                var filePath = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "saved");
                if (File.Exists(filePath))
                {
                    var serializer = new XmlSerializer(typeof(Saved));
                    using (var stream = new FileStream(filePath, FileMode.Open))
                    {
                        saved = serializer.Deserialize(stream) as Saved;
                    }
                }

                LogFile.Info($"Reading the 'saved' file. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Warn($"Reading the 'saved' file. Failed. {ex.Message}");
                LogFile.Verbose($"Reading the 'saved' file. Failed. {Environment.NewLine}{ex}");
            }

            if (saved == null)
            {
                saved = new Saved { Option = Options.Unknown };
            }

            return saved;
        }

        private static void CreateSavedFile(Saved saved)
        {
            LogFile.Info($"Creating the 'saved' file...");

            //
            // Create a "saved" file to save the selected options.
            //
            var filePath = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "saved");
            var serializer = new XmlSerializer(typeof(Saved));
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                serializer.Serialize(stream, saved);
            }

            LogFile.Info($"Creating the 'saved' file. Done.");
        }

        private static void MarkComplete(Saved saved)
        {
            try
            {
                CreateSavedFile(saved);
            }
            catch (Exception ex)
            {
                LogFile.Warn($"Creating the 'saved' file. Failed. {ex.Message}");
                LogFile.Verbose($"Creating the 'saved' file. Failed. {Environment.NewLine}{ex}");
            }

            //
            // Remove the following key from the registry.
            // This key make the launcher run again on log-on.
            //
            try
            {
                LogFile.Info($"Making sure the Launcher will not run at next logon...");

                var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
                if (key != null)
                {
                    // Remove both the current and the legacy (pre-rename) autostart value names.
                    key.DeleteValue("VisionPro Server Setup", false);
                    key.DeleteValue("VisionPro VMS Launcher", false);
                    key.DeleteValue("ABSln VMS Launcher", false);
                    key.Close();
                }

                LogFile.Info($"Making sure the Launcher will not run at next logon. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Warn($"Making sure the Launcher will not run at next logon. Failed. {ex.Message}");
                LogFile.Verbose($"Making sure the Launcher will not run at next logon. Failed. {Environment.NewLine}{ex}");
            }
        }
    }
}
