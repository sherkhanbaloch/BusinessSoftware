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
    public partial class frmProducts : Form
    {
        public frmProducts()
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
        private void frmProducts_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                fetchProducts();

                dataGridView1.Columns["categoryID"].Visible = false;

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

        private void btnAddProducts_Click(object sender, EventArgs e)
        {
            try
            {
                frmAddProducts addProducts = new frmAddProducts();
                addProducts.ShowDialog();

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
                fetchProducts();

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
                    frmAddProducts addProducts = new frmAddProducts();
                    addProducts.Text = "Update Existing Product";
                    addProducts.label1.Text = "Update Existing Product";
                    addProducts.idtxt.Text = dataGridView1.CurrentRow.Cells["ID"].Value.ToString();
                    addProducts.nametxt.Text = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
                    addProducts.barCodetxt.Text = dataGridView1.CurrentRow.Cells["Bar Code"].Value.ToString();
                    //addProducts = dataGridView1.CurrentRow.Cells["CategoryID"].Value.ToString();
                    addProducts.categoryCmb.Text = dataGridView1.CurrentRow.Cells["Category"].Value.ToString();
                    addProducts.purchaseRatetxt.Text = dataGridView1.CurrentRow.Cells["Purchase Rate"].Value.ToString();
                    addProducts.saleratetxt.Text = dataGridView1.CurrentRow.Cells["Sale Rate"].Value.ToString();
                    addProducts.openingStocktxt.Text = dataGridView1.CurrentRow.Cells["Opening Stock"].Value.ToString();
                    addProducts.categoryID = dataGridView1.CurrentRow.Cells["categoryid"].Value.ToString();
                    addProducts.btnUpdate.Enabled = true;
                    addProducts.btnSave.Enabled = false;
                    addProducts.ShowDialog();
                }

                else if (e.ColumnIndex == dataGridView1.Columns["deleteLink"].Index)
                {
                    DialogResult a = MessageBox.Show("Do you want to delete this product?", "Delete Product", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (a == DialogResult.Yes)
                    {
                        deleteProduct();
                        dt.Clear();
                        fetchProducts();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void productnametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dt.DefaultView.RowFilter = string.Format("Name LIKE '%" + productnametxt.Text + "%'", productnametxt.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        DataTable dt = new DataTable();
        public void fetchProducts()
        {
            MainClass.dbConnection.Open();
            string qry = "select p.productId as ID, p.productName as [Name], p.barCode as 'Bar Code',  c.CategoryID, c.categoryName as Category, p.purchaseRate as [Purchase Rate], p.saleRate as [Sale Rate], p.openingStock as [Opening Stock] from tbl_Products as p inner join tbl_Category as c on c.categoryID = p.categoryID where p.productStatus = 1";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void deleteProduct()
        {
            MainClass.dbConnection.Open();
            string qry = "update tbl_Products set productStatus = 0 where productID = '" + dataGridView1.CurrentRow.Cells[2].Value.ToString() + "'";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Product Deleted successfuly.");
            MainClass.dbConnection.Close();
        }

    }
}
