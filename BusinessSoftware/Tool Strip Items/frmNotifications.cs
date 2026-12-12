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
    public partial class frmNotifications : Form
    {
        public frmNotifications()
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

        private void frmNotifications_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                MainClass.styleDataGridView(dataGridView1);

                dataGridView1.RowTemplate.Height = 100;

                dataGridView1.Columns.Add("title", "Title");

                DataGridViewImageColumn ImageColumn = new DataGridViewImageColumn();
                ImageColumn.HeaderText = "Image";
                ImageColumn.Name = "ImageColumn";
                ImageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dataGridView1.Columns.Add(ImageColumn);

                fetchnotifcations();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void fetchnotifcations()
        {
            MainClass.dbConnection.Open();
            string qry = "select notificationTitle as Title, notificationImage as Image from tbl_Notifications order by notificationTitle desc";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader["Title"], reader["Image"]);
            }
            MainClass.dbConnection.Close();
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Do you want to clear notifications?", "Clear Notifications", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.Yes)
            {
                MainClass.dbConnection.Open();
                string qry = "truncate table tbl_Notifications";
                SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                cmd.ExecuteNonQuery();
                MainClass.dbConnection.Close();
                fetchnotifcations();
            }

        }
    }
}
