namespace extension
{
    partial class formAdvanced2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formAdvanced2));
            this.buttonOk = new System.Windows.Forms.Button();
            this.pm = new System.Windows.Forms.Panel();
            this.cbmSave = new System.Windows.Forms.CheckBox();
            this.pi = new System.Windows.Forms.Panel();
            this.cbiTry = new System.Windows.Forms.CheckBox();
            this.pi2 = new System.Windows.Forms.Panel();
            this.pi4 = new System.Windows.Forms.Panel();
            this.cbic = new System.Windows.Forms.CheckBox();
            this.cbicAddressing = new System.Windows.Forms.CheckBox();
            this.liAddressingNumber = new System.Windows.Forms.Label();
            this.niAddressingNumber = new System.Windows.Forms.NumericUpDown();
            this.pi3 = new System.Windows.Forms.Panel();
            this.lifAddressing = new System.Windows.Forms.Label();
            this.cbifAddressing = new System.Windows.Forms.ComboBox();
            this.cbifaSharedRelative2 = new System.Windows.Forms.CheckBox();
            this.cbipSharedDependant = new System.Windows.Forms.CheckBox();
            this.pm.SuspendLayout();
            this.pi.SuspendLayout();
            this.pi2.SuspendLayout();
            this.pi4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.niAddressingNumber)).BeginInit();
            this.pi3.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonOk
            // 
            this.buttonOk.Font = new System.Drawing.Font("Consolas", 9.26F);
            this.buttonOk.Location = new System.Drawing.Point(5, 481);
            this.buttonOk.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new System.Drawing.Size(146, 45);
            this.buttonOk.TabIndex = 0;
            this.buttonOk.Text = "ok";
            this.buttonOk.UseVisualStyleBackColor = true;
            this.buttonOk.Click += new System.EventHandler(this.buttonOkClick);
            // 
            // pm
            // 
            this.pm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pm.Controls.Add(this.cbmSave);
            this.pm.Location = new System.Drawing.Point(3, 3);
            this.pm.Name = "pm";
            this.pm.Size = new System.Drawing.Size(857, 45);
            this.pm.TabIndex = 23;
            // 
            // cbmSave
            // 
            this.cbmSave.AutoSize = true;
            this.cbmSave.Checked = true;
            this.cbmSave.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbmSave.Location = new System.Drawing.Point(7, 13);
            this.cbmSave.Name = "cbmSave";
            this.cbmSave.Size = new System.Drawing.Size(215, 18);
            this.cbmSave.TabIndex = 21;
            this.cbmSave.Text = "auto save files to be moved";
            this.cbmSave.UseVisualStyleBackColor = true;
            // 
            // pi
            // 
            this.pi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pi.Controls.Add(this.cbiTry);
            this.pi.Controls.Add(this.pi2);
            this.pi.Location = new System.Drawing.Point(3, 126);
            this.pi.Name = "pi";
            this.pi.Size = new System.Drawing.Size(857, 282);
            this.pi.TabIndex = 22;
            // 
            // cbiTry
            // 
            this.cbiTry.AutoSize = true;
            this.cbiTry.Checked = true;
            this.cbiTry.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbiTry.Location = new System.Drawing.Point(7, 12);
            this.cbiTry.Name = "cbiTry";
            this.cbiTry.Size = new System.Drawing.Size(593, 18);
            this.cbiTry.TabIndex = 21;
            this.cbiTry.Text = "try to update #include directives   (to reflect file positions after being moved)" +
    "";
            this.cbiTry.UseVisualStyleBackColor = true;
            this.cbiTry.CheckedChanged += new System.EventHandler(this.cbiTryCheckedChanged);
            // 
            // pi2
            // 
            this.pi2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pi2.Controls.Add(this.pi4);
            this.pi2.Controls.Add(this.pi3);
            this.pi2.Controls.Add(this.cbipSharedDependant);
            this.pi2.Enabled = false;
            this.pi2.Location = new System.Drawing.Point(3, 46);
            this.pi2.Name = "pi2";
            this.pi2.Size = new System.Drawing.Size(849, 226);
            this.pi2.TabIndex = 20;
            // 
            // pi4
            // 
            this.pi4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pi4.Controls.Add(this.cbic);
            this.pi4.Controls.Add(this.cbicAddressing);
            this.pi4.Controls.Add(this.liAddressingNumber);
            this.pi4.Controls.Add(this.niAddressingNumber);
            this.pi4.Location = new System.Drawing.Point(8, 127);
            this.pi4.Name = "pi4";
            this.pi4.Size = new System.Drawing.Size(320, 86);
            this.pi4.TabIndex = 25;
            // 
            // cbic
            // 
            this.cbic.AutoSize = true;
            this.cbic.Checked = true;
            this.cbic.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbic.Location = new System.Drawing.Point(11, 7);
            this.cbic.Name = "cbic";
            this.cbic.Size = new System.Drawing.Size(201, 18);
            this.cbic.TabIndex = 23;
            this.cbic.Text = "comment previous includes";
            this.cbic.UseVisualStyleBackColor = true;
            // 
            // cbicAddressing
            // 
            this.cbicAddressing.AutoSize = true;
            this.cbicAddressing.Checked = true;
            this.cbicAddressing.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbicAddressing.Location = new System.Drawing.Point(12, 55);
            this.cbicAddressing.Name = "cbicAddressing";
            this.cbicAddressing.Size = new System.Drawing.Size(243, 18);
            this.cbicAddressing.TabIndex = 24;
            this.cbicAddressing.Text = "comment include addressing type";
            this.cbicAddressing.UseVisualStyleBackColor = true;
            // 
            // liAddressingNumber
            // 
            this.liAddressingNumber.AutoSize = true;
            this.liAddressingNumber.Location = new System.Drawing.Point(10, 32);
            this.liAddressingNumber.Name = "liAddressingNumber";
            this.liAddressingNumber.Size = new System.Drawing.Size(238, 14);
            this.liAddressingNumber.TabIndex = 26;
            this.liAddressingNumber.Text = "previous includes count to keep";
            // 
            // niAddressingNumber
            // 
            this.niAddressingNumber.Location = new System.Drawing.Point(265, 30);
            this.niAddressingNumber.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.niAddressingNumber.Name = "niAddressingNumber";
            this.niAddressingNumber.Size = new System.Drawing.Size(41, 21);
            this.niAddressingNumber.TabIndex = 25;
            // 
            // pi3
            // 
            this.pi3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pi3.Controls.Add(this.lifAddressing);
            this.pi3.Controls.Add(this.cbifAddressing);
            this.pi3.Controls.Add(this.cbifaSharedRelative2);
            this.pi3.Location = new System.Drawing.Point(8, 44);
            this.pi3.Name = "pi3";
            this.pi3.Size = new System.Drawing.Size(650, 68);
            this.pi3.TabIndex = 24;
            // 
            // lifAddressing
            // 
            this.lifAddressing.AutoSize = true;
            this.lifAddressing.Location = new System.Drawing.Point(7, 11);
            this.lifAddressing.Name = "lifAddressing";
            this.lifAddressing.Size = new System.Drawing.Size(210, 14);
            this.lifAddressing.TabIndex = 19;
            this.lifAddressing.Text = "force include addressing type";
            // 
            // cbifAddressing
            // 
            this.cbifAddressing.AllowDrop = true;
            this.cbifAddressing.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbifAddressing.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbifAddressing.FormattingEnabled = true;
            this.cbifAddressing.Items.AddRange(new object[] {
            "same as before",
            "relative     (to current file)",
            "relative     (to additionalIncludeDirectories)",
            "absolute"});
            this.cbifAddressing.Location = new System.Drawing.Point(269, 8);
            this.cbifAddressing.Name = "cbifAddressing";
            this.cbifAddressing.Size = new System.Drawing.Size(370, 21);
            this.cbifAddressing.TabIndex = 18;
            // 
            // cbifaSharedRelative2
            // 
            this.cbifaSharedRelative2.AutoSize = true;
            this.cbifaSharedRelative2.Checked = true;
            this.cbifaSharedRelative2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbifaSharedRelative2.Location = new System.Drawing.Point(9, 35);
            this.cbifaSharedRelative2.Name = "cbifaSharedRelative2";
            this.cbifaSharedRelative2.Size = new System.Drawing.Size(537, 18);
            this.cbifaSharedRelative2.TabIndex = 20;
            this.cbifaSharedRelative2.Text = "force addressing of shared file: always relative to the shared project\'s root";
            this.cbifaSharedRelative2.UseVisualStyleBackColor = true;
            // 
            // cbipSharedDependant
            // 
            this.cbipSharedDependant.AutoSize = true;
            this.cbipSharedDependant.Checked = true;
            this.cbipSharedDependant.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbipSharedDependant.Location = new System.Drawing.Point(9, 12);
            this.cbipSharedDependant.Name = "cbipSharedDependant";
            this.cbipSharedDependant.Size = new System.Drawing.Size(803, 18);
            this.cbipSharedDependant.TabIndex = 21;
            this.cbipSharedDependant.Text = "update include directives even inside a project2 that is dependent on the curre" +
    "nt shared project being operated on";
            this.cbipSharedDependant.UseVisualStyleBackColor = true;
            // 
            // formAdvanced2
            // 
            this.AcceptButton = this.buttonOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(863, 529);
            this.Controls.Add(this.pm);
            this.Controls.Add(this.pi);
            this.Controls.Add(this.buttonOk);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Consolas", 8.54F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(7000, 6614);
            this.Name = "formAdvanced2";
            this.pm.ResumeLayout(false);
            this.pm.PerformLayout();
            this.pi.ResumeLayout(false);
            this.pi.PerformLayout();
            this.pi2.ResumeLayout(false);
            this.pi2.PerformLayout();
            this.pi4.ResumeLayout(false);
            this.pi4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.niAddressingNumber)).EndInit();
            this.pi3.ResumeLayout(false);
            this.pi3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button buttonOk;
        private System.Windows.Forms.Label lifAddressing;
        private System.Windows.Forms.Panel pi2;
        public System.Windows.Forms.CheckBox cbifaSharedRelative2;
        public System.Windows.Forms.CheckBox cbmSave;
        private System.Windows.Forms.Panel pm;
        private System.Windows.Forms.Panel pi;
        public System.Windows.Forms.CheckBox cbiTry;
        public System.Windows.Forms.CheckBox cbicAddressing;
        public System.Windows.Forms.CheckBox cbic;
        public System.Windows.Forms.CheckBox cbipSharedDependant;
        private System.Windows.Forms.Label liAddressingNumber;
        public System.Windows.Forms.NumericUpDown niAddressingNumber;
        public System.Windows.Forms.ComboBox cbifAddressing;
        private System.Windows.Forms.Panel pi4;
        private System.Windows.Forms.Panel pi3;
    }
}