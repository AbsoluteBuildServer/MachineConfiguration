using Microsoft.Web.Administration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace VisionPro.VMS.ServerSetup
{
    public static class WebSite
    {
        public static void Start()
        {
            try
            {
                LogFile.Info($"Starting VisionPro web-site and application pool...");

                if (!IISInstalled())
                {
                    throw new ApplicationException("Could not start VisionPro web-site. IIS is not installed on this machine.");
                }

                var serverManager = new ServerManager();
                foreach (ApplicationPool pool in serverManager.ApplicationPools)
                {
                    if (pool.Name == "VisionPro AppPool")
                    {
                        LogFile.Info($"VisionPro application pool's state: {pool.State}.");
                        if (pool.State == ObjectState.Stopped)
                        {
                            LogFile.Info($"Starting VisionPro application pool...");
                            var state = pool.Start();
                            LogFile.Info($"Starting VisionPro application pool. Done. State = {state}.");
                        }
                    }
                }

                foreach (var site in serverManager.Sites)
                {
                    if (site.Name == "VisionPro WebClient")
                    {
                        LogFile.Info($"VisionPro web-site's state: {site.State}.");
                        if (site.State == ObjectState.Stopped)
                        {
                            LogFile.Info($"Starting VisionPro web-site...");
                            var state = site.Start();
                            site.ServerAutoStart = true;
                            serverManager.CommitChanges();
                            LogFile.Info($"Starting VisionPro web-site. Done. State = {state}.");
                        }
                    }
                }

                LogFile.Info($"Starting VisionPro web-site and application pool. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Error($"Starting VisionPro web-site and application pool. Failed. {ex.Message}");
                LogFile.Verbose($"Starting VisionPro web-site and application pool. Failed. {Environment.NewLine}{ex}");
                throw new ApplicationException("Failed to start VisionPro web-site and application pool.", ex);
            }
        }

        public static void Stop()
        {
            try
            {
                LogFile.Info($"Stopping VisionPro web-site and application pool...");

                if (!IISInstalled())
                {
                    //
                    // Do nothing.
                    //
                    LogFile.Info($"Stopping VisionPro web-site and application pool. Done. IIS isn't installed.");
                    return;
                }

                var serverManager = new ServerManager();
                foreach (ApplicationPool pool in serverManager.ApplicationPools)
                {
                    if (pool.Name == "VisionPro AppPool" &&
                        pool.State == ObjectState.Started)
                    {
                        LogFile.Info($"Stopping VisionPro application pool...");
                        pool.Stop();
                        LogFile.Info($"Stopping VisionPro application pool. Done.");
                    }
                }

                foreach (var site in serverManager.Sites)
                {
                    if (site.Name == "VisionPro WebClient" &&
                        site.State == ObjectState.Started)
                    {
                        LogFile.Info($"Stopping VisionPro web-site...");
                        site.Stop();
                        site.ServerAutoStart = false;
                        serverManager.CommitChanges();
                        LogFile.Info($"Stopping VisionPro web-site. Done.");
                    }
                }

                LogFile.Info($"Stopping VisionPro web-site and application pool. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Error($"Stopping VisionPro web-site and application pool. Failed. {ex.Message}");
                LogFile.Verbose($"Stopping VisionPro web-site and application pool. Failed. {Environment.NewLine}{ex}");
                throw new ApplicationException("Failed to stop VisionPro web-site and application pool.", ex);
            }
        }

        private static bool IISInstalled()
        {
            try
            {
                var sc = new ServiceController("World Wide Web Publishing Service");
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
