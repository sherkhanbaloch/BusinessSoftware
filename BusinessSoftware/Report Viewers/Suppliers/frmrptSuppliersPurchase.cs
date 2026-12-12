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
    public partial class frmrptSuppliersPurchase : Form
    {
        public frmrptSuppliersPurchase()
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


        Reports.English.Suppliers.rptSuppliersPurchaseList rptList = new Reports.English.Suppliers.rptSuppliersPurchaseList();
        Reports.English.Suppliers.rptSuppliersPurchaseChart rptChart = new Reports.English.Suppliers.rptSuppliersPurchaseChart();

        private void frmrptSuppliersList_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                crystalReportViewer1.ReportSource = rptList;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listRB_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (listRB.Checked)
                {
                    crystalReportViewer1.ReportSource = rptList;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void chartRB_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chartRB.Checked)
                {
                    crystalReportViewer1.ReportSource = rptChart;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
