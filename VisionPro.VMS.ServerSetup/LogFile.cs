using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace VisionPro.VMS.ServerSetup
{
    public static class LogFile
    {
        private static string filePath;
        private static int processId = -1;

        private static string FilePath
        {
            get
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    var path = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
                    filePath = Path.Combine(path, "log.txt");
                }
                return filePath;
            }
        }

        private static int ProcessId
        {
            get
            {
                if (processId == -1)
                {
                    processId = Process.GetCurrentProcess().Id;
                }
                return processId;
            }
        }

        public static void Verbose(string message)
        {
            Log("Verbose", message);
        }

        public static void Debug(string message)
        {
            Log("Debug", message);
        }

        public static void Info(string message)
        {
            Log("Info", message);
        }

        public static void Warn(string message)
        {
            Log("Warn", message);
        }

        public static void Error(string message)
        {
            Log("Error", message);
        }

        private static void Log(string level, string message)
        {
            //
            // Log the message in the same format as our ABS.Logger:
            // "|%date|%property{LoggerOrigin}|%property{ThreadId}|%property{FlowContextId}|%logger|%level|%message%newline"
            //
            var date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            var origin = $"VmsServerSetup ({ProcessId})";
            var logger = "VmsServerSetup";
            var threadId = Thread.CurrentThread.ManagedThreadId;
            var format = $"|{date}|{origin}|{threadId}||{logger}|{level}|{message}{Environment.NewLine}";

            try
            {
                File.AppendAllText(FilePath, format);
            }
            catch { }
        }
    }
}
