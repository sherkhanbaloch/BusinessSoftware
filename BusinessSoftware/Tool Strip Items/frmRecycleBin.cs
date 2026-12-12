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
    public partial class frmRecycleBin : Form
    {
        public frmRecycleBin()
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

        private void frmRecycleBin_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                fetchRecord();

                DataGridViewLinkColumn restoreLink = new DataGridViewLinkColumn();
                restoreLink.Name = "restoreLink";
                restoreLink.HeaderText = "Restore";
                restoreLink.Text = "Restore";
                restoreLink.LinkBehavior = LinkBehavior.HoverUnderline;
                restoreLink.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                restoreLink.LinkColor = Color.Blue;
                restoreLink.VisitedLinkColor = Color.Blue;
                restoreLink.UseColumnTextForLinkValue = true;
                dataGridView1.Columns.Add(restoreLink);

                MainClass.styleDataGridView(dataGridView1);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        DataTable dt = new DataTable();
        public void fetchRecord()
        {
            string qry = "select * from vw_RecycleBin";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == dataGridView1.Columns["restoreLink"].Index)
                {
                    MainClass.dbConnection.Open();
                    string qry = "update tbl_" + dataGridView1.CurrentRow.Cells["Type"].Value.ToString() + "s set " + dataGridView1.CurrentRow.Cells["Type"].Value.ToString() + "status = 1 where " + dataGridView1.CurrentRow.Cells["Type"].Value.ToString() + "ID = " + dataGridView1.CurrentRow.Cells["ID"].Value.ToString();
                    SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Restored Successfully.");
                    MainClass.dbConnection.Close();
                    dt.Clear();
                    fetchRecord();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void searchTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dt.DefaultView.RowFilter = string.Format("Name LIKE '%" + searchTxt.Text + "%'", searchTxt.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void filterCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                dt.DefaultView.RowFilter = string.Format("Type LIKE '%" + filterCmb.SelectedItem.ToString() + "%'", filterCmb.SelectedItem.ToString());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
