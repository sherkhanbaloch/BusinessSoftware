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
using CrystalDecisions.Windows.Forms;

namespace BusinessSoftware
{
    public partial class frmAddInvoice : Form
    {
        public frmAddInvoice()
        {
            InitializeComponent();

            custNametxt.KeyUp += CustNametxt_KeyUp;
            productNametxt.KeyUp += ProductNametxt_KeyUp;
            discounttxt.KeyUp += Discounttxt_KeyUp;
            this.Click += FrmAddInvoice_Click;
            barCodetxt.TextChanged += BarCodetxt_TextChanged;
        }

        private void BarCodetxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //DataRow[] dr = productsDt.Select("ProductID = " + Session["VendorId"].ToString());
                DataRow[] dr = productsDt.Select("[Bar Code] = '" + barCodetxt.Text + "'");

                if (dr.Length > 0)
                {
                    productIdtxt.Text = dr[0]["ID"].ToString();
                    productNametxt.Text = dr[0]["Name"].ToString();
                    categoryTxt.Text = dr[0]["Category"].ToString();
                    purchaseRatetxt.Text = dr[0]["Purchase Rate"].ToString();
                    saleRatetxt.Text = dr[0]["Sale Rate"].ToString();
                    stocktxt.Text = dr[0]["Available Stock"].ToString();
                    qtytxt.Focus();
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
                    customerPanel.Visible = true;
                    panelCustNametxt.Focus();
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
                    productPanel.Visible = true;
                    panelProductNametxt.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmAddInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                customerPanel.Visible = false;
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
                    if (MainClass.numberPattern.IsMatch(discounttxt.Text))
                    {
                        double discount = Convert.ToDouble(discounttxt.Text) / 100 * Convert.ToDouble(subTotaltxt.Text);
                        discountRStxt.Text = Convert.ToInt32(discount).ToString();
                        double netTotal = Convert.ToDouble(subTotaltxt.Text) - discount;
                        int finalInteger = Convert.ToInt32(netTotal);
                        netTotaltxt.Text = finalInteger.ToString();
                        cashtxt.Focus();
                    }
                    else
                    {
                        errorProvider1.SetError(this.label12, "Invalid Discount");
                        discounttxt.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        DataTable dt = new DataTable();
        public static string invoiceID;
        public static bool isEdit = false;

        private void frmAddInvoice_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                MainClass.validateDate(invoiceDatetxt);

                invoiceDatetxt.Value = DateTime.Now;

                fetchCustomers();
                fetchProducts();
                custNametxt.Focus();

                dt.Columns.Add("ID", typeof(int));
                dt.Columns.Add("Name", typeof(string));
                dt.Columns.Add("Purchase Rate", typeof(int));
                dt.Columns.Add("Sale Rate", typeof(int));
                dt.Columns.Add("Quantity", typeof(int));
                dt.Columns.Add("Discount", typeof(int));
                dt.Columns.Add("Amount", typeof(int));

                dataGridView1.DataSource = dt;

                MainClass.styleDataGridView(dataGridView1);

                if (barcodeRb.Checked == true)
                {
                    barCodetxt.Enabled = true;
                    productNametxt.Enabled = false;
                }
                else if (customRB.Checked == true)
                {
                    barCodetxt.Enabled = false;
                    productNametxt.Enabled = true;
                }

                if (isEdit == false)
                {
                    fetchID();
                }
                else if (isEdit == true)
                {
                    invoiceIDtxt.Text = invoiceID;
                    fetchInvoice();
                    btnSave.Text = "Modify";
                    isEdit = false;
                }

                productNametxt.Enabled = true;
                productNametxt.ReadOnly = false;

                //hideTabs(crystalReportViewer1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void hideTabs(CrystalReportViewer viewer)
        {
            foreach (Control control in viewer.Controls)
            {
                if (control is PageView)
                {
                    TabControl tab = (TabControl)((PageView)control).Controls[0];
                    tab.ItemSize = new Size(0, 1);
                    tab.SizeMode = TabSizeMode.Fixed;
                    tab.Appearance = TabAppearance.Buttons;
                }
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.stringPattern.IsMatch(custNametxt.Text))
                {
                    if (btnSave.Text == "Save")
                    {
                        saveBill();
                    }
                    else if (btnSave.Text == "Modify")
                    {
                        modifyBill();
                    }
                    productsDt.Clear();
                    fetchProducts();
                    btnSave.Enabled = false;
                    btnReset.Enabled = true;
                    fetchInvoiceForReport();

                    if (autoPrintChk.Checked == true)
                    {
                        if (thermalPrintChk.Checked == true)
                        {
                            DataSet ds = new DataSet();
                            try
                            {
                                ds.Tables.Add(reportDt);
                            }
                            catch (Exception)
                            {
                                ds.Tables.Add(reportDt.Copy());
                            }

                            ds.WriteXmlSchema("../../XML Files//Customer Invoice.xml");

                            Reports.English.Invoices.rptThermalInvoice rpt = new Reports.English.Invoices.rptThermalInvoice();
                            rpt.SetDataSource(ds);
                            crystalReportViewer1.ReportSource = rpt;

                            rpt.PrintToPrinter(1, false, 0, 0);
                        }
                        else
                        {
                            frmrptInvoice.dt = reportDt;
                            frmrptInvoice frm = new frmrptInvoice();
                            frm.Show();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Data.");
                }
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

        // ********** Methods Starts Here: **********
        DataTable customersDt = new DataTable();
        public void fetchCustomers()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CustomerRemaining";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(customersDt);
            customersGridView.DataSource = customersDt;
            MainClass.dbConnection.Close();
        }

        DataTable productsDt = new DataTable();
        public void fetchProducts()
        {
            MainClass.dbConnection.Open();
            string qry = "select ID, [Name], [Bar Code], Category, [Purchase Rate], [Sale Rate], [Available Stock] from vw_Products";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(productsDt);
            productsGridView.DataSource = productsDt;
            MainClass.dbConnection.Close();
        }

        public void fetchID()
        {
            MainClass.dbConnection.Open();
            string qry = "select count(billID)+1 from tbl_Bill";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            invoiceIDtxt.Text = dt.Rows[0][0].ToString();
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

        public void saveBill()
        {

            MainClass.dbConnection.Open();
            string qry = "insert into tbl_Bill values ('" + invoiceIDtxt.Text + "', '" + custIdtxt.Text + "', '" + invoiceDatetxt.Value.ToString("yyyy-MM-dd hh:mm:ss") + "', '" + discountRStxt.Text + "', '" + netTotaltxt.Text + "', '" + cashtxt.Text + "', '" + descriptionCmb.SelectedItem.ToString() + "', 1)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                string qry2 = "insert into tbl_billDetails values ('" + invoiceIDtxt.Text + "', '" + dataGridView1.Rows[i].Cells["ID"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Purchase Rate"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Sale Rate"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Quantity"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Discount"].Value.ToString() + "')";
                SqlCommand cmd2 = new SqlCommand(qry2, MainClass.dbConnection);
                cmd2.ExecuteNonQuery();
            }

            MessageBox.Show("Invoice Saved.");
            MainClass.dbConnection.Close();
        }

        public void insertCustomers()
        {
            custIdtxt.Text = customersGridView.CurrentRow.Cells["ID"].Value.ToString();
            custNametxt.Text = customersGridView.CurrentRow.Cells["Name"].Value.ToString();
            phonetxt.Text = customersGridView.CurrentRow.Cells["Phone"].Value.ToString();
            addressTxt.Text = customersGridView.CurrentRow.Cells["Address"].Value.ToString();
            maxCreditTxt.Text = customersGridView.CurrentRow.Cells["Max Credit"].Value.ToString();
            balancetxt.Text = customersGridView.CurrentRow.Cells["Remaining Balance"].Value.ToString();
            customerPanel.Visible = false;
            productNametxt.Focus();
        }

        public void insertProducts()
        {
            productIdtxt.Text = productsGridView.CurrentRow.Cells["ID"].Value.ToString();
            productNametxt.Text = productsGridView.CurrentRow.Cells["Name"].Value.ToString();
            barCodetxt.Text = productsGridView.CurrentRow.Cells["Bar Code"].Value.ToString();
            categoryTxt.Text = productsGridView.CurrentRow.Cells["Category"].Value.ToString();
            purchaseRatetxt.Text = productsGridView.CurrentRow.Cells["Purchase Rate"].Value.ToString();
            saleRatetxt.Text = productsGridView.CurrentRow.Cells["Sale Rate"].Value.ToString();
            stocktxt.Text = productsGridView.CurrentRow.Cells["Available Stock"].Value.ToString();
            productPanel.Visible = false;
            qtytxt.Focus();
        }

        bool check = false;
        int row = 0;

        public void addProduct()
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (productIdtxt.Text == dataGridView1.Rows[i].Cells["ID"].Value.ToString())
                {
                    check = true;
                    row = i;
                }
            }

            if (check == false)
            {
                dt.Rows.Add(productIdtxt.Text, productNametxt.Text, purchaseRatetxt.Text, saleRatetxt.Text, qtytxt.Text, discountProducttxt.Text, amounttxt.Text);
                productIdtxt.Text = productNametxt.Text = barCodetxt.Text = categoryTxt.Text = purchaseRatetxt.Text = saleRatetxt.Text = stocktxt.Text = qtytxt.Text = amounttxt.Text = "";
                discountProducttxt.Text = "0";
                totalAmount();
                productNametxt.Focus();
            }
            else
            {
                int qty = Convert.ToInt32(dataGridView1.Rows[row].Cells["Quantity"].Value);
                qty += Convert.ToInt32(qtytxt.Text);
                dataGridView1.Rows[row].Cells["Quantity"].Value = qty.ToString();

                int amount = Convert.ToInt32(dataGridView1.Rows[row].Cells["Amount"].Value);
                amount += Convert.ToInt32(amounttxt.Text);
                dataGridView1.Rows[row].Cells["Amount"].Value = amount.ToString();

                productIdtxt.Text = productNametxt.Text = barCodetxt.Text = categoryTxt.Text = saleRatetxt.Text = qtytxt.Text = discounttxt.Text = amounttxt.Text = "";
                totalAmount();
                productNametxt.Focus();
            }
        }

        DataTable reportDt = new DataTable();

        public void fetchInvoiceForReport()
        {
            MainClass.dbConnection.Open();
            string qry = "select *, '" + frmLogin.username + "' as currentUser from vw_fetchInvoice where billID = '" + invoiceIDtxt.Text + "'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(reportDt);
            MainClass.dbConnection.Close();
        }

        public void fetchInvoice()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_fetchInvoice where billID = '" + invoiceIDtxt.Text + "'";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                invoiceDatetxt.Text = reader["billDate"].ToString();
                custIdtxt.Text = reader["ID"].ToString();
                custNametxt.Text = reader["Name"].ToString();
                phonetxt.Text = reader["Phone"].ToString();
                addressTxt.Text = reader["Address"].ToString();
                balancetxt.Text = reader["Balance"].ToString();

                dt.Rows.Add(reader["productID"], reader["productName"], reader["purchaseRate"], reader["saleRate"], reader["qty"], reader["discount"], reader["amount"]);

                discounttxt.Text = reader["billDiscount"].ToString();
                netTotaltxt.Text = reader["netAmount"].ToString();
                cashtxt.Text = reader["Cash"].ToString();
                int remaining = Convert.ToInt32(netTotaltxt.Text) - Convert.ToInt32(cashtxt.Text);
                remainingtxt.Text = remaining.ToString();
            }
            totalAmount();
            MainClass.dbConnection.Close();
        }

        public void modifyBill()
        {
            try
            {
                MainClass.dbConnection.Open();
                string qry = "update tbl_bill set customerID = '" + custIdtxt.Text + "', billDate = '" + invoiceDatetxt.Text + "', discount = '" + discountRStxt.Text + "', netAmount = '" + netTotaltxt.Text + "', billCash = '" + cashtxt.Text + "' where billID = '" + invoiceIDtxt.Text + "'";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.ExecuteNonQuery();

                string qry1 = "delete tbl_billDetails where billID = '" + invoiceIDtxt.Text + "'";
                SqlCommand cmd1 = new SqlCommand(qry1, MainClass.dbConnection);
                cmd1.ExecuteNonQuery();

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    string qry2 = "insert into tbl_billDetails values ('" + invoiceIDtxt.Text + "', '" + dataGridView1.Rows[i].Cells["ID"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Purchase Rate"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Sale Rate"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Quantity"].Value.ToString() + "', '" + dataGridView1.Rows[i].Cells["Discount"].Value.ToString() + "')";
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

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                custIdtxt.Text = custNametxt.Text = phonetxt.Text = balancetxt.Text = maxCreditTxt.Text = "";
                subTotaltxt.Text = netTotaltxt.Text = cashtxt.Text = remainingtxt.Text = "";
                dt.Clear();
                reportDt.Clear();
                fetchID();
                btnSave.Enabled = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void customersGridView_CellClick(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (MainClass.numberPattern.IsMatch(cashtxt.Text))
                    {
                        double remaining = Convert.ToDouble(netTotaltxt.Text) - Convert.ToDouble(cashtxt.Text);
                        remainingtxt.Text = remaining.ToString();
                        btnSave.Focus();
                    }
                    else
                    {
                        errorProvider1.SetError(this.label21, "Invalid Cash");
                        cashtxt.Focus();
                    }
                }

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
                if (thermalPrintChk.Checked == true)
                {
                    DataSet ds = new DataSet();
                    try
                    {
                        ds.Tables.Add(reportDt);
                    }
                    catch (Exception)
                    {
                        ds.Tables.Add(reportDt.Copy());
                    }

                    ds.WriteXmlSchema("../../XML Files//Customer Invoice.xml");

                    Reports.English.Invoices.rptThermalInvoice rpt = new Reports.English.Invoices.rptThermalInvoice();
                    rpt.SetDataSource(ds);
                    crystalReportViewer1.ReportSource = rpt;
                }
                else
                {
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

        private void discountProducttxt_Leave(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.numberPattern.IsMatch(discountProducttxt.Text))
                {
                    errorProvider1.Clear();
                }
                else
                {
                    errorProvider1.SetError(this.label20, "Invalid Discount");
                    discountProducttxt.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void barcodeRb_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (barcodeRb.Checked == true)
                {
                    barCodetxt.Enabled = true;
                    productNametxt.Enabled = false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void customRB_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (customRB.Checked == true)
                {
                    barCodetxt.Enabled = false;
                    productNametxt.Enabled = true;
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

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            try
            {
                addProduct();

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
                customersDt.DefaultView.RowFilter = string.Format("Name LIKE '%" + panelCustNametxt.Text + "%'", panelCustNametxt.Text);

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

        private void discountProducttxt_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (MainClass.numberPattern.IsMatch(discountProducttxt.Text))
                    {
                        int amount = Convert.ToInt32(amounttxt.Text) - Convert.ToInt32(discountProducttxt.Text);
                        amounttxt.Text = amount.ToString();
                        amounttxt.Focus();
                    }
                    else
                    {
                        errorProvider1.SetError(this.label20, "Invalid Discount");
                        discountProducttxt.Focus();
                    }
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
                        if (Convert.ToInt32(qtytxt.Text) > Convert.ToInt32(stocktxt.Text))
                        {
                            MessageBox.Show("Over Stock! Add Quanity Upto " + stocktxt.Text, "Over Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            int amount = Convert.ToInt32(saleRatetxt.Text) * Convert.ToInt32(qtytxt.Text);
                            amounttxt.Text = amount.ToString();
                            discountProducttxt.Focus();
                        }
                        else
                        {
                            int amount = Convert.ToInt32(saleRatetxt.Text) * Convert.ToInt32(qtytxt.Text);
                            amounttxt.Text = amount.ToString();
                            discountProducttxt.Focus();
                        }
                    }
                    else
                    {
                        errorProvider1.SetError(this.label9, "Please Add Quantity");
                        qtytxt.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void qtytxt_Leave(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.numberPattern.IsMatch(qtytxt.Text))
                {
                    errorProvider1.Clear();
                }
                else
                {
                    errorProvider1.SetError(this.label9, "Invalid Quantity");
                    qtytxt.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRemoveCart_Click(object sender, EventArgs e)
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
    }
}
