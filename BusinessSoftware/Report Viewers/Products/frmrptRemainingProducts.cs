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
    public partial class frmrptRemainingProducts : Form
    {
        public frmrptRemainingProducts()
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

        Reports.English.Products.rptRemainingProducts rpt = new Reports.English.Products.rptRemainingProducts();

        private void frmrptRemainingProducts_Load(object sender, EventArgs e)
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
                ds.WriteXmlSchema("../../XML Files//Remaining Products.xml");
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
