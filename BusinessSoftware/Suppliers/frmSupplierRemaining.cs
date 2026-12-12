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
    public partial class frmSupplierRemaining : Form
    {
        public frmSupplierRemaining()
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

        private void frmSupplierRemaining_Load(object sender, EventArgs e)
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

                fetchRemainingList();

                MainClass.styleDataGridView(dataGridView1);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void suppNametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dt.DefaultView.RowFilter = string.Format("Name LIKE '%" + suppNametxt.Text + "%'", suppNametxt.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void fetchRemainingList()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_SupplierRemaining where Name != 'Counter Cash' and [Remaining Balance] > 0";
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

    }
}
