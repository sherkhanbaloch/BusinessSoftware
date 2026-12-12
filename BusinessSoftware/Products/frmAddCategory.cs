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
    public partial class frmAddCategory : Form
    {
        public frmAddCategory()
        {
            InitializeComponent();
        }

        int flag = 0;
        private void frmAddCategory_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                fetchID();
                fetchCategory();
                MainClass.styleDataGridView(dataGridView1);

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
                if (flag == 0)
                {
                    if (MainClass.stringPattern.IsMatch(nametxt.Text))
                    {
                        addCategory();
                        fetchCategory();
                        fetchID();
                        nametxt.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Invalid Data.");
                    }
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
                if (flag == 1)
                {
                    if (MainClass.stringPattern.IsMatch(nametxt.Text))
                    {
                        updateCategory();
                        fetchCategory();
                        fetchID();
                        nametxt.Text = "";
                        flag = 0;
                    }
                    else
                    {
                        MessageBox.Show("Invalid Data.");
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (flag == 1)
                {
                    deleteCategory();
                    fetchCategory();
                    fetchID();
                    nametxt.Text = "";
                    flag = 0;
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
            string qry = "select count(categoryID)+1 as ID from tbl_Category";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            idtxt.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void fetchCategory()
        {
            MainClass.dbConnection.Open();
            string qry = "select categoryID as ID, categoryName as 'Category Name' from tbl_Category where categoryStatus = 1";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void addCategory()
        {
            MainClass.dbConnection.Open();
            string qry = "insert into tbl_Category values ('" + idtxt.Text + "', '" + nametxt.Text + "', 1)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MainClass.dbConnection.Close();
        }

        public void updateCategory()
        {
            MainClass.dbConnection.Open();
            string qry = "update tbl_Category set categoryName = '" + nametxt.Text + "' where categoryID = '" + idtxt.Text + "' ";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MainClass.dbConnection.Close();
        }

        public void deleteCategory()
        {
            MainClass.dbConnection.Open();
            string qry = "update tbl_Category set categoryStatus = 0 where categoryID = '" + idtxt.Text + "' ";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MainClass.dbConnection.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                flag = 1;
                idtxt.Text = dataGridView1.CurrentRow.Cells["ID"].Value.ToString();
                nametxt.Text = dataGridView1.CurrentRow.Cells["Category Name"].Value.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
