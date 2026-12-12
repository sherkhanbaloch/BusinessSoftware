using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Data.SqlClient;

namespace BusinessSoftware
{
    public partial class frmAllReportsViewer : Form
    {
        public frmAllReportsViewer()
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

        DataTable dt = new DataTable();

        private void frmAllReportsViewer_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                treeView1.BeginUpdate();

                treeView1.Nodes.Add("Accounting");
                treeView1.Nodes[0].Nodes.Add("Balance Sheet");
                treeView1.Nodes[0].Nodes.Add("Cashbook");
                treeView1.Nodes[0].Nodes.Add("Trial Balance");

                treeView1.Nodes.Add("Customers");
                treeView1.Nodes[1].Nodes.Add("Registered Customers");
                treeView1.Nodes[1].Nodes.Add("Customer Ledger");
                //treeView1.Nodes[0].Nodes.Add("Child 2");
                //treeView1.Nodes[0].Nodes[1].Nodes.Add("Grandchild");
                //treeView1.Nodes[0].Nodes[1].Nodes[0].Nodes.Add("Great Grandchild");

                treeView1.Nodes.Add("Invoices");
                treeView1.Nodes[2].Nodes.Add("Date Wise Total Sale");

                treeView1.Nodes.Add("Products");
                treeView1.Nodes[3].Nodes.Add("Bar Code Stickers");
                treeView1.Nodes[3].Nodes.Add("Current Stock");
                treeView1.Nodes[3].Nodes.Add("Products Details");

                treeView1.Nodes.Add("Suppliers");
                treeView1.Nodes[4].Nodes.Add("Total Purchased (List)");
                treeView1.Nodes[4].Nodes.Add("Total Purchased (Charts)");

                treeView1.EndUpdate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                TreeNode node = treeView1.SelectedNode;

                if (node.Text == "Registered Customers")
                {
                    Reports.English.Customers.rptCustomersList rpt = new Reports.English.Customers.rptCustomersList();
                    rpt.DataSourceConnections[0].SetConnection(Environment.MachineName, "BusinessSoftware", true);
                    crystalReportViewer1.ReportSource = rpt;
                    crystalReportViewer1.RefreshReport();
                }
                else if (node.Text == "Customer Ledger")
                {
                    frmRptCustomerLedger frm = new frmRptCustomerLedger();
                    frm.ShowDialog();
                }
                else if (node.Text == "Date Wise Total Sale")
                {
                    Reports.English.Invoices.rptDateWiseBills rpt = new Reports.English.Invoices.rptDateWiseBills();
                    rpt.DataSourceConnections[0].SetConnection(Environment.MachineName, "BusinessSoftware", true);
                    crystalReportViewer1.ReportSource = rpt;
                    crystalReportViewer1.RefreshReport();
                }
                else if (node.Text == "Bar Code Stickers")
                {
                    Reports.English.Products.rptProductsBarcodes rpt = new Reports.English.Products.rptProductsBarcodes();
                    rpt.DataSourceConnections[0].SetConnection(Environment.MachineName, "BusinessSoftware", true);
                    crystalReportViewer1.ReportSource = rpt;
                    crystalReportViewer1.RefreshReport();
                }
                else if (node.Text == "Current Stock")
                {
                    Reports.English.Products.rptCurrentStock rpt = new Reports.English.Products.rptCurrentStock();
                    rpt.DataSourceConnections[0].SetConnection(Environment.MachineName, "BusinessSoftware", true);
                    crystalReportViewer1.ReportSource = rpt;
                    crystalReportViewer1.RefreshReport();
                }
                else if (node.Text == "Products Details")
                {
                    Reports.English.Products.rptProductDetails rpt = new Reports.English.Products.rptProductDetails();
                    rpt.DataSourceConnections[0].SetConnection(Environment.MachineName, "BusinessSoftware", true);
                    crystalReportViewer1.ReportSource = rpt;
                    crystalReportViewer1.RefreshReport();
                }
                else if (node.Text == "Total Purchased (List)")
                {
                    Reports.English.Suppliers.rptSuppliersPurchaseList rptList = new Reports.English.Suppliers.rptSuppliersPurchaseList();
                    rptList.DataSourceConnections[0].SetConnection(Environment.MachineName, "BusinessSoftware", true);
                    crystalReportViewer1.ReportSource = rptList;
                    crystalReportViewer1.RefreshReport();
                }
                else if (node.Text == "Total Purchased (Charts)")
                {
                    Reports.English.Suppliers.rptSuppliersPurchaseChart rptChart = new Reports.English.Suppliers.rptSuppliersPurchaseChart();
                    rptChart.DataSourceConnections[0].SetConnection(Environment.MachineName, "BusinessSoftware", true);
                    crystalReportViewer1.ReportSource = rptChart;
                    crystalReportViewer1.RefreshReport();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
