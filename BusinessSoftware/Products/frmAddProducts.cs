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
    public partial class frmAddProducts : Form
    {
        public frmAddProducts()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (nametxt.Text == "")
                {
                    errorProvider1.SetError(nametxt, "Fill The Name");
                }
                else if (purchaseRatetxt.Text == "")
                {
                    errorProvider1.SetError(purchaseRatetxt, "Fill The Purchase Rate");
                }
                else if (saleratetxt.Text == "")
                {
                    errorProvider1.SetError(saleratetxt, "Fill The Sale Rate");
                }
                else if (openingStocktxt.Text == "")
                {
                    errorProvider1.SetError(openingStocktxt, "Fill The Available Stock");
                }
                else
                {
                    addProduct();
                    nametxt.Text = barCodetxt.Text = categoryCmb.Text = purchaseRatetxt.Text = saleratetxt.Text = openingStocktxt.Text = "";
                    nametxt.Focus();
                    fetchID();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


       public string categoryID = "0";

        private void frmAddProducts_Load(object sender, EventArgs e)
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
                fetchCategory();

                //foreach (var s in categoryID)
                //{
                //    MessageBox.Show(s.ToString());
                //}

                //      expiryDatetxt.MinDate = expiryDatetxt.Value = Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy"));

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
                if (nametxt.Text == "")
                {
                    errorProvider1.SetError(nametxt, "Fill The Name");
                }
                else if (purchaseRatetxt.Text == "")
                {
                    errorProvider1.SetError(purchaseRatetxt, "Fill The Purchase Rate");
                }
                else if (saleratetxt.Text == "")
                {
                    errorProvider1.SetError(saleratetxt, "Fill The Sale Rate");
                }
                else if (openingStocktxt.Text == "")
                {
                    errorProvider1.SetError(openingStocktxt, "Fill The Available Stock");
                }
                else
                {
                    updateProduct();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        //    int categoryID = 1;
        private void categoryCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // categoryID += categoryCmb.SelectedIndex;
                categoryID = categoryList[categoryCmb.SelectedIndex];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void fetchID()
        {
            MainClass.dbConnection.Open();
            string qry = "select count(productID)+1 as ID from tbl_products";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            idtxt.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }

        public static List<string> categoryList = new List<string>();

        public void fetchCategory()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from tbl_Category where categoryStatus = 1";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                categoryList.Add(reader["categoryID"].ToString());
                categoryCmb.Items.Add(reader["categoryName"]);
            }
            MainClass.dbConnection.Close();
        }

        public void addProduct()
        {
            MainClass.dbConnection.Open();
            string qry = "insert into tbl_products values ('" + idtxt.Text + "', '" + nametxt.Text + "', '" + barCodetxt.Text + "', '" + categoryID + "', '" + purchaseRatetxt.Text + "', '" + saleratetxt.Text + "', '" + openingStocktxt.Text + "', 1)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Product Added.");
            MainClass.dbConnection.Close();
        }

        public void updateProduct()
        {
            MainClass.dbConnection.Open();
            string qry = "update tbl_Products set productName = '" + nametxt.Text + "', barCode = '" + barCodetxt.Text + "', categoryID = '" + categoryID + "', purchaseRate = '" + purchaseRatetxt.Text + "', saleRate = '" + saleratetxt.Text + "', openingStock = '" + openingStocktxt.Text + "' where productID = '" + idtxt.Text + "'";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Product Updated.");
            MainClass.dbConnection.Close();
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            try
            {
                frmAddCategory addCategory = new frmAddCategory();
                addCategory.ShowDialog();
                categoryCmb.Items.Clear();
                fetchCategory();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
