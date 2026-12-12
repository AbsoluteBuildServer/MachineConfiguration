using System.Text.Json;

namespace ABSLicense.Core;

public sealed class LicenseOptions
{
    /// <summary>Product name that must match the license payload, e.g. "ABS.AppServer".</summary>
    public required string Product { get; init; }

    /// <summary>Public key PEM embedded in the application.</summary>
    public required string PublicKeyPem { get; init; }

    /// <summary>Where the active license is stored, e.g. %ProgramData%\ABSLicense\ABS.AppServer.lic.</summary>
    public required string LicensePath { get; init; }

    /// <summary>
    /// Optional license shipped with the installer. Copied to LicensePath on first run, the same way
    /// LicenseManager copies its template to ProgramData. Ignored if missing.
    /// </summary>
    public string? TemplatePath { get; init; }

    /// <summary>File that records the latest time seen, for clock-rollback detection.</summary>
    public required string ClockStatePath { get; init; }

    public static LicenseOptions ForDefaults(string product, string publicKeyPem, string? templatePath = null) => new()
    {
        Product = product,
        PublicKeyPem = publicKeyPem,
        LicensePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "ABSLicense", product + ".lic"),
        TemplatePath = templatePath,
        ClockStatePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "ABSLicense", product + ".clock.json"),
    };
}

/// <summary>
/// Holds the current license state for the application. Mirrors the existing LicenseManager flow:
/// Initialize() runs once at startup (first call), again after a license is activated, and on a daily timer.
/// Every check reads the stored result; nothing is recomputed per request. No network calls are made.
/// </summary>
public sealed class LicenseService : IDisposable
{
    private readonly LicenseOptions _options;
    private readonly object _lock = new();
    private LicenseCheckResult _current = new() { Status = LicenseStatus.Missing, Message = "Not initialized." };
    private Timer? _dailyTimer;

    public LicenseService(LicenseOptions options)
    {
        _options = options;
    }

    public LicenseCheckResult Current
    {
        get { lock (_lock) return _current; }
    }

    public bool IsValid => Current.IsValid;
    public bool IsFeatureEnabled(string feature) => Current.IsFeatureEnabled(feature);

    /// <summary>Called once at startup. Copies the template on first run, then loads and verifies the license.</summary>
    public LicenseCheckResult Initialize()
    {
        lock (_lock)
        {
            if (!File.Exists(_options.LicensePath) && _options.TemplatePath is not null && File.Exists(_options.TemplatePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_options.LicensePath)!);
                File.Copy(_options.TemplatePath, _options.LicensePath);
            }

            _current = Evaluate();
            ScheduleDailyRecheck();
            return _current;
        }
    }

    /// <summary>
    /// Imports a license file (e.g. from offline activation). The new file is verified before it replaces
    /// the active one; an invalid file leaves the current license untouched.
    /// </summary>
    public LicenseCheckResult Activate(string licenseJson)
    {
        var candidate = Verify(licenseJson);
        if (!candidate.IsValid)
            return candidate;

        lock (_lock)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_options.LicensePath)!);
            File.WriteAllText(_options.LicensePath, licenseJson);
            _current = Evaluate();
            return _current;
        }
    }

    private LicenseCheckResult Evaluate()
    {
        if (!File.Exists(_options.LicensePath))
            return new LicenseCheckResult { Status = LicenseStatus.Missing, Message = "No license is installed. Activate a license file." };

        LicenseCheckResult result;
        try
        {
            result = Verify(File.ReadAllText(_options.LicensePath));
        }
        catch (IOException ex)
        {
            result = new LicenseCheckResult { Status = LicenseStatus.Invalid, Message = $"License file could not be read: {ex.Message}" };
        }
        return result;
    }

    private LicenseCheckResult Verify(string licenseJson)
    {
        var now = DateTime.UtcNow;
        if (!ClockGuard.CheckAndRecord(_options.ClockStatePath, now))
            return new LicenseCheckResult { Status = LicenseStatus.ClockTampered, Message = "System clock was set back. License checks are blocked." };

        var serial = MachineSerial.Read();
        var fingerprint = MachineFingerprint.Compute();
        var result = LicenseVerifier.Verify(licenseJson, _options.PublicKeyPem, _options.Product, fingerprint, now, serial);

        // Boards with no usable serial (blank or "Default string", common on mini PCs) are bound by the
        // Windows machine ID instead: the license must carry this computer's fingerprint (checked above).
        if (serial is null && result.IsValid && string.IsNullOrEmpty(result.Payload?.Fingerprint))
            return new LicenseCheckResult
            {
                Status = LicenseStatus.WrongMachine,
                Message = "This computer has no hardware serial number, so the license must be issued for its machine ID: " + fingerprint,
                Payload = result.Payload,
            };

        return result;
    }

    private void ScheduleDailyRecheck()
    {
        _dailyTimer?.Dispose();
        var nextMidnight = DateTime.Today.AddDays(1) - DateTime.Now;
        _dailyTimer = new Timer(_ => Initialize(), null, nextMidnight, Timeout.InfiniteTimeSpan);
    }

    public void Dispose() => _dailyTimer?.Dispose();
}
