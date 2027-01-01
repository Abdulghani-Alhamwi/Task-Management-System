namespace To_Do_List_Project.Screens
{
    partial class frmPowerSupplyCheck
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPowerSupplyCheck));
            this.btnBack = new System.Windows.Forms.Button();
            this.btnStartCheck = new System.Windows.Forms.Button();
            this.btnStopCheck = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbBatteryLevels = new System.Windows.Forms.ComboBox();
            this.lblTitleBatteryNotChargeQeustion = new System.Windows.Forms.Label();
            this.chkHibernateBasedOnBatterLevel = new System.Windows.Forms.CheckBox();
            this.lblBatteryLevel = new System.Windows.Forms.Label();
            this.lblBatteryCheckTitle = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(190)))));
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnBack.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.btnBack.Location = new System.Drawing.Point(51, 612);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(154, 59);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnStartCheck
            // 
            this.btnStartCheck.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnStartCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(80)))), ((int)(((byte)(190)))));
            this.btnStartCheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartCheck.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold);
            this.btnStartCheck.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.btnStartCheck.Location = new System.Drawing.Point(504, 199);
            this.btnStartCheck.Name = "btnStartCheck";
            this.btnStartCheck.Size = new System.Drawing.Size(381, 102);
            this.btnStartCheck.TabIndex = 0;
            this.btnStartCheck.Text = "Start Check";
            this.btnStartCheck.UseVisualStyleBackColor = false;
            this.btnStartCheck.Click += new System.EventHandler(this.btnStartCheck_Click);
            // 
            // btnStopCheck
            // 
            this.btnStopCheck.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnStopCheck.BackColor = System.Drawing.Color.Purple;
            this.btnStopCheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStopCheck.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold);
            this.btnStopCheck.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.btnStopCheck.Location = new System.Drawing.Point(63, 199);
            this.btnStopCheck.Name = "btnStopCheck";
            this.btnStopCheck.Size = new System.Drawing.Size(381, 102);
            this.btnStopCheck.TabIndex = 1;
            this.btnStopCheck.Text = "Stop Check";
            this.btnStopCheck.UseVisualStyleBackColor = false;
            this.btnStopCheck.Click += new System.EventHandler(this.btnStopCheck_Click);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.lblBatteryCheckTitle);
            this.panel1.Controls.Add(this.cbBatteryLevels);
            this.panel1.Controls.Add(this.lblTitleBatteryNotChargeQeustion);
            this.panel1.Controls.Add(this.chkHibernateBasedOnBatterLevel);
            this.panel1.Controls.Add(this.lblBatteryLevel);
            this.panel1.Controls.Add(this.btnStopCheck);
            this.panel1.Controls.Add(this.btnStartCheck);
            this.panel1.Controls.Add(this.btnBack);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(946, 673);
            this.panel1.TabIndex = 12;
            // 
            // cbBatteryLevels
            // 
            this.cbBatteryLevels.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbBatteryLevels.Font = new System.Drawing.Font("Tahoma", 25F);
            this.cbBatteryLevels.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.cbBatteryLevels.FormattingEnabled = true;
            this.cbBatteryLevels.Items.AddRange(new object[] {
            "20",
            "30",
            "40",
            "50",
            "60",
            "70"});
            this.cbBatteryLevels.Location = new System.Drawing.Point(423, 509);
            this.cbBatteryLevels.Name = "cbBatteryLevels";
            this.cbBatteryLevels.Size = new System.Drawing.Size(94, 48);
            this.cbBatteryLevels.TabIndex = 3;
            this.cbBatteryLevels.SelectedIndexChanged += new System.EventHandler(this.cbBatteryLevels_SelectedIndexChanged);
            // 
            // lblTitleBatteryNotChargeQeustion
            // 
            this.lblTitleBatteryNotChargeQeustion.AutoSize = true;
            this.lblTitleBatteryNotChargeQeustion.Font = new System.Drawing.Font("Tahoma", 25F);
            this.lblTitleBatteryNotChargeQeustion.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblTitleBatteryNotChargeQeustion.Location = new System.Drawing.Point(63, 365);
            this.lblTitleBatteryNotChargeQeustion.Name = "lblTitleBatteryNotChargeQeustion";
            this.lblTitleBatteryNotChargeQeustion.Size = new System.Drawing.Size(714, 41);
            this.lblTitleBatteryNotChargeQeustion.TabIndex = 14;
            this.lblTitleBatteryNotChargeQeustion.Text = "Do you want when battery is not charging to :";
            // 
            // chkHibernateBasedOnBatterLevel
            // 
            this.chkHibernateBasedOnBatterLevel.AutoSize = true;
            this.chkHibernateBasedOnBatterLevel.Font = new System.Drawing.Font("Tahoma", 25F);
            this.chkHibernateBasedOnBatterLevel.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.chkHibernateBasedOnBatterLevel.Location = new System.Drawing.Point(63, 432);
            this.chkHibernateBasedOnBatterLevel.Name = "chkHibernateBasedOnBatterLevel";
            this.chkHibernateBasedOnBatterLevel.Size = new System.Drawing.Size(814, 45);
            this.chkHibernateBasedOnBatterLevel.TabIndex = 2;
            this.chkHibernateBasedOnBatterLevel.Text = "Hibernate when battery level equals or lower then :";
            this.chkHibernateBasedOnBatterLevel.UseVisualStyleBackColor = true;
            this.chkHibernateBasedOnBatterLevel.CheckedChanged += new System.EventHandler(this.chkHibernateBasedOnBatterLevel_CheckedChanged);
            // 
            // lblBatteryLevel
            // 
            this.lblBatteryLevel.AutoSize = true;
            this.lblBatteryLevel.Font = new System.Drawing.Font("Tahoma", 25F);
            this.lblBatteryLevel.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblBatteryLevel.Location = new System.Drawing.Point(63, 31);
            this.lblBatteryLevel.Name = "lblBatteryLevel";
            this.lblBatteryLevel.Size = new System.Drawing.Size(108, 41);
            this.lblBatteryLevel.TabIndex = 12;
            this.lblBatteryLevel.Text = "label1";
            // 
            // lblBatteryCheckTitle
            // 
            this.lblBatteryCheckTitle.AutoSize = true;
            this.lblBatteryCheckTitle.Font = new System.Drawing.Font("Tahoma", 25F);
            this.lblBatteryCheckTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblBatteryCheckTitle.Location = new System.Drawing.Point(63, 119);
            this.lblBatteryCheckTitle.Name = "lblBatteryCheckTitle";
            this.lblBatteryCheckTitle.Size = new System.Drawing.Size(751, 41);
            this.lblBatteryCheckTitle.TabIndex = 15;
            this.lblBatteryCheckTitle.Text = "Get Notified when the battery chreger is offline :";
            // 
            // frmPowerSupplyCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(946, 705);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmPowerSupplyCheck";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Task Management System";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmPowerCheck_FormClosed);
            this.Load += new System.EventHandler(this.frmPowerSupplyCheck_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnStartCheck;
        private System.Windows.Forms.Button btnStopCheck;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblBatteryLevel;
        private System.Windows.Forms.Label lblTitleBatteryNotChargeQeustion;
        private System.Windows.Forms.CheckBox chkHibernateBasedOnBatterLevel;
        private System.Windows.Forms.ComboBox cbBatteryLevels;
        private System.Windows.Forms.Label lblBatteryCheckTitle;
    }
}