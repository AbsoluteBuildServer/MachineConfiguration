namespace VisionPro.VMS.ServerSetup
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.btnConfigure = new System.Windows.Forms.Button();
            this.btnNextTime = new System.Windows.Forms.Button();
            this.pnlAll = new System.Windows.Forms.Panel();
            this.radioAll = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.ckbFailoverNVR1 = new System.Windows.Forms.CheckBox();
            this.lblFailoverNVR1 = new System.Windows.Forms.Label();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pnlAS = new System.Windows.Forms.Panel();
            this.radioAS = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlNVR = new System.Windows.Forms.Panel();
            this.radioNVR = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.ckbFailoverNVR2 = new System.Windows.Forms.CheckBox();
            this.lblFailoverNVR2 = new System.Windows.Forms.Label();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pnlAnalytics = new System.Windows.Forms.Panel();
            this.radioAnalytics = new System.Windows.Forms.RadioButton();
            this.lblAnalyticsDesc = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblAccent = new System.Windows.Forms.Label();
            this.panelOptions = new System.Windows.Forms.Panel();
            this.panelError = new System.Windows.Forms.Panel();
            this.txtError = new System.Windows.Forms.TextBox();
            this.timerShutdown = new System.Windows.Forms.Timer(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.picLoaderGif = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlAll.SuspendLayout();
            this.pnlAS.SuspendLayout();
            this.pnlNVR.SuspendLayout();
            this.pnlAnalytics.SuspendLayout();
            this.panelOptions.SuspendLayout();
            this.panelError.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoaderGif)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            //
            // btnConfigure
            //
            this.btnConfigure.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConfigure.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnConfigure.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfigure.FlatAppearance.BorderSize = 0;
            this.btnConfigure.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnConfigure.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnConfigure.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfigure.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfigure.ForeColor = System.Drawing.Color.White;
            this.btnConfigure.Location = new System.Drawing.Point(604, 608);
            this.btnConfigure.Name = "btnConfigure";
            this.btnConfigure.Size = new System.Drawing.Size(152, 40);
            this.btnConfigure.TabIndex = 0;
            this.btnConfigure.Text = "Configure now";
            this.btnConfigure.UseVisualStyleBackColor = false;
            this.btnConfigure.Click += new System.EventHandler(this.btnConfigure_Click);
            //
            // btnNextTime
            //
            this.btnNextTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNextTime.BackColor = System.Drawing.Color.FromArgb(238, 242, 246);
            this.btnNextTime.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNextTime.FlatAppearance.BorderSize = 0;
            this.btnNextTime.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(214, 222, 232);
            this.btnNextTime.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnNextTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextTime.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextTime.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
            this.btnNextTime.Location = new System.Drawing.Point(409, 608);
            this.btnNextTime.Name = "btnNextTime";
            this.btnNextTime.Size = new System.Drawing.Size(183, 40);
            this.btnNextTime.TabIndex = 1;
            this.btnNextTime.Text = "Close";
            this.btnNextTime.UseVisualStyleBackColor = false;
            this.btnNextTime.Click += new System.EventHandler(this.btnNextTime_Click);
            //
            // pnlAll
            //
            this.pnlAll.BackColor = System.Drawing.Color.White;
            this.pnlAll.Controls.Add(this.radioAll);
            this.pnlAll.Controls.Add(this.label2);
            this.pnlAll.Controls.Add(this.ckbFailoverNVR1);
            this.pnlAll.Controls.Add(this.lblFailoverNVR1);
            this.pnlAll.Controls.Add(this.pictureBox4);
            this.pnlAll.Location = new System.Drawing.Point(0, 0);
            this.pnlAll.Name = "pnlAll";
            this.pnlAll.Size = new System.Drawing.Size(732, 120);
            this.pnlAll.TabIndex = 2;
            //
            // radioAll
            //
            this.radioAll.AutoSize = false;
            this.radioAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioAll.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioAll.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
            this.radioAll.Location = new System.Drawing.Point(16, 16);
            this.radioAll.Name = "radioAll";
            this.radioAll.Size = new System.Drawing.Size(220, 28);
            this.radioAll.TabIndex = 2;
            this.radioAll.Tag = "ALL";
            this.radioAll.Text = "All-In-One";
            this.radioAll.UseVisualStyleBackColor = true;
            this.radioAll.CheckedChanged += new System.EventHandler(this.radio_CheckedChanged);
            //
            // label2
            //
            this.label2.AutoSize = false;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(71, 84, 103);
            this.label2.Location = new System.Drawing.Point(40, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(680, 40);
            this.label2.TabIndex = 6;
            this.label2.Text = "Choose this option if this is a single server system or runs the application, " +
    "recording and analytics servers for the system.";
            //
            // ckbFailoverNVR1
            //
            this.ckbFailoverNVR1.AutoSize = false;
            this.ckbFailoverNVR1.Location = new System.Drawing.Point(40, 96);
            this.ckbFailoverNVR1.Name = "ckbFailoverNVR1";
            this.ckbFailoverNVR1.Size = new System.Drawing.Size(16, 16);
            this.ckbFailoverNVR1.TabIndex = 8;
            this.ckbFailoverNVR1.UseVisualStyleBackColor = true;
            //
            // lblFailoverNVR1
            //
            this.lblFailoverNVR1.AutoSize = false;
            this.lblFailoverNVR1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblFailoverNVR1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFailoverNVR1.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
            this.lblFailoverNVR1.Location = new System.Drawing.Point(64, 96);
            this.lblFailoverNVR1.Name = "lblFailoverNVR1";
            this.lblFailoverNVR1.Size = new System.Drawing.Size(560, 24);
            this.lblFailoverNVR1.TabIndex = 15;
            this.lblFailoverNVR1.Text = "Check this box if the recording server should be set as a failover server.";
            this.lblFailoverNVR1.Click += new System.EventHandler(this.lblFailoverNVR1_Click);
            //
            // pictureBox4
            //
            this.pictureBox4.Image = global::VisionPro.VMS.ServerSetup.Properties.Resources.InfoIcon;
            this.pictureBox4.Location = new System.Drawing.Point(640, 96);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(18, 18);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 9;
            this.pictureBox4.TabStop = false;
            this.toolTip1.SetToolTip(this.pictureBox4, resources.GetString("pictureBox4.ToolTip"));
            //
            // pnlAS
            //
            this.pnlAS.BackColor = System.Drawing.Color.White;
            this.pnlAS.Controls.Add(this.radioAS);
            this.pnlAS.Controls.Add(this.label1);
            this.pnlAS.Location = new System.Drawing.Point(0, 128);
            this.pnlAS.Name = "pnlAS";
            this.pnlAS.Size = new System.Drawing.Size(732, 80);
            this.pnlAS.TabIndex = 3;
            //
            // radioAS
            //
            this.radioAS.AutoSize = false;
            this.radioAS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioAS.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioAS.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
            this.radioAS.Location = new System.Drawing.Point(16, 16);
            this.radioAS.Name = "radioAS";
            this.radioAS.Size = new System.Drawing.Size(220, 28);
            this.radioAS.TabIndex = 3;
            this.radioAS.Tag = "AS";
            this.radioAS.Text = "Application Server";
            this.radioAS.UseVisualStyleBackColor = true;
            this.radioAS.CheckedChanged += new System.EventHandler(this.radio_CheckedChanged);
            //
            // label1
            //
            this.label1.AutoSize = false;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(71, 84, 103);
            this.label1.Location = new System.Drawing.Point(40, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(680, 24);
            this.label1.TabIndex = 3;
            this.label1.Text = "Choose this option if this server is a dedicated application server.";
            //
            // pnlNVR
            //
            this.pnlNVR.BackColor = System.Drawing.Color.White;
            this.pnlNVR.Controls.Add(this.radioNVR);
            this.pnlNVR.Controls.Add(this.label3);
            this.pnlNVR.Controls.Add(this.ckbFailoverNVR2);
            this.pnlNVR.Controls.Add(this.lblFailoverNVR2);
            this.pnlNVR.Controls.Add(this.pictureBox5);
            this.pnlNVR.Location = new System.Drawing.Point(0, 216);
            this.pnlNVR.Name = "pnlNVR";
            this.pnlNVR.Size = new System.Drawing.Size(732, 120);
            this.pnlNVR.TabIndex = 4;
            //
            // radioNVR
            //
            this.radioNVR.AutoSize = false;
            this.radioNVR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioNVR.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioNVR.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
            this.radioNVR.Location = new System.Drawing.Point(16, 16);
            this.radioNVR.Name = "radioNVR";
            this.radioNVR.Size = new System.Drawing.Size(220, 28);
            this.radioNVR.TabIndex = 4;
            this.radioNVR.Tag = "NVR";
            this.radioNVR.Text = "Recording Server";
            this.radioNVR.UseVisualStyleBackColor = true;
            this.radioNVR.CheckedChanged += new System.EventHandler(this.radio_CheckedChanged);
            //
            // label3
            //
            this.label3.AutoSize = false;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(71, 84, 103);
            this.label3.Location = new System.Drawing.Point(40, 48);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(680, 24);
            this.label3.TabIndex = 7;
            this.label3.Text = "Choose this option if this server is a dedicated recording server.";
            //
            // ckbFailoverNVR2
            //
            this.ckbFailoverNVR2.AutoSize = false;
            this.ckbFailoverNVR2.Location = new System.Drawing.Point(40, 96);
            this.ckbFailoverNVR2.Name = "ckbFailoverNVR2";
            this.ckbFailoverNVR2.Size = new System.Drawing.Size(16, 16);
            this.ckbFailoverNVR2.TabIndex = 17;
            this.ckbFailoverNVR2.UseVisualStyleBackColor = true;
            //
            // lblFailoverNVR2
            //
            this.lblFailoverNVR2.AutoSize = false;
            this.lblFailoverNVR2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblFailoverNVR2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFailoverNVR2.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
            this.lblFailoverNVR2.Location = new System.Drawing.Point(64, 96);
            this.lblFailoverNVR2.Name = "lblFailoverNVR2";
            this.lblFailoverNVR2.Size = new System.Drawing.Size(560, 24);
            this.lblFailoverNVR2.TabIndex = 19;
            this.lblFailoverNVR2.Text = "Check this box if the recording server should be set as a failover server.";
            this.lblFailoverNVR2.Click += new System.EventHandler(this.lblFailoverNVR2_Click);
            //
            // pictureBox5
            //
            this.pictureBox5.Image = global::VisionPro.VMS.ServerSetup.Properties.Resources.InfoIcon;
            this.pictureBox5.Location = new System.Drawing.Point(640, 96);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(18, 18);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 18;
            this.pictureBox5.TabStop = false;
            this.toolTip1.SetToolTip(this.pictureBox5, resources.GetString("pictureBox5.ToolTip"));
            //
            // pnlAnalytics
            //
            this.pnlAnalytics.BackColor = System.Drawing.Color.White;
            this.pnlAnalytics.Controls.Add(this.radioAnalytics);
            this.pnlAnalytics.Controls.Add(this.lblAnalyticsDesc);
            this.pnlAnalytics.Location = new System.Drawing.Point(0, 344);
            this.pnlAnalytics.Name = "pnlAnalytics";
            this.pnlAnalytics.Size = new System.Drawing.Size(732, 80);
            this.pnlAnalytics.TabIndex = 5;
            //
            // radioAnalytics
            //
            this.radioAnalytics.AutoSize = false;
            this.radioAnalytics.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioAnalytics.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioAnalytics.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
            this.radioAnalytics.Location = new System.Drawing.Point(16, 16);
            this.radioAnalytics.Name = "radioAnalytics";
            this.radioAnalytics.Size = new System.Drawing.Size(180, 28);
            this.radioAnalytics.TabIndex = 5;
            this.radioAnalytics.Tag = "ANALYTICS";
            this.radioAnalytics.Text = "Analytics Server";
            this.radioAnalytics.UseVisualStyleBackColor = true;
            this.radioAnalytics.CheckedChanged += new System.EventHandler(this.radio_CheckedChanged);
            //
            // lblAnalyticsDesc
            //
            this.lblAnalyticsDesc.AutoSize = false;
            this.lblAnalyticsDesc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnalyticsDesc.ForeColor = System.Drawing.Color.FromArgb(71, 84, 103);
            this.lblAnalyticsDesc.Location = new System.Drawing.Point(40, 48);
            this.lblAnalyticsDesc.Name = "lblAnalyticsDesc";
            this.lblAnalyticsDesc.Size = new System.Drawing.Size(680, 24);
            this.lblAnalyticsDesc.TabIndex = 20;
            this.lblAnalyticsDesc.Text = "Choose this option if this server is a dedicated analytics server.";
            //
            // lblMessage
            //
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
            this.lblMessage.Location = new System.Drawing.Point(24, 112);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(732, 44);
            this.lblMessage.TabIndex = 11;
            this.lblMessage.Text = "This tool configures the functionality of this server.\r\nChoose from the options below:";
            //
            // label5
            //
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.BackColor = System.Drawing.Color.FromArgb(208, 215, 226);
            this.label5.Location = new System.Drawing.Point(0, 96);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(780, 1);
            this.label5.TabIndex = 12;
            //
            // lblAccent
            //
            this.lblAccent.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblAccent.Location = new System.Drawing.Point(24, 94);
            this.lblAccent.Name = "lblAccent";
            this.lblAccent.Size = new System.Drawing.Size(56, 3);
            this.lblAccent.TabIndex = 22;
            //
            // panelOptions
            //
            this.panelOptions.Controls.Add(this.pnlAnalytics);
            this.panelOptions.Controls.Add(this.pnlNVR);
            this.panelOptions.Controls.Add(this.pnlAS);
            this.panelOptions.Controls.Add(this.pnlAll);
            this.panelOptions.Location = new System.Drawing.Point(24, 168);
            this.panelOptions.Name = "panelOptions";
            this.panelOptions.Size = new System.Drawing.Size(732, 424);
            this.panelOptions.TabIndex = 13;
            //
            // panelError
            //
            this.panelError.Controls.Add(this.txtError);
            this.panelError.Location = new System.Drawing.Point(24, 168);
            this.panelError.Name = "panelError";
            this.panelError.Size = new System.Drawing.Size(732, 424);
            this.panelError.TabIndex = 15;
            this.panelError.Visible = false;
            //
            // txtError
            //
            this.txtError.BackColor = System.Drawing.Color.White;
            this.txtError.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtError.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
            this.txtError.Location = new System.Drawing.Point(0, 0);
            this.txtError.Multiline = true;
            this.txtError.Name = "txtError";
            this.txtError.ReadOnly = true;
            this.txtError.Size = new System.Drawing.Size(732, 424);
            this.txtError.TabIndex = 15;
            //
            // timerShutdown
            //
            this.timerShutdown.Interval = 1;
            this.timerShutdown.Tick += new System.EventHandler(this.timerShutdown_Tick);
            //
            // toolTip1
            //
            this.toolTip1.AutoPopDelay = 30000;
            this.toolTip1.InitialDelay = 100;
            this.toolTip1.ReshowDelay = 100;
            //
            // picLoaderGif
            //
            this.picLoaderGif.BackColor = System.Drawing.Color.Transparent;
            this.picLoaderGif.Image = global::VisionPro.VMS.ServerSetup.Properties.Resources.loader;
            this.picLoaderGif.Location = new System.Drawing.Point(355, 344);
            this.picLoaderGif.Name = "picLoaderGif";
            this.picLoaderGif.Size = new System.Drawing.Size(70, 70);
            this.picLoaderGif.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLoaderGif.TabIndex = 16;
            this.picLoaderGif.TabStop = false;
            this.picLoaderGif.Visible = false;
            //
            // pictureBox1
            //
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.pictureBox1.Image = global::VisionPro.VMS.ServerSetup.Properties.Resources.ABSLogo;
            this.pictureBox1.Location = new System.Drawing.Point(24, 16);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(136, 68);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
            this.lblTitle.Location = new System.Drawing.Point(184, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 41);
            this.lblTitle.TabIndex = 20;
            this.lblTitle.Text = "VisionPro";
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(71, 84, 103);
            this.lblSubtitle.Location = new System.Drawing.Point(184, 56);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(230, 19);
            this.lblSubtitle.TabIndex = 21;
            this.lblSubtitle.Text = "Server configuration";
            //
            // MainForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(780, 688);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.picLoaderGif);
            this.Controls.Add(this.panelOptions);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblAccent);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnNextTime);
            this.Controls.Add(this.btnConfigure);
            this.Controls.Add(this.panelError);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = global::VisionPro.VMS.ServerSetup.Properties.Resources.CameraIcon;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VisionPro Server Setup";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.pnlAll.ResumeLayout(false);
            this.pnlAS.ResumeLayout(false);
            this.pnlNVR.ResumeLayout(false);
            this.pnlAnalytics.ResumeLayout(false);
            this.panelOptions.ResumeLayout(false);
            this.panelError.ResumeLayout(false);
            this.panelError.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoaderGif)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConfigure;
        private System.Windows.Forms.Button btnNextTime;
        private System.Windows.Forms.Panel pnlAll;
        private System.Windows.Forms.RadioButton radioAll;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox ckbFailoverNVR1;
        private System.Windows.Forms.Label lblFailoverNVR1;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Panel pnlAS;
        private System.Windows.Forms.RadioButton radioAS;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlNVR;
        private System.Windows.Forms.RadioButton radioNVR;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox ckbFailoverNVR2;
        private System.Windows.Forms.Label lblFailoverNVR2;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Panel pnlAnalytics;
        private System.Windows.Forms.RadioButton radioAnalytics;
        private System.Windows.Forms.Label lblAnalyticsDesc;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblAccent;
        private System.Windows.Forms.Panel panelOptions;
        private System.Windows.Forms.Panel panelError;
        private System.Windows.Forms.TextBox txtError;
        private System.Windows.Forms.Timer timerShutdown;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.PictureBox picLoaderGif;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
    }
}
