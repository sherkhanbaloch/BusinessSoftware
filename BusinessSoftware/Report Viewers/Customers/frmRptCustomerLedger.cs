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
    public partial class frmRptCustomerLedger : Form
    {
        public frmRptCustomerLedger()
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

        public static DataTable dt = new DataTable();

        private void frmRptCustomerLedger_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                dt.Clear();
                fetchCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        List<string> IDList = new List<string>();

        List<string> PhoneList = new List<string>();

        string customerID = "0";
        string customerphone = "0";

        public void fetchCustomers()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_CustomerLedgerBalance";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                nameCmb.Items.Add(reader["Name"]);
                IDList.Add(reader["ID"].ToString());
                PhoneList.Add(reader["Phone"].ToString());
            }
            MainClass.dbConnection.Close();
        }

        public void fetchLedgerProcedure()
        {
            MainClass.dbConnection.Open();
            string qry = "exec sp_CustomerLedgerForPrint '" + idtxt.Text + "', '" + fromDtp.Value.ToString("yyyy-MM-dd") + "', '" + toDtp.Value.ToString("yyyy-MM-dd") + "'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            MainClass.dbConnection.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                customerID = IDList[nameCmb.SelectedIndex];
                customerphone = PhoneList[nameCmb.SelectedIndex];

                idtxt.Text = customerID;
                phonetxt.Text = customerphone;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                fetchLedgerProcedure();
                DataSet ds = new DataSet();
                Reports.English.Customers.rptCustomerLedger rpt = new Reports.English.Customers.rptCustomerLedger();
                try
                {
                    ds.Tables.Add(dt);
                }
                catch (Exception)
                {
                    ds.Tables.Add(dt.Copy());
                }
                ds.WriteXmlSchema("../../XML Files//Customers Reports//Customer Ledger.xml");
                rpt.SetDataSource(ds);
                crystalReportViewer1.ReportSource = rpt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
