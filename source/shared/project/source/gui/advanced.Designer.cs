namespace extension
{
    partial class formAdvanced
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formAdvanced));
            this.components = new System.ComponentModel.Container();
            this.textBoxRootDir = new u.forms.control.textBox2();
            this.calculateMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.labelRootDir = new System.Windows.Forms.Label();
            this.buttonCaluculate = new System.Windows.Forms.Button();
            this.textBoxRootFilter = new u.forms.control.textBox2();
            this.checkBoxRootFilter = new System.Windows.Forms.CheckBox();
            this.buttonOk = new System.Windows.Forms.Button();
            this.textBoxResult = new u.forms.control.textBox2();
            this.dialogFolder = new System.Windows.Forms.FolderBrowserDialog();
            this.textBoxIn = new u.forms.control.textBox2();
            this.buttonIn = new System.Windows.Forms.Button();
            this.radioButtonInProject = new System.Windows.Forms.RadioButton();
            this.radioButtonInDir = new System.Windows.Forms.RadioButton();
            this.radioButtonInDirSubDir = new System.Windows.Forms.RadioButton();
            this.labelIn = new System.Windows.Forms.Label();
            this.labelCalculate = new System.Windows.Forms.Label();
            this.labelOut = new System.Windows.Forms.Label();
            this.labelIn2 = new System.Windows.Forms.Label();
            this.labelCalculate2 = new System.Windows.Forms.Label();
            this.labelOut2 = new System.Windows.Forms.Label();
            this.checkBoxCalculateDeleteFilters = new System.Windows.Forms.CheckBox();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPageGenerate = new System.Windows.Forms.TabPage();
            this.tabPageOther = new System.Windows.Forms.TabPage();
            this.buttonCalculateFiltersDeleteAll = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControlMain.SuspendLayout();
            this.tabPageGenerate.SuspendLayout();
            this.tabPageOther.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBoxRootDir
            // 
            this.textBoxRootDir.ContextMenuStrip = this.calculateMenu;
            this.textBoxRootDir.Location = new System.Drawing.Point(11, 282);
            this.textBoxRootDir.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textBoxRootDir.Name = "textBoxRootDir";
            this.textBoxRootDir.Size = new System.Drawing.Size(767, 21);
            this.textBoxRootDir.TabIndex = 1;
            // 
            // calculateMenu
            // 
            this.calculateMenu.Font = new System.Drawing.Font("Consolas", 8.54F);
            this.calculateMenu.Name = "calculateMenu";
            this.calculateMenu.Size = new System.Drawing.Size(181, 26);
            this.calculateMenu.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.calculateMenuItemClicked);
            // 
            // labelRootDir
            // 
            this.labelRootDir.Font = new System.Drawing.Font("Consolas", 8.54F, System.Drawing.FontStyle.Bold);
            this.labelRootDir.Location = new System.Drawing.Point(9, 264);
            this.labelRootDir.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelRootDir.Name = "labelRootDir";
            this.labelRootDir.Size = new System.Drawing.Size(73, 13);
            this.labelRootDir.TabIndex = 4;
            this.labelRootDir.Text = "root   dir";
            // 
            // buttonCaluculate
            // 
            this.buttonCaluculate.ContextMenuStrip = this.calculateMenu;
            this.buttonCaluculate.Location = new System.Drawing.Point(672, 227);
            this.buttonCaluculate.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.buttonCaluculate.Name = "buttonCaluculate";
            this.buttonCaluculate.Size = new System.Drawing.Size(105, 49);
            this.buttonCaluculate.TabIndex = 4;
            this.buttonCaluculate.Text = "browse";
            this.buttonCaluculate.UseVisualStyleBackColor = true;
            this.buttonCaluculate.Click += new System.EventHandler(this.buttonCalculateClick);
            // 
            // textBoxRootFilter
            // 
            this.textBoxRootFilter.Enabled = false;
            this.textBoxRootFilter.Location = new System.Drawing.Point(9, 490);
            this.textBoxRootFilter.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textBoxRootFilter.Name = "textBoxRootFilter";
            this.textBoxRootFilter.Size = new System.Drawing.Size(765, 21);
            this.textBoxRootFilter.TabIndex = 3;
            this.textBoxRootFilter.Text = "/source/";
            // 
            // checkBoxRootFilter
            // 
            this.checkBoxRootFilter.Font = new System.Drawing.Font("Consolas", 8.54F, System.Drawing.FontStyle.Bold);
            this.checkBoxRootFilter.Location = new System.Drawing.Point(9, 472);
            this.checkBoxRootFilter.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkBoxRootFilter.Name = "checkBoxRootFilter";
            this.checkBoxRootFilter.Size = new System.Drawing.Size(124, 17);
            this.checkBoxRootFilter.TabIndex = 2;
            this.checkBoxRootFilter.Text = "[root   filter]";
            this.checkBoxRootFilter.UseVisualStyleBackColor = true;
            this.checkBoxRootFilter.CheckedChanged += new System.EventHandler(this.checkBoxRootFilterCheckedChanged);
            // 
            // buttonOk
            // 
            this.buttonOk.Font = new System.Drawing.Font("Consolas", 9.26F);
            this.buttonOk.Location = new System.Drawing.Point(7, 627);
            this.buttonOk.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new System.Drawing.Size(146, 45);
            this.buttonOk.TabIndex = 0;
            this.buttonOk.Text = "ok";
            this.buttonOk.UseVisualStyleBackColor = true;
            this.buttonOk.Click += new System.EventHandler(this.buttonOkClick);
            // 
            // textBoxResult
            // 
            this.textBoxResult.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxResult.Font = new System.Drawing.Font("Consolas", 8.54F);
            this.textBoxResult.Location = new System.Drawing.Point(159, 627);
            this.textBoxResult.Multiline = true;
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxResult.Size = new System.Drawing.Size(621, 45);
            this.textBoxResult.TabIndex = 5;
            // 
            // textBoxIn
            // 
            this.textBoxIn.Enabled = false;
            this.textBoxIn.Location = new System.Drawing.Point(9, 116);
            this.textBoxIn.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textBoxIn.Name = "textBoxIn";
            this.textBoxIn.Size = new System.Drawing.Size(768, 21);
            this.textBoxIn.TabIndex = 6;
            // 
            // buttonIn
            // 
            this.buttonIn.Enabled = false;
            this.buttonIn.Location = new System.Drawing.Point(672, 63);
            this.buttonIn.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.buttonIn.Name = "buttonIn";
            this.buttonIn.Size = new System.Drawing.Size(105, 49);
            this.buttonIn.TabIndex = 7;
            this.buttonIn.Text = "browse";
            this.buttonIn.UseVisualStyleBackColor = true;
            this.buttonIn.Click += new System.EventHandler(this.buttonInClick);
            // 
            // radioButtonInProject
            // 
            this.radioButtonInProject.Checked = true;
            this.radioButtonInProject.Font = new System.Drawing.Font("Consolas", 8.54F, System.Drawing.FontStyle.Bold);
            this.radioButtonInProject.Location = new System.Drawing.Point(9, 56);
            this.radioButtonInProject.Name = "radioButtonInProject";
            this.radioButtonInProject.Size = new System.Drawing.Size(123, 17);
            this.radioButtonInProject.TabIndex = 8;
            this.radioButtonInProject.TabStop = true;
            this.radioButtonInProject.Text = "project   whole";
            this.radioButtonInProject.UseVisualStyleBackColor = true;
            this.radioButtonInProject.CheckedChanged += new System.EventHandler(this.radioButtonInCheckedChanged);
            // 
            // radioButtonInDir
            // 
            this.radioButtonInDir.Font = new System.Drawing.Font("Consolas", 8.54F);
            this.radioButtonInDir.Location = new System.Drawing.Point(9, 96);
            this.radioButtonInDir.Name = "radioButtonInDir";
            this.radioButtonInDir.Size = new System.Drawing.Size(44, 17);
            this.radioButtonInDir.TabIndex = 9;
            this.radioButtonInDir.Text = "dir";
            this.radioButtonInDir.UseVisualStyleBackColor = true;
            this.radioButtonInDir.CheckedChanged += new System.EventHandler(this.radioButtonInCheckedChanged);
            // 
            // radioButtonInDirSubDir
            // 
            this.radioButtonInDirSubDir.Location = new System.Drawing.Point(9, 76);
            this.radioButtonInDirSubDir.Name = "radioButtonInDirSubDir";
            this.radioButtonInDirSubDir.Size = new System.Drawing.Size(150, 17);
            this.radioButtonInDirSubDir.TabIndex = 10;
            this.radioButtonInDirSubDir.Text = "dir   and   subDirs";
            this.radioButtonInDirSubDir.UseVisualStyleBackColor = true;
            this.radioButtonInDirSubDir.CheckedChanged += new System.EventHandler(this.radioButtonInCheckedChanged);
            // 
            // labelIn
            // 
            this.labelIn.Font = new System.Drawing.Font("Consolas", 13.53F, System.Drawing.FontStyle.Bold);
            this.labelIn.Location = new System.Drawing.Point(6, 3);
            this.labelIn.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelIn.Name = "labelIn";
            this.labelIn.Size = new System.Drawing.Size(38, 21);
            this.labelIn.TabIndex = 11;
            this.labelIn.Text = "in";
            // 
            // labelCalculate
            // 
            this.labelCalculate.Font = new System.Drawing.Font("Consolas", 13.53F, System.Drawing.FontStyle.Bold);
            this.labelCalculate.Location = new System.Drawing.Point(6, 211);
            this.labelCalculate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelCalculate.Name = "labelCalculate";
            this.labelCalculate.Size = new System.Drawing.Size(104, 21);
            this.labelCalculate.TabIndex = 12;
            this.labelCalculate.Text = "calculate";
            // 
            // labelOut
            // 
            this.labelOut.Font = new System.Drawing.Font("Consolas", 13.53F, System.Drawing.FontStyle.Bold);
            this.labelOut.Location = new System.Drawing.Point(6, 419);
            this.labelOut.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelOut.Name = "labelOut";
            this.labelOut.Size = new System.Drawing.Size(47, 21);
            this.labelOut.TabIndex = 13;
            this.labelOut.Text = "out";
            // 
            // labelIn2
            // 
            this.labelIn2.Font = new System.Drawing.Font("Consolas", 8.54F);
            this.labelIn2.Location = new System.Drawing.Point(7, 38);
            this.labelIn2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelIn2.Name = "labelIn2";
            this.labelIn2.Size = new System.Drawing.Size(133, 13);
            this.labelIn2.TabIndex = 14;
            this.labelIn2.Text = "input files are in:";
            // 
            // labelCalculate2
            // 
            this.labelCalculate2.Font = new System.Drawing.Font("Consolas", 8.54F);
            this.labelCalculate2.Location = new System.Drawing.Point(7, 246);
            this.labelCalculate2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelCalculate2.Name = "labelCalculate2";
            this.labelCalculate2.Size = new System.Drawing.Size(253, 13);
            this.labelCalculate2.TabIndex = 15;
            this.labelCalculate2.Text = "1.   filters are named as subDirs of:";
            // 
            // labelOut2
            // 
            this.labelOut2.Font = new System.Drawing.Font("Consolas", 8.54F);
            this.labelOut2.Location = new System.Drawing.Point(7, 454);
            this.labelOut2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelOut2.Name = "labelOut2";
            this.labelOut2.Size = new System.Drawing.Size(179, 13);
            this.labelOut2.TabIndex = 16;
            this.labelOut2.Text = "filters are placed out to:";
            // 
            // checkBoxCalculateDeleteFilters
            // 
            this.checkBoxCalculateDeleteFilters.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.checkBoxCalculateDeleteFilters.Checked = true;
            this.checkBoxCalculateDeleteFilters.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxCalculateDeleteFilters.Location = new System.Drawing.Point(7, 317);
            this.checkBoxCalculateDeleteFilters.Name = "checkBoxCalculateDeleteFilters";
            this.checkBoxCalculateDeleteFilters.Size = new System.Drawing.Size(271, 17);
            this.checkBoxCalculateDeleteFilters.TabIndex = 17;
            this.checkBoxCalculateDeleteFilters.Text = "2.   delete already empty filters:   ";
            this.checkBoxCalculateDeleteFilters.UseVisualStyleBackColor = true;
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabPageGenerate);
            this.tabControlMain.Controls.Add(this.tabPageOther);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Location = new System.Drawing.Point(0, 0);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(793, 698);
            this.tabControlMain.TabIndex = 18;
            // 
            // tabPageGenerate
            // 
            this.tabPageGenerate.Controls.Add(this.labelIn);
            this.tabPageGenerate.Controls.Add(this.checkBoxCalculateDeleteFilters);
            this.tabPageGenerate.Controls.Add(this.textBoxRootDir);
            this.tabPageGenerate.Controls.Add(this.labelOut2);
            this.tabPageGenerate.Controls.Add(this.labelRootDir);
            this.tabPageGenerate.Controls.Add(this.labelCalculate2);
            this.tabPageGenerate.Controls.Add(this.buttonCaluculate);
            this.tabPageGenerate.Controls.Add(this.labelIn2);
            this.tabPageGenerate.Controls.Add(this.buttonOk);
            this.tabPageGenerate.Controls.Add(this.labelOut);
            this.tabPageGenerate.Controls.Add(this.textBoxResult);
            this.tabPageGenerate.Controls.Add(this.labelCalculate);
            this.tabPageGenerate.Controls.Add(this.textBoxRootFilter);
            this.tabPageGenerate.Controls.Add(this.checkBoxRootFilter);
            this.tabPageGenerate.Controls.Add(this.radioButtonInDirSubDir);
            this.tabPageGenerate.Controls.Add(this.textBoxIn);
            this.tabPageGenerate.Controls.Add(this.radioButtonInDir);
            this.tabPageGenerate.Controls.Add(this.buttonIn);
            this.tabPageGenerate.Controls.Add(this.radioButtonInProject);
            this.tabPageGenerate.Location = new System.Drawing.Point(4, 22);
            this.tabPageGenerate.Name = "tabPageGenerate";
            this.tabPageGenerate.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageGenerate.Size = new System.Drawing.Size(785, 672);
            this.tabPageGenerate.TabIndex = 1;
            this.tabPageGenerate.Text = "generate";
            this.tabPageGenerate.UseVisualStyleBackColor = true;
            // 
            // tabPageOther
            // 
            this.tabPageOther.Controls.Add(this.buttonCalculateFiltersDeleteAll);
            this.tabPageOther.Controls.Add(this.label1);
            this.tabPageOther.Location = new System.Drawing.Point(4, 22);
            this.tabPageOther.Name = "tabPageOther";
            this.tabPageOther.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageOther.Size = new System.Drawing.Size(785, 672);
            this.tabPageOther.TabIndex = 0;
            this.tabPageOther.Text = "other";
            this.tabPageOther.UseVisualStyleBackColor = true;
            // 
            // buttonCalculateFiltersDeleteAll
            // 
            this.buttonCalculateFiltersDeleteAll.Font = new System.Drawing.Font("Consolas", 8.54F);
            this.buttonCalculateFiltersDeleteAll.Location = new System.Drawing.Point(7, 246);
            this.buttonCalculateFiltersDeleteAll.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.buttonCalculateFiltersDeleteAll.Name = "buttonCalculateFiltersDeleteAll";
            this.buttonCalculateFiltersDeleteAll.Size = new System.Drawing.Size(157, 51);
            this.buttonCalculateFiltersDeleteAll.TabIndex = 14;
            this.buttonCalculateFiltersDeleteAll.Text = "delete all filters";
            this.buttonCalculateFiltersDeleteAll.UseVisualStyleBackColor = true;
            this.buttonCalculateFiltersDeleteAll.Click += new System.EventHandler(this.buttonCalculateFiltersDeleteAllClick);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Consolas", 13.53F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(6, 211);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 21);
            this.label1.TabIndex = 13;
            this.label1.Text = "calculate";
            // 
            // formAdvanced
            // 
            this.AcceptButton = this.buttonOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(793, 698);
            this.Controls.Add(this.tabControlMain);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Consolas", 8.54F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(7000, 6614);
            this.Name = "formAdvanced";
            this.tabControlMain.ResumeLayout(false);
            this.tabPageGenerate.ResumeLayout(false);
            this.tabPageOther.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label labelRootDir;
        private System.Windows.Forms.Button buttonCaluculate;
        private System.Windows.Forms.Button buttonOk;
        public System.Windows.Forms.CheckBox checkBoxRootFilter;
        private System.Windows.Forms.FolderBrowserDialog dialogFolder;
        private System.Windows.Forms.Button buttonIn;
        private System.Windows.Forms.Label labelIn;
        private System.Windows.Forms.Label labelCalculate;
        private System.Windows.Forms.Label labelOut;
        private System.Windows.Forms.Label labelIn2;
        private System.Windows.Forms.Label labelCalculate2;
        private System.Windows.Forms.Label labelOut2;
        public System.Windows.Forms.RadioButton radioButtonInProject;
        public System.Windows.Forms.RadioButton radioButtonInDir;
        public System.Windows.Forms.RadioButton radioButtonInDirSubDir;
        public System.Windows.Forms.CheckBox checkBoxCalculateDeleteFilters;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPageOther;
        private System.Windows.Forms.TabPage tabPageGenerate;
        private System.Windows.Forms.Button buttonCalculateFiltersDeleteAll;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.ContextMenuStrip calculateMenu;
        public u.forms.control.textBox2 textBoxRootDir;
        public u.forms.control.textBox2 textBoxRootFilter;
        private u.forms.control.textBox2 textBoxResult;
        public u.forms.control.textBox2 textBoxIn;
    }
}