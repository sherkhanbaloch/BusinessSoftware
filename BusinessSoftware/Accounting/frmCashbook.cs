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

namespace BusinessSoftware
{
    public partial class frmCashbook : Form
    {
        public frmCashbook()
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

        private void frmCashbook_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                MainClass.styleDataGridView(dataGridView1);
                fetchcCashbook();
                calculateBalance();

            }
            catch (Exception ex)
            {
                MainClass.dbConnection.Close();
                MessageBox.Show(ex.Message);
            }
        }

        DataTable dt = new DataTable();

        public void fetchcCashbook()
        {
            MainClass.dbConnection.Open();
            //string qry = "select transactionID as 'Transaction ID', accountName as 'Account Name', cashbookDescription as 'Description', cashbookDate as 'Date', cashbookDebit as 'Debit', cashbookCredit as 'Credit' from tbl_Cashbook";
            string qry2 = "select * from vw_Cashbook where Debit > 0 or Credit > 0 order by Date asc";
            SqlDataAdapter da = new SqlDataAdapter(qry2, MainClass.dbConnection);
            da.Fill(dt);
            reportDt.Clear();
            da.Fill(reportDt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void fetchcCashbookWithAccountName()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CashbookWithAccountName where Debit > 0 or Credit > 0 order by Date asc";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            reportDt.Clear();
            da.Fill(reportDt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void fetchcCashbookWithCashAccount()
        {
            MainClass.dbConnection.Open();
            string qry2 = "select * from vw_CashbookWithCashAccount where Debit > 0 or Credit > 0 order by Date asc";
            SqlDataAdapter da = new SqlDataAdapter(qry2, MainClass.dbConnection);
            da.Fill(dt);
            reportDt.Clear();
            da.Fill(reportDt);
            dataGridView1.DataSource = dt;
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

        public void todayBills()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @today as date = getdate() select * from vw_Cashbook where Format([Date], 'yyyy-MM-dd') = @today order by Date asc";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            reportDt.Clear();
            da.Fill(reportDt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void yesterdayBills()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @yesterday as date = DATEADD(DAY,-1,GETDATE()) select * from vw_Cashbook where Format([Date], 'yyyy-MM-dd') = @yesterday order by Date asc";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            reportDt.Clear();
            da.Fill(reportDt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void thisWeekBills()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @fromWeek as date =  DATEADD(WEEK,-1,GETDATE()) select * from vw_Cashbook where Format([Date], 'yyyy-MM-dd') between @fromWeek and GETDATE() order by Date asc";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            reportDt.Clear();
            da.Fill(reportDt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void thisMonthBills()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @fromMonth as date = Format(GETDATE(), 'yyyy-MM') + '-01' select * from vw_Cashbook where Format([Date], 'yyyy-MM-dd') between @fromMonth and GETDATE() order by Date asc";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            reportDt.Clear();
            da.Fill(reportDt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void thisYearBills()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @fromYear as date = Format(GETDATE(), 'yyyy') + '-01-01' select * from vw_Cashbook where Format([Date], 'yyyy-MM-dd') between @fromYear and GETDATE() order by Date asc";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            reportDt.Clear();
            da.Fill(reportDt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void dateWiseFilter()
        {
            DataTable dt = new DataTable();
            dt.Clear();
            MainClass.dbConnection.Open();
            string qry = "select * from vw_Cashbook where Format([Date], 'yyyy-MM-dd') between '" + fromDate.Text + "' and '" + toDate.Text + "' order by Date asc";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            reportDt.Clear();
            da.Fill(reportDt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void dateWiseVisiblity()
        {
            label3.Visible = false;
            fromDate.Visible = false;
            label4.Visible = false;
            toDate.Visible = false;
        }

        private void filtercmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (filtercmb.SelectedItem.ToString() == "All")
            {
                dateWiseVisiblity();
                dt.Clear();
                fetchcCashbook();
                calculateBalance();
            }

            else if (filtercmb.SelectedItem.ToString() == "Today")
            {
                dateWiseVisiblity();
                todayBills();
                calculateBalance();
            }

            else if (filtercmb.SelectedItem.ToString() == "Yesterday")
            {
                dateWiseVisiblity();
                yesterdayBills();
                calculateBalance();
            }

            else if (filtercmb.SelectedItem.ToString() == "This Week")
            {
                dateWiseVisiblity();
                thisWeekBills();
                calculateBalance();
            }

            else if (filtercmb.SelectedItem.ToString() == "This Month")
            {
                dateWiseVisiblity();
                thisMonthBills();
                calculateBalance();
            }

            else if (filtercmb.SelectedItem.ToString() == "This Year")
            {
                dateWiseVisiblity();
                thisYearBills();
                calculateBalance();
            }

            else if (filtercmb.SelectedItem.ToString() == "Date Wise")
            {
                label3.Visible = true;
                fromDate.Visible = true;
                label4.Visible = true;
                toDate.Visible = true;
                calculateBalance();
            }
        }

        private void fromDate_ValueChanged(object sender, EventArgs e)
        {
            dateWiseFilter();
        }

        private void toDate_ValueChanged(object sender, EventArgs e)
        {
            dateWiseFilter();
        }

        DataTable reportDt = new DataTable();
        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                // Gettinig From Frid View
                //printLedger();
                //reportDt.Clear();
                //for (int i = 0; i < dataGridView1.Rows.Count; i++)
                //{
                //    reportDt.Rows.Add(dataGridView1.Rows[i].Cells["Transaction ID"].Value, dataGridView1.Rows[i].Cells["Account Name"].Value, dataGridView1.Rows[i].Cells["Date"].Value, dataGridView1.Rows[i].Cells["Description"].Value, dataGridView1.Rows[i].Cells["Debit"].Value, dataGridView1.Rows[i].Cells["Credit"].Value);
                //}

                // Getting Direct In Report DT After Calling in Local DT
                frmrptCashbook.dt = reportDt;
                frmrptCashbook frm = new frmrptCashbook();
                frm.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void printLedger()
        {
            reportDt.Columns.Add("Transaction ID", typeof(string));
            reportDt.Columns.Add("Account Name", typeof(string));
            reportDt.Columns.Add("Date", typeof(DateTime));
            reportDt.Columns.Add("Description", typeof(string));
            reportDt.Columns.Add("Debit", typeof(int));
            reportDt.Columns.Add("Credit", typeof(int));
        }

        private void typeCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (typeCmb.SelectedItem.ToString() == "Fully Detailed")
            {
                dt.Clear();
                fetchcCashbook();
                calculateBalance();
            }
            else if (typeCmb.SelectedItem.ToString() == "With Account Name")
            {
                dt.Clear();
                fetchcCashbookWithAccountName();
                calculateBalance();
            }
            else if (typeCmb.SelectedItem.ToString() == "With Cash Account")
            {
                dt.Clear();
                fetchcCashbookWithCashAccount();
                calculateBalance();
            }
        }
    }
}
