using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;
using System.Data.SqlClient;
using System.Web;

namespace BusinessSoftware
{
    public partial class frmSMSAndEmail : Form
    {
        public frmSMSAndEmail()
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

        private void frmSMSAndEmail_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                loadEmailandSMSDetails();

                MainClass.styleDataGridView(SMSGridView);
                MainClass.styleDataGridView(EmailGridView);
                receiveEmail();
                receiveSMS();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog fileDialog = new OpenFileDialog();
                fileDialog.Title = "Select Your File";
                fileDialog.Filter = "Images |*.jpeg; *.png; *.jpg; *.gif; *.bmp; | All Files | *.*";

                if (fileDialog.ShowDialog() == DialogResult.OK)
                {
                    attachmenttxt.Text = fileDialog.FileName;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                sendEmail();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                emailtxt.Text = subjecttxt.Text = messagetxt.Text = attachmenttxt.Text = "";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        string mailSmtp, fromMailAddress, userPassword, defaultSMSTitle = "";

        public void loadEmailandSMSDetails()
        {
            MainClass.dbConnection.Open();
            string qry = "select mailSmtp, mailEmailAddress, mailPassword, defaultSMSTitle from tbl_ApplicationsCredentials";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                mailSmtp = dt.Rows[0]["mailSmtp"].ToString();
                fromMailAddress = dt.Rows[0]["mailEmailAddress"].ToString();
                userPassword = dt.Rows[0]["mailPassword"].ToString();
                defaultSMSTitle = dt.Rows[0]["defaultSMSTitle"].ToString();
            }
            MainClass.dbConnection.Close();
        }

        public static string SendSMS(string Masking, string toNumber, string MessageText, string MyUsername, string MyPassword)
        {
            String URI = "https://sendpk.com" +
            "/api/sms.php?" +
            "api_key=" + "923150346814-59efb85e-736a-4406-b26c-681ce648033f" +
            "&sender=" + Masking +
            "&mobile=" + toNumber +
            "&message=" + Uri.UnescapeDataString(MessageText); // Visual Studio 10-15
            //"//&message=" + System.Net.WebUtility.UrlEncode(MessageText);// Visual Studio 12
            try
            {
                WebRequest req = WebRequest.Create(URI);
                WebResponse resp = req.GetResponse();
                var sr = new System.IO.StreamReader(resp.GetResponseStream());
                return sr.ReadToEnd().Trim();
            }
            catch (WebException ex)
            {
                var httpWebResponse = ex.Response as HttpWebResponse;
                if (httpWebResponse != null)
                {
                    switch (httpWebResponse.StatusCode)
                    {
                        case HttpStatusCode.NotFound:
                            return "404:URL not found :" + URI;
                            break;
                        case HttpStatusCode.BadRequest:
                            return "400:Bad Request";
                            break;
                        default:
                            return httpWebResponse.StatusCode.ToString();
                    }
                }
            }
            return null;
        }

        private void btnSendSMS_Click(object sender, EventArgs e)
        {
            string MyApiKey = "923150346814-59efb85e-736a-4406-b26c-681ce648033f";
            string toNumber = phoneTxt.Text;
            string Masking = defaultSMSTitle;
            string MessageText = smsMessageTxt.Text;
            string jsonResponse = SendSMS(Masking, toNumber, MessageText, "923150346814", "afaquejaansendpk");
            Console.Write(jsonResponse);
            MessageBox.Show("SMS Sent To: " + phoneTxt.Text);
        }

        private void emailtxt_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                gridViewPanel.Visible = true;
                panelNametxt.Focus();
            }
        }

        private void panelNametxt_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                gridViewPanel.Visible = false;
                emailtxt.Focus();
            }
        }

        public void sendEmail()
        {
            try
            {
                MailMessage mailMessage = new MailMessage(fromMailAddress, emailtxt.Text, subjecttxt.Text, messagetxt.Text);

                if (attachmenttxt.Text != "")
                {
                    mailMessage.Attachments.Add(new Attachment(attachmenttxt.Text.ToString()));
                }

                SmtpClient smtpClient = new SmtpClient(mailSmtp);

                // Port Number: 587 or 465 or 25
                smtpClient.Port = 587;

                smtpClient.Credentials = new NetworkCredential(fromMailAddress, userPassword);

                smtpClient.EnableSsl = true;

                smtpClient.Send(mailMessage);

                MessageBox.Show("Email Has Been Sent To: " + emailtxt.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void receiveSMS()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("From", typeof(string));
            dt.Columns.Add("Message", typeof(string));
            SMSGridView.DataSource = dt;
        }

        public void receiveEmail()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("From", typeof(string));
            dt.Columns.Add("Subject", typeof(string));
            dt.Columns.Add("Message", typeof(string));
            EmailGridView.DataSource = dt;
        }

    }
}
