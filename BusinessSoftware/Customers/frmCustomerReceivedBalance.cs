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
    public partial class frmCustomerReceivedBalance : Form
    {
        public frmCustomerReceivedBalance()
        {
            InitializeComponent();
        }

        DataTable dt = new DataTable();

        private void frmCustomerDebit_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                fetchID();
                fetchCustomers();
                fetchReceivedList();
                nametxt.Focus();
                MainClass.styleDataGridView(dataGridView1);

                MainClass.validateDate(datetxt);

                datetxt.Value = DateTime.Now;

                DataGridViewLinkColumn printLink = new DataGridViewLinkColumn();
                printLink.Name = "printLink";
                printLink.HeaderText = "Print";
                printLink.Text = "Print";
                printLink.LinkBehavior = LinkBehavior.HoverUnderline;
                printLink.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                printLink.LinkColor = Color.Blue;
                printLink.VisitedLinkColor = Color.Blue;
                printLink.UseColumnTextForLinkValue = true;
                dataGridView1.Columns.Add(printLink);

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
                if (MainClass.stringPattern.IsMatch(nametxt.Text) && MainClass.numberPattern.IsMatch(amounttxt.Text))
                {
                    if (payMethodCmb.SelectedItem.ToString() == "Cash" || payMethodCmb.SelectedItem.ToString() == "Cheque")
                    {
                        addCustomerBalance();
                        dt.Clear();
                        fetchReceivedList();
                        customersDt.Clear();
                        fetchCustomers();
                        //       fetchListForPrint();
                        btnSave.Enabled = false;
                        btnReset.Enabled = true;
                        btnPrint.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Define Receive Method.");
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

        public void fetchID()
        {
            MainClass.dbConnection.Open();
            string qry = "select count(receivedID)+1 as ID from tbl_CustomerReceived";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            idtxt.Text = dt.Rows[0]["ID"].ToString();
            MainClass.dbConnection.Close();
        }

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

        public void addCustomerBalance()
        {
            MainClass.dbConnection.Open();
            string qry = "insert into tbl_CustomerReceived values ('" + idtxt.Text + "', '" + custIdtxt.Text + "', '" + datetxt.Value.ToString("yyyy-MM-dd hh:mm:ss") + "', '" + balancetxt.Text + "', '" + amounttxt.Text + "', '" + descriptiontxt.Text + "', '" + payMethodCmb.Text + "', 1)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Balance Received.");
            MainClass.dbConnection.Close();
        }

        frmMDI frm = new frmMDI();
        public void fetchReceivedList()
        {
            MainClass.dbConnection.Open();
            string qry = "select receivedID as ID, tbl_customers.customerName as [Name], receivedDate as [Date], previousBalance as 'Previous Amount', receivedAmount as 'Received Amount', receivedDescription as [Description], receivedMethod as [Receive Method] from tbl_CustomerReceived inner join tbl_customers on tbl_customers.customerID = tbl_CustomerReceived.customerID";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        DataTable reportDt = new DataTable();

        public void fetchListForPrint()
        {
            MainClass.dbConnection.Open();
            string qry = "select receivedID as ID, tbl_customers.customerName as [Name], receivedDate as [Date],  previousBalance as 'Previous Amount', receivedAmount as 'Received Amount', receivedDescription as [Description], receivedMethod as [Receive Method], '" + frmLogin.username + "' as currentUser from tbl_CustomerReceived inner join tbl_customers on tbl_customers.customerID = tbl_CustomerReceived.customerID where receivedID = '" + idtxt.Text + "'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(reportDt);
            MainClass.dbConnection.Close();
        }

        public void insertCustomer()
        {
            custIdtxt.Text = customersGridView.CurrentRow.Cells["ID"].Value.ToString();
            nametxt.Text = customersGridView.CurrentRow.Cells["Name"].Value.ToString();
            phonetxt.Text = customersGridView.CurrentRow.Cells["Phone"].Value.ToString();
            balancetxt.Text = customersGridView.CurrentRow.Cells["Remaining Balance"].Value.ToString();
            customerPanel.Visible = false;
            amounttxt.Focus();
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

        private void customersGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                insertCustomer();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void nametxt_KeyUp(object sender, KeyEventArgs e)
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
                }
                else if (e.KeyCode == Keys.Enter)
                {
                    amounttxt.Focus();
                }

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
                custIdtxt.Text = nametxt.Text = phonetxt.Text = balancetxt.Text = amounttxt.Text = "";
                fetchID();
                btnSave.Enabled = true;
                btnReset.Enabled = false;
                btnPrint.Enabled = false;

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
                if (e.KeyCode == Keys.Escape)
                {
                    nametxt.Focus();
                }
                else if (e.KeyCode == Keys.Down)
                {
                    customersGridView.Focus();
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
                    insertCustomer();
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
                    descriptiontxt.Focus();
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
                reportDt.Clear();
                fetchListForPrint();
                frmrptReceivedReceipt.dt = reportDt;
                frmrptReceivedReceipt frm = new frmrptReceivedReceipt();
                frm.Show();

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
                if (e.ColumnIndex == dataGridView1.Columns["printLink"].Index)
                {
                    reportDt.Clear();
                    MainClass.dbConnection.Open();
                    string qry = "select receivedID as ID, tbl_customers.customerName as [Name], receivedDate as [Date],  previousBalance as 'Previous Amount', receivedAmount as 'Received Amount', receivedDescription as [Description], receivedMethod as [Receive Method], '" + frmLogin.username + "' as currentUser from tbl_CustomerReceived inner join tbl_customers on tbl_customers.customerID = tbl_CustomerReceived.customerID where receivedID = '" + dataGridView1.CurrentRow.Cells["ID"].Value.ToString() + "'";
                    SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
                    da.Fill(reportDt);
                    MainClass.dbConnection.Close();
                    frmrptReceivedReceipt.dt = reportDt;
                    frmrptReceivedReceipt frm = new frmrptReceivedReceipt();
                    frm.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cashChk_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void customersGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
