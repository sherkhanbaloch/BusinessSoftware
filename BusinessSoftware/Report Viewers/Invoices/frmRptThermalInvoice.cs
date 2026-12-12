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
    public partial class frmRptThermalInvoice : Form
    {
        public frmRptThermalInvoice()
        {
            InitializeComponent();
        }

        public static DataTable dt = new DataTable();

        Reports.English.Invoices.rptThermalInvoice rpt = new Reports.English.Invoices.rptThermalInvoice();

        private void frmRptThermalInvoice_Load(object sender, EventArgs e)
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

                ds.WriteXmlSchema("../../XML Files//Customer Invoice.xml");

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
