using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Deployment.WindowsInstaller;
using System.ServiceProcess;
using System.Diagnostics;
using System.Threading;
using System.IO;

namespace CustomActions.Common
{
    public class NvrActions
    {
        [CustomAction]
        public static ActionResult ChangePowerPlan(Session session)
        {
            try
            {
                Process.Start(new ProcessStartInfo("powercfg", "/setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c") { CreateNoWindow = true, UseShellExecute = false }).WaitForExit();
                Process.Start(new ProcessStartInfo("powercfg", "/change disk-timeout-ac 0") { CreateNoWindow = true, UseShellExecute = false }).WaitForExit();
                Process.Start(new ProcessStartInfo("powercfg", "/change standby-timeout-ac 0") { CreateNoWindow = true, UseShellExecute = false }).WaitForExit();
                Process.Start(new ProcessStartInfo("powercfg", "/change hibernate-timeout-ac 0") { CreateNoWindow = true, UseShellExecute = false }).WaitForExit();
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult DeleteMediaStorage(Session session)
        {
            try
            {
                foreach (DriveInfo drive in DriveInfo.GetDrives())
                {
                    if (drive.DriveType != DriveType.CDRom &&
                        drive.DriveType != DriveType.Network)
                    {
                        var mediaStoragePath = Path.Combine(drive.RootDirectory.Root.Name, "MediaStorage");
                        try
                        {
                            Directory.Delete(mediaStoragePath, true);
                        }
                        catch (Exception ex)
                        {
                            session.Log(ex.ToString());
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
    }
}
