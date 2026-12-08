using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Deployment.WindowsInstaller;
using System.ServiceProcess;
using System.Diagnostics;
using System.Threading;
using System.IO;
using System.Windows.Forms;
using System.Linq;

namespace CustomActions.Common
{
    public class CommonActions
    {
        private static TimeSpan SERVICE_TIMEOUT = TimeSpan.FromSeconds(30);

        public const string SERVICE_NAME = "serviceName";
        public const string PROCESS_NAME_WAIT_FOR_EXIT = "processNameWaitForExit";
        public const string PROCESS_NAME = "processName";
        public const string PATH = "path";
        public const string FILE_PATH = "filePath";
        public const string RECURSIVE = "recursive";
        public const string ONLY_IF_EMPTY = "onlyIfEmpty";

        [CustomAction]
        public static ActionResult SetServiceFailure(Session session)
        {
            try
            {
                var serviceName = session.GetActionData(CommonActions.SERVICE_NAME, "");

                if (string.IsNullOrEmpty(serviceName))
                {
                    session.Log(string.Format("SetServiceFailure - '{0}' parameter is empty.", CommonActions.SERVICE_NAME));
                    return ActionResult.Success;
                }

                //
                // There is no way to change the failure options of an already installed service in .NET
                // so we'll use sc.exe to do that.
                //
                var startInfo = new ProcessStartInfo("sc.exe", string.Format("failure \"{0}\" reset= 10 actions= restart/1/restart/1/restart/1", serviceName))
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                var p = Process.Start(startInfo);
                p.WaitForExit();
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult SetServiceDisabled(Session session)
        {
            try
            {
                var serviceName = session.GetActionData(CommonActions.SERVICE_NAME, "");

                if (string.IsNullOrEmpty(serviceName))
                {
                    session.Log(string.Format("SetServiceDisabled - '{0}' parameter is empty.", CommonActions.SERVICE_NAME));
                    return ActionResult.Success;
                }

                //
                // There is no way to change the startup mode of an already installed service in .NET
                // so we'll use sc.exe to configure the service.
                //
                var startInfo = new ProcessStartInfo("sc.exe", string.Format("config \"{0}\" start= disabled", serviceName))
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                var p = Process.Start(startInfo);
                p.WaitForExit();
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult SetServiceAutomatic(Session session)
        {
            try
            {
                var serviceName = session.GetActionData(CommonActions.SERVICE_NAME, "");

                if (string.IsNullOrEmpty(serviceName))
                {
                    session.Log(string.Format("SetServiceAutomatic - '{0}' parameter is empty.", CommonActions.SERVICE_NAME));
                    return ActionResult.Success;
                }

                //
                // There is no way to change the startup mode of an already installed service in .NET
                // so we'll use sc.exe to configure the service.
                //
                var startInfo = new ProcessStartInfo("sc.exe", string.Format("config \"{0}\" start= auto", serviceName))
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                var p = Process.Start(startInfo);
                p.WaitForExit();
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult StopService(Session session)
        {
            try
            {
                var serviceName = session.GetActionData(CommonActions.SERVICE_NAME, "");
                var processName = session.GetActionData(CommonActions.PROCESS_NAME_WAIT_FOR_EXIT, "");

                //
                // Stop the service.
                //
                if (string.IsNullOrEmpty(serviceName))
                {
                    session.Log(string.Format("StopService - '{0}' parameter is empty.", CommonActions.SERVICE_NAME));
                    return ActionResult.Success;
                }

                var sc = new ServiceController(serviceName);
                switch (sc.Status)
                {
                    case ServiceControllerStatus.Paused:
                    case ServiceControllerStatus.Running:
                        sc.Stop();
                        sc.WaitForStatus(ServiceControllerStatus.Stopped, SERVICE_TIMEOUT);
                        break;

                    case ServiceControllerStatus.StopPending:
                        sc.WaitForStatus(ServiceControllerStatus.Stopped, SERVICE_TIMEOUT);
                        break;

                    case ServiceControllerStatus.StartPending:
                        sc.WaitForStatus(ServiceControllerStatus.Running, SERVICE_TIMEOUT);
                        sc.Stop();
                        sc.WaitForStatus(ServiceControllerStatus.Stopped, SERVICE_TIMEOUT);
                        break;
                }

                //
                // Wait for the process to unload from memory.
                //
                if (!string.IsNullOrEmpty(processName))
                {
                    const int TIME_LIMIT_SECONDS = 30;
                    var processes = Process.GetProcessesByName(processName);
                    foreach (var p in processes)
                    {
                        var exitWithinTimeLimit = p.WaitForExit(TIME_LIMIT_SECONDS * 1000);
                        if (!exitWithinTimeLimit)
                        {
                            session.Log(string.Format("StopService: Process '{0}' is still running. Setup waited for {1} seconds for the process to exit, and it did not. Setup will continue despite the running process.", processName, TIME_LIMIT_SECONDS));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult StartService(Session session)
        {
            try
            {
                var serviceName = session.GetActionData(CommonActions.SERVICE_NAME, "");

                //
                // Start the service.
                //
                if (string.IsNullOrEmpty(serviceName))
                {
                    session.Log(string.Format("StartService - '{0}' parameter is empty.", CommonActions.SERVICE_NAME));
                    return ActionResult.Success;
                }

                var sc = new ServiceController(serviceName);
                switch (sc.Status)
                {
                    case ServiceControllerStatus.StopPending:
                    case ServiceControllerStatus.Stopped:
                        sc.WaitForStatus(ServiceControllerStatus.Stopped, SERVICE_TIMEOUT);
                        sc.Start();
                        break;
                }
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult KillProcess(Session session)
        {
            try
            {
                var processName = session.GetActionData(CommonActions.PROCESS_NAME, "");
                if (string.IsNullOrEmpty(processName))
                {
                    session.Log(string.Format("KillProcess - '{0}' parameter is empty.", CommonActions.PROCESS_NAME));
                    return ActionResult.Success;
                }

                var processes = Process.GetProcessesByName(processName);
                foreach (var p in processes)
                {
                    p.Kill();
                    p.WaitForExit(500);
                }
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult DeleteDirectory(Session session)
        {
            try
            {
                var path = session.GetActionData(CommonActions.PATH, "");
                var recursive = session.GetActionData(CommonActions.RECURSIVE, false);
                var onlyIfEmpty = session.GetActionData(CommonActions.ONLY_IF_EMPTY, false);

                if (string.IsNullOrEmpty(path))
                {
                    session.Log(string.Format("DeleteDirectory - '{0}' parameter is empty.", CommonActions.PATH));
                    return ActionResult.Success;
                }

                if (onlyIfEmpty)
                {
                    var info = new DirectoryInfo(path);
                    if (info.EnumerateDirectories().Any() ||
                        info.EnumerateFiles().Any())
                    {
                        //
                        // Directory isn't empty - do not delete it.
                        //
                        return ActionResult.Success;
                    }
                }

                Directory.Delete(path, recursive);
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult Debug_Attach(Session session)
        {
            MessageBox.Show("Attach.");
            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult Debug_Break(Session session)
        {
            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult CopyVmsSetupFile(Session session)
        {
            try
            {
                var path = session.GetActionData(CommonActions.PATH, "");

                if (string.IsNullOrEmpty(path))
                {
                    session.Log(string.Format("CopyVmsSetupFile - '{0}' parameter is empty.", CommonActions.PATH));
                    return ActionResult.Success;
                }

                session.Log(string.Format("CopyVmsSetupFile - copying VMS setup file to '{0}'...", path));

                //
                // Delete old setup files if any.
                //
                session.Log(string.Format("CopyVmsSetupFile - before copying the setup file, deleting old files from '{0}'...", path));

                //
                // Get the current setup file's name.
                //
                var currentSetupFileName = session["AI_SETUPEXEPATH"];

                //
                // Do not delete the setup file itself if it is running from 
                // the SetupFiles directory when running via the central upgrade.
                //
                var filesToKeep = new HashSet<string>();
                if (string.IsNullOrEmpty(currentSetupFileName))
                {
                    session.Log(string.Format("CopyVmsSetupFile - could not get the current setup file name."));
                }
                else
                {
                    session.Log(string.Format("CopyVmsSetupFile - current setup file name '{0}'.", currentSetupFileName));
                    var currentSetupDirectory = string.Empty;
                    try
                    {
                        currentSetupDirectory = Path.GetDirectoryName(currentSetupFileName);
                    }
                    catch (Exception ex)
                    {
                        session.Log(string.Format("CopyVmsSetupFile - could not get the current setup directory. {0}", ex));
                    }

                    if (!string.IsNullOrEmpty(currentSetupDirectory) &&
                        currentSetupDirectory.ToLower() == path.ToLower())
                    {
                        session.Log(string.Format("CopyVmsSetupFile - The setup is running from within the SetupFiles directory."));
                        filesToKeep.Add(currentSetupFileName);

                        var fileInfo = FileVersionInfo.GetVersionInfo(currentSetupFileName);
                        filesToKeep.Add(Path.Combine(path, "msi-database-" + fileInfo.ProductVersion + ".xml"));
                        filesToKeep.Add(Path.Combine(path, "msi-database-" + fileInfo.ProductVersion + ".xml.export-done"));
                    }
                }


                var directoryInfo = new DirectoryInfo(path);
                FileInfo[] filesInDirectory = null;
                try
                {
                    filesInDirectory = directoryInfo.GetFiles("*.*");
                }
                catch (Exception ex)
                {
                    session.Log(string.Format("CopyVmsSetupFile - Getting the list of files from '{0}' failed.", path));
                    session.Log(ex.ToString());
                }

                if (filesInDirectory != null)
                {
                    foreach (var fileInfo in filesInDirectory)
                    {
                        if (filesToKeep.Contains(fileInfo.FullName))
                        {
                            session.Log(string.Format("CopyVmsSetupFile - Skipping deleting file '{0}'.", fileInfo.Name));
                            continue;
                        }

                        try
                        {
                            if (fileInfo.Name.ToLower().StartsWith("msi-database-"))
                            {
                                session.Log(string.Format("CopyVmsSetupFile - Deleting file '{0}'.", fileInfo.Name));
                                fileInfo.Delete();
                                continue;
                            }
                            else
                            {
                                var fileVersionInfo = FileVersionInfo.GetVersionInfo(fileInfo.FullName);
                                if (fileVersionInfo != null &&
                                    !string.IsNullOrEmpty(fileVersionInfo.ProductName) &&
                                    fileVersionInfo.ProductName.ToLower() == "visionpro vms")
                                {
                                    session.Log(string.Format("CopyVmsSetupFile - Deleting file '{0}'.", fileInfo.Name));
                                    fileInfo.Delete();
                                    continue;
                                }
                            }

                            session.Log(string.Format("CopyVmsSetupFile - File '{0}' will not be deleted.", fileInfo.Name));
                        }
                        catch (Exception ex)
                        {
                            session.Log(string.Format("CopyVmsSetupFile - Failed to delete file '{0}'.", fileInfo.Name));
                            session.Log(ex.ToString());
                        }
                    }
                }

                session.Log(string.Format("CopyVmsSetupFile - before copying the setup file, deleting old files from '{0}'. Done.", path));


                //
                // Copy the current setup file.
                //
                if (!string.IsNullOrEmpty(currentSetupFileName))
                {
                    var destinationFile = Path.Combine(path, Path.GetFileName(currentSetupFileName));
                    if (!File.Exists(destinationFile))
                    {
                        File.Copy(currentSetupFileName, destinationFile);
                    }
                }

                session.Log(string.Format("CopyVmsSetupFile - copying VMS setup file to '{0}'. Done.", path));

                return ActionResult.Success;
            }
            catch (Exception ex)
            {
                session.Log(string.Format("CopyVmsSetupFile - copying VMS setup file. Failed."));
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult DeleteDesktopShortcut(Session session)
        {
            try
            {
                var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                var shortcutFile = Path.Combine(desktopPath, "VisionPro VMS.lnk");
                try
                {
                    File.Delete(shortcutFile);
                }
                catch { }
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult SetVersionTextParameters(Session session)
        {
            session.Log("SetVersionParameters. Version = {0}", session["ProductVersion"]);

            try
            {
                Version version = null;
                if (Version.TryParse(session["ProductVersion"], out version))
                {
                    int major = version.Major;
                    int release = version.Minor / 100;
                    int update = version.Minor % 100;

                    var shortText = " " + major.ToString();
                    if (release >= 2)
                    {
                        shortText = string.Format("{0} R{1}", shortText, release);
                    }

                    var longText = shortText;
                    if (update > 0)
                    {
                        longText = string.Format("{0}, Update {1}", longText, update);
                    }

                    session["VERSION_TEXT_SHORT"] = shortText;
                    session["VERSION_TEXT_LONG"] = longText;
                }
                else
                {
                    session["VERSION_TEXT_SHORT"] = string.Empty;
                    session["VERSION_TEXT_LONG"] = string.Empty;
                }
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }
    }
}
