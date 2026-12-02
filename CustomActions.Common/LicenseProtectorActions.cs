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
    public class LicenseProtectorActions
    {
        [CustomAction]
        public static ActionResult RegisterLicence(Session session)
        {
            try
            {
                var path = session.GetActionData(CommonActions.PATH, "");
                if (string.IsNullOrEmpty(path))
                {
                    session.Log("RegisterLicence - 'path' parameter is empty.");
                    return ActionResult.Failure;
                }
                var directory = Path.Combine(path, "Protector");
                var filePath = Path.Combine(directory, "lpregister500.EXE");
                var arguments = "LicProtector500.exe";

                var p = Process.Start(new ProcessStartInfo(filePath, arguments) { UseShellExecute = true, WorkingDirectory = directory, Verb = "runas" });
                p.WaitForExit();
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }
    }
}
