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
    public partial class frmSuppliers : Form
    {
        public frmSuppliers()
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

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                frmAddSuppliers addSupplier = new frmAddSuppliers();
                addSupplier.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void frmSuppliers_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                fetchSuppliers();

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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                dt.Clear();
                fetchSuppliers();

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
                    frmAddSuppliers addSuppliers = new frmAddSuppliers();
                    addSuppliers.Text = "Update Existing Supplier";
                    addSuppliers.label1.Text = "Update Existing Supplier";
                    addSuppliers.idtxt.Text = dataGridView1.CurrentRow.Cells["ID"].Value.ToString();
                    addSuppliers.nametxt.Text = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
                    addSuppliers.companyCmb.Text = dataGridView1.CurrentRow.Cells["Company"].Value.ToString();
                    addSuppliers.phonetxt.Text = dataGridView1.CurrentRow.Cells["Phone"].Value.ToString();
                    addSuppliers.addresstxt.Text = dataGridView1.CurrentRow.Cells["Address"].Value.ToString();
                    addSuppliers.openBalancetxt.Text = dataGridView1.CurrentRow.Cells["Opening Balance"].Value.ToString();
                    addSuppliers.btnUpdate.Enabled = true;
                    addSuppliers.btnSave.Enabled = false;
                    addSuppliers.ShowDialog();
                }

                else if (e.ColumnIndex == dataGridView1.Columns["deleteLink"].Index)
                {
                    DialogResult a = MessageBox.Show("Do you want to delete this Supplier?", "Delete Supplier", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (a == DialogResult.Yes)
                    {
                        deleteSupplier();
                        dt.Clear();
                        fetchSuppliers();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        DataTable dt = new DataTable();
        public void fetchSuppliers()
        {
            MainClass.dbConnection.Open();
            string qry = "select s.supplierID as ID, s.supplierName as Name, c.companyName as Company, s.supplierPhone as Phone, s.supplierAddress as Address, s.openingBalance as [Opening Balance] from tbl_Suppliers as s inner join tbl_Company as c on c.companyID = s.companyID where s.supplierStatus = 1";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void deleteSupplier()
        {
            MainClass.dbConnection.Open();
            string qry = "update tbl_Suppliers set supplierStatus = 0 where supplierID = '" + dataGridView1.CurrentRow.Cells[2].Value.ToString() + "'";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Supplier Deleted successfuly.");
            MainClass.dbConnection.Close();
        }

        private void supplierNametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dt.DefaultView.RowFilter = string.Format("Name LIKE '%" + supplierNametxt.Text + "%'", supplierNametxt.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
