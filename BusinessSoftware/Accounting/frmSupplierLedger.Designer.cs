namespace BusinessSoftware
{
    partial class frmSupplierLedger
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSupplierLedger));
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.balancetxt = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.addresstxt = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.phonetxt = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.suppNametxt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.suppIdtxt = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.supplierPanel = new System.Windows.Forms.Panel();
            this.supplierGridView = new System.Windows.Forms.DataGridView();
            this.label14 = new System.Windows.Forms.Label();
            this.panelSuppNametxt = new System.Windows.Forms.TextBox();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.supplierPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.supplierGridView)).BeginInit();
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
            this.label1.Size = new System.Drawing.Size(1387, 70);
            this.label1.TabIndex = 7;
            this.label1.Text = "Monthly Ledger of Suppliers";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.groupBox2.Controls.Add(this.suppNametxt);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.suppIdtxt);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox2.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.Black;
            this.groupBox2.Location = new System.Drawing.Point(0, 70);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1387, 119);
            this.groupBox2.TabIndex = 27;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Supplier Information:";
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
            // suppNametxt
            // 
            this.suppNametxt.BackColor = System.Drawing.Color.White;
            this.suppNametxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.suppNametxt.Location = new System.Drawing.Point(176, 70);
            this.suppNametxt.Name = "suppNametxt";
            this.suppNametxt.Size = new System.Drawing.Size(386, 37);
            this.suppNametxt.TabIndex = 1;
            this.suppNametxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.suppNametxt.KeyUp += new System.Windows.Forms.KeyEventHandler(this.suppNametxt_KeyUp);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 38);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(121, 29);
            this.label4.TabIndex = 5;
            this.label4.Text = "Supplier ID";
            // 
            // suppIdtxt
            // 
            this.suppIdtxt.BackColor = System.Drawing.Color.White;
            this.suppIdtxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.suppIdtxt.Location = new System.Drawing.Point(12, 70);
            this.suppIdtxt.Name = "suppIdtxt";
            this.suppIdtxt.ReadOnly = true;
            this.suppIdtxt.Size = new System.Drawing.Size(158, 37);
            this.suppIdtxt.TabIndex = 0;
            this.suppIdtxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(175, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(159, 29);
            this.label5.TabIndex = 7;
            this.label5.Text = "Supplier Name";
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
            this.dataGridView1.Size = new System.Drawing.Size(1387, 473);
            this.dataGridView1.TabIndex = 28;
            // 
            // supplierPanel
            // 
            this.supplierPanel.BackColor = System.Drawing.Color.White;
            this.supplierPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.supplierPanel.Controls.Add(this.supplierGridView);
            this.supplierPanel.Controls.Add(this.label14);
            this.supplierPanel.Controls.Add(this.panelSuppNametxt);
            this.supplierPanel.Location = new System.Drawing.Point(176, 181);
            this.supplierPanel.Name = "supplierPanel";
            this.supplierPanel.Size = new System.Drawing.Size(950, 312);
            this.supplierPanel.TabIndex = 32;
            this.supplierPanel.Visible = false;
            // 
            // supplierGridView
            // 
            this.supplierGridView.AllowUserToAddRows = false;
            this.supplierGridView.AllowUserToDeleteRows = false;
            this.supplierGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(239)))), ((int)(((byte)(249)))));
            this.supplierGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.supplierGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.supplierGridView.BackgroundColor = System.Drawing.Color.White;
            this.supplierGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.supplierGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.supplierGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.supplierGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.supplierGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.SeaGreen;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.supplierGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.supplierGridView.EnableHeadersVisualStyles = false;
            this.supplierGridView.Location = new System.Drawing.Point(8, 62);
            this.supplierGridView.Name = "supplierGridView";
            this.supplierGridView.ReadOnly = true;
            this.supplierGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.supplierGridView.RowTemplate.Height = 28;
            this.supplierGridView.Size = new System.Drawing.Size(927, 243);
            this.supplierGridView.TabIndex = 1;
            this.supplierGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.supplierGridView_CellContentClick);
            this.supplierGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.supplierGridView_KeyDown);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(3, 11);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(230, 29);
            this.label14.TabIndex = 15;
            this.label14.Text = "Search Supplier Name";
            // 
            // panelSuppNametxt
            // 
            this.panelSuppNametxt.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelSuppNametxt.Location = new System.Drawing.Point(239, 8);
            this.panelSuppNametxt.Name = "panelSuppNametxt";
            this.panelSuppNametxt.Size = new System.Drawing.Size(696, 37);
            this.panelSuppNametxt.TabIndex = 0;
            this.panelSuppNametxt.TextChanged += new System.EventHandler(this.panelSuppNametxt_TextChanged);
            this.panelSuppNametxt.KeyUp += new System.Windows.Forms.KeyEventHandler(this.panelSuppNametxt_KeyUp);
            // 
            // frmSupplierLedger
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1387, 662);
            this.ControlBox = false;
            this.Controls.Add(this.supplierPanel);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmSupplierLedger";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Supplier Ledger";
            this.Load += new System.EventHandler(this.frmSupplierLedger_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.supplierPanel.ResumeLayout(false);
            this.supplierPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.supplierGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        public System.Windows.Forms.TextBox balancetxt;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox addresstxt;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox phonetxt;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox suppNametxt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox suppIdtxt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel supplierPanel;
        private System.Windows.Forms.DataGridView supplierGridView;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox panelSuppNametxt;
    }
}