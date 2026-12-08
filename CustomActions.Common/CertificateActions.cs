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
using System.Xml.Linq;
using System.Xml.XPath;
using System.Threading.Tasks;
using System.Net;

namespace CustomActions.Common
{
    public class CertificateActions
    {
        public const string PORT = "port";

        [CustomAction]
        public static ActionResult InstallSelfSignedCertificate(Session session)
        {
            var port = session.GetActionData(CertificateActions.PORT, 0);

            if (port == 0)
            {
                session.Log($"InstallSelfSignedCertificate - '{CertificateActions.PORT}' parameter is empty.");
                return ActionResult.Success;
            }

            try
            {
                ABS.Cryptography.Https.Prepare(port, (message) => session.Log(message)).Wait();
            }
            catch (AggregateException ex)
            {
                session.Log(ex.InnerException.ToString());
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult RemoveSelfSignedCertificate(Session session)
        {
            var port = session.GetActionData(CertificateActions.PORT, 0);

            if (port == 0)
            {
                session.Log($"RemoveSelfSignedCertificate - '{CertificateActions.PORT}' parameter is empty.");
                return ActionResult.Success;
            }

            //
            // Remove only if VMS/ABSlnNet Gateway/Internet Gateway aren't installed.
            //
            if (InstalledVersions.VMS != null)
            {
                session.Log($"RemoveSelfSignedCertificate - Certificate will not be removed. VMS is still installed.");
                return ActionResult.Success;
            }
            if (InstalledVersions.ABSlnNetGateway != null)
            {
                session.Log($"RemoveSelfSignedCertificate - Certificate will not be removed. ABSlnNetGateway is still installed.");
                return ActionResult.Success;
            }
            if (InstalledVersions.InternetGateway != null)
            {
                session.Log($"RemoveSelfSignedCertificate - Certificate will not be removed. InternetGateway is still installed.");
                return ActionResult.Success;
            }


            try
            {
                session.Log($"RemoveSelfSignedCertificate - Certificate will be removed.");
                ABS.Cryptography.Certificate.Store.RemoveVisionProSelfSigned();
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            try
            {
                var ipport = $"0.0.0.0:{port}";
                var bindingInfo = ABS.Cryptography.Certificate.Binding.GetInfo(ipport).Result;
                if (bindingInfo.Exists &&
                    bindingInfo.BoundByAppServer)
                {
                    ABS.Cryptography.Certificate.Binding.Remove(ipport);
                }
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }
    }
}
