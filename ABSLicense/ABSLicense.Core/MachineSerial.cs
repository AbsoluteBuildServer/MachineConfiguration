using System.Management;

namespace ABSLicense.Core;

/// <summary>
/// The machine ID a license is bound to, taken in this order:
///   1. motherboard serial (Win32_BaseBoard.SerialNumber)
///   2. machine UUID (Win32_ComputerSystemProduct.UUID)
/// Blank and factory-default values ("Default string", 03000200-0400-0500-0006-000700080009, ...) are skipped,
/// because many boards share them. When neither is usable, Read returns null and the license service binds
/// the license to the Windows machine ID (MachineFingerprint) instead.
/// Must match ABS.License.Offline.MachineSerial in the AppServer.
/// </summary>
public static class MachineSerial
{
    public const string SourceBoardSerial = "motherboard serial";
    public const string SourceUuid = "machine UUID";

    private static readonly string[] Placeholders =
    {
        "To Be Filled By O.E.M.", "Default string", "System Serial Number",
        "None", "N/A", "0", "00000000", "Not Specified",
    };

    // UUIDs left at a factory default and shared by many machines.
    private static readonly string[] PlaceholderUuids =
    {
        "00000000-0000-0000-0000-000000000000",
        "FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF",
        "03000200-0400-0500-0006-000700080009",
        "00020003-0004-0005-0006-000700080009",
    };

    /// <summary>The machine ID, or null when the board has neither a usable serial nor a usable UUID.</summary>
    public static string? Read() => Read(out _);

    /// <summary>The machine ID and where it came from (<see cref="SourceBoardSerial"/> or <see cref="SourceUuid"/>).</summary>
    public static string? Read(out string? source)
    {
        var serial = ReadWmi("SELECT SerialNumber FROM Win32_BaseBoard", "SerialNumber", IsUsable);
        if (serial is not null)
        {
            source = SourceBoardSerial;
            return serial;
        }

        var uuid = ReadWmi("SELECT UUID FROM Win32_ComputerSystemProduct", "UUID", IsUsableUuid);
        if (uuid is not null)
        {
            source = SourceUuid;
            return uuid.ToUpperInvariant();
        }

        source = null;
        return null;
    }

    public static bool IsUsable(string? value) =>
        !string.IsNullOrWhiteSpace(value) &&
        !Placeholders.Any(p => string.Equals(p, value, StringComparison.OrdinalIgnoreCase));

    public static bool IsUsableUuid(string? value) =>
        IsUsable(value) &&
        Guid.TryParse(value, out _) &&
        !PlaceholderUuids.Any(p => string.Equals(p, value, StringComparison.OrdinalIgnoreCase));

    private static string? ReadWmi(string query, string property, Func<string?, bool> usable)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(query);
            foreach (ManagementObject item in searcher.Get())
            {
                var value = (item[property] as string)?.Trim();
                if (usable(value))
                    return value;
            }
        }
        catch (ManagementException)
        {
            // WMI unavailable: treated as "no value".
        }
        return null;
    }
}
