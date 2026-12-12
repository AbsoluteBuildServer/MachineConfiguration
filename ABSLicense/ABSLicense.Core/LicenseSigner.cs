using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ABSLicense.Core;

/// <summary>Vendor side: generates keys and signs license payloads. Runs only on the license-maker machine.</summary>
public static class LicenseSigner
{
    private const int PbkdfIterations = 200_000;

    /// <summary>Generates a random key pair. The private key is returned unencrypted; call EncryptPrivateKey before saving.</summary>
    public static (string PrivateKeyPem, string PublicKeyPem) GenerateKeyPair()
    {
        using var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        return (ecdsa.ExportPkcs8PrivateKeyPem(), ecdsa.ExportSubjectPublicKeyInfoPem());
    }

    /// <summary>Encrypts a private key PEM with a passphrase (AES-256, PBKDF2-SHA256).</summary>
    public static string EncryptPrivateKey(string privateKeyPem, string passphrase)
    {
        using var ecdsa = ECDsa.Create();
        ecdsa.ImportFromPem(privateKeyPem);
        return ecdsa.ExportEncryptedPkcs8PrivateKeyPem(
            passphrase,
            new PbeParameters(PbeEncryptionAlgorithm.Aes256Cbc, HashAlgorithmName.SHA256, PbkdfIterations));
    }

    public static bool IsEncrypted(string privateKeyPem) =>
        privateKeyPem.Contains("ENCRYPTED PRIVATE KEY", StringComparison.Ordinal);

    /// <summary>Signs a payload. The passphrase is required when the key is encrypted.</summary>
    public static LicenseEnvelope Sign(LicensePayload payload, string privateKeyPem, string? passphrase = null)
    {
        var payloadBytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload, LicenseEnvelope.JsonOptions));

        using var ecdsa = ECDsa.Create();
        if (IsEncrypted(privateKeyPem))
        {
            if (string.IsNullOrEmpty(passphrase))
                throw new InvalidOperationException("The private key is encrypted. A passphrase is required.");
            ecdsa.ImportFromEncryptedPem(privateKeyPem, passphrase);
        }
        else
        {
            ecdsa.ImportFromPem(privateKeyPem);
        }
        var signature = ecdsa.SignData(payloadBytes, HashAlgorithmName.SHA256);

        return new LicenseEnvelope
        {
            Format = LicenseEnvelope.FormatTag,
            Payload = Convert.ToBase64String(payloadBytes),
            Signature = Convert.ToBase64String(signature),
        };
    }
}
