using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VersionReader
{
    class Program
    {
        private const string _appSeverName = "ABS.AppServer.Host.exe";
        private const string _nvrName = "ABS.NVR.Host.exe";
        private const string _clientName = "ABSlnVMS.Web.Portal.UI.dll";
        private const string _appSeverFolder = "AppServer";
        private const string _nvrFolder = "NVR";
        private const string _clientFolder = "WebClient";

        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                string strPath = SearchDirectoryPath();
                Version ver = AssemblyName.GetAssemblyName(strPath + _appSeverFolder + "\\" +_appSeverName).Version;
                string strVer = ver.Major + "." + ver.Minor + "." + ver.Build;

                using (FileStream fs = new FileStream(_appSeverFolder + ".txt", FileMode.Create))
                {
                    byte[] code = new UTF8Encoding(true).GetBytes(strVer);
                    fs.Write(code, 0, code.Length);
                    fs.Flush();
                }

                ver = AssemblyName.GetAssemblyName(strPath + _nvrFolder + "\\" + _nvrName).Version;
                strVer = ver.Major + "." + ver.Minor + "." + ver.Build;

                using (FileStream fs = new FileStream(_nvrFolder + ".txt", FileMode.Create))
                {
                    byte[] code = new UTF8Encoding(true).GetBytes(strVer);
                    fs.Write(code, 0, code.Length);
                    fs.Flush();
                }

                ver = AssemblyName.GetAssemblyName(strPath + _clientFolder + "\\bin\\" + _clientName).Version;
                strVer = ver.Major + "." + ver.Minor + "." + ver.Build;

                using (FileStream fs = new FileStream(_clientFolder + ".txt", FileMode.Create))
                {
                    byte[] code = new UTF8Encoding(true).GetBytes(strVer);
                    fs.Write(code, 0, code.Length);
                    fs.Flush();
                }
            }
            catch(Exception ex)
            {
                string strMsg = ex.Message;
            }
        }

        private static string SearchDirectoryPath()
        {
            string strAppPath = Application.StartupPath;
            int iInd = strAppPath.LastIndexOf("\\");
            if (iInd != -1)
            {
                string strShortPath = strAppPath.Substring(0, iInd);
                iInd = strShortPath.LastIndexOf("\\");
                if (iInd != -1)
                {
                    strShortPath = strShortPath.Substring(0, iInd);
                    string strSavedPath = strShortPath;
                    strShortPath += "\\Src\\";
                    if (Directory.Exists(strShortPath))
                    {
                        return strShortPath;
                    }
                    strShortPath = strSavedPath;
                    iInd = strShortPath.LastIndexOf("\\");
                    if (iInd != -1)
                    {
                        strShortPath = strShortPath.Substring(0, iInd);
                        strShortPath += "\\Src\\";
                        if (Directory.Exists(strShortPath))
                        {
                            return strShortPath;
                        }
                    }
                }





                //if (Directory.Exists(strShortPath + "\\" + _mainProjName))
                //{
                //    return strShortPath + "\\" + _mainProjName + "\\Properties\\";
                //}
                //else // try one level up
                //{
                //    iInd = strShortPath.LastIndexOf("\\");
                //    while (iInd != -1)
                //    {
                //        strShortPath = strAppPath.Substring(0, iInd);
                //        if (Directory.Exists(strShortPath + "\\" + _mainProjName))
                //        {
                //            return strShortPath + "\\" + _mainProjName + "\\Properties\\";
                //        }
                //        iInd = strShortPath.LastIndexOf("\\");
                //    }
                //}
            }

            throw new DirectoryNotFoundException("main proj directory not found");
        }

    }
}
