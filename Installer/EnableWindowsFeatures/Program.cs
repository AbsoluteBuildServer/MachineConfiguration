using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

// Usage: EnableWindowsFeatures.exe IIS-DefaultDocument IIS-StaticContent ...
// Enables the given Windows optional features (and their parent features) with DISM.
// Exit code is DISM's: 0 = success, 3010 = success, restart required.
internal static class Program
{
    private static int Main(string[] args)
    {
        var features = args.Where(a => !string.IsNullOrWhiteSpace(a)).ToArray();
        if (features.Length == 0)
        {
            Console.Error.WriteLine("No features given.");
            return 87; // ERROR_INVALID_PARAMETER
        }

        // Use the 64-bit DISM on 64-bit Windows even if this process runs as 32-bit.
        var windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        var systemDir = Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess ? "Sysnative" : "System32";
        var dism = Path.Combine(windows, systemDir, "dism.exe");

        var arguments = "/Online /Enable-Feature " +
                        string.Join(" ", features.Select(f => "/FeatureName:" + f)) +
                        " /All /NoRestart /Quiet";
        Console.WriteLine($"{dism} {arguments}");

        var startInfo = new ProcessStartInfo(dism, arguments)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        using (var process = Process.Start(startInfo))
        {
            Console.WriteLine(process.StandardOutput.ReadToEnd());
            Console.Error.WriteLine(process.StandardError.ReadToEnd());
            process.WaitForExit();
            Console.WriteLine($"DISM exit code: {process.ExitCode}");
            return process.ExitCode;
        }
    }
}
