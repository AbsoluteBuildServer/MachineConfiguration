namespace ABSLicense.Core;

/// <summary>A licensable feature or server module (on/off).</summary>
public sealed record LicenseFeature(string Code, string Name, string Group);

/// <summary>
/// Single source of truth for licensable features. A license enables a feature by listing its Code.
/// Anything not listed is disabled. Add new features here only.
/// </summary>
public static class LicenseFeatures
{
    public const string Thumbnail = "THUM";
    public const string Episode = "EPSE";
    public const string LensDewarp360 = "360L";
    public const string CentralUpgrade = "CENT";
    public const string SystemStatistics = "SYST";
    public const string KeypadPlc = "KEYL";
    public const string IPv6 = "NETS";
    public const string EventsSearch = "EVEN";
    public const string Maps = "MAPV";
    public const string Bookmarks = "BOOK";
    public const string AuditLogs = "AUDI";
    public const string PartnerIntegration = "PART";
    public const string VisionProDecoder = "VISI";
    public const string GeoMaps = "GEOM";
    public const string CreatingSnapshot = "CREA";
    public const string MobileStreaming = "MOBI";

    public const string AppServerRedundancy = "ASRED";
    public const string FailoverNvrs = "RNVR";
    public const string VideoAnalyticsServer = "VASA";
    public const string ActiveDirectory = "ADIR";
    public const string EventsFrameworkServer = "EFWS";

    public static readonly IReadOnlyList<LicenseFeature> All = new List<LicenseFeature>
    {
        new(Thumbnail, "Thumbnail Search", "Features"),
        new(Episode, "Episode Search", "Features"),
        new(LensDewarp360, "360 Lens Dewarp", "Features"),
        new(CentralUpgrade, "Central Upgrade", "Features"),
        new(SystemStatistics, "System Statistics", "Features"),
        new(KeypadPlc, "Keypad and PLC", "Features"),
        new(IPv6, "IPv6 Support", "Features"),
        new(EventsSearch, "Events Search", "Features"),
        new(Maps, "Maps", "Features"),
        new(Bookmarks, "Bookmarks", "Features"),
        new(AuditLogs, "Audit Logs", "Features"),
        new(PartnerIntegration, "Partner Integration", "Features"),
        new(VisionProDecoder, "VisionPro Decoder", "Features"),
        new(GeoMaps, "GeoMaps", "Features"),
        new(CreatingSnapshot, "Creating Snapshot", "Features"),
        new(MobileStreaming, "Mobile App Streaming Video", "Features"),
        new(AppServerRedundancy, "Application Server Redundancy", "Redundancy"),
        new(FailoverNvrs, "Failover NVRs", "Redundancy"),
        new(VideoAnalyticsServer, "Video Analytics Server", "Analytics"),
        new(ActiveDirectory, "Active Directory", "Integration"),
        new(EventsFrameworkServer, "Events Framework Server", "Integration"),
    };

    /// <summary>Old codes that are still accepted and converted to the current code.</summary>
    public static readonly IReadOnlyDictionary<string, string> LegacyAliases = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["SAVVI"] = VideoAnalyticsServer,
    };

    /// <summary>Returns the current code for a code or legacy alias; other input is returned unchanged.</summary>
    public static string Normalize(string code) =>
        LegacyAliases.TryGetValue(code, out var current) ? current : code.ToUpperInvariant();

    public static bool IsKnown(string code) =>
        All.Any(f => string.Equals(f.Code, Normalize(code), StringComparison.Ordinal));
}
