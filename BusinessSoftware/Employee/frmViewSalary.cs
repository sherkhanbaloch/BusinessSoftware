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
    public partial class frmViewSalary : Form
    {
        public frmViewSalary()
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

        private void frmViewSalary_Load(object sender, EventArgs e)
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
            string qry = "select * from vw_ViewSalary where [Pay Date] = '" + dateTimePicker1.Value.ToString("MMM-yyyy") + "'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        private void btnViewSalary_Click(object sender, EventArgs e)
        {
            dt.Clear();
            fetchAttendance();
        }
    }
}
