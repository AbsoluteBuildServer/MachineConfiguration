using ABSLicense.Core;
using Xunit;

namespace ABSLicense.Tests;

public class LicenseServiceTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "absl-svc-" + Guid.NewGuid());
    private readonly string _pub;
    private readonly string _priv;

    public LicenseServiceTests()
    {
        Directory.CreateDirectory(_dir);
        (_priv, _pub) = LicenseSigner.GenerateKeyPair();
    }

    public void Dispose() => Directory.Delete(_dir, true);

    private LicenseOptions Options(string? template = null) => new()
    {
        Product = "ABS.AppServer",
        PublicKeyPem = _pub,
        LicensePath = Path.Combine(_dir, "data", "ABS.AppServer.lic"),
        TemplatePath = template,
        ClockStatePath = Path.Combine(_dir, "data", "clock.json"),
    };

    /// <summary>Issues a full license for this computer, valid from a day ago until the given date.</summary>
    private string IssueFull(string expires)
    {
        var env = LicenseSigner.Sign(new LicensePayload
        {
            Serial = MachineSerial.Read() ?? "SN-1",
            IssuedAtUtc = DateTime.UtcNow.AddDays(-1).ToString("o"),
            Expires = expires,
            Features = new() { "MAPV" },
        }, _priv);
        return System.Text.Json.JsonSerializer.Serialize(env, LicenseEnvelope.JsonOptions);
    }

    [Fact]
    public void First_call_copies_template_and_activates()
    {
        var template = Path.Combine(_dir, "template.lic");
        File.WriteAllText(template, IssueFull("2099-12-31"));
        using var svc = new LicenseService(Options(template));

        var result = svc.Initialize();

        Assert.True(File.Exists(Options().LicensePath));
        Assert.Equal(LicenseStatus.Valid, result.Status);
        Assert.True(svc.IsFeatureEnabled("MAPV"));
    }

    [Fact]
    public void No_license_installed_reports_missing()
    {
        using var svc = new LicenseService(Options());
        Assert.Equal(LicenseStatus.Missing, svc.Initialize().Status);
        Assert.False(svc.IsValid);
    }

    [Fact]
    public void Invalid_activation_does_not_replace_current_license()
    {
        using var svc = new LicenseService(Options());
        svc.Activate(IssueFull("2099-12-31"));
        var before = File.ReadAllText(Options().LicensePath);

        var r = svc.Activate("{\"format\":\"ABSL1\",\"payload\":\"e30=\",\"signature\":\"AAAA\"}");

        Assert.False(r.IsValid);
        Assert.True(svc.IsValid);
        Assert.Equal(before, File.ReadAllText(Options().LicensePath));
    }

    [Fact]
    public void Expired_stored_license_is_not_reported_valid()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Options().LicensePath)!);
        File.WriteAllText(Options().LicensePath, IssueFull("2020-06-01"));
        using var svc = new LicenseService(Options());
        var r = svc.Initialize();
        Assert.Equal(LicenseStatus.Expired, r.Status);
        Assert.False(svc.IsValid);
        Assert.False(svc.IsFeatureEnabled("MAPV"));
    }

    [Fact]
    public void Clock_set_back_blocks_the_license()
    {
        using var svc = new LicenseService(Options());
        svc.Activate(IssueFull("2099-12-31"));
        Directory.CreateDirectory(Path.GetDirectoryName(Options().ClockStatePath)!);
        File.WriteAllText(Options().ClockStatePath, "{\"LastSeenUtc\":\"2099-01-01T00:00:00Z\"}");

        Assert.Equal(LicenseStatus.ClockTampered, svc.Initialize().Status);
    }
}
