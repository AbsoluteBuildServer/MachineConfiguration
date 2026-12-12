using ABSLicense.Core;

namespace ABSLicense.Maker;

/// <summary>
/// Vendor UI: issue a trial or full license file for a customer's computer.
/// Inputs: Serial Number (device label), Machine ID (from Get-MachineId.ps1 on the target computer) and the
/// PassKey of the vendor private key. Uses the same signing code as the command-line tool.
/// </summary>
public sealed class MainForm : Form
{
    private const int DefaultTrialDays = 60;
    private const string Product = "ABS.AppServer";
    private const string NoSerial = "NO-SERIAL";

    private readonly TextBox _serial = new() { Width = 300 };
    private readonly TextBox _machineId = new() { Width = 300 };
    private readonly Label _idKind = new() { AutoSize = true, ForeColor = SystemColors.GrayText, MaximumSize = new Size(420, 0) };
    private readonly TextBox _passKey = new() { Width = 300, UseSystemPasswordChar = true };
    private readonly CheckBox _showPassKey = new() { Text = "Show", AutoSize = true };
    private readonly RadioButton _primary = new() { Text = "Primary / All-in-one", Checked = true, AutoSize = true };
    private readonly RadioButton _redundant = new() { Text = "Redundant (standby)", AutoSize = true };
    private readonly RadioButton _trial = new() { Text = "Trial", Checked = true, AutoSize = true };
    private readonly RadioButton _full = new() { Text = "Full license", AutoSize = true };
    private readonly NumericUpDown _trialDays = new() { Minimum = 1, Maximum = 36500, Value = DefaultTrialDays, Width = 80 };
    private readonly DateTimePicker _expires = new() { Format = DateTimePickerFormat.Short, Width = 120, Value = DateTime.Today.AddYears(1) };
    private readonly TextBox _privateKey = new() { Width = 300, Text = @"C:\ABSLicenseVendor\vendor-private.pem" };
    private readonly TextBox _publicKey = new() { Width = 300, Text = @"C:\ABSLicenseVendor\vendor-public.pem" };
    private readonly TextBox _output = new() { Width = 300 };
    private readonly CheckedListBox _features = new() { Height = 230, Width = 420, CheckOnClick = true };
    private readonly TextBox _log = new() { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical };
    private bool _outputEdited;

    public MainForm()
    {
        Text = "ABS License Maker";
        Width = 1100;
        Height = 760;
        StartPosition = FormStartPosition.CenterScreen;

        foreach (var f in LicenseFeatures.All)
            _features.Items.Add(new FeatureItem(f), false);

        _showPassKey.CheckedChanged += (_, _) => _passKey.UseSystemPasswordChar = !_showPassKey.Checked;
        _trial.CheckedChanged += (_, _) => UpdateMode();
        _full.CheckedChanged += (_, _) => UpdateMode();
        _machineId.TextChanged += (_, _) => { UpdateIdKind(); SuggestOutput(); };
        _serial.TextChanged += (_, _) => SuggestOutput();
        _output.KeyPress += (_, _) => _outputEdited = true;

        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 600 };
        split.Panel1.Controls.Add(BuildForm());
        var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
        right.Controls.Add(_log);
        split.Panel2.Controls.Add(right);
        Controls.Add(split);

        UpdateMode();
        UpdateIdKind();
        Log("Enter the customer's Serial Number and Machine ID (run Get-MachineId.ps1 on their computer), then the PassKey.");
    }

    private Control BuildForm()
    {
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10), AutoScroll = true };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var thisPc = new Button { Text = "This PC", Width = 80 };
        thisPc.Click += (_, _) =>
        {
            var (id, source) = MachineFingerprint.LocalMachineId();
            _machineId.Text = id;
            Log($"This PC: {source}: {id}");
        };

        var roleRow = Row(_primary, _redundant);
        var typeRow = Row(_trial, _full);
        var lengthRow = Row(_trialDays, Caption("days"), Caption("    Valid until:"), _expires);

        var featureButtons = new FlowLayoutPanel { AutoSize = true };
        var all = new Button { Text = "Select all", Width = 90 };
        var none = new Button { Text = "Select none", Width = 90 };
        all.Click += (_, _) => SetAllFeatures(true);
        none.Click += (_, _) => SetAllFeatures(false);
        featureButtons.Controls.AddRange(new Control[] { all, none });

        var issue = new Button { Text = "Create license", Width = 160, Height = 38, Font = new Font(Font, FontStyle.Bold) };
        issue.Click += (_, _) => IssueLicense();
        AcceptButton = issue;

        AddRow(grid, "Serial Number:", Row(_serial));
        AddRow(grid, "", Caption("Label serial of the device (optional when the Machine ID is a Windows machine ID)", gray: true));
        AddRow(grid, "Machine ID: *", Row(_machineId, thisPc));
        AddRow(grid, "", _idKind);
        AddRow(grid, "PassKey: *", Row(_passKey, _showPassKey));
        AddRow(grid, "Server role:", roleRow);
        AddRow(grid, "License type:", typeRow);
        AddRow(grid, "Length:", lengthRow);
        AddRow(grid, "Features:", _features);
        AddRow(grid, "", featureButtons);
        AddRow(grid, "Private key file:", Row(_privateKey, BrowseButton(_privateKey, "PEM files|*.pem|All files|*.*", save: false)));
        AddRow(grid, "Public key file:", Row(_publicKey, BrowseButton(_publicKey, "PEM files|*.pem|All files|*.*", save: false)));
        AddRow(grid, "Save license as:", Row(_output, BrowseButton(_output, "License files|*.lic|All files|*.*", save: true)));
        AddRow(grid, "", issue);
        return grid;
    }

    private static FlowLayoutPanel Row(params Control[] controls)
    {
        var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
        row.Controls.AddRange(controls);
        return row;
    }

    private static Label Caption(string text, bool gray = false) => new()
    {
        Text = text, AutoSize = true, Padding = new Padding(0, 6, 0, 0),
        ForeColor = gray ? SystemColors.GrayText : SystemColors.ControlText, MaximumSize = new Size(420, 0),
    };

    private static void AddRow(TableLayoutPanel grid, string label, Control control)
    {
        grid.RowCount++;
        grid.Controls.Add(Caption(label), 0, grid.RowCount - 1);
        grid.Controls.Add(control, 1, grid.RowCount - 1);
    }

    private Button BrowseButton(TextBox box, string filter, bool save)
    {
        var b = new Button { Text = "...", Width = 30 };
        b.Click += (_, _) =>
        {
            if (save)
            {
                using var dlg = new SaveFileDialog { Filter = filter, FileName = box.Text };
                if (dlg.ShowDialog(this) == DialogResult.OK) { box.Text = dlg.FileName; _outputEdited = true; }
            }
            else
            {
                using var dlg = new OpenFileDialog { Filter = filter };
                if (dlg.ShowDialog(this) == DialogResult.OK) box.Text = dlg.FileName;
            }
        };
        return b;
    }

    private void SetAllFeatures(bool on)
    {
        for (var i = 0; i < _features.Items.Count; i++) _features.SetItemChecked(i, on);
    }

    private void UpdateMode()
    {
        _trialDays.Enabled = _trial.Checked;
        _expires.Enabled = _full.Checked;
    }

    private void UpdateIdKind()
    {
        var id = _machineId.Text.Trim();
        _idKind.Text = id.Length == 0
            ? "From Get-MachineId.ps1 on the customer's computer, or \"This PC\"."
            : MachineFingerprint.IsFingerprint(id)
                ? "Windows machine ID: the license is bound to this Windows installation."
                : "Motherboard serial / machine UUID: the license is bound to this hardware ID.";
    }

    private void SuggestOutput()
    {
        if (_outputEdited) return;
        var name = _serial.Text.Trim();
        var id = _machineId.Text.Trim();
        if (name.Length == 0) name = MachineFingerprint.IsFingerprint(id) ? id[..12] : id;
        if (name.Length == 0) { _output.Text = string.Empty; return; }
        foreach (var c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
        _output.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), name + ".lic");
    }

    private void IssueLicense()
    {
        try
        {
            var serialLabel = _serial.Text.Trim();
            var machineId = _machineId.Text.Trim();
            if (machineId.Length == 0)
                throw new InvalidOperationException("Machine ID is required. Run Get-MachineId.ps1 on the customer's computer.");
            if (_passKey.Text.Length == 0)
                throw new InvalidOperationException("PassKey is required (the passphrase of the vendor private key).");
            if (!File.Exists(_privateKey.Text))
                throw new InvalidOperationException("Private key file not found: " + _privateKey.Text);
            if (_output.Text.Trim().Length == 0)
                throw new InvalidOperationException("Choose where to save the license.");

            var windowsId = MachineFingerprint.IsFingerprint(machineId);
            if (!windowsId && serialLabel.Length > 0 && !string.Equals(serialLabel, machineId, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "The Machine ID is a hardware serial/UUID, so the license is bound to it. Leave Serial Number empty or make it equal to the Machine ID.");

            var features = _features.CheckedItems.Cast<FeatureItem>().Select(f => f.Feature.Code).ToList();
            if (features.Count == 0 &&
                MessageBox.Show(this, "No features are selected. Create the license anyway?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            if (_redundant.Checked &&
                MessageBox.Show(this, "Redundant role: this server will NOT be able to add or change NVRs, devices or gateways (done on the primary).\n\nCreate a redundant license?",
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            var payload = new LicensePayload
            {
                Product = Product,
                Serial = windowsId ? (serialLabel.Length > 0 ? serialLabel : NoSerial) : machineId,
                Fingerprint = windowsId ? machineId.ToLowerInvariant() : string.Empty,
                IssuedAtUtc = DateTime.UtcNow.ToString("o"),
                Features = features,
                Ras = _redundant.Checked,
            };
            string length;
            if (_trial.Checked)
            {
                payload.TrialDays = (int)_trialDays.Value;
                length = $"trial, {payload.TrialDays} days";
            }
            else
            {
                payload.Expires = DateOnly.FromDateTime(_expires.Value).ToString("yyyy-MM-dd");
                length = $"full, valid until {payload.Expires}";
            }

            var keyPem = File.ReadAllText(_privateKey.Text);
            var envelope = LicenseSigner.Sign(payload, keyPem, LicenseSigner.IsEncrypted(keyPem) ? _passKey.Text : null);
            var json = System.Text.Json.JsonSerializer.Serialize(envelope, LicenseEnvelope.JsonOptions);
            var outPath = Path.GetFullPath(_output.Text.Trim());
            Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);
            File.WriteAllText(outPath, json);

            Log($"Created: {length}; role {(payload.Ras ? "REDUNDANT" : "primary")}; " +
                (windowsId ? $"Windows machine ID {payload.Fingerprint[..12]}..., serial label {payload.Serial}" : $"hardware ID {payload.Serial}") +
                $"; features: {(features.Count == 0 ? "none" : string.Join(", ", features))}");
            Log($"Saved: {outPath}");
            SelfCheck(json, payload, windowsId);
        }
        catch (System.Security.Cryptography.CryptographicException)
        {
            Fail("The PassKey is not correct for this private key.");
        }
        catch (Exception ex)
        {
            Fail(ex.Message);
        }
    }

    // Verifies the new file with the public key, as the customer's AppServer will (signature, dates, ID binding).
    private void SelfCheck(string json, LicensePayload payload, bool windowsId)
    {
        if (!File.Exists(_publicKey.Text))
        {
            Log("Check skipped: public key file not found.");
            return;
        }
        var r = LicenseVerifier.Verify(json, File.ReadAllText(_publicKey.Text), Product,
            windowsId ? payload.Fingerprint : string.Empty, DateTime.UtcNow, windowsId ? null : payload.Serial);
        Log(r.IsValid ? "Check: OK - the license verifies with the public key." : $"Check FAILED: {r.Status}: {r.Message}");
        if (r.IsValid)
            MessageBox.Show(this, "License created and verified.\n\n" + Path.GetFullPath(_output.Text.Trim()), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Fail(string message)
    {
        Log("Error: " + message);
        MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void Log(string line) => _log.AppendText($"{DateTime.Now:HH:mm:ss}  {line}{Environment.NewLine}");

    private sealed record FeatureItem(LicenseFeature Feature)
    {
        public override string ToString() => $"{Feature.Code}  {Feature.Name}  ({Feature.Group})";
    }
}
