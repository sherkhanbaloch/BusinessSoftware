using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace BusinessSoftware
{
    public partial class frmSupplierLedger : Form
    {
        public frmSupplierLedger()
        {
            InitializeComponent();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        DataTable dt = new DataTable();

        private void frmSupplierLedger_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                MainClass.styleDataGridView(dataGridView1);

                dt.Columns.Add("Date", typeof(string));
                dt.Columns.Add("Decription", typeof(string));
                dt.Columns.Add("Debit", typeof(int));
                dt.Columns.Add("Credit", typeof(int));
                dt.Columns.Add("Balance", typeof(int));

                dataGridView1.DataSource = dt;

                fetchSupplier();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        DataTable supplierDt = new DataTable();
        public void fetchSupplier()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_SupplierLedgerBalance";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(supplierDt);
            supplierGridView.DataSource = supplierDt;
            MainClass.dbConnection.Close();
        }

        public void fetchLedger()
        {
            int balance = Convert.ToInt32(balancetxt.Text);

            MainClass.dbConnection.Open();
            string qry = " declare @fromMonth as date = Format(GETDATE(), 'yyyy-MM') + '-01' select * from tbl_SupplierLedger where SupplierID = '" + suppIdtxt.Text + "' and ledgerDate between @fromMonth and GETDATE()";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int debit = Convert.ToInt32(reader["ledgerDebit"]);
                int credit = Convert.ToInt32(reader["ledgerCredit"]);
                balance += credit - debit;

                dt.Rows.Add(reader["ledgerDate"], reader["ledgerDescription"], reader["ledgerDebit"], reader["ledgerCredit"], balance);
            }
            MainClass.dbConnection.Close();
        }

        public void fetchLedgerProcudure()
        {
            MainClass.dbConnection.Open();
            string qry = "exec sp_SupplierLedger '" + suppIdtxt.Text + "'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void insertSupplier()
        {
            suppIdtxt.Text = supplierGridView.CurrentRow.Cells[0].Value.ToString();
            suppNametxt.Text = supplierGridView.CurrentRow.Cells[1].Value.ToString();
            phonetxt.Text = supplierGridView.CurrentRow.Cells[2].Value.ToString();
            addresstxt.Text = supplierGridView.CurrentRow.Cells[3].Value.ToString();
            balancetxt.Text = supplierGridView.CurrentRow.Cells[4].Value.ToString();
            supplierPanel.Visible = false;
        }

        private void supplierGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                insertSupplier();
                dt.Clear();
                // fetchLedger();
                fetchLedgerProcudure();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void supplierGridView_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    insertSupplier();
                    dt.Clear();
                    //  fetchLedger();
                    fetchLedgerProcudure();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void panelSuppNametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                supplierDt.DefaultView.RowFilter = string.Format("Name LIKE '%" + panelSuppNametxt.Text + "%'", panelSuppNametxt.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panelSuppNametxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {

                if (e.KeyCode == Keys.F1)
                {
                    supplierPanel.Visible = false;
                }
                else if (e.KeyCode == Keys.Down)
                {
                    supplierGridView.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void suppNametxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F1)
                {
                    supplierPanel.Visible = true;
                    panelSuppNametxt.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
