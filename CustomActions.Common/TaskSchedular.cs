using Microsoft.Deployment.WindowsInstaller;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomActions.Common
{
    public class TaskSchedular
    {
        public const string TASK_SCHEDULAR_NAME = "taskSchedularName";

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

            try
            {
                var fileName = "schtasks.exe";
                var args = string.Format("/Create /TN \"{0}\" /SC ONLOGON /TR \"{1}\" /RL HIGHEST", taskName, filePath);
                Process.Start(new ProcessStartInfo(fileName, args) { CreateNoWindow = true, UseShellExecute = false }).WaitForExit();
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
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
                var fileName = "schtasks.exe";
                var args = string.Format("/Delete /TN \"{0}\" /f", taskName);
                Process.Start(new ProcessStartInfo(fileName, args) { CreateNoWindow = true, UseShellExecute = false }).WaitForExit();
            }
            catch (Exception ex)
            {
                session.Log(ex.ToString());
            }

            return ActionResult.Success;
        }
    }
}
