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
    public partial class frmComparativeSalesReport : Form
    {
        public frmComparativeSalesReport()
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

        private void frmComparativeSalesReport_Load(object sender, EventArgs e)
        {
            if (MainClass.dbConnection.State == ConnectionState.Open)
            {
                MainClass.dbConnection.Close();
            }

//            dt.Columns.Add("Description");
            fetchData();

       //     dtColumns();

            MainClass.styleDataGridView(dataGridView1);
        }

        DataTable dt = new DataTable();

        public void dtColumns()
        {
            MainClass.dbConnection.Open();
            string qry = "select distinct QUOTENAME(Format(billDate, 'MMM-yyyy')) as BillDate from tbl_Bill";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dt.Columns.Add(reader["billDate"].ToString());
            }
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();

        }


        public void fetchData()
        {
            MainClass.dbConnection.Open();
            string qry = "EXECUTE sp_ProductsSaleInPivot";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            //SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            //SqlDataReader reader = cmd.ExecuteReader();
            //while (reader.Read())
            //{
            //    dt.Rows.Add(reader["Description"].ToString());
            //}
            MainClass.dbConnection.Close();
        }
    }
}
