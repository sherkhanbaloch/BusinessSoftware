namespace BusinessSoftware
{
    partial class frmLedger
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLedger));
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.balancetxt = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.addresstxt = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.phonetxt = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.custNametxt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.custIdtxt = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.customerPanel = new System.Windows.Forms.Panel();
            this.customersGridView = new System.Windows.Forms.DataGridView();
            this.label14 = new System.Windows.Forms.Label();
            this.panelCustNametxt = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.customerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.customersGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(39)))), ((int)(((byte)(76)))));
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Calibri", 16F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1583, 70);
            this.label1.TabIndex = 6;
            this.label1.Text = "Monthly Ledger of Customers";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 189);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1583, 473);
            this.dataGridView1.TabIndex = 25;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox2.Controls.Add(this.balancetxt);
            this.groupBox2.Controls.Add(this.label18);
            this.groupBox2.Controls.Add(this.addresstxt);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.phonetxt);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.custNametxt);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.custIdtxt);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox2.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.Black;
            this.groupBox2.Location = new System.Drawing.Point(0, 70);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1583, 119);
            this.groupBox2.TabIndex = 26;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Customer Information:";
            // 
            // balancetxt
            // 
            this.balancetxt.BackColor = System.Drawing.Color.White;
            this.balancetxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.balancetxt.Location = new System.Drawing.Point(1132, 70);
            this.balancetxt.Name = "balancetxt";
            this.balancetxt.ReadOnly = true;
            this.balancetxt.Size = new System.Drawing.Size(192, 37);
            this.balancetxt.TabIndex = 4;
            this.balancetxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(1127, 38);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(180, 29);
            this.label18.TabIndex = 13;
            this.label18.Text = "Previous Balance";
            // 
            // addresstxt
            // 
            this.addresstxt.BackColor = System.Drawing.Color.White;
            this.addresstxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addresstxt.Location = new System.Drawing.Point(740, 70);
            this.addresstxt.Name = "addresstxt";
            this.addresstxt.ReadOnly = true;
            this.addresstxt.Size = new System.Drawing.Size(386, 37);
            this.addresstxt.TabIndex = 3;
            this.addresstxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(735, 38);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(91, 29);
            this.label17.TabIndex = 11;
            this.label17.Text = "Address";
            // 
            // phonetxt
            // 
            this.phonetxt.BackColor = System.Drawing.Color.White;
            this.phonetxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phonetxt.Location = new System.Drawing.Point(568, 70);
            this.phonetxt.Name = "phonetxt";
            this.phonetxt.ReadOnly = true;
            this.phonetxt.Size = new System.Drawing.Size(166, 37);
            this.phonetxt.TabIndex = 2;
            this.phonetxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(563, 38);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(76, 29);
            this.label16.TabIndex = 9;
            this.label16.Text = "Phone";
            // 
            // custNametxt
            // 
            this.custNametxt.BackColor = System.Drawing.Color.White;
            this.custNametxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.custNametxt.Location = new System.Drawing.Point(176, 70);
            this.custNametxt.Name = "custNametxt";
            this.custNametxt.Size = new System.Drawing.Size(386, 37);
            this.custNametxt.TabIndex = 1;
            this.custNametxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.custNametxt.KeyUp += new System.Windows.Forms.KeyEventHandler(this.custNametxt_KeyUp);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 38);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(134, 29);
            this.label4.TabIndex = 5;
            this.label4.Text = "Customer ID";
            // 
            // custIdtxt
            // 
            this.custIdtxt.BackColor = System.Drawing.Color.White;
            this.custIdtxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.custIdtxt.Location = new System.Drawing.Point(12, 70);
            this.custIdtxt.Name = "custIdtxt";
            this.custIdtxt.ReadOnly = true;
            this.custIdtxt.Size = new System.Drawing.Size(158, 37);
            this.custIdtxt.TabIndex = 0;
            this.custIdtxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(176, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(172, 29);
            this.label5.TabIndex = 7;
            this.label5.Text = "Customer Name";
            // 
            // customerPanel
            // 
            this.customerPanel.BackColor = System.Drawing.Color.White;
            this.customerPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customerPanel.Controls.Add(this.customersGridView);
            this.customerPanel.Controls.Add(this.label14);
            this.customerPanel.Controls.Add(this.panelCustNametxt);
            this.customerPanel.Location = new System.Drawing.Point(176, 187);
            this.customerPanel.Name = "customerPanel";
            this.customerPanel.Size = new System.Drawing.Size(950, 312);
            this.customerPanel.TabIndex = 27;
            this.customerPanel.Visible = false;
            // 
            // customersGridView
            // 
            this.customersGridView.AllowUserToAddRows = false;
            this.customersGridView.AllowUserToDeleteRows = false;
            this.customersGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(239)))), ((int)(((byte)(249)))));
            this.customersGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.customersGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.customersGridView.BackgroundColor = System.Drawing.Color.White;
            this.customersGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.customersGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.customersGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.customersGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.customersGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.SeaGreen;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.customersGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.customersGridView.EnableHeadersVisualStyles = false;
            this.customersGridView.Location = new System.Drawing.Point(4, 62);
            this.customersGridView.Name = "customersGridView";
            this.customersGridView.ReadOnly = true;
            this.customersGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.customersGridView.RowTemplate.Height = 28;
            this.customersGridView.Size = new System.Drawing.Size(932, 243);
            this.customersGridView.TabIndex = 1;
            this.customersGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.customersGridView_CellContentClick);
            this.customersGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.customersGridView_KeyDown);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(15, 11);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(243, 29);
            this.label14.TabIndex = 15;
            this.label14.Text = "Search Customer Name";
            // 
            // panelCustNametxt
            // 
            this.panelCustNametxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelCustNametxt.Location = new System.Drawing.Point(264, 8);
            this.panelCustNametxt.Name = "panelCustNametxt";
            this.panelCustNametxt.Size = new System.Drawing.Size(672, 37);
            this.panelCustNametxt.TabIndex = 0;
            this.panelCustNametxt.TextChanged += new System.EventHandler(this.panelCustNametxt_TextChanged);
            this.panelCustNametxt.KeyUp += new System.Windows.Forms.KeyEventHandler(this.panelCustNametxt_KeyUp);
            // 
            // frmLedger
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1583, 662);
            this.ControlBox = false;
            this.Controls.Add(this.customerPanel);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmLedger";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Ledger";
            this.Load += new System.EventHandler(this.frmLedger_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.customerPanel.ResumeLayout(false);
            this.customerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.customersGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox addresstxt;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox phonetxt;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox custNametxt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox custIdtxt;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.TextBox balancetxt;
        private System.Windows.Forms.Panel customerPanel;
        private System.Windows.Forms.DataGridView customersGridView;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox panelCustNametxt;
    }
}