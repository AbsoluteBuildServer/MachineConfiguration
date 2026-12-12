using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

namespace ABSLicense.Core;

/// <summary>
/// Stable per-machine identifier. Uses the Windows MachineGuid (set at OS install) and hashes it,
/// so the raw GUID is not stored in the license file.
/// </summary>
public static class MachineFingerprint
{
    /// <summary>
    /// True when a Machine ID is a Windows machine ID (64 hex characters, from Compute) rather than a
    /// motherboard serial or machine UUID. Such a license binds by fingerprint instead of serial.
    /// </summary>
    public static bool IsFingerprint(string? id) =>
        id is not null && System.Text.RegularExpressions.Regex.IsMatch(id.Trim(), "^[0-9a-fA-F]{64}$");

    /// <summary>This computer's Machine ID: motherboard serial, then machine UUID, then the Windows machine ID.</summary>
    public static (string Id, string Source) LocalMachineId()
    {
        var id = MachineSerial.Read(out var source);
        return id is not null
            ? (id, source!)
            : (Compute(), "Windows machine ID (no usable serial or UUID on this board)");
    }

    public static string Compute()
    {
        var guid = Registry.GetValue(
            @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Cryptography", "MachineGuid", null) as string;
        if (string.IsNullOrWhiteSpace(guid))
            throw new InvalidOperationException("MachineGuid could not be read from the registry.");

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes("ABSL|" + guid.Trim().ToLowerInvariant()));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
