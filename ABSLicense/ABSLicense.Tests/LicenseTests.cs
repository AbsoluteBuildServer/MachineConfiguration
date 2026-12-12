using System.Text.Json;
using ABSLicense.Core;
using Xunit;

namespace ABSLicense.Tests;

public class LicenseTests
{
    private static readonly DateTime Today = new(2026, 6, 15, 12, 0, 0, DateTimeKind.Utc);
    private const string Early = "2026-01-01T00:00:00.0000000Z";

    private static LicensePayload Full(string expires = "2026-12-31", string issuedAt = Early, string fp = "") => new()
    {
        Serial = "test-0001",
        IssuedAtUtc = issuedAt,
        Expires = expires,
        Fingerprint = fp,
        Features = new() { "THUM" },
    };

    private static LicensePayload Trial(int days, string issuedAt = "2026-06-01T00:00:00.0000000Z") => new()
    {
        Serial = "test-0001",
        IssuedAtUtc = issuedAt,
        TrialDays = days,
        Features = new() { "THUM" },
    };

    private static (string Json, string Pub, string Priv) Keys(LicensePayload p)
    {
        var (priv, pub) = LicenseSigner.GenerateKeyPair();
        var env = LicenseSigner.Sign(p, priv);
        return (JsonSerializer.Serialize(env, LicenseEnvelope.JsonOptions), pub, priv);
    }

    private static (string Json, string Pub) Issue(LicensePayload p)
    {
        var (json, pub, _) = Keys(p);
        return (json, pub);
    }

    [Fact]
    public void Valid_full_license_verifies_and_reports_features()
    {
        var (json, pub) = Issue(Full());
        var r = LicenseVerifier.Verify(json, pub, "ABS.AppServer", null, Today);
        Assert.Equal(LicenseStatus.Valid, r.Status);
        Assert.True(r.IsFeatureEnabled("THUM"));
        Assert.False(r.IsFeatureEnabled("MAPV"));
    }

    [Fact]
    public void Tampered_payload_fails_signature()
    {
        var (json, pub, priv) = Keys(Full());
        var env = JsonSerializer.Deserialize<LicenseEnvelope>(json)!;
        var forged = Full(expires: "2099-12-31");
        env.Payload = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(forged, LicenseEnvelope.JsonOptions)));
        var r = LicenseVerifier.Verify(JsonSerializer.Serialize(env), pub, "ABS.AppServer", null, Today);
        Assert.Equal(LicenseStatus.Invalid, r.Status);
    }

    [Fact]
    public void Wrong_public_key_fails()
    {
        var (json, _) = Issue(Full());
        var (_, otherPub) = LicenseSigner.GenerateKeyPair();
        Assert.Equal(LicenseStatus.Invalid, LicenseVerifier.Verify(json, otherPub, "ABS.AppServer", null, Today).Status);
    }

    [Fact]
    public void Expired_full_license_is_rejected()
    {
        var (json, pub) = Issue(Full(expires: "2026-03-01"));
        Assert.Equal(LicenseStatus.Expired, LicenseVerifier.Verify(json, pub, "ABS.AppServer", null, Today).Status);
    }

    [Fact]
    public void Not_yet_valid_license_is_rejected()
    {
        var (json, pub) = Issue(Full(issuedAt: "2026-12-01T00:00:00Z", expires: "2027-12-31"));
        Assert.Equal(LicenseStatus.NotYetValid, LicenseVerifier.Verify(json, pub, "ABS.AppServer", null, Today).Status);
    }

    [Fact]
    public void Default_trial_is_60_days_from_signed_issue_time()
    {
        var (json, pub) = Issue(Trial(60));
        Assert.Equal(LicenseStatus.Valid, LicenseVerifier.Verify(json, pub, "ABS.AppServer", null, new DateTime(2026, 7, 30, 23, 0, 0, DateTimeKind.Utc)).Status);
        Assert.Equal(LicenseStatus.Expired, LicenseVerifier.Verify(json, pub, "ABS.AppServer", null, new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc)).Status);
    }

    [Theory]
    [InlineData(100)]
    [InlineData(365)]
    [InlineData(1000)]
    public void Custom_trial_lengths_are_honoured(int days)
    {
        var (json, pub) = Issue(Trial(days));
        var issued = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);
        Assert.Equal(LicenseStatus.Valid, LicenseVerifier.Verify(json, pub, "ABS.AppServer", null, issued.AddDays(days - 1)).Status);
        Assert.Equal(LicenseStatus.Expired, LicenseVerifier.Verify(json, pub, "ABS.AppServer", null, issued.AddDays(days + 1)).Status);
    }

    [Fact]
    public void Changing_trial_days_breaks_signature()
    {
        var (json, pub, priv) = Keys(Trial(60));
        var env = JsonSerializer.Deserialize<LicenseEnvelope>(json)!;
        env.Payload = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(Trial(1000), LicenseEnvelope.JsonOptions)));
        Assert.Equal(LicenseStatus.Invalid, LicenseVerifier.Verify(JsonSerializer.Serialize(env), pub, "ABS.AppServer", null, Today).Status);
    }

    [Fact]
    public void Machine_bound_license_rejects_other_machine()
    {
        var (json, pub) = Issue(Full(fp: "aaaa"));
        Assert.Equal(LicenseStatus.WrongMachine, LicenseVerifier.Verify(json, pub, "ABS.AppServer", "bbbb", Today).Status);
        Assert.Equal(LicenseStatus.Valid, LicenseVerifier.Verify(json, pub, "ABS.AppServer", "AAAA", Today).Status);
    }

    [Fact]
    public void Serial_mismatch_is_rejected()
    {
        var (json, pub) = Issue(Full());
        Assert.Equal(LicenseStatus.WrongMachine, LicenseVerifier.Verify(json, pub, "ABS.AppServer", null, Today, "OTHER-BOARD").Status);
        Assert.Equal(LicenseStatus.Valid, LicenseVerifier.Verify(json, pub, "ABS.AppServer", null, Today, "TEST-0001").Status);
    }

    [Fact]
    public void Encrypted_key_signs_with_passphrase_and_rejects_wrong_one()
    {
        var (priv, pub) = LicenseSigner.GenerateKeyPair();
        var enc = LicenseSigner.EncryptPrivateKey(priv, "correct horse battery");
        Assert.True(LicenseSigner.IsEncrypted(enc));
        var env = LicenseSigner.Sign(Full(), enc, "correct horse battery");
        var json = JsonSerializer.Serialize(env, LicenseEnvelope.JsonOptions);
        Assert.Equal(LicenseStatus.Valid, LicenseVerifier.Verify(json, pub, "ABS.AppServer", null, Today).Status);
        Assert.Throws<System.Security.Cryptography.CryptographicException>(() => LicenseSigner.Sign(Full(), enc, "wrong passphrase"));
        Assert.Throws<InvalidOperationException>(() => LicenseSigner.Sign(Full(), enc));
    }

    [Fact]
    public void Wrong_product_is_rejected()
    {
        var (json, pub) = Issue(Full());
        Assert.Equal(LicenseStatus.Invalid, LicenseVerifier.Verify(json, pub, "Other.Product", null, Today).Status);
    }

    [Fact]
    public void Feature_codes_are_unique_and_known()
    {
        var codes = LicenseFeatures.All.Select(f => f.Code).ToList();
        Assert.Equal(codes.Count, codes.Distinct().Count());
        Assert.True(LicenseFeatures.IsKnown(LicenseFeatures.VideoAnalyticsServer));
        Assert.True(LicenseFeatures.IsKnown("SAVVI"));
        Assert.Equal("VASA", LicenseFeatures.Normalize("SAVVI"));
        Assert.False(LicenseFeatures.IsKnown("NOPE"));
    }

    [Fact]
    public void Clock_rollback_is_detected()
    {
        var path = Path.Combine(Path.GetTempPath(), "absl-clock-" + Guid.NewGuid() + ".json");
        try
        {
            Assert.True(ClockGuard.CheckAndRecord(path, Today));
            Assert.False(ClockGuard.CheckAndRecord(path, Today.AddDays(-10)));
            Assert.True(ClockGuard.CheckAndRecord(path, Today.AddDays(1)));
        }
        finally { File.Delete(path); }
    }

    [Theory]
    [InlineData("Default string")]
    [InlineData("To Be Filled By O.E.M.")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Placeholder_board_serials_are_not_used(string? value) =>
        Assert.False(MachineSerial.IsUsable(value));

    [Theory]
    [InlineData("03000200-0400-0500-0006-000700080009")]   // Panache S10-V1 and many other boards
    [InlineData("00000000-0000-0000-0000-000000000000")]
    [InlineData("ffffffff-ffff-ffff-ffff-ffffffffffff")]
    [InlineData("Default string")]
    [InlineData("not-a-guid")]
    public void Placeholder_uuids_are_not_used(string value) =>
        Assert.False(MachineSerial.IsUsableUuid(value));

    [Fact]
    public void Real_uuid_is_used() =>
        Assert.True(MachineSerial.IsUsableUuid("4C4C4544-0052-3410-8048-B3C04F4A3332"));
}
