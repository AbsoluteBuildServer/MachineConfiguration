using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionPro.VMS.ServerSetup
{
    public partial class MainForm : Form
    {
        private bool saving;
        private bool optionExecuted;
        private Arguments arguments;
        private readonly ISetupActions setupActions = new SetupActions();

        private Color ButtonColor = Color.FromArgb(41, 82, 135);

        private void SetupModernUi()
        {
            // Clicking anywhere on an option card selects that option.
            WireCard(pnlAll, radioAll);
            WireCard(pnlAS, radioAS);
            WireCard(pnlNVR, radioNVR);
            WireCard(pnlAnalytics, radioAnalytics);

        }

        private void WireCard(Panel card, RadioButton radio)
        {
            card.Cursor = Cursors.Hand;
            EventHandler select = (s, e) => { radio.Checked = true; };
            card.Click += select;
            foreach (Control c in card.Controls)
            {
                if (c is Label)
                {
                    c.Click += select;
                    c.Cursor = Cursors.Hand;
                }
            }
        }

        // Let text and option controls show the gradient behind them. Solid bars keep their colour.
        private void MakeTextTransparent(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if ((c is Label || c is RadioButton || c is CheckBox) && c != label5 && c != lblAccent)
                {
                    c.BackColor = Color.Transparent;
                }
                MakeTextTransparent(c);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Base: diagonal slate gradient.
            using (var brush = new LinearGradientBrush(ClientRectangle, Color.FromArgb(248, 250, 253), Color.FromArgb(226, 234, 243), 45f))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }

            // Soft teal glow in the top-right corner.
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(ClientRectangle.Width - 380, -220, 620, 480);
                using (var glow = new PathGradientBrush(path))
                {
                    glow.CenterColor = Color.FromArgb(60, 59, 130, 246);
                    glow.SurroundColors = new[] { Color.FromArgb(0, 59, 130, 246) };
                    e.Graphics.FillRectangle(glow, ClientRectangle);
                }
            }
        }

        public MainForm()
        {
            InitializeComponent();
            MakeTextTransparent(this);
            SetupModernUi();

#if !DEBUG
            TopMost = true;
#endif

            Text = "VisionPro";

            var versionText = VersionText.GetLongFormat();
            if (!string.IsNullOrWhiteSpace(versionText))
            {
                Text += versionText;
            }

            Text += " Server Setup";


            ckbFailoverNVR1.Enabled = false;
            lblFailoverNVR1.ForeColor = Color.FromArgb(152, 162, 179);
            ckbFailoverNVR2.Enabled = false;
            lblFailoverNVR2.ForeColor = Color.FromArgb(152, 162, 179);
        }

        public MainForm(Arguments arguments) : this(arguments, new SetupActions())
        {
        }

        internal MainForm(Arguments arguments, ISetupActions setupActions) : this()
        {
            this.setupActions = setupActions;

            if (arguments == null)
            {
                return;
            }

            this.arguments = arguments;

            if (arguments.Origin == Arguments.ORIGIN_SETUP)
            {
                ExecutePreviousOption();
            }
            else if (arguments.Origin == Arguments.ORIGIN_SELF)
            {
                ExecuteUserSelection(arguments.Saved);
            }
            else
            {
                LogFile.Error($"Unknown origin. Arguments.Origin = '{arguments.Origin}'. Quiting.");
                Opacity = 0;
                timerShutdown.Start();
            }
        }

        private void btnNextTime_Click(object sender, EventArgs e)
        {
            //
            // Do nothing.
            //
            Close();
        }

        private void btnConfigure_Click(object sender, EventArgs e)
        {
            if (btnConfigure.Text == "Close")
            {
                Close();
                return;
            }

            if (Privileges.IsRunAsAdmin())
            {
                ExecuteUserSelection(GetUserSelectedSettings());
            }
            else
            {
                //
                // Elevate the process by re-launching it again as administrator.
                //
                var startInfo = new ProcessStartInfo();
                startInfo.UseShellExecute = true;
                startInfo.WorkingDirectory = Environment.CurrentDirectory;
                startInfo.FileName = Application.ExecutablePath;
                startInfo.Verb = "runas";

                var settings = GetUserSelectedSettings();
                startInfo.Arguments = $"origin=self option={settings.Option} rnvr={settings.SetRNVR}";

                try
                {
                    Process.Start(startInfo);
                }
                catch
                {
                    //
                    // The user refused the elevation.
                    // Do nothing and return directly...
                    //
                    return;
                }

                Close();
            }
        }

        private Saved GetUserSelectedSettings()
        {
            var saved = new Saved();

            if (radioAll.Checked)
            {
                saved.Option = Options.AllInOne;
                saved.SetRNVR = ckbFailoverNVR1.Checked;
            }
            else if (radioAS.Checked)
            {
                saved.Option = Options.AS;
            }
            else if (radioNVR.Checked)
            {
                saved.Option = Options.NVR;
                saved.SetRNVR = ckbFailoverNVR2.Checked;
            }
            else if (radioAnalytics.Checked)
            {
                saved.Option = Options.Analytics;
            }
            else
            {
                saved.Option = Options.Unknown;
            }

            return saved;
        }

        public void ExecutePreviousOption()
        {
            var saved = setupActions.ReadSavedFile();
            if (saved.Option != Options.Unknown)
            {
                ExecuteUserSelection(saved);
            }
        }

        private async void ExecuteUserSelection(Saved saved)
        {
            try
            {
                if (saved.Option == Options.Analytics)
                {
                    lblMessage.ForeColor = Color.FromArgb(180, 83, 9);
                    lblMessage.Text = "Analytics Server setup is a placeholder and is not available yet.";
                    return;
                }

                if (saved.Option == Options.Unknown)
                {
                    lblMessage.ForeColor = Color.FromArgb(180, 83, 9);
                    lblMessage.Text = "Please select something...";
                    return;
                }

                saving = true;
                lblMessage.ForeColor = Color.FromArgb(16, 24, 40);
                lblMessage.Text = "Please wait while the system is being configured...";
                panelOptions.Visible = false;
                btnConfigure.Visible = false;
                btnConfigure.Text = "Close";
                btnNextTime.Visible = false;
                picLoaderGif.Visible = true;
                Application.DoEvents();

                await Task.Run((Action)(() =>
                {
                    setupActions.ExecuteUserSelection(saved, true, false, false);
                }));

                Invoke(new MethodInvoker(() =>
                {
                    lblMessage.ForeColor = Color.FromArgb(16, 24, 40);
                    lblMessage.Text = "System configuration completed.";
                }));
            }
            catch (AggregateException ex)
            {
                ShowError($"Something went wrong.{Environment.NewLine}", ex);
            }
            catch (ApplicationException ex)
            {
                ShowError($"Something went wrong.{Environment.NewLine}{ex.Message}", ex);
            }
            catch (Exception ex)
            {
                ShowError($"Something went wrong.{Environment.NewLine}Please contact ABSln support.", ex);
                LogFile.Error(ex.ToString());
            }

            saving = false;
            this.optionExecuted = true;

            Invoke(new MethodInvoker(() =>
            {
                btnConfigure.Visible = true;
                picLoaderGif.Visible = false;
            }));
        }

        private void ShowError(string message, Exception ex)
        {
            Invoke(new MethodInvoker(() =>
            {
                lblMessage.ForeColor = Color.FromArgb(16, 24, 40);
                lblMessage.Text = message;
                panelError.Visible = true;
                panelOptions.Visible = false;
                btnNextTime.Visible = false;
                btnConfigure.Visible = true;
                btnConfigure.Text = "Close";
                picLoaderGif.Visible = false;

                if (ex != null)
                {
                    if (ex is AggregateException)
                    {
                        var sb = new StringBuilder();
                        var aggregateException = ex as AggregateException;
                        if (aggregateException.InnerExceptions.Count == 1)
                        {
                            sb.AppendLine(GetInnerMessages(aggregateException.InnerExceptions[0]));
                        }
                        else
                        {
                            var counter = 1;
                            foreach (var exception in aggregateException.InnerExceptions)
                            {
                                sb.Append(counter);
                                sb.Append(". ");
                                sb.AppendLine(GetInnerMessages(exception));
                                counter++;
                            }
                        }
                        txtError.Text = sb.ToString();
                    }
                    else
                    {
                        txtError.Text = GetInnerMessages(ex);
                    }
                }
            }));
        }

        private string GetInnerMessages(Exception ex)
        {
            var sb = new StringBuilder();
            sb.AppendLine(ex.Message);
            var innerException = ex.InnerException;
            while (innerException != null)
            {
                sb.AppendLine(innerException.Message);
                innerException = innerException.InnerException;
            }
            return sb.ToString();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (saving)
            {
                e.Cancel = true;
                return;
            }

            //
            // Closing without a choice must not configure anything. Windows also closes this
            // window when it restarts, so closing it doesn't mean that the user chose something.
            // The launcher runs again at the next log-on until an option is configured.
            //
            if (!optionExecuted)
            {
                LogFile.Info($"Closing without configuring anything. reason={e.CloseReason}.");
            }
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }

        private void timerShutdown_Tick(object sender, EventArgs e)
        {
            Close();
            timerShutdown.Stop();
        }

        private void UpdateCard(RadioButton radio)
        {
            var card = radio.Parent as Panel;
            if (card == null)
            {
                return;
            }
            card.BackColor = radio.Checked ? Color.FromArgb(219, 234, 254) : Color.FromArgb(255, 255, 255);
        }

        private void radio_CheckedChanged(object sender, EventArgs e)
        {
            ckbFailoverNVR1.Enabled = false;
            lblFailoverNVR1.ForeColor = Color.FromArgb(152, 162, 179);
            ckbFailoverNVR2.Enabled = false;
            lblFailoverNVR2.ForeColor = Color.FromArgb(152, 162, 179);

            var radio = sender as RadioButton;
            UpdateCard(radio);

            if (radio.Checked &&
                radio.Tag.ToString() == "ALL")
            {
                ckbFailoverNVR1.Enabled = true;
                lblFailoverNVR1.ForeColor = Color.FromArgb(16, 24, 40);
                ckbFailoverNVR2.Checked = false;
            }
            else if (radio.Checked &&
                     radio.Tag.ToString() == "NVR")
            {
                ckbFailoverNVR2.Enabled = true;
                lblFailoverNVR2.ForeColor = Color.FromArgb(16, 24, 40);
                ckbFailoverNVR1.Checked = false;
            }
        }

        private void lblFailoverNVR1_Click(object sender, EventArgs e)
        {
            if (ckbFailoverNVR1.Enabled)
            {
                ckbFailoverNVR1.Checked = !ckbFailoverNVR1.Checked;
            }
        }

        private void lblFailoverNVR2_Click(object sender, EventArgs e)
        {
            if (ckbFailoverNVR2.Enabled)
            {
                ckbFailoverNVR2.Checked = !ckbFailoverNVR2.Checked;
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
