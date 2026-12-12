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
using System.IO;

namespace BusinessSoftware
{
    public partial class frmAddUsers : Form
    {
        public frmAddUsers()
        {
            InitializeComponent();
        }

        private void frmAddUsers_Load(object sender, EventArgs e)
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
                addUser();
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
                updateUser();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void fetchID()
        {
            MainClass.dbConnection.Open();
            string qry = "select count(userID)+1 from tbl_Users";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            idtxt.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void addUser()
        {
            MemoryStream stream = new MemoryStream();
            pictureBox1.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
            byte[] pic = stream.ToArray();

            MainClass.dbConnection.Open();
            string qry = "insert into tbl_Users values ('" + idtxt.Text + "', '" + nametxt.Text + "', '" + roleCmb.SelectedItem.ToString() + "', '" + passwordtxt.Text + "',1, @image)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.Parameters.AddWithValue("@image", pic);
            cmd.ExecuteNonQuery();
            MessageBox.Show("User Added Successfully");
            MainClass.dbConnection.Close();
        }

        public void updateUser()
        {
            MemoryStream stream = new MemoryStream();
            pictureBox1.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
            byte[] pic = stream.ToArray();

            MainClass.dbConnection.Open();
            string qry = "update tbl_Users set userName = '" + nametxt.Text + "', userRole = '" + roleCmb.SelectedItem.ToString() + "', userPassword = '" + passwordtxt.Text + "', userImage = @image where userID = '" + idtxt.Text + "'";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.Parameters.AddWithValue("@image", pic);
            cmd.ExecuteNonQuery();
            MessageBox.Show("User Updated Successfully");
            MainClass.dbConnection.Close();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {

        }

        private void btnCapture_Click(object sender, EventArgs e)
        {

        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Title = "Select User Image";
                openFileDialog.FileName = "";
                openFileDialog.Filter = "Images Files | *.jpg; *.jpeg; *.png; *.gif; *.tif;";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Load(openFileDialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {

        }
    }
}
