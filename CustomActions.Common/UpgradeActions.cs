using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Deployment.WindowsInstaller;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace CustomActions.Common
{
    public class UpgradeActions
    {
        [CustomAction]
        public static ActionResult SetVersionBeforeUpgrade(Session session)
        {
            var appDir = session["APPDIR"];
            var versionBeforeUpgrade = InstalledVersions.VMS == null ? "0.0" : InstalledVersions.VMS.ToString();

            var asUpgradeFile = Path.Combine(appDir, "AppServer", "upgrade.xml");
            var nvrUpgradeFile = Path.Combine(appDir, "NVR", "upgrade.xml");
            SetVersion(session, asUpgradeFile, versionBeforeUpgrade);
            SetVersion(session, nvrUpgradeFile, versionBeforeUpgrade);

            return ActionResult.Success;
        }

        private static void SetVersion(Session session, string upgradeFile, string versionBeforeUpgrade)
        {
            //
            // Just before the AppServer/NVR runs the setup file they create the upgrade.xml file.
            // If the file already exists do not change it.
            //

            if (File.Exists(upgradeFile))
            {
                return;
            }

            //
            // Create the file.
            //
            var document = new XDocument(
                             new XDeclaration("1.0", "utf-8", "yes"),
                             new XElement("Upgrade",
                                 new XElement("VersionBeforeUpgrade", versionBeforeUpgrade)));

            try
            {
                document.Save(upgradeFile);
            }
            catch (Exception ex)
            {
                session.Log(string.Format("SetVersionBeforeUpgrade - Failed creating upgrade.xml file for '{0}'. {1}{2}", upgradeFile, Environment.NewLine, ex));
            }
        }

        [CustomAction]
        public static ActionResult DeleteUserSessionsFile(Session session)
        {
            var filePath = session.GetActionData(CommonActions.FILE_PATH, "");

            if (string.IsNullOrEmpty(filePath))
            {
                session.Log(string.Format("DeleteUserSessionsFile - '{0}' parameter is empty.", CommonActions.FILE_PATH));
                return ActionResult.Success;
            }

            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                else
                {
                    session.Log(string.Format("DeleteUserSessionsFile - file '{0}' does not exists.", filePath));
                }
            }
            catch (Exception ex)
            {
                session.Log(string.Format("DeleteUserSessionsFile - failed to delete file '{0}'. {1}", filePath, ex));
            }

            return ActionResult.Success;
        }
    }
}
