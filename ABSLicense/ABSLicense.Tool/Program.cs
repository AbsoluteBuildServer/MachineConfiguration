using ABSLicense.Core;

// ABSLicense.Tool — vendor-side key generation and license issuing, plus local activation and status.
// Usage:
//   keygen      --out <folder>
//   issue       --private <pem> --expires <yyyy-MM-dd> --out <file> --machine-id <id> [--serial label] [--feature code]... [--role primary|redundant]
//   issue       --private <pem> --trial [--trial-days N] --out <file> --machine-id <id> [--serial label] [--feature code]... [--role primary|redundant]
//               (<id> comes from the serial command or Scripts\Get-MachineId.ps1 on the target computer;
//                --serial is only a label when the ID is a Windows machine ID)
//               (trial default is 60 days; N can be any positive number, e.g. 100, 365, 1000)
//   features
//   serial
//   fingerprint
//   status      --public <pem> [--product name] [--license path]
//   activate    --public <pem> --file <license.lic> [--product name] [--license path]

const string DefaultProduct = "ABS.AppServer";
const int DefaultTrialDays = 60;

try
{
    return Run(args);
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 1;
}

static int Run(string[] args)
{
    if (args.Length == 0) return Usage();
    var opts = ParseOptions(args.Skip(1).ToArray());

    switch (args[0].ToLowerInvariant())
    {
        case "keygen":
        {
            var folder = Required(opts, "out");
            Directory.CreateDirectory(folder);
            var (priv, pub) = LicenseSigner.GenerateKeyPair();
            var passphrase = ReadNewPassphrase();
            var privPath = Path.Combine(folder, "vendor-private.pem");
            var pubPath = Path.Combine(folder, "vendor-public.pem");
            File.WriteAllText(privPath, LicenseSigner.EncryptPrivateKey(priv, passphrase));
            File.WriteAllText(pubPath, pub);
            Console.WriteLine($"Private key (KEEP SECRET, do not ship): {privPath}");
            Console.WriteLine($"Public key  (embed in the app):        {pubPath}");
            return 0;
        }

        case "issue":
            return Issue(opts);

        case "encrypt-key":
        {
            var plain = File.ReadAllText(Required(opts, "in"));
            if (LicenseSigner.IsEncrypted(plain))
                throw new ArgumentException("That key is already encrypted.");
            var encrypted = LicenseSigner.EncryptPrivateKey(plain, ReadNewPassphrase());
            File.WriteAllText(Required(opts, "out"), encrypted);
            Console.WriteLine("Encrypted key written. Delete the plain key file after checking the new one works.");
            return 0;
        }

        case "features":
            foreach (var f in LicenseFeatures.All)
                Console.WriteLine($"{f.Code,-6} {f.Name,-30} {f.Group}");
            return 0;

        case "serial":
        {
            // The ID a license for this computer is bound to: motherboard serial, then machine UUID,
            // then (when the board has neither) the Windows machine ID.
            var (id, source) = MachineFingerprint.LocalMachineId();
            Console.WriteLine($"Source     : {source}");
            Console.WriteLine($"Machine ID : {id}");
            Console.WriteLine($"Issue with : --machine-id {id}");
            return 0;
        }

        case "fingerprint":
            Console.WriteLine(MachineFingerprint.Compute());
            return 0;

        case "status":
        {
            var svc = Service(opts);
            var r = svc.Initialize();
            Print(r);
            svc.Dispose();
            return r.IsValid ? 0 : 2;
        }

        case "activate":
        {
            var svc = Service(opts);
            svc.Initialize();
            var r = svc.Activate(File.ReadAllText(Required(opts, "file")));
            Print(r);
            svc.Dispose();
            return r.IsValid ? 0 : 2;
        }

        default:
            return Usage();
    }
}

static int Issue(Options opts)
{
    var isTrial = opts.Has("trial") || opts.Get("trial-days") is not null;
    var expires = opts.Get("expires");

    if (isTrial && expires is not null)
        throw new ArgumentException("Use either --expires (full license) or --trial / --trial-days (trial), not both.");
    if (!isTrial && expires is null)
        throw new ArgumentException("Give --expires <yyyy-MM-dd> for a full license, or --trial [--trial-days N] for a trial.");

    int? trialDays = null;
    if (isTrial)
    {
        var raw = opts.Get("trial-days") ?? DefaultTrialDays.ToString();
        if (!int.TryParse(raw, out var days) || days <= 0)
            throw new ArgumentException($"--trial-days must be a positive whole number, got '{raw}'.");
        trialDays = days;
    }

    // --machine-id is the one value printed by the serial command / Get-MachineId.ps1 on the target computer:
    // a 64-hex Windows machine ID binds by fingerprint; anything else is the motherboard serial or machine UUID.
    var machineId = opts.Get("machine-id")?.Trim();
    var isWindowsId = MachineFingerprint.IsFingerprint(machineId);
    if (machineId is not null && (opts.Get("fingerprint") is not null || (!isWindowsId && opts.Get("serial") is not null)))
        throw new ArgumentException("Give --machine-id alone (plus an optional --serial label when it is a Windows machine ID).");

    var serial = isWindowsId
        ? opts.Get("serial") ?? "NO-SERIAL"
        : machineId ?? opts.Get("serial") ?? MachineSerial.Read()
          ?? throw new ArgumentException("Give --machine-id <ID> (run Get-MachineId.ps1 or the serial command on the target computer).");
    var fingerprint = isWindowsId ? machineId!.ToLowerInvariant() : opts.Get("fingerprint") ?? string.Empty;

    var payload = new LicensePayload
    {
        Product = opts.Get("product") ?? DefaultProduct,
        Serial = serial,
        IssuedAtUtc = DateTime.UtcNow.ToString("o"),
        Expires = isTrial ? null : expires,
        TrialDays = trialDays,
        Fingerprint = fingerprint,
        Features = ValidatedFeatures(opts),
        Ras = IsRedundantRole(opts),
    };

    var privateKey = File.ReadAllText(Required(opts, "private"));
    var passphrase = LicenseSigner.IsEncrypted(privateKey) ? ReadPassphrase("Key passphrase: ") : null;
    var envelope = LicenseSigner.Sign(payload, privateKey, passphrase);
    var outPath = Required(opts, "out");
    File.WriteAllText(outPath, System.Text.Json.JsonSerializer.Serialize(envelope, LicenseEnvelope.JsonOptions));

    var summary = isTrial
        ? $"trial, {trialDays} days from issue time {payload.IssuedAtUtc}"
        : $"full license, expires {expires}";
    Console.WriteLine($"Wrote license ({summary}, role {(payload.Ras ? "REDUNDANT Application Server" : "primary Application Server")}): {outPath}");
    return 0;
}

// Reads a secret from the console without echoing it. Set ABSL_KEY_PASSPHRASE to skip the prompt (for scripts).
static string ReadPassphrase(string prompt)
{
    var fromEnv = Environment.GetEnvironmentVariable("ABSL_KEY_PASSPHRASE");
    if (!string.IsNullOrEmpty(fromEnv)) return fromEnv;
    Console.Write(prompt);
    var chars = new List<char>();
    while (true)
    {
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter) break;
        if (key.Key == ConsoleKey.Backspace) { if (chars.Count > 0) chars.RemoveAt(chars.Count - 1); }
        else if (!char.IsControl(key.KeyChar)) chars.Add(key.KeyChar);
    }
    Console.WriteLine();
    return new string(chars.ToArray());
}

static string ReadNewPassphrase()
{
    var first = ReadPassphrase("New key passphrase: ");
    if (first.Length < 12)
        throw new ArgumentException("Passphrase must be at least 12 characters.");
    if (first != ReadPassphrase("Repeat passphrase: "))
        throw new ArgumentException("Passphrases do not match.");
    return first;
}

// The server role is part of the license. primary (default): all-in-one or main Application Server.
// redundant: a standby Application Server; it cannot change NVRs, devices or gateways (done on the primary).
static bool IsRedundantRole(Options o)
{
    if (o.Has("ras"))
        throw new ArgumentException("--ras is replaced by --role redundant (a standby Application Server). Leave --role out for a normal server.");
    var role = (o.Get("role") ?? "primary").Trim().ToLowerInvariant();
    return role switch
    {
        "primary" => false,
        "redundant" => true,
        _ => throw new ArgumentException($"--role must be primary or redundant, got '{role}'."),
    };
}

static List<string> ValidatedFeatures(Options o)
{
    var given = o.Multi("feature").ToList();
    var unknown = given.Where(c => !LicenseFeatures.IsKnown(c)).ToList();
    if (unknown.Count > 0)
        throw new ArgumentException("Unknown feature code(s): " + string.Join(", ", unknown) + ". Run the features command to see valid codes.");
    return given.Select(LicenseFeatures.Normalize).Distinct().ToList();
}

static LicenseService Service(Options o)
{
    var product = o.Get("product") ?? DefaultProduct;
    var defaults = LicenseOptions.ForDefaults(product, File.ReadAllText(Required(o, "public")));
    return new LicenseService(new LicenseOptions
    {
        Product = product,
        PublicKeyPem = defaults.PublicKeyPem,
        LicensePath = o.Get("license") ?? defaults.LicensePath,
        ClockStatePath = defaults.ClockStatePath,
    });
}

static void Print(LicenseCheckResult r) => Console.WriteLine($"{r.Status}: {r.Message}");

static int Usage()
{
    Console.WriteLine("""
        ABSLicense.Tool
          keygen      --out <folder>
          issue       --private <pem> --expires <yyyy-MM-dd> --out <file> --machine-id <id> [--serial label] [--feature code]... [--role primary|redundant]
          issue       --private <pem> --trial [--trial-days N] --out <file> --machine-id <id> [--serial label] [--feature code]... [--role primary|redundant]
          features
          serial
          fingerprint
          status      --public <pem> [--product name] [--license path]
          activate    --public <pem> --file <license> [--product name] [--license path]
        """);
    return 1;
}

static Options ParseOptions(string[] args)
{
    var o = new Options();
    var flags = new HashSet<string> { "trial", "ras" };
    for (int i = 0; i < args.Length; i++)
    {
        if (!args[i].StartsWith("--")) throw new ArgumentException($"Unexpected argument '{args[i]}'.");
        var key = args[i][2..];
        if (flags.Contains(key))
        {
            o.Add(key, "true");
            continue;
        }
        if (i + 1 >= args.Length) throw new ArgumentException($"Option --{key} needs a value.");
        o.Add(key, args[++i]);
    }
    return o;
}

static string Required(Options o, string key) =>
    o.Get(key) ?? throw new ArgumentException($"Missing required option --{key}.");

sealed class Options
{
    private readonly List<(string Key, string Value)> _items = new();
    public void Add(string k, string v) => _items.Add((k, v));
    public string? Get(string k) => _items.FirstOrDefault(i => i.Key == k).Value;
    public bool Has(string k) => _items.Any(i => i.Key == k);
    public IEnumerable<string> Multi(string k) => _items.Where(i => i.Key == k).Select(i => i.Value);
}
