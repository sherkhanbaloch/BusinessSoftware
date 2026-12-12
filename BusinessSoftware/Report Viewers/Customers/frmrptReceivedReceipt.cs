using CrystalDecisions.CrystalReports.Engine;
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
    public partial class frmrptReceivedReceipt : Form
    {
        public frmrptReceivedReceipt()
        {
            InitializeComponent();
        }

        public static DataTable dt = new DataTable();

        Reports.English.Customers.rptReceivedReceipt rpt = new Reports.English.Customers.rptReceivedReceipt();

        private void frmrptReceivedReceipt_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                DataSet ds = new DataSet();

                try
                {
                    ds.Tables.Add(dt);
                }
                catch (Exception)
                {
                    ds.Tables.Add(dt.Copy());
                }

                ds.WriteXmlSchema("../../XML Files//Customers Reports//Customers Payment.xml");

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
