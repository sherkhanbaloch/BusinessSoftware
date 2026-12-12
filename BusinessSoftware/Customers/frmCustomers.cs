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
    public partial class frmCustomers : Form
    {
        public frmCustomers()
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
                fetchCustomers();
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void frmCustomers_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                fetchCustomers();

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

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                frmAddCustomer addCustomers = new frmAddCustomer();
                addCustomers.ShowDialog();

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
                fetchCustomers();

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
                    frmAddCustomer addCustomer = new frmAddCustomer();
                    addCustomer.Text = "Update Existing Customer";
                    addCustomer.label1.Text = "Update Existing Customer";
                    addCustomer.idtxt.Text = dataGridView1.CurrentRow.Cells["ID"].Value.ToString();
                    addCustomer.nametxt.Text = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
                    addCustomer.phonetxt.Text = dataGridView1.CurrentRow.Cells["Phone"].Value.ToString();
                    addCustomer.addresstxt.Text = dataGridView1.CurrentRow.Cells["Address"].Value.ToString();
                    addCustomer.openBalancetxt.Text = dataGridView1.CurrentRow.Cells["Opening Balance"].Value.ToString();
                    addCustomer.maxCredittxt.Text = dataGridView1.CurrentRow.Cells["Max Credit"].Value.ToString();
                    addCustomer.btnUpdate.Enabled = true;
                    addCustomer.btnSave.Enabled = false;
                    addCustomer.ShowDialog();
                }

                else if (e.ColumnIndex == dataGridView1.Columns["deleteLink"].Index)
                {
                    DialogResult a = MessageBox.Show("Do you want to delete this customer?", "Delete Customer", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (a == DialogResult.Yes)
                    {
                        deleteCustomer();
                        dt.Clear();
                        fetchCustomers();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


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

        DataTable dt = new DataTable();

        public void fetchCustomers()
        {
            MainClass.dbConnection.Open();
            string qry = "select customerID as ID, customerName as Name, customerPhone as Phone, customerAddress as Address, openingBalance as 'Opening Balance', maxcredit as 'Max Credit' from tbl_customers where customerStatus = 1";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void deleteCustomer()
        {
            MainClass.dbConnection.Open();
            string qry = "update tbl_customers set customerStatus = 0 where customerID = '" + dataGridView1.CurrentRow.Cells["ID"].Value.ToString() + "'";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Customer Deleted successfuly.");
            MainClass.dbConnection.Close();
        }

    }
}
