using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ABSLicense.Core;

public enum LicenseStatus
{
    Valid,
    Invalid,          // bad format, bad signature, wrong product
    Expired,
    NotYetValid,
    WrongMachine,
    ClockTampered,
    Missing,          // no license file installed yet
}

public sealed class LicenseCheckResult
{
    public LicenseStatus Status { get; init; }
    public string Message { get; init; } = string.Empty;
    public LicensePayload? Payload { get; init; }

    public bool IsValid => Status == LicenseStatus.Valid;
    public bool IsFeatureEnabled(string feature) => IsValid && Payload!.Features.Contains(feature, StringComparer.OrdinalIgnoreCase);
}

/// <summary>App side: verifies a license file fully offline. No network access is performed.</summary>
public static class LicenseVerifier
{
    private static readonly TimeSpan IssueTolerance = TimeSpan.FromMinutes(5);

    public static LicenseCheckResult Verify(
        string licenseJson,
        string publicKeyPem,
        string expectedProduct,
        string? machineFingerprintHex,
        DateTime? utcNow = null,
        string? machineSerial = null)
    {
        var now = utcNow ?? DateTime.UtcNow;

        LicenseEnvelope? envelope;
        try
        {
            envelope = JsonSerializer.Deserialize<LicenseEnvelope>(licenseJson);
        }
        catch (JsonException)
        {
            return Fail(LicenseStatus.Invalid, "License file is not valid JSON.");
        }
        if (envelope is null || envelope.Format != LicenseEnvelope.FormatTag)
            return Fail(LicenseStatus.Invalid, "Unknown license format.");

        byte[] payloadBytes;
        byte[] signature;
        try
        {
            payloadBytes = Convert.FromBase64String(envelope.Payload);
            signature = Convert.FromBase64String(envelope.Signature);
        }
        catch (FormatException)
        {
            return Fail(LicenseStatus.Invalid, "License file is corrupt.");
        }

        using (var ecdsa = ECDsa.Create())
        {
            ecdsa.ImportFromPem(publicKeyPem);
            if (!ecdsa.VerifyData(payloadBytes, signature, HashAlgorithmName.SHA256))
                return Fail(LicenseStatus.Invalid, "Signature check failed. The license file has been modified or was not issued by the vendor.");
        }

        LicensePayload? payload;
        try
        {
            payload = JsonSerializer.Deserialize<LicensePayload>(Encoding.UTF8.GetString(payloadBytes));
        }
        catch (JsonException)
        {
            return Fail(LicenseStatus.Invalid, "License payload is corrupt.");
        }
        if (payload is null)
            return Fail(LicenseStatus.Invalid, "License payload is empty.");

        if (!string.Equals(payload.Product, expectedProduct, StringComparison.Ordinal))
            return Fail(LicenseStatus.Invalid, $"License is for product '{payload.Product}', not '{expectedProduct}'.");

        if (!DateTime.TryParse(payload.IssuedAtUtc, CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var issuedAt))
            return Fail(LicenseStatus.Invalid, "Issue time is invalid.", payload);

        DateTime expiresAt;
        if (payload.TrialDays is int days)
        {
            if (days <= 0)
                return Fail(LicenseStatus.Invalid, "Trial length is invalid.", payload);
            expiresAt = issuedAt.AddDays(days);
        }
        else
        {
            if (!DateOnly.TryParseExact(payload.Expires, "yyyy-MM-dd", out var expires))
                return Fail(LicenseStatus.Invalid, "Expiry date is invalid.", payload);
            expiresAt = expires.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
        }

        if (now < issuedAt - IssueTolerance)
            return Fail(LicenseStatus.NotYetValid, $"License is not valid before {issuedAt:yyyy-MM-dd HH:mm} UTC.", payload);
        if (now > expiresAt)
            return Fail(LicenseStatus.Expired, $"License expired on {expiresAt:yyyy-MM-dd HH:mm} UTC.", payload);

        if (machineSerial is not null &&
            !string.Equals(payload.Serial, machineSerial, StringComparison.OrdinalIgnoreCase))
            return Fail(LicenseStatus.WrongMachine, "This license was issued for a different computer (serial number mismatch).", payload);
        if (!string.IsNullOrEmpty(payload.Fingerprint) &&
            !string.Equals(payload.Fingerprint, machineFingerprintHex, StringComparison.OrdinalIgnoreCase))
            return Fail(LicenseStatus.WrongMachine, "This license was issued for a different machine.", payload);

        return new LicenseCheckResult { Status = LicenseStatus.Valid, Message = "License is valid.", Payload = payload };
    }

    private static LicenseCheckResult Fail(LicenseStatus status, string message, LicensePayload? payload = null) =>
        new() { Status = status, Message = message, Payload = payload };
}
