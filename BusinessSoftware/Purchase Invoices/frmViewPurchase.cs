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
    public partial class frmViewPurchase : Form
    {
        public frmViewPurchase()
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

        private void frmViewPurchase_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                todayPurchase();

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

        private void supplierNametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dt.DefaultView.RowFilter = string.Format("[Supplier Name] LIKE '%" + supplierNametxt.Text + "%'", supplierNametxt.Text);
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
                    fetchAllPurchase();
                    totalAmount();
                }

                else if (filtercmb.SelectedItem.ToString() == "Today")
                {
                    dateWiseVisiblity();
                    todayPurchase();
                    totalAmount();
                }

                else if (filtercmb.SelectedItem.ToString() == "Yesterday")
                {
                    dateWiseVisiblity();
                    yesterdayPurchase();
                    totalAmount();
                }

                else if (filtercmb.SelectedItem.ToString() == "This Week")
                {
                    dateWiseVisiblity();
                    thisWeekPurchase();
                    totalAmount();
                }

                else if (filtercmb.SelectedItem.ToString() == "This Month")
                {
                    dateWiseVisiblity();
                    thisMonthPurchase();
                    totalAmount();
                }

                else if (filtercmb.SelectedItem.ToString() == "This Year")
                {
                    dateWiseVisiblity();
                    thisYearPurchase();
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
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Methods Starts Here:
        public void fetchAllPurchase()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_ViewPurchase";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void todayPurchase()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @today as date = getdate() select * from vw_ViewPurchase where Date = @today";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void yesterdayPurchase()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @yesterday as date = DATEADD(DAY,-1,GETDATE()) select * from vw_ViewPurchase where Date = @yesterday";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void thisWeekPurchase()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @fromWeek as date =  DATEADD(WEEK,-1,GETDATE()) select * from vw_ViewPurchase where Date between @fromWeek and GETDATE()";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void thisMonthPurchase()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @fromMonth as date = Format(GETDATE(), 'yyyy-MM') + '-01' select * from vw_ViewPurchase where Date between @fromMonth and GETDATE()";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void thisYearPurchase()
        {
            MainClass.dbConnection.Open();
            string qry = "declare @fromYear as date = Format(GETDATE(), 'yyyy') + '-01-01' select * from vw_ViewPurchase where Date between @fromYear and GETDATE()";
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
            string qry = "select * from vw_ViewPurchase where Date between '" + fromDate.Text + "' and '" + toDate.Text + "'";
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
