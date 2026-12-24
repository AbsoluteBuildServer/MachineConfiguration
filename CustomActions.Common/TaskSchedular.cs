using Microsoft.Deployment.WindowsInstaller;
using System;
using System.Diagnostics;
using System.IO;
using System.Security;
using System.Text;

namespace CustomActions.Common
{
    public class TaskSchedular
    {
        public const string TASK_SCHEDULAR_NAME = "taskSchedularName";

        /// <summary>
        /// Creates (or replaces) a task that starts <c>filePath</c> when any user logs on, with the
        /// user's highest privileges. The tray apps ask for administrator rights, and Windows
        /// silently skips such programs in the Startup folder, so a task is the only way to start
        /// them at logon. Run it deferred with Impersonate="no": creating a task for the Users
        /// group needs administrator rights.
        /// </summary>
        [CustomAction]
        public static ActionResult TaskSchedular_Create(Session session)
        {
            var taskName = session.GetActionData(TaskSchedular.TASK_SCHEDULAR_NAME, "");
            var filePath = session.GetActionData(CommonActions.FILE_PATH, "");

            if (string.IsNullOrEmpty(taskName))
            {
                session.Log(string.Format("TaskSchedular_Create - '{0}' parameter is empty.", TaskSchedular.TASK_SCHEDULAR_NAME));
                return ActionResult.Success;
            }

            if (string.IsNullOrEmpty(filePath))
            {
                session.Log(string.Format("TaskSchedular_Create - '{0}' parameter is empty.", CommonActions.FILE_PATH));
                return ActionResult.Success;
            }

            var xmlFile = Path.Combine(Path.GetTempPath(), "ABS-task-" + Guid.NewGuid().ToString("N") + ".xml");
            try
            {
                File.WriteAllText(xmlFile, BuildLogonTaskXml(filePath), Encoding.Unicode);
                var exitCode = RunSchTasks(session, string.Format("/Create /F /TN \"{0}\" /XML \"{1}\"", taskName, xmlFile));
                if (exitCode != 0)
                {
                    session.Log(string.Format("TaskSchedular_Create - schtasks exit code {0} for '{1}'.", exitCode, taskName));
                }
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }
            finally
            {
                try { File.Delete(xmlFile); } catch { }
            }

            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult TaskSchedular_Delete(Session session)
        {
            var taskName = session.GetActionData(TaskSchedular.TASK_SCHEDULAR_NAME, "");

            if (string.IsNullOrEmpty(taskName))
            {
                session.Log(string.Format("TaskSchedular_Delete - '{0}' parameter is empty.", TaskSchedular.TASK_SCHEDULAR_NAME));
                return ActionResult.Success;
            }

            try
            {
                RunSchTasks(session, string.Format("/Delete /F /TN \"{0}\"", taskName));
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }

        /// <summary>
        /// Task Scheduler XML: logon trigger for any member of BUILTIN\Users (S-1-5-32-545),
        /// highest available run level, no battery limits, no time limit, one instance.
        /// </summary>
        public static string BuildLogonTaskXml(string filePath)
        {
            var command = SecurityElement.Escape(filePath);
            var workingDirectory = SecurityElement.Escape(Path.GetDirectoryName(filePath) ?? "");

            return
"<?xml version=\"1.0\" encoding=\"UTF-16\"?>\r\n" +
"<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">\r\n" +
"  <RegistrationInfo><Description>Shows the VisionPro service status icon in the notification area.</Description></RegistrationInfo>\r\n" +
"  <Triggers><LogonTrigger><Enabled>true</Enabled></LogonTrigger></Triggers>\r\n" +
"  <Principals>\r\n" +
"    <Principal id=\"Author\"><GroupId>S-1-5-32-545</GroupId><RunLevel>HighestAvailable</RunLevel></Principal>\r\n" +
"  </Principals>\r\n" +
"  <Settings>\r\n" +
"    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>\r\n" +
"    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>\r\n" +
"    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>\r\n" +
"    <AllowHardTerminate>true</AllowHardTerminate>\r\n" +
"    <StartWhenAvailable>false</StartWhenAvailable>\r\n" +
"    <AllowStartOnDemand>true</AllowStartOnDemand>\r\n" +
"    <Enabled>true</Enabled>\r\n" +
"    <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>\r\n" +
"    <Priority>7</Priority>\r\n" +
"  </Settings>\r\n" +
"  <Actions Context=\"Author\">\r\n" +
"    <Exec><Command>" + command + "</Command><WorkingDirectory>" + workingDirectory + "</WorkingDirectory></Exec>\r\n" +
"  </Actions>\r\n" +
"</Task>\r\n";
        }

        private static int RunSchTasks(Session session, string args)
        {
            session.Log("schtasks.exe " + args);
            var psi = new ProcessStartInfo("schtasks.exe", args)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            using (var p = Process.Start(psi))
            {
                var output = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
                p.WaitForExit();
                session.Log(output.Trim());
                return p.ExitCode;
            }
        }
    }
}
