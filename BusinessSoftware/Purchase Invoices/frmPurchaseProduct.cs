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
    public partial class frmPurchaseProduct : Form
    {
        public frmPurchaseProduct()
        {
            InitializeComponent();

            suppNametxt.KeyUp += SuppNametxt_KeyUp;
            productNametxt.KeyUp += ProductNametxt_KeyUp;
            discounttxt.KeyUp += Discounttxt_KeyUp;
            this.Click += FrmPurchaseProduct_Click;
        }

        private void SuppNametxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F1)
                {
                    if (supplierPanel.Visible == false)
                    {
                        supplierPanel.Visible = true;
                        panelSuppNametxt.Focus();
                    }
                    else if (supplierPanel.Visible == true)
                    {
                        supplierPanel.Visible = false;
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ProductNametxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F1)
                {
                    if (productPanel.Visible == false)
                    {
                        productPanel.Visible = true;
                        panelProductNametxt.Focus();
                    }
                    else if (productPanel.Visible == true)
                    {
                        productPanel.Visible = false;
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmPurchaseProduct_Click(object sender, EventArgs e)
        {
            try
            {
                supplierPanel.Visible = false;
                productPanel.Visible = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Discounttxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    double discount = Convert.ToDouble(discounttxt.Text) / 100 * Convert.ToDouble(subTotaltxt.Text);
                    double netTotal = Convert.ToDouble(subTotaltxt.Text) - discount;
                    int finalInteger = Convert.ToInt32(netTotal);
                    netTotaltxt.Text = finalInteger.ToString();
                    cashtxt.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        DataTable dt = new DataTable();

        private void frmPurchaseProduct_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                MainClass.validateDate(datetxt);

                datetxt.Value = DateTime.Now;

                fetchID();
                fetchBatchID();
                fetchSuppliers();
                fetchProducts();
                suppNametxt.Focus();

                dt.Columns.Add("Product ID", typeof(int));
                dt.Columns.Add("Product Name", typeof(string));
                dt.Columns.Add("Batch ID", typeof(int));
                dt.Columns.Add("Purchase Rate", typeof(int));
                dt.Columns.Add("Sale Rate", typeof(int));
                dt.Columns.Add("Quantity", typeof(int));
                dt.Columns.Add("Discount", typeof(int));
                dt.Columns.Add("Amount", typeof(int));
                dt.Columns.Add("Expiry Date", typeof(string));

                dataGridView1.DataSource = dt;

                MainClass.styleDataGridView(dataGridView1);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void supplierGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                insertSupplier();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void productsGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                insertProducts();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void supplierGridView_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    insertSupplier();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void productsGridView_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    insertProducts();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                int index = dataGridView1.CurrentRow.Index;
                dataGridView1.Rows.RemoveAt(index);
                totalAmount();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panelProductNametxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Down)
                {
                    productsGridView.Focus();
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    productPanel.Visible = false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panelSuppNametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                suppliersDt.DefaultView.RowFilter = string.Format("Name LIKE '%" + panelSuppNametxt.Text + "%'", panelSuppNametxt.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panelSuppNametxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Down)
                {
                    supplierGridView.Focus();
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    supplierPanel.Visible = false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panelProductNametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                productsDt.DefaultView.RowFilter = string.Format("Name LIKE '%" + panelProductNametxt.Text + "%'", panelProductNametxt.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ********** Methods Starts Here: **********
        DataTable suppliersDt = new DataTable();
        public void fetchSuppliers()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_SupplierRemaining";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(suppliersDt);
            supplierGridView.DataSource = suppliersDt;
            MainClass.dbConnection.Close();
        }

        DataTable productsDt = new DataTable();
        public void fetchProducts()
        {
            MainClass.dbConnection.Open();
            string qry = "select ID, [Name], Category, [Purchase Rate], [Sale Rate], [Available Stock] from vw_Products";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(productsDt);
            productsGridView.DataSource = productsDt;
            MainClass.dbConnection.Close();
        }

        public void fetchID()
        {
            MainClass.dbConnection.Open();
            string qry = "select count(purchaseID)+1 from tbl_Purchase";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            purchaseidtxt.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void fetchBatchID()
        {
            MainClass.dbConnection.Open();
            string qry = "select isnull(max(batchID),0)+1 as BatchID from tbl_PurchaseDetails";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            batchTxt.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void totalAmount()
        {
            int sum = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                sum += Convert.ToInt32(dataGridView1.Rows[i].Cells["Amount"].Value);
            }
            netTotaltxt.Text = subTotaltxt.Text = sum.ToString();
        }

        public void savePurchase()
        {
            MainClass.dbConnection.Open();
            string qry = "insert into tbl_Purchase values ('" + purchaseidtxt.Text + "', '" + suppIdtxt.Text + "', '" + datetxt.Value.ToString("yyyy-MM-dd hh:mm:ss") + "', '" + discounttxt.Text + "', '" + netTotaltxt.Text + "', '" + cashtxt.Text + "', 'Purchased Amount', 1)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                string qry2 = "insert into tbl_PurchaseDetails values ('" + purchaseidtxt.Text + "', '" + dataGridView1.Rows[i].Cells["Product ID"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Batch ID"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Purchase Rate"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Sale Rate"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Quantity"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Discount"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Expiry Date"].Value.ToString() + "')";
                SqlCommand cmd2 = new SqlCommand(qry2, MainClass.dbConnection);
                cmd2.ExecuteNonQuery();
            }

            MessageBox.Show("Products Purchased.");
            MainClass.dbConnection.Close();
        }

        public void insertSupplier()
        {
            suppIdtxt.Text = supplierGridView.CurrentRow.Cells[0].Value.ToString();
            suppNametxt.Text = supplierGridView.CurrentRow.Cells[1].Value.ToString();
            phonetxt.Text = supplierGridView.CurrentRow.Cells[2].Value.ToString();
            addresstxt.Text = supplierGridView.CurrentRow.Cells[3].Value.ToString();
            balancetxt.Text = supplierGridView.CurrentRow.Cells[4].Value.ToString();
            supplierPanel.Visible = false;
            productNametxt.Focus();
        }

        public void insertProducts()
        {
            productIdtxt.Text = productsGridView.CurrentRow.Cells[0].Value.ToString();
            productNametxt.Text = productsGridView.CurrentRow.Cells[1].Value.ToString();
            purchaseRatetxt.Text = productsGridView.CurrentRow.Cells[3].Value.ToString();
            saleRatetxt.Text = productsGridView.CurrentRow.Cells[4].Value.ToString();
            stocktxt.Text = productsGridView.CurrentRow.Cells[5].Value.ToString();
            productPanel.Visible = false;
            qtytxt.Focus();
        }

        bool check = false;
        int row = 0;

        public void addProduct()
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (productIdtxt.Text == dataGridView1.Rows[i].Cells["Product ID"].Value.ToString())
                {
                    check = true;
                    row = i;
                }
            }

            if (check == false)
            {
                dt.Rows.Add(productIdtxt.Text, productNametxt.Text, batchTxt.Text, purchaseRatetxt.Text, saleRatetxt.Text, qtytxt.Text, discountProducttxt.Text, amounttxt.Text, expiryDateTxt.Value.ToString("yyyy-MM-dd"));
                productIdtxt.Text = productNametxt.Text = purchaseRatetxt.Text = saleRatetxt.Text = stocktxt.Text = qtytxt.Text = amounttxt.Text = "";
                discountProducttxt.Text = "0";
                totalAmount();
                productNametxt.Focus();
            }
            else
            {
                int qty = Convert.ToInt32(dataGridView1.Rows[row].Cells[4].Value);
                qty += Convert.ToInt32(qtytxt.Text);
                dataGridView1.Rows[row].Cells["Quantity"].Value = qty.ToString();

                int amount = Convert.ToInt32(dataGridView1.Rows[row].Cells[6].Value);
                amount += Convert.ToInt32(amounttxt.Text);
                dataGridView1.Rows[row].Cells["Amount"].Value = amount.ToString();

                productIdtxt.Text = productNametxt.Text = purchaseRatetxt.Text = saleRatetxt.Text = stocktxt.Text = qtytxt.Text = amounttxt.Text = "";
                discountProducttxt.Text = "0";
                totalAmount();
                productNametxt.Focus();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            savePurchase();
            try
            {
                fetchProducts();
                btnSave.Enabled = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void amounttxt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                addProduct();
                int batchID = Convert.ToInt32(batchTxt.Text);
                batchID++;
                batchTxt.Text = batchID.ToString();
            }
            try
            {

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                suppIdtxt.Text = suppNametxt.Text = phonetxt.Text = addresstxt.Text = balancetxt.Text = "";
                subTotaltxt.Text = netTotaltxt.Text = cashtxt.Text = remainingtxt.Text = "";
                dt.Clear();
                fetchID();
                btnSave.Enabled = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void discountProducttxt_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    int amount = Convert.ToInt32(amounttxt.Text) - Convert.ToInt32(discountProducttxt.Text);
                    amounttxt.Text = amount.ToString();
                    amounttxt.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cashtxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    int remaining = Convert.ToInt32(netTotaltxt.Text) - Convert.ToInt32(cashtxt.Text);
                    remainingtxt.Text = remaining.ToString();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void qtytxt_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (MainClass.numberPattern.IsMatch(qtytxt.Text))
                    {
                        int amount = Convert.ToInt32(purchaseRatetxt.Text) * Convert.ToInt32(qtytxt.Text);
                        amounttxt.Text = amount.ToString();
                        discountProducttxt.Focus();
                    }
                    else
                    {
                        errorProvider1.SetError(this.qtytxt, "Please Add Quantity");
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
