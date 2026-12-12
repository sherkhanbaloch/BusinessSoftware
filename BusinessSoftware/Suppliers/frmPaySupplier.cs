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
    public partial class frmPaySupplier : Form
    {
        public frmPaySupplier()
        {
            InitializeComponent();
        }

        private void frmPaySupplier_Load(object sender, EventArgs e)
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
                fetchSuppliers();
                fetchPaidList();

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
            string qry = "select count(payID)+1 as ID from tbl_PaySupplier";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            idtxt.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }

        DataTable suppliersDt = new DataTable();
        public void fetchSuppliers()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_SupplierRemaining";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(suppliersDt);
            suppliersGridView.DataSource = suppliersDt;
            MainClass.dbConnection.Close();
        }

        public void addPayBalance()
        {
            MainClass.dbConnection.Open();
            string qry = "insert into tbl_PaySupplier values ('" + idtxt.Text + "', '" + suppIdtxt.Text + "', '" + datetxt.Value.ToString("yyyy-MM-dd hh:mm:ss") + "', '" + amounttxt.Text + "', '" + descriptiontxt.Text + "', '" + payMethodCmb.Text + "', 1)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Balance Paid.");
            MainClass.dbConnection.Close();
        }

        DataTable dt = new DataTable();
        public void fetchPaidList()
        {
            MainClass.dbConnection.Open();
            string qry = "select p.payID as ID, s.supplierName as [Name], payDate as [Date], payAmount as Amount, payDescription as [Description], payMethod as [Pay Method] from tbl_PaySupplier as P inner join tbl_suppliers as S on S.supplierID = P.supplierID";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void insertSupplier()
        {
            suppIdtxt.Text = suppliersGridView.CurrentRow.Cells[0].Value.ToString();
            nametxt.Text = suppliersGridView.CurrentRow.Cells[1].Value.ToString();
            phonetxt.Text = suppliersGridView.CurrentRow.Cells[2].Value.ToString();
            balancetxt.Text = suppliersGridView.CurrentRow.Cells[4].Value.ToString();
            supplierPanel.Visible = false;
            amounttxt.Focus();
        }

        private void nametxt_KeyUp(object sender, KeyEventArgs e)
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

        private void suppliersGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                insertSupplier();
                supplierPanel.Visible = false;
                amounttxt.Focus();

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

        private void suppNametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dt.DefaultView.RowFilter = string.Format("Name LIKE '%" + suppNametxt.Text + "%'", suppNametxt.Text);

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
                    if (payMethodCmb.SelectedItem.ToString() == "Cash"|| payMethodCmb.SelectedItem.ToString() == "Cheque")
                    {
                        addPayBalance();
                        dt.Clear();
                        fetchPaidList();
                        suppliersDt.Clear();
                        fetchSuppliers();
                        btnSave.Enabled = false;
                        btnReset.Enabled = true;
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

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                fetchID();
                suppIdtxt.Text = nametxt.Text = phonetxt.Text = balancetxt.Text = amounttxt.Text = "";
                btnSave.Enabled = true;
                btnReset.Enabled = false;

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
                if (e.KeyCode == Keys.Escape)
                {
                    supplierPanel.Visible = false;
                }
                else if (e.KeyCode == Keys.Down)
                {
                    suppliersGridView.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void suppliersGridView_KeyDown(object sender, KeyEventArgs e)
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
    }
}
