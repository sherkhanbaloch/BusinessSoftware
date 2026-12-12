using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace BusinessSoftware
{
    public partial class frmDatabaseConnection : Form
    {
        public frmDatabaseConnection()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {

                string connectionString;
                string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                if (integratedChk.Checked)
                {
                    if (serverTxt.Text != "" && databaseTxt.Text != "")
                    {
                        if (!Directory.Exists(path + "\\Business Accounting Software"))
                        {
                            Directory.CreateDirectory(path + "\\Business Accounting Software");
                            Directory.CreateDirectory(path + "\\Business Accounting Software\\Settings");
                            connectionString = "Data Source=" + serverTxt.Text + ";Initial Catalog=" + databaseTxt.Text + ";Integrated Security=true;";
                            File.WriteAllText(path + "\\Business Accounting Software\\Settings\\DatabaseConnection", connectionString);
                            DialogResult dr = MessageBox.Show("Settings Saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            if (dr == DialogResult.OK)
                            {
                                frmLogin frm = new frmLogin();
                                frm.Show();
                                this.Dispose();
                            }
                        }
                    }

                    else
                    {
                        MessageBox.Show("Please fill complete data to continue");
                    }
                }

                else
                {
                    if (serverTxt.Text != "" && databaseTxt.Text != "" && userNametxt.Text != "" && passwordTxt.Text != "")
                    {
                        if (!Directory.Exists(path + "\\Business Accounting Software"))
                        {
                            Directory.CreateDirectory(path + "\\Business Accounting Software");
                            Directory.CreateDirectory(path + "\\Business Accounting Software\\Settings");
                            connectionString = "Data Source=" + serverTxt.Text + ";Initial Catalog=" + databaseTxt.Text + ";User ID=" + userNametxt.Text + ";Password=" + passwordTxt.Text + ";";
                            File.WriteAllText(path + "\\Business Accounting Software\\Settings\\DatabaseConnection", connectionString);
                            DialogResult dr = MessageBox.Show("Settings Saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            if (dr == DialogResult.OK)
                            {
                                frmLogin frm = new frmLogin();
                                frm.Show();
                                this.Dispose();
                            }
                        }
                    }

                    else
                    {
                        MessageBox.Show("Please fill complete data to continue");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void frmDatabaseConnection_Load(object sender, EventArgs e)
        {
            if (MainClass.dbConnection.State == ConnectionState.Open)
            {
                MainClass.dbConnection.Close();
            }
        }
    }
}
