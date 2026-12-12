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
    public partial class frmEmployeeAttendance : Form
    {
        public frmEmployeeAttendance()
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

        private void frmEmployeeAttendance_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                fetchID();

                MainClass.validateDate(attendanceDatetxt);

                attendanceDatetxt.Value = DateTime.Now;

                fetchEmployees();

                DataGridViewCheckBoxColumn checkBoxPresent = new DataGridViewCheckBoxColumn();
                checkBoxPresent.HeaderText = "Present";
                checkBoxPresent.Name = "checkBoxPresent";
                checkBoxPresent.ValueType = typeof(bool);
                checkBoxPresent.FalseValue = false;
                checkBoxPresent.TrueValue = true;
                dataGridView1.Columns.Add(checkBoxPresent);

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
            string qry = "select count(attendanceID)+1 as ID from tbl_Attendance";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            attendaceIDtxt.Text = dt.Rows[0]["ID"].ToString();
            MainClass.dbConnection.Close();
        }
        public void fetchEmployees()
        {
            MainClass.dbConnection.Open();
            string qry = "select employeeID as ID, employeeName as Name, employeeCNIC as CNIC, employeePhone as Phone, employeeAddress as Address from tbl_Employee where employeeStatus = 1";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void addAttendance()
        {
            MainClass.dbConnection.Open();
            string qry = "insert into tbl_Attendance values ('" + attendaceIDtxt.Text + "', '" + attendanceDatetxt.Value.ToString("yyyy-MM-dd") + "')";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (Convert.ToBoolean(dataGridView1.Rows[i].Cells["checkBoxPresent"].Value) == true)
                {
                    string qry2 = "insert into tbl_AttendanceDetails values ('" + attendaceIDtxt.Text + "', '" + dataGridView1.Rows[i].Cells["ID"].Value.ToString() + "')";
                    SqlCommand cmd2 = new SqlCommand(qry2, MainClass.dbConnection);
                    cmd2.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Attendace Saved.");
            MainClass.dbConnection.Close();
        }

        int total = 0;
        int present = 0;
        int absent = 0;
        public void calculatePresentAbsent()
        {
            // Method 01



            // Method 02
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                total++;

                if (Convert.ToBoolean(row.Cells["checkBoxPresent"].Value).ToString().Equals("True"))
                {
                    present++;
                }
                else if (Convert.ToBoolean(row.Cells["checkBoxPresent"].Value).ToString().Equals("False"))
                {
                    absent++;
                }
            }
            //presenttxt.Text = present.ToString();
            //absenttxt.Text = absent.ToString();
            //MessageBox.Show("Total: " + total + "\n" + " Present: " + total + "\n" + " Absent: " + total);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == dataGridView1.Columns["checkBoxPresent"].Index)
                {
                    if (Convert.ToBoolean(dataGridView1.CurrentRow.Cells["checkBoxPresent"].Value) == false)
                    {
                        dataGridView1.CurrentRow.Cells["Name"].Style.BackColor = Color.Green;
                        dataGridView1.CurrentRow.Cells["Name"].Style.ForeColor = Color.White;
                    }
                    else if (Convert.ToBoolean(dataGridView1.CurrentRow.Cells["checkBoxPresent"].Value) == true)
                    {
                        dataGridView1.CurrentRow.Cells["Name"].Style.BackColor = Color.White;
                        dataGridView1.CurrentRow.Cells["Name"].Style.ForeColor = Color.Black;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSaveAttendance_Click(object sender, EventArgs e)
        {
            addAttendance();
            dt.Clear();
            fetchID();
            fetchEmployees();
        }
    }
}
