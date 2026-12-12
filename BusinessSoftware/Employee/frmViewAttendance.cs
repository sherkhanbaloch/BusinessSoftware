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
    public partial class frmViewAttendance : Form
    {
        public frmViewAttendance()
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


        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            dt.Clear();
            fetchAttendance();
        }
        DataTable dt = new DataTable();
        private void frmViewAttendance_Load(object sender, EventArgs e)
        {
            if (MainClass.dbConnection.State == ConnectionState.Open)
            {
                MainClass.dbConnection.Close();
            }

            MainClass.styleDataGridView(dataGridView1);
        }

        public void fetchAttendance()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_ViewAttendance where Date = '" + dateTimePicker1.Value.ToString("dd-MMM-yyyy") + "'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }
    }
}
