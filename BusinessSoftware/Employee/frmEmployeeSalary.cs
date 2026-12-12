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
    public partial class frmEmployeeSalary : Form
    {
        public frmEmployeeSalary()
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
                fetchEmployees();
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        DataTable dt = new DataTable();

        private void frmEmployeeSalary_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                fetchID();

                dt.Columns.Add("Employee ID", typeof(int));
                dt.Columns.Add("Name", typeof(string));
                dt.Columns.Add("Basic Pay", typeof(int));
                dt.Columns.Add("Allowance", typeof(int));
                dt.Columns.Add("Account Balance", typeof(int));
                dt.Columns.Add("Advance", typeof(int));
                dt.Columns.Add("Total Paid", typeof(int));

                dataGridView1.DataSource = dt;

                fetchEmployees();

                DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
                checkBoxColumn.HeaderText = "Pay";
                checkBoxColumn.Name = "checkBoxPay";
                checkBoxColumn.ValueType = typeof(bool);
                dataGridView1.Columns.Add(checkBoxColumn);

                MainClass.styleDataGridView(dataGridView1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public void fetchID()
        {
            MainClass.dbConnection.Open();
            string qry = "select count(salaryID)+1 as salaryID from tbl_Salary";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            idTxt.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void fetchEmployees()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from tbl_Employee where employeeStatus = 1";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dt.Rows.Add(reader["employeeID"], reader["employeeName"], reader["basicPay"], 0, 0, 0, reader["basicPay"]);
            }
            MainClass.dbConnection.Close();
        }

        public void calculateSalary()
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                int basicPay = Convert.ToInt32(dataGridView1.Rows[i].Cells["Basic Pay"].Value);
                int allowance = Convert.ToInt32(dataGridView1.Rows[i].Cells["Allowance"].Value);
                int accountBalance = Convert.ToInt32(dataGridView1.Rows[i].Cells["Account Balance"].Value);
                int advance = Convert.ToInt32(dataGridView1.Rows[i].Cells["Advance"].Value);
                int totalPay = basicPay + allowance - advance;
                dataGridView1.Rows[i].Cells["Total Paid"].Value = totalPay;
            }
        }

        public void saveSalary()
        {
            MainClass.dbConnection.Open();
            string qry1 = "insert into tbl_Salary values ('" + idTxt.Text + "', '" + payDateDtp.Value.ToString("yyyy-MM-dd") + "', '" + monthCmb.Text + "', 1)";
            SqlCommand cmd1 = new SqlCommand(qry1, MainClass.dbConnection);
            cmd1.ExecuteNonQuery();
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (Convert.ToBoolean(dataGridView1.Rows[i].Cells["checkBoxPay"].Value) == true)
                {
                    string qry2 = "insert into tbl_SalaryDetails values ('" + idTxt.Text + "', '" + dataGridView1.Rows[i].Cells["Employee ID"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Basic Pay"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Allowance"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Advance"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Total Paid"].Value.ToString() + "')";
                    SqlCommand cmd2 = new SqlCommand(qry2, MainClass.dbConnection);
                    cmd2.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Salary Saved.");
            MainClass.dbConnection.Close();
        }

        private void dataGridView1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                calculateSalary();

                //int basicPay = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Basic Pay"].Value);
                //int allowance = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Allowance"].Value);
                //int accountBalance = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Account Balance"].Value);
                //int advance = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Advance"].Value);
                //int totalPay = basicPay + allowance - advance;
                //dataGridView1.CurrentRow.Cells["Total Paid"].Value = totalPay.ToString();
            }
        }

        private void btnPaySalary_Click(object sender, EventArgs e)
        {
            saveSalary();
        }
    }
}
