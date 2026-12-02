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
    public class MsiDatabaseActions
    {
        public const string EXPORT_DATABASE = "exportDatabase";
        public const string EXPORT_DIRECTORY = "exportDirectory";
        public const string SKIP_INSTALL = "skipInstall";

        [CustomAction]
        public static ActionResult ExportMsiDatabase(Session session)
        {
            var exportDatabase = session.GetActionData(EXPORT_DATABASE, "0");
            var exportDirectory = session.GetActionData(EXPORT_DIRECTORY, "0");

            if (string.IsNullOrEmpty(exportDatabase) ||
                exportDatabase.Trim().ToLower() == "no")
            {
                //
                // Proceed with the installation.
                //
                return ActionResult.Success;
            }

            if (string.IsNullOrEmpty(exportDirectory) ||
                exportDirectory.Trim().ToLower() == "empty")
            {
                session.Log("Exporting msi database failed. EXPORT_DIRECTORY is empty.");
                return ActionResult.UserExit;
            }

            //
            // Make sure to always create the "*.export-done" file at the end.
            // Do not return in the middle of the method!
            //

            var format = exportDatabase.Trim().ToLower();
            var version = session["ProductVersion"];
            
            var fileName = Path.Combine(exportDirectory, "msi-database-" + version);
            fileName += format.ToLower() == "xml" ? ".xml" : ".html";

            if (format == "xml" ||
                format == "html")
            {
                session.Log(string.Format("Exporting msi database in format: {0}...", format));

                var directoryExists = true;

                if (!Directory.Exists(exportDirectory))
                {
                    try
                    {
                        Directory.CreateDirectory(exportDirectory);
                    }
                    catch (Exception ex)
                    {
                        session.Log(string.Format("Exporting msi database failed. Failed to create directory EXPORT_DIRECTORY={0}. {1}", exportDirectory, ex.Message));
                        directoryExists = false;
                    }
                }

                if (directoryExists)
                {
                    DeleteFile(session, fileName + ".export-done");
                    CreateFile(session, fileName + ".exporting");

                    try
                    {
                        session.ExtractDatabase(fileName, format);
                        session.Log(string.Format("Exporting msi database in format: {0}. Done.", format));
                    }
                    catch (Exception ex)
                    {
                        session.Log("Exporting msi database failed. " + ex.Message);
                    }
                }
                else
                {
                    session.Log("Exporting msi database failed. Export directory does not exists.");
                }
            }
            else
            {
                session.Log("Exporting msi database: incorrect value for EXPORT_DATABASE. Available values are: 0-none, 1-xml, 2-html, 3-xml+html");
            }


            DeleteFile(session, fileName + ".exporting");
            CreateFile(session, fileName + ".export-done");


            var skipInstall = session.GetActionData(SKIP_INSTALL, false);
            if (skipInstall)
            {
                //
                // When the export MSI database is requested by the Application Server, we should quit the installation.
                //
                return ActionResult.UserExit;
            }
            else
            {
                //
                // When the export MSI database is requested by the installation itself, we must proceed with the installation.
                //
                return ActionResult.Success;
            }
        }

        private static void DeleteFile(Session session, string fileName)
        {
            try
            {
                File.Delete(fileName);
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }
        }

        private static void CreateFile(Session session, string fileName)
        {
            try
            {
                File.WriteAllText(fileName, "");
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }
        }
    }
}
