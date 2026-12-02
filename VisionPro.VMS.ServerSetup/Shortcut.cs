using IWshRuntimeLibrary;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace VisionPro.VMS.ServerSetup
{
    public static class Shortcut
    {
        private static string pathLink = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\ABSLogo.lnk";
        private static string legacyPathLink_VisionPro = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\VisionPro VMS.lnk";
        private static string legacyPathLink_Valerus = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\Valerus VMS.lnk";
        private static string legacyPathLink_Vicon = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\Vicon VMS.lnk";

        public static void Create()
        {
            try
            {
                LogFile.Info($"Creating a shortcut on the desktop...");

                var shell = new WshShell();
                var shortcut = (IWshShortcut)shell.CreateShortcut(pathLink);
                shortcut.Arguments = "\"http://localhost\"";
                shortcut.IconLocation = @"C:\ABSBuildServer\AdvanceInstaller\VisionLogo.ico";
                shortcut.WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + @"\Internet Explorer";
                shortcut.TargetPath = shortcut.WorkingDirectory + @"\iexplore.exe";
                shortcut.WindowStyle = 3; // 3 = Maximized
                shortcut.Save();

                LogFile.Info($"Creating a shortcut on the desktop. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Warn($"Creating a shortcut on the desktop. Failed. {ex.Message}");
                LogFile.Verbose($"Creating a shortcut on the desktop. Failed. {Environment.NewLine}{ex}");
            }
        }

        public static void Delete()
        {
            try
            {
                LogFile.Info($"Deleting the shortcut from the desktop...");
                System.IO.File.Delete(pathLink);
                System.IO.File.Delete(legacyPathLink_VisionPro);
                System.IO.File.Delete(legacyPathLink_Valerus);
                System.IO.File.Delete(legacyPathLink_Vicon);
                LogFile.Info($"Deleting the shortcut from the desktop. Done.");
            }
            catch (Exception ex)
            {
                LogFile.Warn($"Deleting the shortcut from the desktop. Failed. {ex.Message}");
                LogFile.Verbose($"Deleting the shortcut from the desktop. Failed. {Environment.NewLine}{ex}");
            }
        }
    }
}
