using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionPro.VMS.ServerSetup
{
    public static class VersionText
    {
        public static string GetLongFormat()
        {
            var version = InstalledVersions.VMS;

            if (version == null)
            {
                return string.Empty;
            }

            try
            {
                int major = version.Major;
                int release = version.Minor / 100;
                int update = version.Minor % 100;

                var shortText = " " + major.ToString();
                if (release >= 2)
                {
                    shortText = string.Format("{0} R{1}", shortText, release);
                }

                var longText = shortText;
                if (update > 0)
                {
                    longText = string.Format("{0}, Update {1}", longText, update);
                }

                return longText;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
