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
    public partial class frmViewBills : Form
    {
        public frmViewBills()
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

        private void frmViewBills_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                todayBills();

                MainClass.styleDataGridView(dataGridView1);
                totalAmount();

                DataGridViewLinkColumn editLink = new DataGridViewLinkColumn();
                editLink.Name = "editLink";
                editLink.HeaderText = "Edit";
                editLink.Text = "Edit";
                editLink.LinkBehavior = LinkBehavior.HoverUnderline;
                editLink.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                editLink.LinkColor = Color.Blue;
                editLink.VisitedLinkColor = Color.Blue;
                editLink.UseColumnTextForLinkValue = true;
                dataGridView1.Columns.Add(editLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        DataTable dt = new DataTable();

        private void custnametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dt.DefaultView.RowFilter = string.Format("[Customer Name] LIKE '%" + custnametxt.Text + "%'", custnametxt.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void filtercmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (filtercmb.SelectedItem.ToString() == "All")
                {
                    dateWiseVisiblity();
                    dt.Clear();
                    fetchAllBills();
                    totalAmount();
                }

                else if (filtercmb.SelectedItem.ToString() == "Today")
                {
                    dateWiseVisiblity();
                    todayBills();
                    totalAmount();
                }

                else if (filtercmb.SelectedItem.ToString() == "Yesterday")
                {
                    dateWiseVisiblity();
                    yesterdayBills();
                    totalAmount();
                }

                else if (filtercmb.SelectedItem.ToString() == "This Week")
                {
                    dateWiseVisiblity();
                    thisWeekBills();
                    totalAmount();
                }

                else if (filtercmb.SelectedItem.ToString() == "This Month")
                {
                    dateWiseVisiblity();
                    thisMonthBills();
                    totalAmount();
                }

                else if (filtercmb.SelectedItem.ToString() == "This Year")
                {
                    dateWiseVisiblity();
                    thisYearBills();
                    totalAmount();
                }

                else if (filtercmb.SelectedItem.ToString() == "Date Wise")
                {
                    label3.Visible = true;
                    fromDate.Visible = true;
                    label4.Visible = true;
                    toDate.Visible = true;
                    totalAmount();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void fromDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                dateWiseFilter();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void toDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                dateWiseFilter();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                frmAddInvoice addInvoice = new frmAddInvoice();
                addInvoice.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static string billID;

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //  MessageBox.Show(dataGridView1.CurrentCell.ColumnIndex.ToString());

                if (e.ColumnIndex == dataGridView1.Columns["editLink"].Index)
                {
                    frmAddInvoice.isEdit = true;
                    frmAddInvoice.invoiceID = dataGridView1.CurrentRow.Cells["Bill ID"].Value.ToString();
                    frmAddInvoice editInvoice = new frmAddInvoice();
                    editInvoice.ShowDialog();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Methods Starts Here:
        public void fetchAllBills()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_ViewBills";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void todayBills()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @today as date = getdate() select * from vw_ViewBills where[Bill Date] = @today";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void yesterdayBills()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @yesterday as date = DATEADD(DAY,-1,GETDATE()) select * from vw_ViewBills where [Bill Date] = @yesterday";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void thisWeekBills()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @fromWeek as date =  DATEADD(WEEK,-1,GETDATE()) select * from vw_ViewBills where [Bill Date] between @fromWeek and GETDATE()";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void thisMonthBills()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @fromMonth as date = Format(GETDATE(), 'yyyy-MM') + '-01' select * from vw_ViewBills where [Bill Date] between @fromMonth and GETDATE()";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void thisYearBills()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @fromYear as date = Format(GETDATE(), 'yyyy') + '-01-01' select * from vw_ViewBills where [Bill Date] between @fromYear and GETDATE()";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void dateWiseFilter()
        {
            DataTable dt = new DataTable();
            dt.Clear();
            MainClass.dbConnection.Open();
            string qry = "select * from vw_ViewBills where [Bill Date] between '" + fromDate.Text + "' and '" + toDate.Text + "'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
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

        int sum;
        public void totalAmount()
        {
            totalAmounttxt.Clear();

            sum = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                sum += Convert.ToInt32(dataGridView1.Rows[i].Cells["Net Amount"].Value);
            }

            totalAmounttxt.Text = sum.ToString();
        }

    }
}
