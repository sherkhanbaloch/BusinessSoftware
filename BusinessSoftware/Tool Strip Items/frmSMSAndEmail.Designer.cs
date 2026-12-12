namespace BusinessSoftware
{
    partial class frmSMSAndEmail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSMSAndEmail));
            this.btnReset = new System.Windows.Forms.Button();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.attachmenttxt = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.btnSend = new System.Windows.Forms.Button();
            this.messagetxt = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.emailtxt = new System.Windows.Forms.TextBox();
            this.subjecttxt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.gridViewPanel = new System.Windows.Forms.Panel();
            this.accountsGridView = new System.Windows.Forms.DataGridView();
            this.label12 = new System.Windows.Forms.Label();
            this.panelNametxt = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.emailSearchtxt = new System.Windows.Forms.TextBox();
            this.EmailGridView = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.smsSearchTxt = new System.Windows.Forms.TextBox();
            this.SMSGridView = new System.Windows.Forms.DataGridView();
            this.btnSMSReset = new System.Windows.Forms.Button();
            this.btnSendSMS = new System.Windows.Forms.Button();
            this.smsMessageTxt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.phoneTxt = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.gridViewPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.accountsGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EmailGridView)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SMSGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Calibri", 12F);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(330, 635);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(273, 65);
            this.btnReset.TabIndex = 46;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.Location = new System.Drawing.Point(508, 572);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(95, 37);
            this.btnBrowse.TabIndex = 35;
            this.btnBrowse.Text = "Browse";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // attachmenttxt
            // 
            this.attachmenttxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.attachmenttxt.Location = new System.Drawing.Point(49, 572);
            this.attachmenttxt.Name = "attachmenttxt";
            this.attachmenttxt.Size = new System.Drawing.Size(453, 37);
            this.attachmenttxt.TabIndex = 34;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(44, 540);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(182, 29);
            this.label9.TabIndex = 45;
            this.label9.Text = "Attachment (File)";
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Calibri", 12F);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(49, 635);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(275, 65);
            this.btnSend.TabIndex = 41;
            this.btnSend.Text = "Send Mail";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // messagetxt
            // 
            this.messagetxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.messagetxt.Location = new System.Drawing.Point(49, 325);
            this.messagetxt.Multiline = true;
            this.messagetxt.Name = "messagetxt";
            this.messagetxt.Size = new System.Drawing.Size(554, 195);
            this.messagetxt.TabIndex = 33;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(44, 293);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(99, 29);
            this.label8.TabIndex = 44;
            this.label8.Text = "Message";
            // 
            // emailtxt
            // 
            this.emailtxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailtxt.Location = new System.Drawing.Point(49, 153);
            this.emailtxt.Name = "emailtxt";
            this.emailtxt.Size = new System.Drawing.Size(554, 37);
            this.emailtxt.TabIndex = 30;
            this.emailtxt.KeyUp += new System.Windows.Forms.KeyEventHandler(this.emailtxt_KeyUp);
            // 
            // subjecttxt
            // 
            this.subjecttxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subjecttxt.Location = new System.Drawing.Point(49, 236);
            this.subjecttxt.Name = "subjecttxt";
            this.subjecttxt.Size = new System.Drawing.Size(554, 37);
            this.subjecttxt.TabIndex = 31;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(44, 204);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 29);
            this.label4.TabIndex = 36;
            this.label4.Text = "Subject";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(44, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(151, 29);
            this.label3.TabIndex = 32;
            this.label3.Text = "Email Address";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(39)))), ((int)(((byte)(76)))));
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Calibri", 16F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1889, 70);
            this.label1.TabIndex = 27;
            this.label1.Text = "Email && SMS Service";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Calibri", 12F);
            this.tabControl1.Location = new System.Drawing.Point(0, 70);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.Padding = new System.Drawing.Point(10, 10);
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1889, 810);
            this.tabControl1.TabIndex = 50;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.gridViewPanel);
            this.tabPage1.Controls.Add(this.comboBox1);
            this.tabPage1.Controls.Add(this.label10);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.emailSearchtxt);
            this.tabPage1.Controls.Add(this.EmailGridView);
            this.tabPage1.Controls.Add(this.messagetxt);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.btnReset);
            this.tabPage1.Controls.Add(this.subjecttxt);
            this.tabPage1.Controls.Add(this.btnBrowse);
            this.tabPage1.Controls.Add(this.emailtxt);
            this.tabPage1.Controls.Add(this.attachmenttxt);
            this.tabPage1.Controls.Add(this.label8);
            this.tabPage1.Controls.Add(this.label9);
            this.tabPage1.Controls.Add(this.btnSend);
            this.tabPage1.Location = new System.Drawing.Point(4, 52);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1881, 754);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Email Service";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // gridViewPanel
            // 
            this.gridViewPanel.BackColor = System.Drawing.Color.White;
            this.gridViewPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridViewPanel.Controls.Add(this.accountsGridView);
            this.gridViewPanel.Controls.Add(this.label12);
            this.gridViewPanel.Controls.Add(this.panelNametxt);
            this.gridViewPanel.Location = new System.Drawing.Point(49, 196);
            this.gridViewPanel.Name = "gridViewPanel";
            this.gridViewPanel.Size = new System.Drawing.Size(739, 301);
            this.gridViewPanel.TabIndex = 51;
            this.gridViewPanel.Visible = false;
            // 
            // accountsGridView
            // 
            this.accountsGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.accountsGridView.Location = new System.Drawing.Point(8, 55);
            this.accountsGridView.Name = "accountsGridView";
            this.accountsGridView.RowTemplate.Height = 28;
            this.accountsGridView.Size = new System.Drawing.Size(718, 241);
            this.accountsGridView.TabIndex = 34;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(3, 12);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(229, 29);
            this.label12.TabIndex = 33;
            this.label12.Text = "Search Account Name";
            // 
            // panelNametxt
            // 
            this.panelNametxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelNametxt.Location = new System.Drawing.Point(287, 9);
            this.panelNametxt.Name = "panelNametxt";
            this.panelNametxt.Size = new System.Drawing.Size(439, 37);
            this.panelNametxt.TabIndex = 0;
            this.panelNametxt.KeyUp += new System.Windows.Forms.KeyEventHandler(this.panelNametxt_KeyUp);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Customers",
            "Supplier",
            "Employee",
            "User",
            "Other"});
            this.comboBox1.Location = new System.Drawing.Point(50, 70);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(554, 37);
            this.comboBox1.TabIndex = 51;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(45, 38);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(210, 29);
            this.label10.TabIndex = 50;
            this.label10.Text = "Select Account Type";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1232, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 29);
            this.label2.TabIndex = 49;
            this.label2.Text = "Search";
            // 
            // emailSearchtxt
            // 
            this.emailSearchtxt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.emailSearchtxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailSearchtxt.Location = new System.Drawing.Point(1317, 70);
            this.emailSearchtxt.Name = "emailSearchtxt";
            this.emailSearchtxt.Size = new System.Drawing.Size(554, 37);
            this.emailSearchtxt.TabIndex = 48;
            // 
            // EmailGridView
            // 
            this.EmailGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.EmailGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.EmailGridView.Location = new System.Drawing.Point(660, 121);
            this.EmailGridView.Name = "EmailGridView";
            this.EmailGridView.RowTemplate.Height = 28;
            this.EmailGridView.Size = new System.Drawing.Size(1211, 579);
            this.EmailGridView.TabIndex = 47;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.comboBox2);
            this.tabPage2.Controls.Add(this.label11);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.smsSearchTxt);
            this.tabPage2.Controls.Add(this.SMSGridView);
            this.tabPage2.Controls.Add(this.btnSMSReset);
            this.tabPage2.Controls.Add(this.btnSendSMS);
            this.tabPage2.Controls.Add(this.smsMessageTxt);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.phoneTxt);
            this.tabPage2.Location = new System.Drawing.Point(4, 52);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1881, 744);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "SMS Service";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
            "Customers",
            "Supplier",
            "Employee",
            "User",
            "Other"});
            this.comboBox2.Location = new System.Drawing.Point(50, 70);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(554, 37);
            this.comboBox2.TabIndex = 54;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(45, 38);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(210, 29);
            this.label11.TabIndex = 53;
            this.label11.Text = "Select Account Type";
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(1234, 73);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(79, 29);
            this.label7.TabIndex = 52;
            this.label7.Text = "Search";
            // 
            // smsSearchTxt
            // 
            this.smsSearchTxt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.smsSearchTxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.smsSearchTxt.Location = new System.Drawing.Point(1319, 70);
            this.smsSearchTxt.Name = "smsSearchTxt";
            this.smsSearchTxt.Size = new System.Drawing.Size(554, 37);
            this.smsSearchTxt.TabIndex = 51;
            // 
            // SMSGridView
            // 
            this.SMSGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.SMSGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.SMSGridView.Location = new System.Drawing.Point(660, 119);
            this.SMSGridView.Name = "SMSGridView";
            this.SMSGridView.RowTemplate.Height = 28;
            this.SMSGridView.Size = new System.Drawing.Size(1224, 390);
            this.SMSGridView.TabIndex = 50;
            // 
            // btnSMSReset
            // 
            this.btnSMSReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnSMSReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSMSReset.Font = new System.Drawing.Font("Calibri", 12F);
            this.btnSMSReset.ForeColor = System.Drawing.Color.White;
            this.btnSMSReset.Location = new System.Drawing.Point(331, 444);
            this.btnSMSReset.Name = "btnSMSReset";
            this.btnSMSReset.Size = new System.Drawing.Size(273, 65);
            this.btnSMSReset.TabIndex = 48;
            this.btnSMSReset.Text = "Reset";
            this.btnSMSReset.UseVisualStyleBackColor = false;
            // 
            // btnSendSMS
            // 
            this.btnSendSMS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnSendSMS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendSMS.Font = new System.Drawing.Font("Calibri", 12F);
            this.btnSendSMS.ForeColor = System.Drawing.Color.White;
            this.btnSendSMS.Location = new System.Drawing.Point(50, 444);
            this.btnSendSMS.Name = "btnSendSMS";
            this.btnSendSMS.Size = new System.Drawing.Size(275, 65);
            this.btnSendSMS.TabIndex = 47;
            this.btnSendSMS.Text = "Send SMS";
            this.btnSendSMS.UseVisualStyleBackColor = false;
            this.btnSendSMS.Click += new System.EventHandler(this.btnSendSMS_Click);
            // 
            // smsMessageTxt
            // 
            this.smsMessageTxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.smsMessageTxt.Location = new System.Drawing.Point(50, 232);
            this.smsMessageTxt.Multiline = true;
            this.smsMessageTxt.Name = "smsMessageTxt";
            this.smsMessageTxt.Size = new System.Drawing.Size(554, 195);
            this.smsMessageTxt.TabIndex = 45;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(45, 200);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 29);
            this.label6.TabIndex = 46;
            this.label6.Text = "Message";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(45, 119);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(162, 29);
            this.label5.TabIndex = 34;
            this.label5.Text = "Phone Number";
            // 
            // phoneTxt
            // 
            this.phoneTxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phoneTxt.Location = new System.Drawing.Point(50, 151);
            this.phoneTxt.Name = "phoneTxt";
            this.phoneTxt.Size = new System.Drawing.Size(554, 37);
            this.phoneTxt.TabIndex = 33;
            // 
            // frmSMSAndEmail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1889, 880);
            this.ControlBox = false;
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmSMSAndEmail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SMS & Email";
            this.Load += new System.EventHandler(this.frmSMSAndEmail_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.gridViewPanel.ResumeLayout(false);
            this.gridViewPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.accountsGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EmailGridView)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SMSGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.TextBox attachmenttxt;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox messagetxt;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox emailtxt;
        private System.Windows.Forms.TextBox subjecttxt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView EmailGridView;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox emailSearchtxt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox phoneTxt;
        private System.Windows.Forms.TextBox smsMessageTxt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnSMSReset;
        private System.Windows.Forms.Button btnSendSMS;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox smsSearchTxt;
        private System.Windows.Forms.DataGridView SMSGridView;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel gridViewPanel;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox panelNametxt;
        private System.Windows.Forms.DataGridView accountsGridView;
    }
}