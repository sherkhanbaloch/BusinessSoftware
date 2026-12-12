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
    public partial class frmCustomerRemainingBalance : Form
    {
        public frmCustomerRemainingBalance()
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

        private void frmCustomerCredit_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                dt.Columns.Add("Sr No", typeof(int));
                dt.Columns.Add("ID", typeof(int));
                dt.Columns.Add("Name", typeof(string));
                dt.Columns.Add("Phone", typeof(string));
                dt.Columns.Add("Address", typeof(string));
                dt.Columns.Add("Remaining Balance", typeof(int));

                dataGridView1.DataSource = dt;

                //dataGridView1.Columns.Add("SrNo", "Sr No");
                //dataGridView1.Columns.Add("ID", "ID");
                //dataGridView1.Columns.Add("Name", "Name");
                //dataGridView1.Columns.Add("Phone", "Phone");
                //dataGridView1.Columns.Add("Address", "Address");
                //dataGridView1.Columns.Add("RemainingBalance", "Remaining Balance");

                fetchRemainingList();

                MainClass.styleDataGridView(dataGridView1);

                totalAmount();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public void fetchRemainingList()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CustomerRemaining where Name != 'Counter Cash' and [Remaining Balance] > 0";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            int srNo = 0;
            while (reader.Read())
            {
                srNo++;
                dt.Rows.Add(srNo, reader["ID"], reader["Name"], reader["Phone"], reader["Address"], reader["Remaining Balance"]);
            }
            MainClass.dbConnection.Close();
        }

        private void custnametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dt.DefaultView.RowFilter = string.Format("Name LIKE '%" + custnametxt.Text + "%'", custnametxt.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void totalAmount()
        {
            int sum = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                sum += Convert.ToInt32(dataGridView1.Rows[i].Cells["Remaining Balance"].Value);
            }

            totalAmounttxt.Text = sum.ToString();
        }

        private void btnReceiveBalance_Click(object sender, EventArgs e)
        {

        }
    }
}
