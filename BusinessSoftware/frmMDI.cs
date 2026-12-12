using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Speech.Synthesis;
using System.Speech.Recognition;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;

namespace BusinessSoftware
{
    public partial class frmMDI : Form
    {
        public frmMDI()
        {
            InitializeComponent();

            searchFormTxt.TextChanged += SearchFormTxt_TextChanged;
            searchFormTxt.KeyUp += SearchFormTxt_KeyUp;
        }

        private void SearchFormTxt_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void SearchFormTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void logOutMenu_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Dispose();
        }

        private void smsEmailMenu_Click(object sender, EventArgs e)
        {
            openOnce<frmSMSAndEmail>("frmSMSAndEmail");
        }

        //private void sideLabel_Paint(object sender, PaintEventArgs e)
        //{
        //    Font myFont = new Font("Arial", 12);
        //    Brush myBrush = new System.Drawing.SolidBrush(System.Drawing.Color.Black);
        //    e.Graphics.TranslateTransform(30, 170);
        //    e.Graphics.RotateTransform(-90);
        //    e.Graphics.DrawString("Inventory Management System", myFont, myBrush, 0, 0);
        //}

        private void viewCustomersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmCustomers>("frmCustomers");
        }

        private void addCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddCustomer addCustomer = new frmAddCustomer();
            addCustomer.ShowDialog();
        }

        private void customerReceiveBalanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCustomerReceivedBalance customerReceived = new frmCustomerReceivedBalance();
            customerReceived.ShowDialog();
        }

        private void customerRemaningBalanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmCustomerRemainingBalance>("frmCustomerRemainingBalance");
        }

        private void viewProductsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmProducts>("frmProducts");
        }

        private void addProductsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddProducts addProducts = new frmAddProducts();
            addProducts.ShowDialog();
        }

        private void addCategoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddCategory addCategory = new frmAddCategory();
            addCategory.ShowDialog();
        }

        private void productProfitLossToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmProductProfit>("frmProductProfit");
        }

        private void viewInvoicesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmViewBills>("frmViewBills");
        }

        private void addInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddInvoice addInvoice = new frmAddInvoice();
            addInvoice.ShowDialog();
        }

        private void modifyInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditinvoice editInvoice = new frmEditinvoice();
            editInvoice.ShowDialog();
        }

        private void viewSuppliersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmSuppliers>("frmSuppliers");
        }

        private void addSupplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddSuppliers addSuppliers = new frmAddSuppliers();
            addSuppliers.ShowDialog();
        }

        private void addCompanyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddCompany addCompany = new frmAddCompany();
            addCompany.ShowDialog();
        }

        private void paySupplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPaySupplier paySupplier = new frmPaySupplier();
            paySupplier.ShowDialog();
        }

        private void supplierRemainingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmSupplierRemaining>("frmSupplierRemaining");
        }

        private void viewUsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmUsers>("frmUsers");
        }

        private void addUsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUsers addUsers = new frmAddUsers();
            addUsers.ShowDialog();
        }

        private void dashboardMenu_Click(object sender, EventArgs e)
        {
            openOnce<frmDashboard>("frmDashboard");
        }


        private void frmMDI_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                timer1.Start();

                loginProfileMenu.Image = frmLogin.img;
                loginProfileMenu.Text = frmLogin.username;

                autoComplete();

                // openOnce<frmDashboard>("frmDashboard");

                notifyIcon1.Icon = SystemIcons.Application;
                notifyIcon1.BalloonTipTitle = "Business Management System";
                notifyIcon1.BalloonTipText = "Login Successfull. Application is ready for use.";
                notifyIcon1.ShowBalloonTip(1000);

                //  MessageBox.Show(System.Environment.MachineName);

                //string value = "121331-319";
                //value = value.Substring(0,value.IndexOf("-"));
                //MessageBox.Show(value);

                progressBar();

                reportDetails();
            }
            catch (Exception ex)
            {
                MainClass.dbConnection.Close();
                MessageBox.Show(ex.Message);
            }
        }

        public void reportDetails()
        {
            MainClass.dbConnection.Open();
            string qry = "select reportTitle, reportContact, reportAddress, reportLogo from tbl_ApplicationsCredentials";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DataSet ds = new DataSet();
            try
            {
                ds.Tables.Add(dt);
            }
            catch (Exception)
            {
                ds.Tables.Add(dt.Copy());
            }
            ds.WriteXmlSchema("../../XML Files//Settings//reportsDetails.xml");
            MainClass.dbConnection.Close();
        }

        public void progressBar()
        {
            DateTime fromDate;
            DateTime toDate;

            MainClass.dbConnection.Close();
            MainClass.dbConnection.Open();
            string qry = "select * from tbl_ApplicationsCredentials";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["fromDate"] != DBNull.Value && dt.Rows[0]["toDate"] != DBNull.Value)
                {
                    fromDate = Convert.ToDateTime(dt.Rows[0]["fromDate"].ToString());
                    toDate = Convert.ToDateTime(dt.Rows[0]["toDate"].ToString());
                }
                else
                {
                    fromDate = DateTime.Now;
                    toDate = DateTime.Now.AddYears(1);
                }
                MainClass.dbConnection.Close();

                int totalDays = Convert.ToInt32((toDate - fromDate).Days);

                int remainingDays = Convert.ToInt32((toDate - DateTime.Now).Days);

                if (DateTime.Now.Date > toDate.Date)
                {
                    MessageBox.Show("Your Application Is Expired. Please Contact Mr. Afaque Buledi - Cell: 0315-0346814 - Address: Larkana, Sindh, Pakistan.", "Appication Expired.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                }
                else
                {
                    healthProgressBar.Minimum = 0;
                    healthProgressBar.Maximum = totalDays;
                    healthProgressBar.Value = remainingDays;
                }
            }
        }

        private void recycleBinMenu_Click(object sender, EventArgs e)
        {
            openOnce<frmRecycleBin>("frmRecycleBin");
        }

        private void btnCalculator_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(@"C:\Windows\System32\calc.exe");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSpeech_Click(object sender, EventArgs e)
        {
            try
            {
                SpeechSynthesizer ss = new SpeechSynthesizer();
                ss.SetOutputToDefaultAudioDevice();
                ss.Speak("Hello Welcome Mr " + loginProfileMenu.Text + "I am Your Assistant For This Application");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void customerLedgerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmLedger>("frmLedger");
        }

        private void supplierLedgerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmSupplierLedger>("frmSupplierLedger");
        }

        private void cashbookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmCashbook>("frmCashbook");
        }

        private void exitApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do You want to close Application. All Unsaved work can be loss.", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void balanceSheetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmBalanceSheet>("frmBalanceSheet");
        }

        private void trialBalanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmTrialBalance>("frmTrialBalance");
        }

        private void productLedgerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmProductLedger>("frmProductLedger");
        }

        private void remainingProductsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmRemainingProducts>("frmRemainingProducts");
        }

        // Methods
        public void openOnce<T>(string formName) where T : Form, new()
        {
            try
            {
                bool isOpen = false;

                foreach (Form form in Application.OpenForms)
                {
                    if (form.Name == formName)
                    {
                        isOpen = true;
                        form.Focus();
                        break;
                    }
                }

                if (isOpen == false)
                {
                    T frm = new T();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.ControlBox = false;
                    frm.Show();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public void Fileing()
        {
            // --- Method One: ---
            // string dirName = AppDomain.CurrentDomain.BaseDirectory; // Starting Dir
            // FileInfo fileInfo = new FileInfo(dirName);
            // DirectoryInfo parentDir = fileInfo.Directory.Parent;
            // string parentDirName = parentDir.FullName; // Parent of Starting Dir

            // --- Method Two: ---
            // string path = (new FileInfo(Application.ExecutablePath)).Directory.Parent.FullName;

            // --- Method Three: ---
            // MessageBox.Show(Directory.GetParent(Application.ExecutablePath).Parent.FullName);

            // foreach(string files in Directory. .GetFiles(fullpath))
            // {
            //    toolStripTextBox1.AutoCompleteCustomSource.Add(files);
            // }

            // if (!Directory.Exists("D:\\Backups"))
            // {
            //    Directory.CreateDirectory("D:\\Backups");
            // }

            // foreach (string myFiles in Directory.GetFiles("D:\\Backups"))
            // {
            //    FileInfo fileInfo = new FileInfo(myFiles);
            //    listBox1.Items.Add(fileInfo.Name);
            //    File.Copy(myFiles, "D:\\Backups" + fileInfo.Name);
            // }
        }

        public void autoComplete()
        {
            string[] formsNames = { "Customers", "Products", "Suppliers", "Users", "AddCustomer" };
            searchFormTxt.AutoCompleteSource = AutoCompleteSource.CustomSource;
            searchFormTxt.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            searchFormTxt.AutoCompleteCustomSource.AddRange(formsNames);
        }

        private void lockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnKeyboard_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnKeyboard.Text == "Enable Screen Keyboard")
                {
                    //  Process.Start("C:\\Windows\\System32\\osk.exe");
                    string progFiles = @"C:\Program Files\Common Files\Microsoft Shared\ink";
                    string keyboardPath = Path.Combine(progFiles, "TabTip.exe");
                    Process.Start(keyboardPath);
                    btnKeyboard.Text = "Disable Screen Keyboard";
                }
                else if (btnKeyboard.Text == "Disable Screen Keyboard")
                {
                    //Kill all on screen keyboards
                    Process[] oskProcessArray = Process.GetProcessesByName("TabTip");
                    foreach (Process onscreenProcess in oskProcessArray)
                    {
                        onscreenProcess.Kill();
                    }
                    btnKeyboard.Text = "Enable Screen Keyboard";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void connectDatabaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDatabaseConnection frm = new frmDatabaseConnection();
            frm.ShowDialog();
        }

        private void registeredCustomersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmrptCustomersList>("frmrptCustomersList");
        }

        private void currentStockReportToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void productsBarCodesToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            openOnce<frmrptProductsBarcodes>("frmrptProductsBarcodes");
        }

        private void suppliersToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            openOnce<frmrptSuppliersPurchase>("frmrptSuppliersPurchase");
        }

        private void dateWiseBillsToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            openOnce<frmrptDateWiseBills>("frmrptDateWiseBills");
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            openOnce<frmAllReportsViewer>("frmAllReportsViewer");
        }

        private void developerProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDeveloperProfile frm = new frmDeveloperProfile();
            //frm.MdiParent = this;
            frm.Show();

        }

        private void viewEmployeesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmEmployee>("frmEmployee");
        }

        private void addEmployeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEmployee frm = new frmAddEmployee();
            frm.ShowDialog();
        }

        private void payEmployeeSalaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmEmployeeSalary>("frmEmployeeSalary");
        }

        private void viewAttendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmViewAttendance>("frmViewAttendance");
        }

        private void addAttendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmEmployeeAttendance>("frmEmployeeAttendance");

        }

        private void customerLedgerToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void comparativeSalesReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmComparativeSalesReport>("frmComparativeSalesReport");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblCurrentDate.Text = "Current System Date && Time is: " + DateTime.Now.ToString();
        }


        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSettings frm = new frmSettings();
            frm.Show();
        }

        private void btnNotifications_Click(object sender, EventArgs e)
        {
            openOnce<frmNotifications>("frmNotifications");
        }

        private void addPurchaseInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPurchaseProduct purchaseProduct = new frmPurchaseProduct();
            purchaseProduct.ShowDialog();
        }

        private void expiredProductsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmExpiredProducts>("frmExpiredProducts");
        }

        private void nearExpiryProductsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmNearExpiry>("frmNearExpiry");
        }

        private void viewInvoicesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            openOnce<frmViewPurchase>("frmViewPurchase");
        }

        private void viewSalaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openOnce<frmViewSalary>("frmViewSalary");
        }

        private void frmMDI_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Do You want to close Application. All Unsaved work can be loss.", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
