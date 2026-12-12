using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusinessSoftware
{
    public partial class frmDeveloperProfile : Form
    {
        public frmDeveloperProfile()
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

        private void frmDeveloperProfile_Load(object sender, EventArgs e)
        {
            if (MainClass.dbConnection.State == ConnectionState.Open)
            {
                MainClass.dbConnection.Close();
            }
        }
    }
}
