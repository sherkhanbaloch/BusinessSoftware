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
using AForge;
using AForge.Video;
using AForge.Video.DirectShow;
using System.Drawing;
using System.Drawing.Imaging;

namespace BusinessSoftware
{
    public partial class frmAddEmployee : Form
    {
        public frmAddEmployee()
        {
            InitializeComponent();

            cameraList();
        }

        private FilterInfoCollection captureDevices;
        private VideoCaptureDevice videoDevices;

        public void cameraList()
        {
            captureDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            foreach (FilterInfo devices in captureDevices)
            {
                cameraListCmb.Items.Add(devices.Name);
            }
        }

        private void frmAddEmployee_Load(object sender, EventArgs e)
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
                    nametxt.Focus();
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
                if (MainClass.stringPattern.IsMatch(nametxt.Text) && cnicTxt.Text != "" && phonetxt.Text != "" && addresstxt.Text != "")
                {
                    addEmployee();
                    nametxt.Text = cnicTxt.Text = phonetxt.Text = addresstxt.Text = "";
                    fetchID();
                    nametxt.Focus();
                }

                else
                {
                    MessageBox.Show("Enter Valid Data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                if (MainClass.stringPattern.IsMatch(nametxt.Text) && cnicTxt.Text != "" && phonetxt.Text != "" && addresstxt.Text != "")
                {
                    updateEmployee();
                }

                else
                {
                    MessageBox.Show("Enter Valid Data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            string qry = "select count(EmployeeID)+1 as ID from tbl_Employee";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            idtxt.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void addEmployee()
        {
            MemoryStream stream = new MemoryStream();
            pictureBox1.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
            byte[] pic = stream.ToArray();

            MainClass.dbConnection.Open();
            string qry = "insert into tbl_Employee values ('" + idtxt.Text + "', '" + dateofJoiningtxt.Value.ToString("yyyy-MM-dd") + "', '" + nametxt.Text + "', '" + cnicTxt.Text + "', '" + phonetxt.Text + "', '" + basicPayTxt.Text + "', '" + addresstxt.Text + "', @image, 1)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.Parameters.AddWithValue("@image", pic);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Employee Added.");
            MainClass.dbConnection.Close();
        }

        public void updateEmployee()
        {
            MemoryStream stream = new MemoryStream();
            pictureBox1.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
            byte[] pic = stream.ToArray();

            MainClass.dbConnection.Open();
            string qry = "update tbl_Employee set dateofJoining = '" + Convert.ToDateTime(dateofJoiningtxt.Text) + "', employeeName = '" + nametxt.Text + "', employeePhone = '" + phonetxt.Text + "', basicPay = '" + basicPayTxt.Text + "', employeeAddress = '" + addresstxt.Text + "', employeeCNIC = '" + cnicTxt.Text + "', employeePicture = @image where customerID = '" + idtxt.Text + "'";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            cmd.Parameters.AddWithValue("@image", pic);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Employee Updated.");
            MainClass.dbConnection.Close();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                videoDevices = new VideoCaptureDevice(captureDevices[cameraListCmb.SelectedIndex].MonikerString);
                videoDevices.NewFrame += VideoDevices_NewFrame;
                videoDevices.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void VideoDevices_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            try
            {
                pictureBox1.Image = (Bitmap)eventArgs.Frame.Clone();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            try
            {
                Image img = (Bitmap)pictureBox1.Image.Clone();
                pictureBox1.Image = img;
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
                    if (videoDevices.IsRunning == true)
                    {
                        videoDevices.Stop();
                    }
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
            if (videoDevices.IsRunning == true)
            {
                videoDevices.Stop();
            }
        }
    }
}

