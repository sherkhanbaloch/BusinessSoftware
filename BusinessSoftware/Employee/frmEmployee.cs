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
    public partial class frmEmployee : Form
    {
        public frmEmployee()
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

        private void frmEmployee_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                fetchEmployees();

                MainClass.styleDataGridView(dataGridView1);

                DataGridViewLinkColumn updateLink = new DataGridViewLinkColumn();
                updateLink.Name = "updateLink";
                updateLink.HeaderText = "Update";
                updateLink.Text = "Update";
                updateLink.LinkBehavior = LinkBehavior.HoverUnderline;
                updateLink.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                updateLink.LinkColor = Color.Blue;
                updateLink.VisitedLinkColor = Color.Blue;
                updateLink.UseColumnTextForLinkValue = true;
                dataGridView1.Columns.Add(updateLink);

                DataGridViewLinkColumn deleteLink = new DataGridViewLinkColumn();
                deleteLink.Name = "deleteLink";
                deleteLink.HeaderText = "Delete";
                deleteLink.Text = "Delete";
                deleteLink.LinkBehavior = LinkBehavior.HoverUnderline;
                deleteLink.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                deleteLink.LinkColor = Color.Red;
                deleteLink.VisitedLinkColor = Color.Red;
                deleteLink.UseColumnTextForLinkValue = true;
                dataGridView1.Columns.Add(deleteLink);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            try
            {
                frmAddEmployee addEmployees = new frmAddEmployee();
                addEmployees.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                dt.Clear();
                fetchEmployees();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //  MessageBox.Show(dataGridView1.CurrentCell.ColumnIndex.ToString());

                if (e.ColumnIndex == dataGridView1.Columns["updateLink"].Index)
                {
                    frmAddEmployee addEmployee = new frmAddEmployee();
                    addEmployee.Text = "Update Existing Employee";
                    addEmployee.label1.Text = "Update Existing Employee";
                    addEmployee.idtxt.Text = dataGridView1.CurrentRow.Cells["ID"].Value.ToString();
                    addEmployee.nametxt.Text = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
                    addEmployee.cnicTxt.Text = dataGridView1.CurrentRow.Cells["CNIC"].Value.ToString();
                    addEmployee.phonetxt.Text = dataGridView1.CurrentRow.Cells["Phone"].Value.ToString();
                    addEmployee.addresstxt.Text = dataGridView1.CurrentRow.Cells["Address"].Value.ToString();
                    addEmployee.btnUpdate.Enabled = true;
                    addEmployee.btnSave.Enabled = false;
                    addEmployee.ShowDialog();
                }

                else if (e.ColumnIndex == dataGridView1.Columns["deleteLink"].Index)
                {
                    DialogResult a = MessageBox.Show("Do you want to delete this employee?", "Delete Employe", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (a == DialogResult.Yes)
                    {
                        deleteEmployee();
                        dt.Clear();
                        fetchEmployees();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        DataTable dt = new DataTable();

        public void fetchEmployees()
        {
            MainClass.dbConnection.Open();
            string qry = "select employeeID as ID, employeeName as Name, employeeCNIC as CNIC, employeePhone as Phone, basicPay as 'Basic Pay', dateofJoining as 'Joining Date', employeeAddress as Address from tbl_Employee where employeeStatus = 1";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void deleteEmployee()
        {
            MainClass.dbConnection.Open();
            string qry = "update tbl_Employee set employeeStatus = 0 where employeeID = '" + dataGridView1.CurrentRow.Cells["ID"].Value.ToString() + "'";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Customer Deleted successfuly.");
            MainClass.dbConnection.Close();
        }
    }
}
