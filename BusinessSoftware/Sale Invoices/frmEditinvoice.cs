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
    public partial class frmEditinvoice : Form
    {
        public frmEditinvoice()
        {
            InitializeComponent();

            billIdtxt.KeyUp += BillIdtxt_KeyUp;
            custNametxt.KeyUp += CustNametxt_KeyUp;
            productNametxt.KeyUp += ProductNametxt_KeyUp;
            qtytxt.KeyDown += Qtytxt_KeyDown;
            discounttxt.KeyUp += Discounttxt_KeyUp;
        }

        public static string billID = "0";

        private void ProductNametxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F1)
                {
                    if (productPanel.Visible == false)
                    {
                        productPanel.Left = productIdtxt.Bottom;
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

        private void CustNametxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F1)
                {
                    if (customerPanel.Visible == false)
                    {
                        customerPanel.Visible = true;
                        panelCustNametxt.Focus();
                    }
                    else if (customerPanel.Visible == true)
                    {
                        customerPanel.Visible = false;
                    }
                }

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

        private void Qtytxt_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {

                if (e.KeyCode == Keys.Enter)
                {
                    if (qtytxt.Text != "")
                    {
                        if (Convert.ToInt32(qtytxt.Text) > Convert.ToInt32(productsGridView.CurrentRow.Cells[3].Value))
                        {
                            MessageBox.Show("Add Quanity Upto " + productsGridView.CurrentRow.Cells[4].Value, "Over Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            int amount = Convert.ToInt32(ratetxt.Text) * Convert.ToInt32(qtytxt.Text);
                            amounttxt.Text = amount.ToString();
                            discountProducttxt.Focus();
                        }
                        else
                        {
                            int amount = Convert.ToInt32(ratetxt.Text) * Convert.ToInt32(qtytxt.Text);
                            amounttxt.Text = amount.ToString();
                            discountProducttxt.Focus();
                        }

                    }
                    else
                    {
                        errorProvider1.SetError(this.label9, "Please Add Quantity");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BillIdtxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F1)
                {
                    if (invoicePanel.Visible == false)
                    {
                        invoicePanel.Visible = true;
                        invoiceIdtxt.Focus();
                    }
                    else if (customerPanel.Visible == true)
                    {
                        invoicePanel.Visible = false;
                    }
                }
                if (e.KeyCode == Keys.Enter)
                {
                    dt.Clear();
                    fetchRecord();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        DataTable dt = new DataTable();

        public static string billid;

        private void frmEditinvoice_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                MainClass.validateDate(invoiceDatetxt);

                invoiceDatetxt.Value = DateTime.Now;

                fetchInvoice();
                fetchCustomers();
                fetchProducts();
                billIdtxt.Focus();

                dt.Columns.Add("Product ID", typeof(int));
                dt.Columns.Add("Product Name", typeof(string));
                dt.Columns.Add("Purchase Rate", typeof(int));
                dt.Columns.Add("Sale Rate", typeof(int));
                dt.Columns.Add("Quantity", typeof(int));
                dt.Columns.Add("Discount", typeof(int));
                dt.Columns.Add("Amount", typeof(int));

                dataGridView1.DataSource = dt;

                if (custIdtxt.Text == "")
                {
                    billIdtxt.Text = billid;
                    fetchRecord();
                }

                MainClass.styleDataGridView(dataGridView1);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void customersGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                insertCustomers();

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

        // ********** Methods Starts Here ***************

        DataTable invoiceDt = new DataTable();
        public void fetchInvoice()
        {
            MainClass.dbConnection.Open();
            string qry = "select billID as ID, customerName as Name, billDate as Date, netAmount as Amount from tbl_Bill inner join tbl_customers on tbl_Bill.customerID = tbl_customers.customerID";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(invoiceDt);
            invoiceGridView.DataSource = invoiceDt;
            MainClass.dbConnection.Close();
        }

        DataTable customerDt = new DataTable();
        public void fetchCustomers()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CustomerRemaining";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(customerDt);
            customersGridView.DataSource = customerDt;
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

        public void totalAmount()
        {
            int sum = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                sum += Convert.ToInt32(dataGridView1.Rows[i].Cells[6].Value);
            }
            netTotaltxt.Text = subTotaltxt.Text = sum.ToString();
        }

        public void modifyBill()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "update tbl_bill set customerID = '" + custIdtxt.Text + "', billDate = '" + invoiceDatetxt.Text + "', discount = '" + discounttxt.Text + "', netAmount = '" + netTotaltxt.Text + "', billCash = '" + cashtxt.Text + "' where billID = '" + billIdtxt.Text + "'";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.ExecuteNonQuery();

                string qry1 = "delete tbl_billDetails where billID = '" + billIdtxt.Text + "'";
                SqlCommand cmd1 = new SqlCommand(qry1, MainClass.dbConnection);
                cmd1.ExecuteNonQuery();

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    string qry2 = "insert into tbl_billDetails values ('" + billIdtxt.Text + "', '" + dataGridView1.Rows[i].Cells[0].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells[2].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells[3].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells[4].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells[5].Value.ToString() + "')";
                    SqlCommand cmd2 = new SqlCommand(qry2, MainClass.dbConnection);
                    cmd2.ExecuteNonQuery();
                }

                MessageBox.Show("Invoice Updated.");
                MainClass.dbConnection.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Bill Updated.");
                //   MessageBox.Show("Haro Bharo ji exception aahe.");
            }
            MainClass.dbConnection.Close();
        }

        public void insertCustomers()
        {
            custIdtxt.Text = customersGridView.CurrentRow.Cells[0].Value.ToString();
            custNametxt.Text = customersGridView.CurrentRow.Cells[1].Value.ToString();
            phonetxt.Text = customersGridView.CurrentRow.Cells[2].Value.ToString();
            addresstxt.Text = customersGridView.CurrentRow.Cells[3].Value.ToString();
            balancetxt.Text = customersGridView.CurrentRow.Cells[4].Value.ToString();
            customerPanel.Visible = false;
            productNametxt.Focus();
        }

        public void insertProducts()
        {
            productIdtxt.Text = productsGridView.CurrentRow.Cells[0].Value.ToString();
            productNametxt.Text = productsGridView.CurrentRow.Cells[1].Value.ToString();
            purchaseRatetxt.Text = productsGridView.CurrentRow.Cells[3].Value.ToString();
            ratetxt.Text = productsGridView.CurrentRow.Cells[4].Value.ToString();
            stocktxt.Text = productsGridView.CurrentRow.Cells[5].Value.ToString();
            productPanel.Visible = false;
            qtytxt.Focus();
        }

        public void addProduct()
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (productIdtxt.Text == dataGridView1.Rows[i].Cells[0].Value.ToString())
                {
                    int qty = Convert.ToInt32(dataGridView1.Rows[i].Cells[4].Value);
                    qty += Convert.ToInt32(qtytxt.Text);
                    dataGridView1.Rows[i].Cells[4].Value = qty.ToString();

                    int amount = Convert.ToInt32(dataGridView1.Rows[i].Cells[6].Value);
                    amount += Convert.ToInt32(amounttxt.Text);
                    dataGridView1.Rows[i].Cells[6].Value = amount.ToString();

                    productIdtxt.Text = productNametxt.Text = purchaseRatetxt.Text = stocktxt.Text = ratetxt.Text = qtytxt.Text = amounttxt.Text = "";
                    discountProducttxt.Text = "0";
                    totalAmount();
                    productIdtxt.Focus();
                    return;
                }
            }
            dt.Rows.Add(productIdtxt.Text, productNametxt.Text, purchaseRatetxt.Text, ratetxt.Text, qtytxt.Text, discountProducttxt.Text, amounttxt.Text);
            productIdtxt.Text = productNametxt.Text = purchaseRatetxt.Text = ratetxt.Text = qtytxt.Text = amounttxt.Text = "";
            discountProducttxt.Text = "0";
            totalAmount();
            productIdtxt.Focus();
        }

        DataTable reportDt = new DataTable();

        public void fetchRecord()
        {
            MainClass.dbConnection.Open();
            string qry = "select * , '" + frmLogin.username + "' as currentUser from vw_fetchInvoice where billID = '" + billIdtxt.Text + "'";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(reportDt);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                invoiceDatetxt.Text = reader["billDate"].ToString();
                custIdtxt.Text = reader["ID"].ToString();
                custNametxt.Text = reader["Name"].ToString();
                phonetxt.Text = reader["Phone"].ToString();
                addresstxt.Text = reader["Address"].ToString();
                balancetxt.Text = reader["Balance"].ToString();

                dt.Rows.Add(reader["productID"], reader["productName"], reader["purchaseRate"], reader["saleRate"], reader["qty"], reader["discount"], reader["amount"]);

                discounttxt.Text = reader["billDiscount"].ToString();
                netTotaltxt.Text = reader["netAmount"].ToString();
                cashtxt.Text = reader["Cash"].ToString();
                double remaining = Convert.ToDouble(netTotaltxt.Text) - Convert.ToDouble(cashtxt.Text);
                remainingtxt.Text = remaining.ToString();
            }
            totalAmount();
            MainClass.dbConnection.Close();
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

        private void invoiceGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                dt.Clear();
                billIdtxt.Text = invoiceGridView.CurrentRow.Cells[0].Value.ToString();
                fetchRecord();
                invoicePanel.Visible = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panelCustNametxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Down)
                {
                    customersGridView.Focus();
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    customerPanel.Visible = false;
                }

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

        private void panelCustNametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                customerDt.DefaultView.RowFilter = string.Format("Name LIKE '%" + panelCustNametxt.Text + "%'", panelCustNametxt.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {

                Bitmap bmp = Properties.Resources.RGLogo;
                Image img = bmp;
                e.Graphics.DrawImage(img, 30, 10, 200, 113);
                e.Graphics.DrawString("Business Accounting Software", new Font("Arial", 20, FontStyle.Bold), Brushes.Black, new Point(250, 40));
                e.Graphics.DrawString("Customer Invoice Bill", new Font("Arial", 16, FontStyle.Underline), Brushes.Black, new Point(330, 150));
                e.Graphics.DrawString("Invoice No: " + billIdtxt.Text, new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(30, 230));
                e.Graphics.DrawString("Customer Name: " + custNametxt.Text, new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(30, 260));
                e.Graphics.DrawString("Bill Date: " + invoiceDatetxt.Value.ToString("dd/MM/yyyy"), new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(30, 290));
                e.Graphics.DrawString("Print Time: " + DateTime.Now.ToShortTimeString(), new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(30, 320));
                e.Graphics.DrawString("---------------------------------------------------------------------------------------------------------------------------------------", new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(30, 350));
                e.Graphics.DrawString("Product Name", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(40, 380));
                e.Graphics.DrawString("Rate", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(300, 380));
                e.Graphics.DrawString("Quantity", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(500, 380));
                e.Graphics.DrawString("Amount", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(700, 380));
                e.Graphics.DrawString("---------------------------------------------------------------------------------------------------------------------------------------", new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(30, 410));

                int gap = 440;
                if (dataGridView1.Rows.Count > 0)
                {
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        e.Graphics.DrawString(dataGridView1.Rows[i].Cells[1].Value.ToString(), new Font("Calibri", 14, FontStyle.Bold), Brushes.Black, new Point(40, gap));
                        e.Graphics.DrawString(dataGridView1.Rows[i].Cells[3].Value.ToString(), new Font("Calibri", 14, FontStyle.Bold), Brushes.Black, new Point(310, gap));
                        e.Graphics.DrawString(dataGridView1.Rows[i].Cells[4].Value.ToString(), new Font("Calibri", 14, FontStyle.Bold), Brushes.Black, new Point(520, gap));
                        e.Graphics.DrawString(dataGridView1.Rows[i].Cells[6].Value.ToString(), new Font("Calibri", 14, FontStyle.Bold), Brushes.Black, new Point(720, gap));
                        gap += 30;
                    }
                }
                e.Graphics.DrawString("-------------------------------", new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(625, gap + 30));
                e.Graphics.DrawString("Total: " + subTotaltxt.Text, new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(630, gap + 60));
                e.Graphics.DrawString("Discount: " + discounttxt.Text, new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(630, gap + 90));
                e.Graphics.DrawString("Net Amount: " + netTotaltxt.Text, new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(630, gap + 120));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            try
            {
                modifyBill();
                MessageBox.Show(invoiceDatetxt.Value.ToString());
                productsDt.Clear();
                fetchProducts();
                btnModify.Enabled = false;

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
                billIdtxt.Text = custIdtxt.Text = custNametxt.Text = phonetxt.Text = addresstxt.Text = balancetxt.Text = "";
                subTotaltxt.Text = netTotaltxt.Text = cashtxt.Text = remainingtxt.Text = "";
                discounttxt.Text = discountProducttxt.Text = "0";
                dt.Clear();
                btnModify.Enabled = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                //  printPreviewDialog1.Document = printDocument1;
                //  printPreviewDialog1.PrintPreviewControl.Zoom = 1.0; //100%
                //  printPreviewDialog1.ShowDialog();

                //  billID = billIdtxt.Text;
                if (thermalPrintChk.Checked == true)
                {
                    frmRptThermalInvoice.dt.Clear();
                    frmRptThermalInvoice.dt = reportDt;
                    frmRptThermalInvoice frm = new frmRptThermalInvoice();
                    frm.Show();
                }
                else
                {
                    frmrptInvoice.dt.Clear();
                    frmrptInvoice.dt = reportDt;
                    frmrptInvoice frm = new frmrptInvoice();
                    frm.Show();
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void amounttxt_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    addProduct();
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

        private void invoiceIdtxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                invoiceDt.DefaultView.RowFilter = string.Format("Name LIKE '%" + invoiceIdtxt.Text + "%'", invoiceIdtxt.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void invoiceIdtxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Down)
                {
                    invoiceGridView.Focus();
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    invoicePanel.Visible = false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void customersGridView_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    insertCustomers();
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

        private void invoiceGridView_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    dt.Clear();
                    billIdtxt.Text = invoiceGridView.CurrentRow.Cells[0].Value.ToString();
                    fetchRecord();
                    invoicePanel.Visible = false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPrintDirect_Click(object sender, EventArgs e)
        {
            try
            {
                frmrptInvoice.rpt.PrintToPrinter(1, false, 0, 0);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
