using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusinessSoftware
{
    public partial class frmTrialBalance : Form
    {
        public frmTrialBalance()
        {
            InitializeComponent();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
            }
            else if (keyData == Keys.F5)
            {
                dt.Clear();
                fetchTrialBalance();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        DataTable dt = new DataTable();

        private void frmTrialBalance_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                MainClass.styleDataGridView(dataGridView1);

                dt.Columns.Add("Account ID", typeof(int));
                dt.Columns.Add("Account Name", typeof(string));
                dt.Columns.Add("Account Type", typeof(string));
                dt.Columns.Add("Debit", typeof(int));
                dt.Columns.Add("Credit", typeof(int));

                dataGridView1.DataSource = dt;

                fetchTrialBalance();

                calculateBalance();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void fetchTrialBalance()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_TrialBalance where Debit > 0 or Credit > 0";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int debit = Convert.ToInt32(reader["Debit"]);
                int credit = Convert.ToInt32(reader["Credit"]);
                int dr = 0;
                int cr = 0;
                if (debit > credit)
                {
                    dr = debit - credit;
                }
                else if (credit > debit)
                {
                    cr = credit - debit;
                }
                dt.Rows.Add(reader["ID"], reader["Name"], reader["Type"], dr, cr);
            }

            int debitSum = 0;
            int creditsum = 0;
            int drSum = 0;
            int crSum = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                debitSum += Convert.ToInt32(dataGridView1.Rows[i].Cells["Debit"].Value);
                creditsum += Convert.ToInt32(dataGridView1.Rows[i].Cells["Credit"].Value);
            }
            int total = debitSum - creditsum;

            if (debitSum > creditsum)
            {
                crSum = debitSum - creditsum;
            }
            else if (creditsum > debitSum)
            {
                drSum = creditsum - debitSum;
            }

            dt.Rows.Add(1, "Cash", "Cash", drSum, crSum);

            MainClass.dbConnection.Close();
        }

        public void calculateBalance()
        {
            int debit = 0;
            int credit = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                debit += Convert.ToInt32(dataGridView1.Rows[i].Cells["Debit"].Value);
                credit += Convert.ToInt32(dataGridView1.Rows[i].Cells["Credit"].Value);
            }
            debitTxt.Text = debit.ToString();
            creditTxt.Text = credit.ToString();
        }

        public void printTrialBalance()
        {
            reportDt.Columns.Add("Account ID", typeof(int));
            reportDt.Columns.Add("Account Name", typeof(string));
            reportDt.Columns.Add("Account Type", typeof(string));
            reportDt.Columns.Add("Debit", typeof(int));
            reportDt.Columns.Add("Credit", typeof(int));
        }

        private void accountNametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dt.DefaultView.RowFilter = string.Format("[Account Name] LIKE '%" + accountNametxt.Text + "%'", accountNametxt.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        DataTable reportDt = new DataTable();
        private void btnPrint_Click(object sender, EventArgs e)
        {
            printTrialBalance();
            reportDt.Clear();

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                reportDt.Rows.Add(dataGridView1.Rows[i].Cells["Account ID"].Value, dataGridView1.Rows[i].Cells["Account Name"].Value, dataGridView1.Rows[i].Cells["Account Type"].Value, dataGridView1.Rows[i].Cells["Debit"].Value, dataGridView1.Rows[i].Cells["Credit"].Value);
            }

            frmrptTrialBalance.dt = reportDt;
            frmrptTrialBalance frm = new frmrptTrialBalance();
            frm.Show();

        }
    }
}
