using Microsoft.Win32;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomActions.Common
{
    public static class InstalledVersions
    {
        private const string VMS_NAME = "visionpro vms";
        private const string ABSLNNET_GATEWAY_NAME = "visionpro abslnnet gateway";
        private const string INTERNET_GATEWAY_NAME = "visionpro internet gateway";

        private static ConcurrentDictionary<string, Version> products;

        private static bool initialized = false;

        public static Version VMS
        {
            get
            {
                if (!initialized)
                {
                    ReadVersions();
                }
                return products[VMS_NAME];
            }
        }

        public static Version ABSlnNetGateway
        {
            get
            {
                if (!initialized)
                {
                    ReadVersions();
                }
                return products[ABSLNNET_GATEWAY_NAME];
            }
        }

        public static Version InternetGateway
        {
            get
            {
                if (!initialized)
                {
                    ReadVersions();
                }
                return products[INTERNET_GATEWAY_NAME];
            }
        }

        private static void ReadVersions()
        {
            if (initialized)
            {
                return;
            }

            products = new ConcurrentDictionary<string, Version>();
            products.TryAdd(VMS_NAME, null);
            products.TryAdd(ABSLNNET_GATEWAY_NAME, null);
            products.TryAdd(INTERNET_GATEWAY_NAME, null);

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
                                var displayName = (string)subkey.GetValue("DisplayName");
                                if (string.Compare(displayName, VMS_NAME, true) == 0 ||
                                    string.Compare(displayName, ABSLNNET_GATEWAY_NAME, true) == 0 ||
                                    string.Compare(displayName, INTERNET_GATEWAY_NAME, true) == 0)
                                {
                                    var version = subkey.GetValue("DisplayVersion") as string;
                                    Version temp;
                                    if (Version.TryParse(version, out temp))
                                    {
                                        products[displayName.ToLower()] = temp;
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

            initialized = true;
        }
    }
}
