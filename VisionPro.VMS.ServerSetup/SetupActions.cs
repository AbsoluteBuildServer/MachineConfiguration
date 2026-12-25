namespace VisionPro.VMS.ServerSetup
{
    /// <summary>
    /// What the form does to this machine. An interface so that tests can run the form
    /// without touching services, IIS or scheduled tasks.
    /// </summary>
    internal interface ISetupActions
    {
        Saved ReadSavedFile();
        void ExecuteUserSelection(Saved saved, bool markComplete, bool restartWhenDone, bool executePreviousOption);
    }

    internal class SetupActions : ISetupActions
    {
        public Saved ReadSavedFile()
        {
            return ServerConfig.ReadSavedFile();
        }

        public void ExecuteUserSelection(Saved saved, bool markComplete, bool restartWhenDone, bool executePreviousOption)
        {
            ServerConfig.ExecuteUserSelection(saved, markComplete, restartWhenDone, executePreviousOption);
        }
    }
}
