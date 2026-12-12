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
using Zen.Barcode;
using System.Drawing.Drawing2D;

namespace BusinessSoftware
{
    public partial class frmDashboard : Form
    {
        public frmDashboard()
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

        private void frmHome_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                PictureBoxUserImage.Image = frmLogin.img;
                lblUserID.Text = frmLogin.userid;
                lblUserName.Text = frmLogin.username;
                lblPosition.Text = frmLogin.userrole;
                lblCurrentLogin.Text = frmLogin.userLoginDateTime;
                lblLastLogin.Text = frmLogin.userLastLogin;

                countCustomers();
                countProducts();
                countSuppliers();
                countEmployees();
                countCompanies();
                countCategories();
                countUsers();

                todaySale();
                todayPuchased();
                todayReceived();
                todayPaidBalance();
                todayCredit();
                todayDebit();
                todayTransactions();

                // QR Code
                string qrCodeText = "Business Management System - Final Version is Licenced To: Demo Version.";
                CodeQrBarcodeDraw qrCode = BarcodeDrawFactory.CodeQr;
                qrCodePictureBox.Image = qrCode.Draw(qrCodeText, 50);

                // Bar Code
                Code128BarcodeDraw barCode = BarcodeDrawFactory.Code128WithChecksum;
                //barCodePictureBox.Image = barCode.Draw(qrCodeText, 50);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void countCustomers()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CountCustomers";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblTotalCustomers.Text = dt.Rows[0][0].ToString();
            lblCustomerBalance.Text = dt.Rows[1][0].ToString();
            lblActiveCustomers.Text = dt.Rows[2][0].ToString();
            lblDeactiveCustomers.Text = dt.Rows[3][0].ToString();
            MainClass.dbConnection.Close();
        }
        public void countProducts()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CountProducts";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblTotalProducts.Text = dt.Rows[0][0].ToString();
            lblOutofStock.Text = dt.Rows[1][0].ToString();
            lblNearExpiry.Text = dt.Rows[2][0].ToString();
            lblExpired.Text = dt.Rows[3][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void countSuppliers()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CountSuppliers";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblTotalSupplier.Text = dt.Rows[0][0].ToString();
            lblSupplierBalance.Text = dt.Rows[1][0].ToString();
            lblActiveSuppliers.Text = dt.Rows[2][0].ToString();
            lblDeactiveSuppliers.Text = dt.Rows[3][0].ToString();
            MainClass.dbConnection.Close();
        }
        public void countEmployees()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CountEmployees";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblTotalEmployee.Text = dt.Rows[0][0].ToString();
            lblEmployeeSalary.Text = dt.Rows[1][0].ToString();
            lblPresentEmployee.Text = dt.Rows[2][0].ToString();
            int absent = Convert.ToInt32(dt.Rows[0][0].ToString()) - Convert.ToInt32(dt.Rows[2][0].ToString());
            lblAbsentEmployee.Text = absent.ToString();
            MainClass.dbConnection.Close();
        }

        public void countCompanies()
        {
            MainClass.dbConnection.Open();
            string qry = "select count(companyID) as Companies from tbl_Company where companyStatus = 1";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblCompanies.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void countCategories()
        {
            MainClass.dbConnection.Open();
            string qry = "select count(categoryID) as Categories from tbl_Category where categoryStatus = 1";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblCategories.Text = dt.Rows[0][0].ToString();
            MainClass.dbConnection.Close();
        }


        public void countUsers()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CountUsers";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblUsers.Text = dt.Rows[0][0].ToString();
            lblActiveUsers.Text = dt.Rows[1][0].ToString();
            lblDeactiveUsers.Text = dt.Rows[2][0].ToString();
            MainClass.dbConnection.Close();
        }

        public void todaySale()
        {
            MainClass.dbConnection.Open();
            string qry = "select isnull(SUM(netAmount), 0) as todaySale from tbl_Bill where Format(billDate, 'dd/MM/yyyy') = Format(GETDATE(), 'dd/MM/yyyy')";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblSaleToday.Text = dt.Rows[0]["todaySale"].ToString();
            MainClass.dbConnection.Close();
        }

        public void todayPuchased()
        {
            MainClass.dbConnection.Open();
            string qry = "select isnull(SUM(netAmount), 0) as todayPurchased from tbl_Purchase where Format(purchaseDate, 'dd/MM/yyyy') = Format(GETDATE(), 'dd/MM/yyyy')";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblPurchasedToday.Text = dt.Rows[0]["todayPurchased"].ToString();
            MainClass.dbConnection.Close();
        }

        public void todayReceived()
        {
            MainClass.dbConnection.Open();
            string qry = "select isnull(SUM(receivedAmount), 0) as todayReceived from tbl_CustomerReceived where Format(receivedDate, 'dd/MM/yyyy') = Format(GETDATE(), 'dd/MM/yyyy')";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblReceivedToday.Text = dt.Rows[0]["todayReceived"].ToString();
            MainClass.dbConnection.Close();
        }

        public void todayPaidBalance()
        {
            MainClass.dbConnection.Open();
            string qry = "select isnull(SUM(payAmount), 0) as todayPaid from tbl_PaySupplier where Format(payDate, 'dd/MM/yyyy') = Format(GETDATE(), 'dd/MM/yyyy')";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblPaidToday.Text = dt.Rows[0]["todayPaid"].ToString();
            MainClass.dbConnection.Close();
        }

        public void todayCredit()
        {
            MainClass.dbConnection.Open();
            string qry = "select isnull(SUM(Credit), 0) as todayCredit from vw_Cashbook where Format(Date, 'dd/MM/yyyy') = Format(GETDATE(), 'dd/MM/yyyy')";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblCreditToday.Text = dt.Rows[0]["todayCredit"].ToString();
            MainClass.dbConnection.Close();
        }


        public void todayDebit()
        {
            MainClass.dbConnection.Open();
            string qry = "select isnull(SUM(Debit), 0) as todayDebit from vw_Cashbook where Format(Date, 'dd/MM/yyyy') = Format(GETDATE(), 'dd/MM/yyyy')";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lblDebitToday.Text = dt.Rows[0]["todayDebit"].ToString();
            MainClass.dbConnection.Close();
        }

        public void todayTransactions()
        {
            int transactions = Convert.ToInt32(lblSaleToday.Text) + Convert.ToInt32(lblPurchasedToday.Text) + Convert.ToInt32(lblReceivedToday.Text) + Convert.ToInt32(lblPaidToday.Text);
            lblTransaction.Text = transactions.ToString();
        }

        private void panelCredit_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Pen pen = new Pen(Color.FromArgb(0, 147, 233), 1);
            Rectangle rectangle = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectangle, Color.FromArgb(0, 147, 233), Color.FromArgb(128, 208, 199), LinearGradientMode.Horizontal);
            graphics.FillRectangle(linearGradientBrush, rectangle);
            graphics.DrawRectangle(pen, rectangle);
        }

        private void panelDebit_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Pen pen = new Pen(Color.FromArgb(251, 171, 126), 1);
            Rectangle rectangle = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectangle, Color.FromArgb(251, 171, 126), Color.FromArgb(247, 206, 104), LinearGradientMode.Horizontal);
            graphics.FillRectangle(linearGradientBrush, rectangle);
            graphics.DrawRectangle(pen, rectangle);
        }

        private void panelTotalTransaction_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Pen pen = new Pen(Color.FromArgb(139, 198, 236), 1);
            Rectangle rectangle = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectangle, Color.FromArgb(139, 198, 236), Color.FromArgb(149, 153, 226), LinearGradientMode.Horizontal);
            graphics.FillRectangle(linearGradientBrush, rectangle);
            graphics.DrawRectangle(pen, rectangle);
        }
    }
}
