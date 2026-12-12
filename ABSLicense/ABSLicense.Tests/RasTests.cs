using System.Text.Json;
using ABSLicense.Core;
using Xunit;

namespace ABSLicense.Tests;

public class RasTests
{
    private static readonly DateTime Today = new(2026, 6, 15, 12, 0, 0, DateTimeKind.Utc);

    private static LicensePayload Full(bool ras) => new()
    {
        Serial = "test-0001",
        IssuedAtUtc = "2026-01-01T00:00:00.0000000Z",
        Expires = "2026-12-31",
        Features = new() { "THUM" },
        Ras = ras,
    };

    private static (string Json, string Pub) Issue(LicensePayload p)
    {
        var (priv, pub) = LicenseSigner.GenerateKeyPair();
        var env = LicenseSigner.Sign(p, priv);
        return (JsonSerializer.Serialize(env, LicenseEnvelope.JsonOptions), pub);
    }

    [Fact]
    public void Ras_flag_round_trips_through_a_signed_license()
    {
        var (json, pub) = Issue(Full(ras: true));
        var r = LicenseVerifier.Verify(json, pub, "ABS.AppServer", null, Today);
        Assert.Equal(LicenseStatus.Valid, r.Status);
        Assert.True(r.Payload!.Ras);
    }

    [Fact]
    public void Missing_ras_flag_means_standard_license()
    {
        var (json, pub) = Issue(Full(ras: false));
        var r = LicenseVerifier.Verify(json, pub, "ABS.AppServer", null, Today);
        Assert.Equal(LicenseStatus.Valid, r.Status);
        Assert.False(r.Payload!.Ras);
    }

    [Fact]
    public void Standard_payload_does_not_write_the_ras_field()
    {
        // Keeps existing licenses byte-identical in format; only RAS licenses carry the field.
        var (priv, _) = LicenseSigner.GenerateKeyPair();
        var env = LicenseSigner.Sign(Full(ras: false), priv);
        var payload = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(env.Payload));
        Assert.DoesNotContain("\"ras\"", payload);
    }

    [Fact]
    public void Editing_the_ras_flag_breaks_the_signature()
    {
        var (json, pub) = Issue(Full(ras: false));
        var env = JsonSerializer.Deserialize<LicenseEnvelope>(json)!;
        var payload = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(env.Payload));
        var tampered = payload.Replace("\"features\"", "\"ras\": true, \"features\"");
        env.Payload = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(tampered));
        var r = LicenseVerifier.Verify(JsonSerializer.Serialize(env, LicenseEnvelope.JsonOptions), pub, "ABS.AppServer", null, Today);
        Assert.Equal(LicenseStatus.Invalid, r.Status);
    }
}
