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


namespace BusinessSoftware
{
    public partial class frmProductLedger : Form
    {
        public frmProductLedger()
        {
            InitializeComponent();
            nametxt.KeyUp += Nametxt_KeyUp;
            productsGridView.CellContentClick += ProductsGridView_CellContentClick;
            productsGridView.KeyDown += ProductsGridView_KeyDown;
            panelProductNametxt.TextChanged += PanelProductNametxt_TextChanged;
            panelProductNametxt.KeyUp += PanelProductNametxt_KeyUp;
        }

        private void PanelProductNametxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F1)
                {
                    productPanel.Visible = false;
                }
                else if (e.KeyCode == Keys.Down)
                {
                    productsGridView.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void PanelProductNametxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                productDt.DefaultView.RowFilter = string.Format("Name LIKE '%" + panelProductNametxt.Text + "%'", panelProductNametxt.Text);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ProductsGridView_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                insertProducts();
                dt.Clear();
                fetchLedgerProcudure();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ProductsGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                insertProducts();
                dt.Clear();
                fetchLedgerProcudure();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Nametxt_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F1)
                {
                    productPanel.Visible = true;
                    panelProductNametxt.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void frmProductLedger_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.dbConnection.State == ConnectionState.Open)
                {
                    MainClass.dbConnection.Close();
                }

                MainClass.styleDataGridView(dataGridView1);

                fetchProducts();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        DataTable productDt = new DataTable();
        public void fetchProducts()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from vw_ProductLedgerStock";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(productDt);
            productsGridView.DataSource = productDt;
            MainClass.dbConnection.Close();
        }

        DataTable dt = new DataTable();
        public void fetchLedgerProcudure()
        {
            MainClass.dbConnection.Open();
            string qry = "exec sp_ProductLedger '" + idtxt.Text + "'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.dbConnection.Close();
        }

        public void insertProducts()
        {
            idtxt.Text = productsGridView.CurrentRow.Cells[0].Value.ToString();
            nametxt.Text = productsGridView.CurrentRow.Cells[1].Value.ToString();
            Barcodetxt.Text = productsGridView.CurrentRow.Cells[2].Value.ToString();
            stockTxt.Text = productsGridView.CurrentRow.Cells[3].Value.ToString();
            productPanel.Visible = false;
        }
    }
}
