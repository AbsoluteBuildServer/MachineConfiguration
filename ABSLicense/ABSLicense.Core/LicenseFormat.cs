using System.Text.Json;
using System.Text.Json.Serialization;

namespace ABSLicense.Core;

/// <summary>
/// On-disk license envelope. Written as JSON:
/// { "format": "ABSL1", "payload": "&lt;base64 of payload JSON&gt;", "signature": "&lt;base64 ECDSA-P256 signature over the payload bytes&gt;" }
/// The payload bytes are signed exactly as stored, so no re-serialisation happens during verification.
/// </summary>
public sealed class LicenseEnvelope
{
    public const string FormatTag = "ABSL1";

    [JsonPropertyName("format")]
    public string Format { get; set; } = FormatTag;

    [JsonPropertyName("payload")]
    public string Payload { get; set; } = string.Empty;

    [JsonPropertyName("signature")]
    public string Signature { get; set; } = string.Empty;

    public static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
}

/// <summary>
/// The license contents that are signed.
/// Two kinds of license:
///   Trial: TrialDays is set. Expires at IssuedAtUtc + TrialDays (exact time, signed).
///   Full:  Expires is set (yyyy-MM-dd, last valid day inclusive). TrialDays is null.
/// </summary>
public sealed class LicensePayload
{
    [JsonPropertyName("product")]
    public string Product { get; set; } = "ABS.AppServer";

    [JsonPropertyName("serial")]
    public string Serial { get; set; } = string.Empty;

    /// <summary>Time the license was signed (UTC, ISO-8601). Signed, so it cannot be changed.</summary>
    [JsonPropertyName("issuedAtUtc")]
    public string IssuedAtUtc { get; set; } = string.Empty;

    /// <summary>Full licenses only: last valid day (yyyy-MM-dd, UTC, inclusive).</summary>
    [JsonPropertyName("expires")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Expires { get; set; }

    /// <summary>Trial licenses only: number of days from IssuedAtUtc.</summary>
    [JsonPropertyName("trialDays")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? TrialDays { get; set; }

    /// <summary>Hex SHA-256 of the machine fingerprint. Empty = not bound to a machine.</summary>
    [JsonPropertyName("fingerprint")]
    public string Fingerprint { get; set; } = string.Empty;

    /// <summary>Enabled feature codes, e.g. "VASA". Anything not listed is disabled.</summary>
    [JsonPropertyName("features")]
    public List<string> Features { get; set; } = new();

    /// <summary>RAS license: restricted configuration on the redundant Application Server. Absent or false = standard. Signed.</summary>
    [JsonPropertyName("ras")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Ras { get; set; }
}
