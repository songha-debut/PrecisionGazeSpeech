namespace PrecisionGazeMouse
{
    partial class PrecisionGazeMouseForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrecisionGazeMouseForm));
            this.PositionLabel = new System.Windows.Forms.Label();
            this.QuitButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.HeadRotationLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.StatusLabel = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.ClickOnKey = new System.Windows.Forms.Label();
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.PauseOnKey = new System.Windows.Forms.Label();
            this.ConfirmationPanel = new System.Windows.Forms.Panel();
            this.ConfirmationCancelButton = new System.Windows.Forms.Button();
            this.DontShowCheckbox = new System.Windows.Forms.CheckBox();
            this.MessageBox1 = new System.Windows.Forms.TextBox();
            this.OkButton = new System.Windows.Forms.Button();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.label6 = new System.Windows.Forms.Label();
            this.PauseOnKeyInput = new System.Windows.Forms.TextBox();
            this.ClickOnKeyInput = new System.Windows.Forms.TextBox();
            this.PrecisionSensitivityInput = new System.Windows.Forms.TrackBar();
            this.MovementOnKeyPressInput = new System.Windows.Forms.TextBox();
            this.OnKeyPressButton = new System.Windows.Forms.RadioButton();
            this.ContinuousButton = new System.Windows.Forms.RadioButton();
            this.gazeTracker = new System.Windows.Forms.CheckBox();
            this.warpBar = new System.Windows.Forms.CheckBox();
            this.ModeBox = new System.Windows.Forms.ComboBox();
            this.WarpSensitivityInput = new System.Windows.Forms.TrackBar();
            this.ConfirmationPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PrecisionSensitivityInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.WarpSensitivityInput)).BeginInit();
            this.SuspendLayout();
            // 
            // PositionLabel
            // 
            this.PositionLabel.AutoSize = true;
            this.PositionLabel.Location = new System.Drawing.Point(153, 298);
            this.PositionLabel.Name = "PositionLabel";
            this.PositionLabel.Size = new System.Drawing.Size(55, 15);
            this.PositionLabel.TabIndex = 8;
            this.PositionLabel.Text = "(0, 0)";
            // 
            // QuitButton
            // 
            this.QuitButton.Location = new System.Drawing.Point(157, 392);
            this.QuitButton.Name = "QuitButton";
            this.QuitButton.Size = new System.Drawing.Size(75, 22);
            this.QuitButton.TabIndex = 10;
            this.QuitButton.Text = "Quit";
            this.QuitButton.UseVisualStyleBackColor = true;
            this.QuitButton.Click += new System.EventHandler(this.QuitButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(48, 298);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 15);
            this.label1.TabIndex = 10;
            this.label1.Text = "Gaze Position";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(45, 325);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 15);
            this.label2.TabIndex = 11;
            this.label2.Text = "Head Rotation";
            // 
            // HeadRotationLabel
            // 
            this.HeadRotationLabel.AutoSize = true;
            this.HeadRotationLabel.Location = new System.Drawing.Point(153, 325);
            this.HeadRotationLabel.Name = "HeadRotationLabel";
            this.HeadRotationLabel.Size = new System.Drawing.Size(55, 15);
            this.HeadRotationLabel.TabIndex = 12;
            this.HeadRotationLabel.Text = "(0, 0)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(95, 358);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 15);
            this.label3.TabIndex = 13;
            this.label3.Text = "Status";
            // 
            // StatusLabel
            // 
            this.StatusLabel.AutoSize = true;
            this.StatusLabel.Location = new System.Drawing.Point(153, 358);
            this.StatusLabel.Name = "StatusLabel";
            this.StatusLabel.Size = new System.Drawing.Size(71, 15);
            this.StatusLabel.TabIndex = 14;
            this.StatusLabel.Text = "Starting";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(23, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 15);
            this.label5.TabIndex = 17;
            this.label5.Text = "Tracker Mode";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(45, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 15);
            this.label4.TabIndex = 22;
            this.label4.Text = "Movement";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 197);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(175, 15);
            this.label7.TabIndex = 27;
            this.label7.Text = "Precision Sensitivity";
            // 
            // ClickOnKey
            // 
            this.ClickOnKey.AutoSize = true;
            this.ClickOnKey.Location = new System.Drawing.Point(33, 119);
            this.ClickOnKey.Name = "ClickOnKey";
            this.ClickOnKey.Size = new System.Drawing.Size(103, 15);
            this.ClickOnKey.TabIndex = 28;
            this.ClickOnKey.Text = "Click On Key";
            // 
            // notifyIcon
            // 
            this.notifyIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon.Icon")));
            this.notifyIcon.Text = "Precision Gaze Mouse";
            this.notifyIcon.Click += new System.EventHandler(this.notifyIcon_Click);
            // 
            // PauseOnKey
            // 
            this.PauseOnKey.AutoSize = true;
            this.PauseOnKey.Location = new System.Drawing.Point(25, 153);
            this.PauseOnKey.Name = "PauseOnKey";
            this.PauseOnKey.Size = new System.Drawing.Size(103, 15);
            this.PauseOnKey.TabIndex = 30;
            this.PauseOnKey.Text = "Pause On Key";
            // 
            // ConfirmationPanel
            // 
            this.ConfirmationPanel.Controls.Add(this.ConfirmationCancelButton);
            this.ConfirmationPanel.Controls.Add(this.DontShowCheckbox);
            this.ConfirmationPanel.Controls.Add(this.MessageBox1);
            this.ConfirmationPanel.Controls.Add(this.OkButton);
            this.ConfirmationPanel.Location = new System.Drawing.Point(0, 0);
            this.ConfirmationPanel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.ConfirmationPanel.Name = "ConfirmationPanel";
            this.ConfirmationPanel.Size = new System.Drawing.Size(415, 433);
            this.ConfirmationPanel.TabIndex = 31;
            this.ConfirmationPanel.Visible = false;
            // 
            // ConfirmationCancelButton
            // 
            this.ConfirmationCancelButton.Location = new System.Drawing.Point(207, 193);
            this.ConfirmationCancelButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.ConfirmationCancelButton.Name = "ConfirmationCancelButton";
            this.ConfirmationCancelButton.Size = new System.Drawing.Size(100, 27);
            this.ConfirmationCancelButton.TabIndex = 3;
            this.ConfirmationCancelButton.Text = "Cancel";
            this.ConfirmationCancelButton.UseVisualStyleBackColor = true;
            this.ConfirmationCancelButton.Click += new System.EventHandler(this.CancelButton_Click);
            // 
            // DontShowCheckbox
            // 
            this.DontShowCheckbox.AutoSize = true;
            this.DontShowCheckbox.Location = new System.Drawing.Point(132, 243);
            this.DontShowCheckbox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.DontShowCheckbox.Name = "DontShowCheckbox";
            this.DontShowCheckbox.Size = new System.Drawing.Size(157, 19);
            this.DontShowCheckbox.TabIndex = 2;
            this.DontShowCheckbox.Text = "Don\'t show again";
            this.DontShowCheckbox.UseVisualStyleBackColor = true;
            this.DontShowCheckbox.CheckedChanged += new System.EventHandler(this.DontShowCheckbox_CheckedChanged);
            // 
            // MessageBox1
            // 
            this.MessageBox1.BackColor = System.Drawing.SystemColors.Control;
            this.MessageBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.MessageBox1.Location = new System.Drawing.Point(23, 132);
            this.MessageBox1.Margin = new System.Windows.Forms.Padding(27, 87, 27, 23);
            this.MessageBox1.Multiline = true;
            this.MessageBox1.Name = "MessageBox1";
            this.MessageBox1.Size = new System.Drawing.Size(368, 47);
            this.MessageBox1.TabIndex = 0;
            this.MessageBox1.TabStop = false;
            this.MessageBox1.Text = "Message";
            this.MessageBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // OkButton
            // 
            this.OkButton.Location = new System.Drawing.Point(99, 193);
            this.OkButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.OkButton.Name = "OkButton";
            this.OkButton.Size = new System.Drawing.Size(100, 27);
            this.OkButton.TabIndex = 1;
            this.OkButton.Text = "OK";
            this.OkButton.UseVisualStyleBackColor = true;
            this.OkButton.Click += new System.EventHandler(this.OkButton_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(33, 248);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(135, 15);
            this.label6.TabIndex = 33;
            this.label6.Text = "Warp Sensitivity";
            // 
            // PauseOnKeyInput
            // 
            this.PauseOnKeyInput.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::PrecisionGazeMouse.Properties.Settings.Default, "PauseOnKey", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.PauseOnKeyInput.Location = new System.Drawing.Point(129, 151);
            this.PauseOnKeyInput.Name = "PauseOnKeyInput";
            this.PauseOnKeyInput.Size = new System.Drawing.Size(101, 25);
            this.PauseOnKeyInput.TabIndex = 6;
            this.PauseOnKeyInput.Text = global::PrecisionGazeMouse.Properties.Settings.Default.PauseOnKey;
            this.PauseOnKeyInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PauseOnKeyInput_KeyDown);
            // 
            // ClickOnKeyInput
            // 
            this.ClickOnKeyInput.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::PrecisionGazeMouse.Properties.Settings.Default, "ClickOnKey", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ClickOnKeyInput.Location = new System.Drawing.Point(132, 117);
            this.ClickOnKeyInput.Name = "ClickOnKeyInput";
            this.ClickOnKeyInput.Size = new System.Drawing.Size(100, 25);
            this.ClickOnKeyInput.TabIndex = 5;
            this.ClickOnKeyInput.Text = global::PrecisionGazeMouse.Properties.Settings.Default.ClickOnKey;
            this.ClickOnKeyInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OnClickKeyPressInput_KeyDown);
            // 
            // PrecisionSensitivityInput
            // 
            this.PrecisionSensitivityInput.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::PrecisionGazeMouse.Properties.Settings.Default, "PrecisionSensitivity", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.PrecisionSensitivityInput.Location = new System.Drawing.Point(153, 192);
            this.PrecisionSensitivityInput.Maximum = 20;
            this.PrecisionSensitivityInput.Name = "PrecisionSensitivityInput";
            this.PrecisionSensitivityInput.Size = new System.Drawing.Size(241, 56);
            this.PrecisionSensitivityInput.TabIndex = 7;
            this.PrecisionSensitivityInput.Value = global::PrecisionGazeMouse.Properties.Settings.Default.PrecisionSensitivity;
            this.PrecisionSensitivityInput.Scroll += new System.EventHandler(this.PrecisionSensitivityInput_Scroll);
            // 
            // MovementOnKeyPressInput
            // 
            this.MovementOnKeyPressInput.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::PrecisionGazeMouse.Properties.Settings.Default, "MovementKey", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.MovementOnKeyPressInput.Location = new System.Drawing.Point(256, 78);
            this.MovementOnKeyPressInput.Name = "MovementOnKeyPressInput";
            this.MovementOnKeyPressInput.Size = new System.Drawing.Size(100, 25);
            this.MovementOnKeyPressInput.TabIndex = 4;
            this.MovementOnKeyPressInput.Text = global::PrecisionGazeMouse.Properties.Settings.Default.MovementKey;
            this.MovementOnKeyPressInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MovementOnKeyPressButton_Click);
            // 
            // OnKeyPressButton
            // 
            this.OnKeyPressButton.AutoSize = true;
            this.OnKeyPressButton.Checked = global::PrecisionGazeMouse.Properties.Settings.Default.OnKeyPressMovement;
            this.OnKeyPressButton.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::PrecisionGazeMouse.Properties.Settings.Default, "OnKeyPressMovement", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.OnKeyPressButton.Location = new System.Drawing.Point(132, 78);
            this.OnKeyPressButton.Name = "OnKeyPressButton";
            this.OnKeyPressButton.Size = new System.Drawing.Size(124, 19);
            this.OnKeyPressButton.TabIndex = 3;
            this.OnKeyPressButton.TabStop = true;
            this.OnKeyPressButton.Text = "On Key Press";
            this.OnKeyPressButton.UseVisualStyleBackColor = true;
            this.OnKeyPressButton.Click += new System.EventHandler(this.OnKeyPressButton_Click);
            // 
            // ContinuousButton
            // 
            this.ContinuousButton.AutoSize = true;
            this.ContinuousButton.Checked = global::PrecisionGazeMouse.Properties.Settings.Default.ContinuousMovement;
            this.ContinuousButton.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::PrecisionGazeMouse.Properties.Settings.Default, "ContinuousMovement", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ContinuousButton.Location = new System.Drawing.Point(132, 53);
            this.ContinuousButton.Name = "ContinuousButton";
            this.ContinuousButton.Size = new System.Drawing.Size(108, 19);
            this.ContinuousButton.TabIndex = 2;
            this.ContinuousButton.Text = "Continuous";
            this.ContinuousButton.UseVisualStyleBackColor = true;
            this.ContinuousButton.Click += new System.EventHandler(this.ContinuousButton_Click);
            // 
            // gazeTracker
            // 
            this.gazeTracker.AutoSize = true;
            this.gazeTracker.Checked = global::PrecisionGazeMouse.Properties.Settings.Default.ShowGazeTracker;
            this.gazeTracker.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::PrecisionGazeMouse.Properties.Settings.Default, "ShowGazeTracker", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.gazeTracker.Location = new System.Drawing.Point(227, 324);
            this.gazeTracker.Name = "gazeTracker";
            this.gazeTracker.Size = new System.Drawing.Size(165, 19);
            this.gazeTracker.TabIndex = 9;
            this.gazeTracker.Text = "Show Gaze Tracker";
            this.gazeTracker.UseVisualStyleBackColor = true;
            this.gazeTracker.CheckedChanged += new System.EventHandler(this.gazeTracker_CheckedChanged);
            // 
            // warpBar
            // 
            this.warpBar.AutoSize = true;
            this.warpBar.Checked = global::PrecisionGazeMouse.Properties.Settings.Default.ShowWarpBar;
            this.warpBar.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::PrecisionGazeMouse.Properties.Settings.Default, "ShowWarpBar", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.warpBar.Location = new System.Drawing.Point(227, 299);
            this.warpBar.Name = "warpBar";
            this.warpBar.Size = new System.Drawing.Size(133, 19);
            this.warpBar.TabIndex = 8;
            this.warpBar.Text = "Show Warp Bar";
            this.warpBar.UseVisualStyleBackColor = true;
            this.warpBar.CheckedChanged += new System.EventHandler(this.warpBar_CheckedChanged);
            // 
            // ModeBox
            // 
            this.ModeBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::PrecisionGazeMouse.Properties.Settings.Default, "TrackerMode", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ModeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ModeBox.FormattingEnabled = true;
            this.ModeBox.Items.AddRange(new object[] {
            "EyeX and eViacam",
            "EyeX and TrackIR",
            "EyeX and SmartNav",
            "EyeX Only",
            "TrackIR Only",
            "eViacam Only"});
            this.ModeBox.Location = new System.Drawing.Point(132, 16);
            this.ModeBox.Name = "ModeBox";
            this.ModeBox.Size = new System.Drawing.Size(261, 23);
            this.ModeBox.TabIndex = 1;
            this.ModeBox.Text = global::PrecisionGazeMouse.Properties.Settings.Default.TrackerMode;
            this.ModeBox.SelectedIndexChanged += new System.EventHandler(this.ModeBox_SelectedIndexChanged);
            // 
            // WarpSensitivityInput
            // 
            this.WarpSensitivityInput.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::PrecisionGazeMouse.Properties.Settings.Default, "WarpSensitivity", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.WarpSensitivityInput.LargeChange = 25;
            this.WarpSensitivityInput.Location = new System.Drawing.Point(153, 243);
            this.WarpSensitivityInput.Maximum = 500;
            this.WarpSensitivityInput.Minimum = 1;
            this.WarpSensitivityInput.Name = "WarpSensitivityInput";
            this.WarpSensitivityInput.Size = new System.Drawing.Size(241, 56);
            this.WarpSensitivityInput.SmallChange = 5;
            this.WarpSensitivityInput.TabIndex = 34;
            this.WarpSensitivityInput.TickFrequency = 25;
            this.WarpSensitivityInput.Value = global::PrecisionGazeMouse.Properties.Settings.Default.WarpSensitivity;
            this.WarpSensitivityInput.Scroll += new System.EventHandler(this.WarpSensitivityInput_Scroll);
            // 
            // PrecisionGazeMouseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(416, 435);
            this.Controls.Add(this.ConfirmationPanel);
            this.Controls.Add(this.PauseOnKeyInput);
            this.Controls.Add(this.PauseOnKey);
            this.Controls.Add(this.ClickOnKeyInput);
            this.Controls.Add(this.ClickOnKey);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.PrecisionSensitivityInput);
            this.Controls.Add(this.MovementOnKeyPressInput);
            this.Controls.Add(this.OnKeyPressButton);
            this.Controls.Add(this.ContinuousButton);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.gazeTracker);
            this.Controls.Add(this.warpBar);
            this.Controls.Add(this.ModeBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.StatusLabel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.HeadRotationLabel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.QuitButton);
            this.Controls.Add(this.PositionLabel);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.WarpSensitivityInput);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "PrecisionGazeMouseForm";
            this.Text = "Precision Gaze Mouse v1.17";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PrecisionGazeMouseForm_FormClosing);
            this.Resize += new System.EventHandler(this.PrecisionGazeMouseForm_Resize);
            this.ConfirmationPanel.ResumeLayout(false);
            this.ConfirmationPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PrecisionSensitivityInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.WarpSensitivityInput)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public System.Windows.Forms.Label PositionLabel;
        private System.Windows.Forms.Button QuitButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label HeadRotationLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label StatusLabel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox ModeBox;
        private System.Windows.Forms.CheckBox warpBar;
        private System.Windows.Forms.CheckBox gazeTracker;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton ContinuousButton;
        private System.Windows.Forms.RadioButton OnKeyPressButton;
        private System.Windows.Forms.TextBox MovementOnKeyPressInput;
        private System.Windows.Forms.TrackBar PrecisionSensitivityInput;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label ClickOnKey;
        private System.Windows.Forms.TextBox ClickOnKeyInput;
        private System.Windows.Forms.NotifyIcon notifyIcon;
        private System.Windows.Forms.TextBox PauseOnKeyInput;
        private System.Windows.Forms.Label PauseOnKey;
        private System.Windows.Forms.Panel ConfirmationPanel;
        private System.Windows.Forms.TextBox MessageBox1;
        private System.Windows.Forms.Button OkButton;
        private System.Windows.Forms.CheckBox DontShowCheckbox;
        private System.Windows.Forms.Button ConfirmationCancelButton;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TrackBar WarpSensitivityInput;
    }
}

