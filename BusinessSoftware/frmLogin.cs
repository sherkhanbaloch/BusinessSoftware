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
using AForge;
using AForge.Video;
using AForge.Video.DirectShow;
using System.Drawing;
using System.Drawing.Imaging;

namespace BusinessSoftware
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            btnLogin.Click += BtnLogin_Click;
            passwordtxt.KeyPress += Passwordtxt_KeyPress;
            showPasschk.CheckedChanged += ShowPasschk_CheckedChanged;

            loadCredentials();

            //cameraList();
        }

        private FilterInfoCollection captureDevices;
        private VideoCaptureDevice videoDevices;

        List<string> list = new List<string>();

        public void cameraList()
        {
            captureDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            foreach (FilterInfo devices in captureDevices)
            {
                //  cameraListCmb.Items.Add(devices.Name);
                list.Add(devices.Name);
            }
        }

        private void Passwordtxt_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    if (rolecmb.Text != "")
                    {

                        if (userNametxt.Text == "Admin" && passwordtxt.Text == "123")
                        {
                            frmMDI mdi = new frmMDI();
                            mdi.Show();
                        }
                        else
                        {
                            userLogin();
                        }

                        if (incorrectPasswordCount == 3)
                        {
                            pictureBox3.Image = (Bitmap)pictureBox2.Image.Clone();

                            //addSecretImage();
                            incorrectPasswordCount = 0;

                            if (videoDevices.IsRunning == true)
                            {
                                videoDevices.Stop();
                            }
                        }
                        addLoginDetails();
                        if (videoDevices.IsRunning == true)
                        {
                            videoDevices.Stop();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Select User Role.");
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ShowPasschk_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (passwordtxt.UseSystemPasswordChar == true)
                {
                    passwordtxt.UseSystemPasswordChar = false;
                }
                else if (passwordtxt.UseSystemPasswordChar == false)
                {
                    passwordtxt.UseSystemPasswordChar = true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (userNametxt.Text == "Admin" && passwordtxt.Text == "123")
                {
                    frmMDI mdi = new frmMDI();
                    mdi.Show();
                }
                else
                {
                    userLogin();
                }

                if (incorrectPasswordCount == 3)
                {
                    pictureBox3.Image = (Bitmap)pictureBox2.Image.Clone();

                    addSecretImage();

                    incorrectPasswordCount = 0;

                    if (videoDevices.IsRunning == true)
                    {
                        videoDevices.Stop();
                    }
                }

                addLoginDetails();
                if (videoDevices.IsRunning == true)
                {
                    videoDevices.Stop();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                timer1.Start();
                videoDevices = new VideoCaptureDevice(captureDevices[list.IndexOf("Integrated Webcam")].MonikerString);
                videoDevices.NewFrame += VideoDevices_NewFrame;
                videoDevices.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                lblDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //public void loadUserNames()
        //{
        //    userNamecmb.Items.Clear();

        //    MainClass.dbConnection.Open();
        //    string qry = "select userName from tbl_Users where userRole = '" + rolecmb.SelectedItem + "'";
        //    SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
        //    SqlDataReader reader = cmd.ExecuteReader();
        //    while (reader.Read())
        //    {
        //        userNamecmb.Items.Add(reader["userName"]);
        //    }
        //    MainClass.dbConnection.Close();
        //}

        public static Image img;
        public static string userid, username, userrole, userLoginDateTime, userLastLogin;
        int incorrectPasswordCount = 0;

        public void userLogin()
        {
            // Code For Initial Login
            MainClass.dbConnection.Open();
            string qry = "select * from tbl_Users where userRole = '" + rolecmb.Text + "' and userName = '" + userNametxt.Text + "' and userPassword = '" + passwordtxt.Text + "' and userStatus = 1";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count == 1)
            {
                userid = dt.Rows[0]["userid"].ToString();
                saveCredentials();
                this.Hide();

                // Image Code
                if (dt.Rows[0]["userImage"] != DBNull.Value)
                {
                    byte[] image = (byte[])(dt.Rows[0]["userImage"]);
                    MemoryStream ms = new MemoryStream(image);
                    img = Image.FromStream(ms);
                }
                else
                {
                    img = Properties.Resources.not_found;
                }
                username = dt.Rows[0]["userName"].ToString();
                userrole = dt.Rows[0]["userRole"].ToString();
                userLoginDateTime = lblDate.Text + " " + lblTime.Text;
                frmMDI mdi = new frmMDI();
                mdi.Show();
            }
            else
            {
                MessageBox.Show("Invalid User Name or Password", "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                incorrectPasswordCount++;
            }
            MainClass.dbConnection.Close();
        }

        public void addSecretImage()
        {
            MemoryStream stream = new MemoryStream();
            pictureBox3.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
            byte[] pic = stream.ToArray();

            string notificationTitle = "This person was trying to login into your application at " + lblDate.Text + " " + lblTime.Text;

            MainClass.dbConnection.Open();
            string qry = "insert into tbl_Notifications values ('" + notificationTitle + "', @image)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.Parameters.AddWithValue("@image", pic);
            cmd.ExecuteNonQuery();
            MainClass.dbConnection.Close();

        }

        private void VideoDevices_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            pictureBox2.Image = (Bitmap)eventArgs.Frame.Clone();
        }

        public void addLoginDetails()
        {
            MainClass.dbConnection.Open();
            // For Insertion New Record
            string qry = "insert into tbl_LoginDetails values ('" + userid + "', '" + userLoginDateTime + "')";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.ExecuteNonQuery();

            // For Retrive Same Record
            string qry2 = "select Top 2 loginID, userID, format(loginDate, 'dd-MMM-yyyy hh:mm:ss tt') as loginDate from tbl_LoginDetails where userID = '" + userid + "' order by loginID desc";
            SqlDataAdapter da = new SqlDataAdapter(qry2, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            try
            {
                userLastLogin = dt.Rows[1]["loginDate"].ToString();
            }
            catch (Exception)
            {
                userLastLogin = "No Previous Login Record Found.";
            }
            MainClass.dbConnection.Close();
        }

        public void saveCredentials()
        {
            if (rememberchk.Checked == true)
            {
                Properties.Settings.Default.userRole = rolecmb.SelectedItem.ToString();
                Properties.Settings.Default.userName = userNametxt.Text;
                Properties.Settings.Default.userPassword = passwordtxt.Text;
                Properties.Settings.Default.Save();
            }
            else
            {
                Properties.Settings.Default.userRole = "";
                Properties.Settings.Default.userName = "";
                Properties.Settings.Default.userPassword = "";
                Properties.Settings.Default.Save();
            }
        }


        public void loadCredentials()
        {
            if (Properties.Settings.Default.userRole != string.Empty)
            {
                rolecmb.Text = Properties.Settings.Default.userRole;
                userNametxt.Text = Properties.Settings.Default.userName;
                passwordtxt.Text = Properties.Settings.Default.userPassword;
                rememberchk.Checked = true;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
