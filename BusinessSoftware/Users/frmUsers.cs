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
    public partial class frmUsers : Form
    {
        public frmUsers()
        {
            InitializeComponent();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void frmUsers_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                MainClass.styleDataGridView(dataGridView1);

                dataGridView1.Columns.Add("userID", "ID");
                dataGridView1.Columns.Add("userName", "Name");
                dataGridView1.Columns.Add("userRole", "Role");
                dataGridView1.Columns.Add("userPassword", "Password");

                DataGridViewImageColumn ImageColumn = new DataGridViewImageColumn();
                ImageColumn.HeaderText = "Image";
                ImageColumn.Name = "ImageColumn";
                ImageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dataGridView1.Columns.Add(ImageColumn);

                fetchUsers();

                DataGridViewLinkColumn updateLink = new DataGridViewLinkColumn();
                updateLink.Name = "updateLink";
                updateLink.HeaderText = "Update";
                updateLink.Text = "Update";
                updateLink.LinkBehavior = LinkBehavior.HoverUnderline;
                updateLink.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                updateLink.LinkColor = Color.Blue;
                updateLink.VisitedLinkColor = Color.Blue;
                updateLink.UseColumnTextForLinkValue = true;
                dataGridView1.Columns.Add(updateLink);

                DataGridViewLinkColumn deleteLink = new DataGridViewLinkColumn();
                deleteLink.Name = "deleteLink";
                deleteLink.HeaderText = "Delete";
                deleteLink.Text = "Delete";
                deleteLink.LinkBehavior = LinkBehavior.HoverUnderline;
                deleteLink.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                deleteLink.LinkColor = Color.Red;
                deleteLink.VisitedLinkColor = Color.Red;
                deleteLink.UseColumnTextForLinkValue = true;
                dataGridView1.Columns.Add(deleteLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            try
            {
                frmAddUsers addUsers = new frmAddUsers();
                addUsers.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                dt.Clear();
                dataGridView1.Rows.Clear();
                fetchUsers();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void userNametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dt.DefaultView.RowFilter = string.Format("Name LIKE '%" + userNametxt.Text + "%'", userNametxt.Text);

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
                //int ColumnIndex = dataGridView1.CurrentCell.ColumnIndex;

                //MessageBox.Show(ColumnIndex.ToString());

                if (e.ColumnIndex == dataGridView1.Columns["updateLink"].Index)
                {
                    frmAddUsers addUser = new frmAddUsers();
                    addUser.Text = "Update Existing User";
                    addUser.label1.Text = "Update Existing User";
                    addUser.idtxt.Text = dataGridView1.CurrentRow.Cells["userID"].Value.ToString();
                    addUser.nametxt.Text = dataGridView1.CurrentRow.Cells["userName"].Value.ToString();
                    addUser.roleCmb.Text = dataGridView1.CurrentRow.Cells["userRole"].Value.ToString();
                    addUser.passwordtxt.Text = dataGridView1.CurrentRow.Cells["userPassword"].Value.ToString();
                    Image newImage = (Image)dataGridView1.CurrentRow.Cells["ImageColumn"].Value;
                    addUser.pictureBox1.Image = newImage;
                    addUser.btnSave.Enabled = false;
                    addUser.btnUpdate.Enabled = true;
                    addUser.ShowDialog();
                }

                else if (e.ColumnIndex == dataGridView1.Columns["deleteLink"].Index)
                {
                    DialogResult a = MessageBox.Show("Do you want to delete this user?", "Delete User", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (a == DialogResult.Yes)
                    {
                        if (dataGridView1.CurrentRow.Cells["userID"].Value.ToString() == frmLogin.userid)
                        {
                            MessageBox.Show("User Cannot Be Deleted. This User is Currently Loged In.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            deleteUser();
                            dt.Clear();
                            fetchUsers();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        DataTable dt = new DataTable();
        public void fetchUsers()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from tbl_Users where userStatus = 1";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (reader["userImage"] != DBNull.Value)
                {
                    byte[] img = (byte[])(reader["userImage"]);
                    MemoryStream ms = new MemoryStream(img);
                    dataGridView1.Rows.Add(reader["userID"], reader["userName"], reader["userRole"], reader["userPassword"], Image.FromStream(ms));
                }
                else
                {
                    dataGridView1.Rows.Add(reader["userID"], reader["userName"], reader["userRole"], reader["userPassword"], Properties.Resources.not_found);
                }
            }
            MainClass.dbConnection.Close();
        }

        //public void AddARow(DataTable table)
        //{
        //    // Use the NewRow method to create a DataRow with 
        //    // the table's schema.
        //    DataRow newRow = table.NewRow();

        //    // Add the row to the rows collection.
        //    table.Rows.Add(newRow);
        //}

        public void deleteUser()
        {
            MainClass.dbConnection.Open();
            string qry = "update tbl_Users set userStatus = 0 where userID = '" + dataGridView1.CurrentRow.Cells["ID"].Value.ToString() + "'";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Customer Deleted successfuly.");
            MainClass.dbConnection.Close();
        }

    }
}
