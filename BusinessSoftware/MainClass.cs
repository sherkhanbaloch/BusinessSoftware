using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;

namespace BusinessSoftware
{
    class MainClass

    {
        // Connection With User Name & Password
        public static SqlConnection dbConnection = new SqlConnection("Data Source=SQL9001.site4now.net;Initial Catalog=db_ac3562_inventorysys;User Id=db_ac3562_inventorysys_admin;Password=Shuj@123");
        //public static SqlConnection dbConnection = new SqlConnection("Data Source = " + Environment.MachineName + "; Initial Catalog = BusinessSoftware; User ID = \"Afaque Buledi\"; Password = afaque@awbsoftwares");
      //  public static SqlConnection dbConnection = new SqlConnection("workstation id=BusinessSoftware.mssql.somee.com;packet size=4096;user id=afaquejaan_SQLLogin_2;pwd=h6t6uxl7sz;data source=BusinessSoftware.mssql.somee.com;persist security info=False;initial catalog=BusinessSoftware");

        public static void styleDataGridView(DataGridView gridViewName)
        {
            try
            {
                // Design One:

                gridViewName.BorderStyle = BorderStyle.None;
                gridViewName.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
                gridViewName.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                gridViewName.DefaultCellStyle.SelectionBackColor = Color.SeaGreen;
                gridViewName.DefaultCellStyle.SelectionForeColor = Color.White;
                gridViewName.DefaultCellStyle.Font = new Font("Calibri", 10);
                gridViewName.BackgroundColor = Color.FromName("White");
                gridViewName.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
                gridViewName.EnableHeadersVisualStyles = false;
                gridViewName.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                gridViewName.ColumnHeadersDefaultCellStyle.Font = new Font("MS Reference Sans serif", 10);
                gridViewName.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 37, 38);
                gridViewName.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gridViewName.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridViewName.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                gridViewName.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                //DataGridViewColumn gridViewColumn = gridViewName.Columns[0];
                //gridViewColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // Design Two
                //gridViewName.BackgroundColor = Color.White;
                //gridViewName.BorderStyle = BorderStyle.None;
                //gridViewName.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                //gridViewName.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                //gridViewName.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                //gridViewName.RowHeadersVisible = false;
                //gridViewName.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                //gridViewName.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static Regex stringPattern = new Regex("^[a-zA-Z ]+$");

        public static Regex numberPattern = new Regex("^[0-9 .]+$");

        public static Regex stringNumberPattern = new Regex("^[a-zA-Z0-9 ]+$");

        public static void validateDate(DateTimePicker dateTimePicker)
        {
            try
            {
                //string dateToday = DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss");

                //var today = DateTime.Today;
                //var tomorrow = today.AddDays(1);
                //var yesterday = today.AddDays(-1);
                dateTimePicker.Format = DateTimePickerFormat.Custom;
                dateTimePicker.CustomFormat = "MM/dd/yyyy hh:mm:ss";
                dateTimePicker.MaxDate = DateTime.Now.AddDays(2);
                dateTimePicker.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


    }

}
