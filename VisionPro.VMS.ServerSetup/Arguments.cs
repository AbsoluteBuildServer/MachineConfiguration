using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionPro.VMS.ServerSetup
{
    public class Arguments
    {
        public const string ORIGIN_SETUP = "setup";
        public const string ORIGIN_SELF = "self";

        public string Origin { get; set; }
        public Saved Saved { get; set; }
        public bool Silent { get; set; }
        public string VmsVersion { get; set; }

        private Arguments()
        {
            Saved = new Saved();
        }

        public static Arguments Parse(string[] args)
        {
            var arguments = new Arguments();

            if (args == null)
            {
                return arguments;
            }

            foreach (var item in args)
            {
                if (item.ToLower().StartsWith("origin"))
                {
                    var data = item.Split('=');
                    if (data.Length == 2)
                    {
                        arguments.Origin = data[1].ToLower();
                    }
                }
                else if (item.ToLower().StartsWith("vmsversion"))
                {
                    var data = item.Split('=');
                    if (data.Length == 2)
                    {
                        arguments.VmsVersion = data[1].ToLower();
                    }
                }
                else if (item.ToLower().StartsWith("option"))
                {
                    var data = item.Split('=');
                    if (data.Length == 2)
                    {
                        Options option;
                        arguments.Saved.Option = Enum.TryParse(data[1], out option) ? option : Options.Unknown;
                    }
                }
                else if (item.ToLower().StartsWith("rnvr"))
                {
                    var data = item.Split('=');
                    if (data.Length == 2)
                    {
                        bool rnvr;
                        arguments.Saved.SetRNVR = bool.TryParse(data[1], out rnvr) ? rnvr : false;
                    }
                }
                else if (item.ToLower().StartsWith("silent"))
                {
                    var data = item.Split('=');
                    if (data.Length == 2)
                    {
                        bool silent;
                        arguments.Silent = bool.TryParse(data[1], out silent) ? silent : false;
                    }
                }
            }

            LogFile.Verbose($"Arguments.Parse: {arguments.ToString()}");

            return arguments;
        }

        public override string ToString()
        {
            return $"Origin={this.Origin}, Silent={this.Silent}, VmsVersion={this.VmsVersion}, Option={this.Saved.Option}, SetRNVR={this.Saved.SetRNVR}";
        }
    }
}
