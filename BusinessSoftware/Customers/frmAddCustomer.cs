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
using AForge;
using AForge.Video;
using AForge.Video.DirectShow;
using System.Drawing;
using System.Drawing.Imaging;

namespace BusinessSoftware
{
    public partial class frmAddCustomer : Form
    {
        public frmAddCustomer()
        {
            InitializeComponent();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.stringPattern.IsMatch(nametxt.Text) && phonetxt.Text != "" && addresstxt.Text != "" && MainClass.numberPattern.IsMatch(openBalancetxt.Text))
                {
                    addCustomer();
                    nametxt.Text = phonetxt.Text = addresstxt.Text = "";
                    openBalancetxt.Text = "0";
                    fetchID();
                    nametxt.Focus();
                }

                else
                {
                    MessageBox.Show("Enter Valid Data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void frmAddCustomer_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                if (nametxt.Text == "")
                {
                    fetchID();
                    nametxt.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.stringPattern.IsMatch(nametxt.Text) && phonetxt.Text != "" && addresstxt.Text != "" && MainClass.numberPattern.IsMatch(openBalancetxt.Text))
                {
                    updateCustomer();
                }

                else
                {
                    MessageBox.Show("Enter Valid Data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public void fetchID()
        {
            MainClass.dbConnection.Open();
            string qry = "select count(customerID)+1 as ID from tbl_Customers";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            idtxt.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void addCustomer()
        {
            MainClass.dbConnection.Open();
            string qry = "insert into tbl_customers values ('" + idtxt.Text + "', '" + nametxt.Text + "', '" + phonetxt.Text + "', '" + addresstxt.Text + "', '" + openBalancetxt.Text + "', '" + maxCredittxt.Text + "', 1)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Customer Added.");
            MainClass.dbConnection.Close();
        }

        public void updateCustomer()
        {
            MainClass.dbConnection.Open();
            string qry = "update tbl_Customers set customerName = '" + nametxt.Text + "', customerPhone = '" + phonetxt.Text + "', customerAddress = '" + addresstxt.Text + "', openingBalance = '" + openBalancetxt.Text + "', maxCredit = '" + maxCredittxt.Text + "' where customerID = '" + idtxt.Text + "'";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Customer Updated.");
            MainClass.dbConnection.Close();
        }

        private void nametxt_Leave(object sender, EventArgs e)
        {
            try
            {
                if (nametxt.Text != "")
                {
                    nametxt.Text = string.Join(" ", nametxt.Text.Split(' ').ToList().ConvertAll(word => word.Substring(0, 1).ToUpper() + word.Substring(1)));
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void addresstxt_Leave(object sender, EventArgs e)
        {
            try
            {
                addresstxt.Text = string.Join(" ", addresstxt.Text.Split(' ').ToList().ConvertAll(word => word.Substring(0, 1).ToUpper() + word.Substring(1)));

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
                if (e.KeyCode == Keys.Enter)
                {
                    phonetxt.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void phonetxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    openBalancetxt.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void addresstxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    btnSave.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void openBalancetxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    maxCredittxt.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void maxCredittxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    addresstxt.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
