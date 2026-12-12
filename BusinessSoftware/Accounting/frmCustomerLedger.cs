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
    public partial class frmLedger : Form
    {
        public frmLedger()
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

        private void frmLedger_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                MainClass.styleDataGridView(dataGridView1);

                dt.Columns.Add("Date", typeof(string));
                dt.Columns.Add("Description", typeof(string));
                dt.Columns.Add("Debit", typeof(int));
                dt.Columns.Add("Credit", typeof(int));
                dt.Columns.Add("Balance", typeof(int));

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            fetchCutomers();
        }

        DataTable customerDt = new DataTable();
        public void fetchCutomers()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CustomerLedgerBalance";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(customerDt);
            customersGridView.DataSource = customerDt;
            MainClass.dbConnection.Close();
        }

        public void fetchLedger()
        {
            int balance = Convert.ToInt32(balancetxt.Text);

            MainClass.dbConnection.Open();
            string qry = "declare @fromMonth as date = Format(GETDATE(), 'yyyy-MM') + '-01' select * from vw_CustomerLedger where [Customer ID] = '" + custIdtxt.Text + "' and Date between @fromMonth and GETDATE() order by Date asc";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int debit = Convert.ToInt32(reader["Debit"]);
                int credit = Convert.ToInt32(reader["Credit"]);
                balance += debit - credit;

                dt.Rows.Add(reader["Date"], reader["Description"], reader["Debit"], reader["Credit"], balance);
            }
            MainClass.dbConnection.Close();
        }

        public void fetchLedgerProcedure()
        {
            MainClass.dbConnection.Open();
            string qry = "exec sp_CustomerLedger '" + custIdtxt.Text + "'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            //da.Fill(reportDt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }


        public void insertCustomers()
        {
            custIdtxt.Text = customersGridView.CurrentRow.Cells[0].Value.ToString();
            custNametxt.Text = customersGridView.CurrentRow.Cells[1].Value.ToString();
            phonetxt.Text = customersGridView.CurrentRow.Cells[2].Value.ToString();
            addresstxt.Text = customersGridView.CurrentRow.Cells[3].Value.ToString();
            balancetxt.Text = customersGridView.CurrentRow.Cells[4].Value.ToString();
            customerPanel.Visible = false;
        }

        private void custNametxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F1)
                {
                    customerPanel.Visible = true;
                    panelCustNametxt.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void customersGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                insertCustomers();
                dt.Clear();
                // fetchLedger();
                fetchLedgerProcedure();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void customersGridView_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    insertCustomers();
                    dt.Clear();
                    //  fetchLedger();
                    fetchLedgerProcedure();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void panelCustNametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                customerDt.DefaultView.RowFilter = string.Format("Name LIKE '%" + panelCustNametxt.Text + "%'", panelCustNametxt.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panelCustNametxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {

                if (e.KeyCode == Keys.F1)
                {
                    customerPanel.Visible = false;
                }
                else if (e.KeyCode == Keys.Down)
                {
                    customersGridView.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        DataTable reportDt = new DataTable();
        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                printLedger();
                reportDt.Clear();
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    reportDt.Rows.Add(custIdtxt.Text, custNametxt.Text, phonetxt.Text, addresstxt.Text, balancetxt.Text, dataGridView1.Rows[i].Cells["Date"].Value, dataGridView1.Rows[i].Cells["Description"].Value, dataGridView1.Rows[i].Cells["Debit"].Value, dataGridView1.Rows[i].Cells["Credit"].Value, dataGridView1.Rows[i].Cells["Balance"].Value);
                }

                frmRptCustomerLedger.dt = reportDt;
                frmRptCustomerLedger frm = new frmRptCustomerLedger();
                frm.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void printLedger()
        {
            reportDt.Columns.Add("customerID");
            reportDt.Columns.Add("customerName");
            reportDt.Columns.Add("Phone");
            reportDt.Columns.Add("Address");
            reportDt.Columns.Add("previousBalance");
            reportDt.Columns.Add("Date");
            reportDt.Columns.Add("Description");
            reportDt.Columns.Add("Debit");
            reportDt.Columns.Add("Credit");
            reportDt.Columns.Add("Balance");
        }
    }
}
