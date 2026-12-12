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
    public partial class frmAddSuppliers : Form
    {
        public frmAddSuppliers()
        {
            InitializeComponent();
        }

        private void frmAddSuppliers_Load(object sender, EventArgs e)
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
                }
                nametxt.Focus();
                fetchCompany();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        //    int companyID = 1;
        private void companyCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //        companyID += companyCmb.SelectedIndex;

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
                addSupplier();
                fetchID();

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
                updateSupplier();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void fetchID()
        {
            MainClass.dbConnection.Open();
            string qry = "select count(supplierID)+1 as ID from tbl_suppliers";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            idtxt.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }

        public static List<string> companyList = new List<string>();

        public void fetchCompany()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from tbl_Company where companyStatus = 1";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                companyList.Add(reader["companyID"].ToString());
                companyCmb.Items.Add(reader["companyName"]);
            }
            MainClass.dbConnection.Close();
        }

        public void addSupplier()
        {
            MainClass.dbConnection.Open();
            string qry = "insert into tbl_suppliers values ('" + idtxt.Text + "', '" + nametxt.Text + "', '" + companyList[companyCmb.SelectedIndex] + "', '" + phonetxt.Text + "', '" + addresstxt.Text + "', '" + openBalancetxt.Text + "', 1)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Supplier Added.");
            MainClass.dbConnection.Close();
        }

        public void updateSupplier()
        {
            MainClass.dbConnection.Open();
            string qry = "update tbl_suppliers set supplierName = '" + nametxt.Text + "', companyID = '" + companyList[companyCmb.SelectedIndex] + "', supplierPhone = '" + phonetxt.Text + "', supplierAddress = '" + addresstxt.Text + "', openingBalance = '" + openBalancetxt.Text + "' where supplierID = '" + idtxt.Text + "'";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Supplier Updated.");
            MainClass.dbConnection.Close();
        }

        private void btnAddCompany_Click(object sender, EventArgs e)
        {
            try
            {
                frmAddCompany addCompany = new frmAddCompany();
                addCompany.ShowDialog();
                companyCmb.Items.Clear();
                fetchCompany();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
