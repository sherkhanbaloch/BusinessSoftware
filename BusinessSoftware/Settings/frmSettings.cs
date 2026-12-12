using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusinessSoftware
{
    public partial class frmSettings : Form
    {
        public frmSettings()
        {
            InitializeComponent();
        }

        public void saveReportDetails()
        {
            MemoryStream stream = new MemoryStream();
            pictureBox1.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
            byte[] pic = stream.ToArray();

            MainClass.dbConnection.Open();
            string qry = "update tbl_ApplicationsCredentials set reportTitle = '" + titleTxt.Text + "', reportContact = '" + contactTxt.Text + "', reportAddress = '" + addressTxt.Text + "', reportLogo = @image";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.Parameters.AddWithValue("@image", pic);
            cmd.ExecuteNonQuery();
            MainClass.dbConnection.Close();
            MessageBox.Show("Report Credentials Saved Successfully.");
        }

        public void saveReportsXML()
        {
            MainClass.dbConnection.Open();
            string qry = "select reportTitle, reportContact, reportAddress, reportLogo from tbl_ApplicationsCredentials";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            MainClass.dbConnection.Close();

            DataSet ds = new DataSet();
            try
            {
                ds.Tables.Add(dt);
            }
            catch (Exception)
            {
                ds.Tables.Add(dt.Copy());
            }
            ds.WriteXmlSchema("../../XML Files//Settings//Reports Details.xml");
        }

        public void loadReportsDetails()
        {
            MainClass.dbConnection.Open();
            string qry = "select reportTitle, reportContact, reportAddress, reportLogo from tbl_ApplicationsCredentials";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                titleTxt.Text = dt.Rows[0]["reportTitle"].ToString();
                contactTxt.Text = dt.Rows[0]["reportContact"].ToString();
                addressTxt.Text = dt.Rows[0]["reportAddress"].ToString();
                byte[] image = (byte[])(dt.Rows[0]["reportLogo"]);
                MemoryStream ms = new MemoryStream(image);
                pictureBox1.Image = Image.FromStream(ms);
            }
            MainClass.dbConnection.Close();
        }

        public void saveEmailandSMSDetails()
        {
            MainClass.dbConnection.Open();
            string qry = "update tbl_ApplicationsCredentials set mailSmtp = '" + mailSMTPCmb.Text + "', mailEmailAddress = '" + mailAddressTxt.Text + "', mailPassword = '" + mailPasswordTxt.Text + "' , defaultSMSTitle = '" + SMSTitletxt.Text + "' ";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Email and SMS Details Saved Successfully.");
            MainClass.dbConnection.Close();
        }

        public void loadEmailandSMSDetails()
        {
            MainClass.dbConnection.Open();
            string qry = "select mailSmtp, mailEmailAddress, mailPassword, defaultSMSTitle from tbl_ApplicationsCredentials";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                mailSMTPCmb.Text = dt.Rows[0]["mailSmtp"].ToString();
                mailAddressTxt.Text = dt.Rows[0]["mailEmailAddress"].ToString();
                mailPasswordTxt.Text = dt.Rows[0]["mailPassword"].ToString();
                SMSTitletxt.Text = dt.Rows[0]["defaultSMSTitle"].ToString();
                MainClass.dbConnection.Close();
            }
        }

        private void frmSettings_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                loadReportsDetails();
                loadEmailandSMSDetails();
            }
            catch (Exception ex)
            {
                MainClass.dbConnection.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                saveReportDetails();
                saveReportsXML();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

        private void btnBackup_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    string path = Directory.GetParent(Application.ExecutablePath).Parent.Parent.FullName + "\\Database Backup\\";

                    MainClass.dbConnection.Open();
                    string qry = "BACKUP DATABASE BusinessSoftware TO DISK = '" + folderBrowserDialog.SelectedPath + "BusinessSoftware " + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".bak'";
                    SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Database Backup Done.");
                    MainClass.dbConnection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCopyMDF_Click(object sender, EventArgs e)
        {
            try
            {
                File.Copy(@"C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\BusinessSoftware.mdf", @"D:\Backups\BusinessSoftware");
                File.Copy(@"C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\BusinessSoftware_log.mdf", @"D:\Backups\BusinessSoftware_log");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTruncate_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult dialogResult = MessageBox.Show("Are you sure to delete all your data? you won't be able to recover it.", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.OK)
                {
                    MainClass.dbConnection.Open();
                    string qry = "exec sp_MSforeachtable 'truncate table?'";
                    string qry2 = "exec sp_TruncateDatabase";
                    SqlCommand cmd = new SqlCommand(qry2, MainClass.dbConnection);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Database Truncated.");
                    MainClass.dbConnection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSaveEmailDetails_Click(object sender, EventArgs e)
        {
            saveEmailandSMSDetails();
        }

        private void btnSaveTrial_Click(object sender, EventArgs e)
        {
            if (MainClass.dbConnection.State == ConnectionState.Open)
            {
                MainClass.dbConnection.Close();
            }

            MainClass.dbConnection.Open();
            string qry = "update tbl_ApplicationsCredentials set fromDate = '" + fromDatetxt.Value.ToString("yyyy-MM-dd") + "', toDate = '" + toDatetxt.Value.ToString("yyyy-MM-dd") + "'";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();
            MainClass.dbConnection.Close();
            MessageBox.Show("Application Trial Updated Successfully.");
        }
    }
}

