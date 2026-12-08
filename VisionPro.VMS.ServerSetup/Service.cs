using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace VisionPro.VMS.ServerSetup
{
    public static class Service
    {
        private static TimeSpan SERVICE_TIMEOUT = TimeSpan.FromMinutes(2);

        public static void Start(string serviceName)
        {
            Start(serviceName, false);
        }

        /// <summary>
        /// Starts (or restarts) a service.
        /// </summary>
        public static void Start(string serviceName, bool onlyIfAutomatic)
        {
            try
            {
                if (onlyIfAutomatic &&
                    IsStartTypeAutomatic(serviceName) == false)
                {
                    return;
                }

                LogFile.Info($"Starting service '{serviceName}' with timeout of '{SERVICE_TIMEOUT}'...");

                var sc = new ServiceController(serviceName);

                switch (sc.Status)
                {
                    case ServiceControllerStatus.StartPending:
                    case ServiceControllerStatus.Running:
                        sc.WaitForStatus(ServiceControllerStatus.Running, SERVICE_TIMEOUT);
                        sc.Stop();
                        sc.WaitForStatus(ServiceControllerStatus.Stopped, SERVICE_TIMEOUT);
                        sc.Start();
                        sc.WaitForStatus(ServiceControllerStatus.Running, SERVICE_TIMEOUT);
                        break;

                    case ServiceControllerStatus.StopPending:
                    case ServiceControllerStatus.Stopped:
                        sc.WaitForStatus(ServiceControllerStatus.Stopped, SERVICE_TIMEOUT);
                        sc.Start();
                        sc.WaitForStatus(ServiceControllerStatus.Running, SERVICE_TIMEOUT);
                        break;
                }

                LogFile.Info($"Starting service '{serviceName}' with timeout of '{SERVICE_TIMEOUT}'. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Error($"Starting service '{serviceName}' with timeout of '{SERVICE_TIMEOUT}'. Failed. {ex.Message}");
                LogFile.Verbose($"Starting service '{serviceName}' with timeout of '{SERVICE_TIMEOUT}'. Failed. {Environment.NewLine}{ex}");
                throw new ApplicationException($"Failed to start service '{serviceName}'.", ex);
            }
        }

        public static void Stop(string serviceName)
        {
            try
            {
                LogFile.Info($"Stopping service '{serviceName}' with timeout of '{SERVICE_TIMEOUT}'...");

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

                LogFile.Info($"Stopping service '{serviceName}' with timeout of '{SERVICE_TIMEOUT}'. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Error($"Stopping service '{serviceName}' with timeout of '{SERVICE_TIMEOUT}'. Failed. {ex.Message}");
                LogFile.Verbose($"Stopping service '{serviceName}' with timeout of '{SERVICE_TIMEOUT}'. Failed. {Environment.NewLine}{ex}");
                throw new ApplicationException($"Failed to stop service '{serviceName}'.", ex);
            }
        }

        public static void SetAutomatic(string serviceName)
        {
            try
            {
                LogFile.Info($"Setting the service '{serviceName}' as automatic...");

                //
                // There is no way to change the startup mode of an already installed service in .NET
                // so we'll use sc.exe to configure the service.
                //
                if (!string.IsNullOrEmpty(serviceName))
                {
                    var startInfo = new ProcessStartInfo("sc.exe", string.Format("config \"{0}\" start= auto", serviceName))
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false
                    };
                    Process.Start(startInfo).WaitForExit(SERVICE_TIMEOUT.Milliseconds);
                    Thread.Sleep(500);
                }

                LogFile.Info($"Setting the service '{serviceName}' as automatic. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Error($"Setting the service '{serviceName}' as automatic. Failed. {ex.Message}");
                LogFile.Verbose($"Setting the service '{serviceName}' as automatic. Failed. {Environment.NewLine}{ex}");
                throw new ApplicationException($"Failed to set the service '{serviceName}' as automatic.", ex);
            }
        }

        public static void Disable(string serviceName)
        {
            try
            {
                LogFile.Info($"Setting the service '{serviceName}' as disabled...");

                //
                // There is no way to change the startup mode of an already installed service in .NET
                // so we'll use sc.exe to configure the service.
                //
                if (!string.IsNullOrEmpty(serviceName))
                {
                    var startInfo = new ProcessStartInfo("sc.exe", string.Format("config \"{0}\" start= disabled", serviceName))
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false
                    };
                    Process.Start(startInfo).WaitForExit(SERVICE_TIMEOUT.Milliseconds);
                    Thread.Sleep(500);
                }

                LogFile.Info($"Setting the service '{serviceName}' as disabled. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Error($"Setting the service '{serviceName}' as disabled. Failed. {ex.Message}");
                LogFile.Verbose($"Setting the service '{serviceName}' as disabled. Failed. {Environment.NewLine}{ex}");
                throw new ApplicationException($"Failed to set the service '{serviceName}' as disabled.", ex);
            }
        }

        private static bool IsStartTypeAutomatic(string serviceName)
        {
            var query = new ManagementObjectSearcher($"SELECT * FROM Win32_Service WHERE Name = '{serviceName}'");
            if (query == null)
            {
                return false;
            }

            try
            {
                var services = query.Get();
                foreach (ManagementObject service in services)
                {
                    return service.GetPropertyValue("StartMode").ToString() == "Auto";
                }
            }
            catch
            {
                return false;
            }

            return false;
        }
    }
}
