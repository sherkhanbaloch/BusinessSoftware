using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web;
using System.Net;
using System.Net.Mail;
using System.Threading;

namespace BusinessSoftware
{
    public partial class frmSplashScreen : Form
    {
        public frmSplashScreen()
        {
            InitializeComponent();
        }

        ManagementObjectSearcher searcherComputerSystem = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem");

        ManagementObjectSearcher searcherDiskDrive = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");

        ManagementObjectSearcher searcherOperatingSystem = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");

        ManagementObjectSearcher searcherProcessor = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");


        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            for (int i = 0; i <= 100; i++)
            {
                // 5 is more fast than 10.
                Thread.Sleep(20);
                backgroundWorker1.ReportProgress(i);
            }
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            //label2.Text = "Loading " + e.ProgressPercentage.ToString() + "%";
            progressBar1.Value = e.ProgressPercentage;
            if (e.ProgressPercentage == 100)
            {
                this.Hide();
                frmLogin login = new frmLogin();
                login.Show();
            }
        }

        private void frmSplashScreen_Load(object sender, EventArgs e)
        {
            backgroundWorker1.RunWorkerAsync();
            SystemInformation();
            // sendEmail();
        }

        string Message = "";

        public void SystemInformation()
        {
            string msgComputerSystem = "";
            foreach (ManagementObject obj in searcherComputerSystem.Get())
            {
                msgComputerSystem = "Computer System: \n Manufacturer: " + obj["Manufacturer"].ToString() + "\n Model: " + obj["Model"].ToString() + "\n Name: " + obj["Name"].ToString() + "\n Prmary Owner Name: " + obj["PrimaryOwnerName"].ToString() + "\n User Name: " + obj["UserName"].ToString();
            }

            string msgDiskDrive = "";
            foreach (ManagementObject obj in searcherDiskDrive.Get())
            {
                UInt64 byteSize = Convert.ToUInt64(obj["Size"]);
                double GBSize = byteSize / 1e+9;

                msgDiskDrive = "Disk Drive: \n Caption: " + obj["Caption"].ToString() + "\n Manufacturer: " + obj["Manufacturer"].ToString() + "\n Model: " + obj["Model"].ToString() + "\n Serial Number: " + obj["SerialNumber"].ToString() + "\n Size: " + GBSize.ToString();
            }

            string msgOperatingSystem = "";
            foreach (ManagementObject obj in searcherOperatingSystem.Get())
            {
                msgOperatingSystem = "Operating System: \n Caption: " + obj["Caption"].ToString() + "\n Manufacturer: " + obj["Manufacturer"].ToString() + "\n Registered Users: " + obj["RegisteredUser"].ToString() + "\n Serial Number: " + obj["SerialNumber"].ToString() + "\n OS Architecture: " + obj["OSArchitecture"].ToString();
            }

            string msgProcessor = "";
            foreach (ManagementObject obj in searcherProcessor.Get())
            {
                msgProcessor = "Processor: \n Name: " + obj["Name"].ToString();
            }

            Message = msgComputerSystem + "\n\n" + msgDiskDrive + "\n\n" + msgOperatingSystem + "\n\n" + msgProcessor;
        }

        public void sendEmail()
        {
            try
            {
                MailMessage mailMessage = new MailMessage("afaquejaanbuledi@hotmail.com", "afaquejaanbuledi@gmail.com", "Business Management System", Message);
                SmtpClient smtpClient = new SmtpClient("smtp.outlook.com");
                smtpClient.Port = 587;
                smtpClient.Credentials = new NetworkCredential("afaquejaanbuledi@hotmail.com", "khansherbalochhotmail123");
                smtpClient.EnableSsl = true;
                smtpClient.Send(mailMessage);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
