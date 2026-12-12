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
using Microsoft.Web.Administration;

namespace CustomActions.Common
{
    public class IISActions
    {
        public const string WEB_SITE_NAME = "webSiteName";
        public const string APPLICATION_POOL_NAME = "applicationPoolName";
        public const string IIS_ALREADY_INSTALLED = "iisAlreadyInstalled";

        private const string IIS_CONFIGURATION_BACKUP_NAME = "IIS_CONFIGURATION_BACKUP_NAME";
        private const string HTTPS_BINDING_END_POINT = "HTTPS_BINDING_END_POINT";
        private const string HTTPS_BINDING_CERTIFICATE_HASH = "HTTPS_BINDING_CERTIFICATE_HASH";

        [CustomAction]
        public static ActionResult IIS_Backup(Session session)
        {
            //
            // The upgrade process first uninstalls the old version of the product and then installs the new one.
            // The uninstall process will remove the web-site with its configuration.
            // We need to backup the site's configuration before the upgrade begins and restore the configuration when it finishes.
            // The backup (for some reason) does not save the HTTPS's certificate binding. It will only save the port binding.
            // For example: let's say the user configured the site's binding and added a binding to HTTPS on port 4030
            // and selected a certificate named "MyCert".
            // In the backup there will be a row for the HTTPS binding with port 4030, but no information regarding the selected certificate.
            // Further more, the restore operation will remove the certificated binding if there was one.
            //
            // So... we'll need to save the certificate binding information (for the user's chosen port) ourselves.
            //

            var webSiteName = session.GetActionData(IISActions.WEB_SITE_NAME, "");

            if (string.IsNullOrEmpty(webSiteName))
            {
                session.Log("IIS_Backup: '{0}' parameter is empty.", WEB_SITE_NAME);
                return ActionResult.Success;
            }

            ServerManager manager = null;
            var runBackup = false;

            try
            {
                session.Log("IIS_Backup: Checking if web site = '{0}' exists...", webSiteName);
                manager = new ServerManager();

                var site = manager.Sites[webSiteName];
                if (site != null)
                {
                    session.Log("IIS_Backup: Checking if web site = '{0}' exists. It exists.", webSiteName);
                    runBackup = true;

                    //
                    // Save the HTTPS's binding information in the session object.
                    //
                    var httpsBinding = site.Bindings.FirstOrDefault(b => b.Protocol.ToUpper() == "HTTPS");
                    if (httpsBinding != null)
                    {
                        session[HTTPS_BINDING_END_POINT] = httpsBinding.EndPoint.ToString();
                        session.Log("IIS_Backup: Saving HTTPS binding information. EndPoint = '{0}'.", session[HTTPS_BINDING_END_POINT]);

                        var hashAttribute = httpsBinding.Attributes["certificateHash"];
                        if (hashAttribute != null)
                        {
                            session[HTTPS_BINDING_CERTIFICATE_HASH] = hashAttribute.Value.ToString();
                            session.Log("IIS_Backup: Saving HTTPS binding information. Certificate hash = '{0}'.", session[HTTPS_BINDING_CERTIFICATE_HASH]);
                        }
                        else
                        {
                            session.Log("IIS_Backup: Saving HTTPS binding information. No certificate hash! - binding information is incomplete.");
                        }
                    }
                }
                else
                {
                    session.Log("IIS_Backup: Checking if web site = '{0}' exists. It does not exists.", webSiteName);
                }
            }
            catch (Exception ex)
            {
                session.Log("IIS_Backup: Checking if web site = '{0}' exists. Failed. {1}{2}", webSiteName, Environment.NewLine, ex);
            }
            finally
            {
                if (manager != null)
                {
                    manager.Dispose();
                }
            }


            if (runBackup)
            {
                var backupName = string.Format("ABS_{0}", DateTime.Now.ToString("yyyyMMdd.HHmmss"));

                try
                {
                    session.Log("IIS_Backup: Creating a backup for IIS configuration...");

                    Process.Start(new ProcessStartInfo(@"c:\Windows\System32\inetsrv\appcmd.exe", string.Format("add backup {0}", backupName)) { CreateNoWindow = true, UseShellExecute = false }).WaitForExit();

                    session[IIS_CONFIGURATION_BACKUP_NAME] = backupName;

                    session.Log("IIS_Backup: Creating a backup for IIS configuration. Done.");
                }
                catch (Exception ex)
                {
                    session.Log("IIS_Backup: Creating a backup for IIS configuration. Failed. {0}{1}", Environment.NewLine, ex);
                }
            }

            return ActionResult.Success;
        }

        /// <summary>
        /// Removes the Write permission (IIS "accessPolicy" of the handlers section) from a web site.
        /// Runs after IIS_RestoreBackup, because the restored configuration of older versions grants Write.
        /// CustomActionData: webSiteName=...
        /// </summary>
        [CustomAction]
        public static ActionResult IIS_RemoveWriteAccess(Session session)
        {
            const int AccessPolicyWrite = 2;

            var webSiteName = session.GetActionData(IISActions.WEB_SITE_NAME, "");
            if (string.IsNullOrEmpty(webSiteName))
            {
                session.Log("IIS_RemoveWriteAccess: '{0}' parameter is empty.", WEB_SITE_NAME);
                return ActionResult.Success;
            }

            try
            {
                using (var manager = new ServerManager())
                {
                    if (manager.Sites[webSiteName] == null)
                    {
                        session.Log("IIS_RemoveWriteAccess: Web site '{0}' was not found.", webSiteName);
                        return ActionResult.Success;
                    }

                    var section = manager.GetApplicationHostConfiguration().GetSection("system.webServer/handlers", webSiteName);
                    var accessPolicy = Convert.ToInt32(section["accessPolicy"]);
                    session.Log("IIS_RemoveWriteAccess: Web site '{0}' accessPolicy = {1}.", webSiteName, accessPolicy);

                    if ((accessPolicy & AccessPolicyWrite) != 0)
                    {
                        section["accessPolicy"] = accessPolicy & ~AccessPolicyWrite;
                        manager.CommitChanges();
                        session.Log("IIS_RemoveWriteAccess: Write permission removed from web site '{0}'.", webSiteName);
                    }
                }
            }
            catch (Exception ex)
            {
                session.Log("IIS_RemoveWriteAccess: Failed for web site '{0}'. {1}{2}", webSiteName, Environment.NewLine, ex);
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult IIS_RestoreBackup(Session session)
        {
            var backupName = session[IIS_CONFIGURATION_BACKUP_NAME];

            if (string.IsNullOrEmpty(backupName))
            {
                session.Log("IIS_RestoreBackup: Will not restore IIS configuration. A backup was not found.");
                return ActionResult.Success;
            }

            var restoreSuccessful = false;

            try
            {
                session.Log("IIS_RestoreBackup: Restoring IIS configuration from backup...");

                Process.Start(new ProcessStartInfo(@"c:\Windows\System32\inetsrv\appcmd.exe", string.Format("restore backup {0}", backupName)) { CreateNoWindow = true, UseShellExecute = false }).WaitForExit();
                Process.Start(new ProcessStartInfo(@"c:\Windows\System32\inetsrv\appcmd.exe", string.Format("delete backup {0}", backupName)) { CreateNoWindow = true, UseShellExecute = false }).WaitForExit();
				//make sure we have the virtual directory after the restore.
				Process.Start(new ProcessStartInfo(@"c:\Windows\System32\inetsrv\appcmd.exe", string.Format("ADD vdir /app.name:\"VisionPro WebClient/\" /path:/HTMLDocs /physicalPath:%systemdrive%\\ABS.HTMLDocs")) { CreateNoWindow = true, UseShellExecute = false }).WaitForExit();
                restoreSuccessful = true;

                session.Log("IIS_RestoreBackup: Restoring IIS configuration from backup. Done.");
            }
            catch (Exception ex)
            {
                session.Log("IIS_RestoreBackup: Restoring IIS configuration from backup. Failed. {0}{1}", Environment.NewLine, ex);
            }


            if (restoreSuccessful)
            {
                //
                // Restore the certificate binding.
                //
                var endPoint = session[HTTPS_BINDING_END_POINT];

                if (string.IsNullOrEmpty(endPoint))
                {
                    session.Log("IIS_RestoreBackup: HTTPS port binding information was not stored in the session.");
                    return ActionResult.Success;
                }

                try
                {
                    var certificateHash = session[HTTPS_BINDING_CERTIFICATE_HASH];
                    if (!string.IsNullOrEmpty(certificateHash))
                    {
                        session.Log("IIS_RestoreBackup: Restoring HTTPS binding information to EndPoint = '{0}'...", endPoint);

                        const string IIS_APPLICATION_ID = "4dc3e181-e14b-4a21-b022-59fc669b0914";
                        Process.Start(new ProcessStartInfo("netsh", string.Format("http add sslcert ipport={0} certhash={1} appid={{{2}}}", endPoint, certificateHash, IIS_APPLICATION_ID)) { CreateNoWindow = true, UseShellExecute = false }).WaitForExit();

                        session.Log("IIS_RestoreBackup: Restoring HTTPS binding information to EndPoint = '{0}'. Done.", endPoint);
                    }
                    else
                    {
                        session.Log("IIS_RestoreBackup: HTTPS certificate hash for EndPoint = '{0}' was not stored in the session.", endPoint);
                    }
                }
                catch (Exception ex)
                {
                    session.Log("IIS_RestoreBackup: Restoring HTTPS binding information to EndPoint = '{0}'. Failed.{1}{2}", endPoint, Environment.NewLine, ex);
                }
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult IIS_HttpsBinding(Session session)
        {
            var webSiteName = session.GetActionData(IISActions.WEB_SITE_NAME, "");

            if (string.IsNullOrEmpty(webSiteName))
            {
                session.Log("IIS_HttpsBinding: '{0}' parameter is empty.", WEB_SITE_NAME);
                return ActionResult.Success;
            }

            ServerManager manager = null;

            try
            {
                session.Log("IIS_HttpsBinding: Checking if web site = '{0}' exists...", webSiteName);
                manager = new ServerManager();

                var site = manager.Sites[webSiteName];
                if (site != null)
                {
                    //
                    // Add HTTPS binding according to the following xml.
                    //
                    //<site name="Contoso" id="2">
                    //   <application path="/" applicationPool="Contoso">
                    //      <virtualDirectory path="/" physicalPath="C:\inetpub\wwwroot" />
                    //   </application>
                    //   <bindings>
                    //      <binding protocol="http" bindingInformation="192.168.0.1:80:www.contoso.com" />
                    //      <binding protocol="https" bindingInformation="*:443:" />
                    //   </bindings>
                    //</site>

                    session.Log("IIS_HttpsBinding: Checking if web site = '{0}' exists. It exists.", webSiteName);
                    session.Log("IIS_HttpsBinding: Adding binding to https on port 443...", webSiteName);
                    site.Bindings.Add("*:443:", "https");
                    manager.CommitChanges();
                    session.Log("IIS_HttpsBinding: Adding binding to https on port 443. Done.", webSiteName);
                }
                else
                {
                    session.Log("IIS_HttpsBinding: Checking if web site = '{0}' exists. It does not exists.", webSiteName);
                }
            }
            catch (Exception ex)
            {
                session.Log("IIS_HttpsBinding: Checking if web site = '{0}' exists. Failed. {1}{2}", webSiteName, Environment.NewLine, ex);
            }
            finally
            {
                if (manager != null)
                {
                    manager.Dispose();
                }
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult IIS_RemoveAllOtherWebSites(Session session)
        {
            var webSiteName = session.GetActionData(IISActions.WEB_SITE_NAME, "");
            var iisAlreadyInstalled = session.GetActionData(IISActions.IIS_ALREADY_INSTALLED, "");

            if (string.IsNullOrEmpty(webSiteName))
            {
                session.Log("IIS_RemoveAllOtherWebSites: '{0}' parameter is empty.", WEB_SITE_NAME);
                return ActionResult.Success;
            }

            //
            // Only clean up IIS when this setup installed it ("0" = IIS was not installed before the setup ran).
            // If IIS was already there, its web sites belong to the customer and must be kept.
            // Any other value, or no value, keeps the web sites.
            //
            if (iisAlreadyInstalled.Trim() != "0")
            {
                session.Log("IIS_RemoveAllOtherWebSites: '{0}' is '{1}'. IIS was already installed (or unknown), so other web sites are kept.", IIS_ALREADY_INSTALLED, iisAlreadyInstalled);
                return ActionResult.Success;
            }

            ServerManager manager = null;

            try
            {
                session.Log(string.Format("IIS_RemoveAllOtherWebSites: Removing all web sites, except '{0}'...", webSiteName));
                manager = new ServerManager();

                for (int i = manager.Sites.Count - 1; i >= 0; i--)
                {
                    var webSite = manager.Sites[i];
                    if (webSite.Name.ToLower() != webSiteName.ToLower())
                    {
                        session.Log("IIS_RemoveAllOtherWebSites: Removing web site = '{0}'.", webSite.Name);
                        try
                        {
                            manager.Sites.RemoveAt(i);
                        }
                        catch (Exception ex)
                        {
                            session.Log("IIS_RemoveAllOtherWebSites: Failed to remove web site = '{0}'. {1}{2}", webSiteName, Environment.NewLine, ex);
                        }
                    }
                }

                manager.CommitChanges();

                session.Log(string.Format("IIS_RemoveAllOtherWebSites: Removing all web sites, except '{0}'. Done.", webSiteName));
            }
            catch (Exception ex)
            {
                session.Log(string.Format("IIS_RemoveAllOtherWebSites: Removing all web sites, except '{0}'. Failed. {1}{2}", webSiteName, Environment.NewLine, ex));
            }
            finally
            {
                if (manager != null)
                {
                    manager.Dispose();
                }
            }

            return ActionResult.Success;
        }
    }
}
