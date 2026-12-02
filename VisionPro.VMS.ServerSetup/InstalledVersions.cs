using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionPro.VMS.ServerSetup
{
    public static class InstalledVersions
    {
        private static Version vms;
        private static bool initialized = false;

        public static Version VMS
        {
            get
            {
                if (!initialized)
                {
                    ReadVersion();
                }
                return vms;
            }
        }

        private static void ReadVersion()
        {
            if (initialized)
            {
                return;
            }

            initialized = true;


            //
            // Try to locate the installation record of the "VisionPro VMS" in windows registry.
            // If we cannot find it the VMS version will remain null to indicate that the system isn't installed.
            //
            try
            {
                var keys = new RegistryKey[]
                {
                    RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64).OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"),
                    RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32).OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"),
                    Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall"),
                };

                foreach (var key in keys)
                {
                    try
                    {
                        var subKeys = key.GetSubKeyNames();
                        if (subKeys == null)
                        {
                            continue;
                        }

                        foreach (var keyName in subKeys)
                        {
                            try
                            {
                                var subkey = key.OpenSubKey(keyName);
                                if ((string)subkey.GetValue("DisplayName") == "VisionPro VMS")
                                {
                                    var version = subkey.GetValue("DisplayVersion") as string;
                                    Version temp;
                                    if (Version.TryParse(version, out temp))
                                    {
                                        vms = temp;
                                    }
                                    break;
                                }
                            }
                            catch { }
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }
    }
}
