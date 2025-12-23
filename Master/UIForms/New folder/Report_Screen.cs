using ExceptionLib;
using HelperClassLib;
using Master;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Master.UI
{
    public partial class Report : Form
    {
        public Report()
        {
            InitializeComponent();
            float xRatio = (float)Screen.PrimaryScreen.Bounds.Width / GlobalVariable.OrginalFormWidth;
            float yRatio = (float)Screen.PrimaryScreen.Bounds.Height / GlobalVariable.OrginalFormHeight;
            GlobalVariable.ResizeAllControls(this, xRatio, yRatio);
            dtpFromDatePrdata.MinDate = Convert.ToDateTime("01-01-2000");
            //dtpFromDateMachStatus.MinDate = Convert.ToDateTime("01-01-2000");
            //dtpFromDateMacnHelth.MinDate = Convert.ToDateTime("01-01-2000");
            dtpToDatePrdata.MinDate = Convert.ToDateTime("01-01-2000");
            //dtpToDateMachStatus.MinDate = Convert.ToDateTime("01-01-2000");
            //dtpToDateMacnHelth.MinDate = Convert.ToDateTime("01-01-2000");
            dtpToDatePrdata.MaxDate = Convert.ToDateTime("01-01-2050");
            //dtpToDateMachStatus.MaxDate = Convert.ToDateTime("01-01-2050");
            //dtpToDateMacnHelth.MaxDate = Convert.ToDateTime("01-01-2050");  
            dtpFromDatePrdata.MaxDate = Convert.ToDateTime("01-01-2050");
            //dtpFromDateMachStatus.MaxDate = Convert.ToDateTime("01-01-2050");
            //dtpFromDateMacnHelth.MaxDate = Convert.ToDateTime("01-01-2050");
            dtpFromDatePrdata.Value = DateTime.Today;
            //dtpFromDateMachStatus.Value = DateTime.Today;
            //dtpFromDateMacnHelth.Value = DateTime.Today;
            dtpToDatePrdata.Value = DateTime.Today;
            //    dtpToDateMachStatus.Value = DateTime.Today;
            //    dtpToDateMacnHelth.Value = DateTime.Today;
            lblProductionHeader.Left = (tabProductionReport.ClientSize.Width - lblProductionHeader.Width) / 2;

            dgvMachineStatus.AllowUserToAddRows = false;
            dgvMachineHealth.AllowUserToAddRows = false;

            dtpFromDateMachinestatus.MinDate = new DateTime(2000, 1, 1);
            dtpToDateMachinestatus.MaxDate = new DateTime(2050, 1, 1);
            dtpFromDateMachinehlth.MinDate = new DateTime(2000, 1, 1);
            dtpFromDateMachinehlth.MaxDate = new DateTime(2050, 1, 1);

            dtpToDateMachinestatus.MinDate = new DateTime(2000, 1, 1);
            dtpToDateMachinestatus.MaxDate = new DateTime(2050, 1, 1);
            dtpToDateMachinehlth.MinDate = new DateTime(2000, 1, 1);
            dtpToDateMachinehlth.MaxDate = new DateTime(2050, 1, 1);


            dtpFromDateMachinestatus.Margin = new Padding(0);
            dtpFromDateMachinestatus.Margin = new Padding(0);
            dtpFromDateMachinehlth.Margin = new Padding(0);
            dtpFromDateMachinehlth.Margin = new Padding(0);

            dtpToDateMachinestatus.Margin = new Padding(0);
            dtpToDateMachinestatus.Margin = new Padding(0);
            dtpToDateMachinehlth.Margin = new Padding(0);
            dtpToDateMachinehlth.Margin = new Padding(0);

            dtpFromDateMachinestatus.Value = DateTime.Today;
            dtpFromDateMachinehlth.Value = DateTime.Today;

            dtpToDateMachinestatus.Value = DateTime.Today;
            dtpToDateMachinehlth.Value = DateTime.Today;

        }
        public string MshHeader = "Production Report";
        private void dtpFromDatePrdata_ValueChanged(object sender, EventArgs e)
        {
            try
            {
               // dtpToDatePrdata.MinDate = dtpFromDatePrdata.Value;
            }
            catch (Exception)
            {
            }
        }

        private void dtpFromDateMachStatus_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtpFromDateMacnHelth_ValueChanged(object sender, EventArgs e)
        {
            
        }

        private void btnLoadPrdata_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    String shift = "";
            //    if (dtpFromDatePrdata.Value > DateTime.Now.Date || dtpToDatePrdata.Value > DateTime.Now.Date)
            //    {
            //        MessageBox.Show("Please Select valid Date", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        dtpToDatePrdata.Focus();
            //        return;
            //    }
            //    if (dtpFromDatePrdata.Value.Date > dtpToDatePrdata.Value.Date || dtpToDatePrdata.Value.Date < dtpFromDatePrdata.Value.Date)
            //    {
            //        MessageBox.Show("Please Select valid Date", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        dtpToDatePrdata.Focus();
            //        return;
            //    }
            //    if (cmbShiftPrdata.SelectedItem != null)
            //    {
            //        shift = cmbShiftPrdata.SelectedItem.ToString();
            //    }

            //    if (shift == string.Empty)
            //    {
            //        MessageBox.Show("Please Select Shift", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        cmbShiftPrdata.Focus();
            //        return;
            //    }

            //    String BarCode = "";
            //    BarCode = txtBarcodePrdata.Text.Trim();

            //    if (BarCode == string.Empty || BarCode == "")
            //    {
            //        MessageBox.Show("Please Enter Barcode", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        txtBarcodePrdata.Focus();
            //        return;
            //    }
            //    MessageBox.Show("No Data Available", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            //catch (Exception)
            //{

            //    throw;
            //}
            try
            {
                string From_Date = dtpFromDatePrdata.Value.ToString("dd_MM_yyyy_HH");
                string To_Date = dtpToDatePrdata.Value.ToString("dd_MM_yyyy_HH");

                LoadCsvLogsToGrid(From_Date, To_Date, GlobalVariable.Log_Path + @"\Production_Log\", Report_Grid, cmbShiftPrdata.Text.ToString());
            }
            catch (Exception)
            {

                throw;
            }

        }
        public static DataTable resultTable = new DataTable();
        public static void LoadCsvLogsToGrid(string fromDateTimeStr, string toDateTimeStr, string folderPath, DataGridView gridView, string shift)
        {
            DateTime fromDateTime;
            DateTime toDateTime;

            // Parse strings to DateTime
            if (!DateTime.TryParseExact(fromDateTimeStr, "dd_MM_yyyy_HH", CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDateTime) ||
                !DateTime.TryParseExact(toDateTimeStr, "dd_MM_yyyy_HH", CultureInfo.InvariantCulture, DateTimeStyles.None, out toDateTime))
            {
                MessageBox.Show("Invalid date format. Use dd_MM_yyyy_HH (e.g., 06_09_2025_11)");
                return;
            }

            resultTable = new DataTable();
            bool columnsLoaded = false;

            if (!Directory.Exists(folderPath))
            {
                MessageBox.Show("Folder path does not exist.");
                return;
            }

            //var files = Directory.GetFiles(folderPath, "*_Log.csv");
            var files = Directory.GetFiles(folderPath, "*.csv");

            foreach (var file in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(file); // e.g., 09_06_2025_12_Log
                string[] parts = fileName.Split('_');

                if (parts.Length >= 4 &&
                    int.TryParse(parts[0], out int day) &&
                    int.TryParse(parts[1], out int month) &&
                    int.TryParse(parts[2], out int year) &&
                    int.TryParse(parts[3], out int hour))
                {
                    // Adjust if filename is MM_DD_YYYY_HH instead of DD_MM_YYYY_HH
                    DateTime fileDateTime = new DateTime(year, month, day, hour, 0, 0);
                    if (shift == "ALL")
                    {
                        if (fileDateTime >= fromDateTime && fileDateTime <= toDateTime)
                        {
                            string[] lines = File.ReadAllLines(file);
                            if (lines.Length == 0) continue;

                            // Load column headers
                            if (!columnsLoaded)
                            {
                                string[] headers = lines[0].Split(',');
                                foreach (string header in headers)
                                {
                                    resultTable.Columns.Add(header.Trim());
                                }
                                columnsLoaded = true;
                            }

                            // Load data rows
                            foreach (string line in lines.Skip(1))
                            {
                                string[] fields = line.Split(',');
                                if (fields.Length == resultTable.Columns.Count)
                                {
                                    resultTable.Rows.Add(fields);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (fileDateTime >= fromDateTime && fileDateTime <= toDateTime && parts[4] == shift)
                        {
                            string[] lines = File.ReadAllLines(file);
                            if (lines.Length == 0) continue;

                            // Load column headers
                            if (!columnsLoaded)
                            {
                                string[] headers = lines[0].Split(',');
                                foreach (string header in headers)
                                {
                                    resultTable.Columns.Add(header.Trim());
                                }
                                columnsLoaded = true;
                            }

                            // Load data rows
                            foreach (string line in lines.Skip(1))
                            {
                                string[] fields = line.Split(',');
                                if (fields.Length == resultTable.Columns.Count)
                                {
                                    resultTable.Rows.Add(fields);
                                }
                            }
                        }

                    }
                }
            }

            // Bind to DataGridView
            gridView.DataSource = resultTable;
            if (resultTable.Rows.Count == 0)
            {
                MessageBox.Show("No Data To Display !");
            }

        }
        private void btnSavePrdata_Click(object sender, EventArgs e)
        {
            if (resultTable.Rows.Count == 0)
            {
                MessageBox.Show("No Data To Save !");
                return;
            }
            SaveFileDialog saveFileDialog1 = new SaveFileDialog
            {
                Filter = "csv files (*.csv)|*.csv",
                Title = "Production Data",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (!string.IsNullOrEmpty(saveFileDialog1.FileName))
                {
                    GridView.EXPORT_GRIDVIEW_TO_CSV(Report_Grid, saveFileDialog1.FileName);
                    // writeCSV(dt, saveFileDialog1.FileName);
                }
            }
            //MessageBox.Show("No Data Available", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnResetPrdata_Click(object sender, EventArgs e)
        {
            try
            {

                Report_Grid.DataSource = null;

                //if (cmbShiftPrdata.Items.Contains("All"))
                //{
                //    cmbShiftPrdata.SelectedItem = "All";
                //}
                //else if (cmbShiftPrdata.Items.Count > 0)
                //{
                //    cmbShiftPrdata.SelectedIndex = 0;
                //}

                dtpFromDatePrdata.Value = DateTime.Today;
                dtpToDatePrdata.Value = DateTime.Today;
                ////**devchange:uncomment this and need to bind data
                //dgvProdData.DataSource = new DataTable();
                //cmbShiftPrdata.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to reset fields:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadMachStatus_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    String shift = "";
            //    if (cmbShiftMachStatus.SelectedItem != null)
            //    {
            //        shift = cmbShiftMachStatus.SelectedItem.ToString();
            //    }

            //    if (shift == string.Empty)
            //    {
            //        MessageBox.Show("Please Select Shift", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        cmbShiftMachStatus.Focus();
            //        return;
            //    }
            //    MessageBox.Show("No Data Available", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            //catch (Exception)
            //{

            //    throw;
            //}
        }

        private void button10_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    String shift = "";
            //    if (cmbShiftMacnHelth.SelectedItem != null)
            //    {
            //        shift = cmbShiftMacnHelth.SelectedItem.ToString();                  
            //    }

            //    if (shift == string.Empty)
            //    {
            //        MessageBox.Show("Please Select Shift", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        cmbShiftMacnHelth.Focus();
            //        return;
            //    }
            //    MessageBox.Show("No Data Available", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            //catch (Exception)
            //{

            //    throw;
            //}
        }

        private void Report_Load(object sender, EventArgs e)
        {
            Report_Grid.ReadOnly = true;
        }

        private void Report_Grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }




        private async void btnloadMachinehlth_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpFromDateMachinehlth.Value.Date > DateTime.Now.Date || dtpToDateMachinehlth.Value.Date > DateTime.Now.Date)
                {
                    MessageBox.Show("Select valid date", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (dtpFromDateMachinehlth.Value.Date > dtpToDateMachinehlth.Value.Date || dtpToDateMachinehlth.Value.Date < dtpFromDateMachinehlth.Value.Date)
                {
                    MessageBox.Show("Select valid date", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                String shift = "";
                if (cmbShiftMachinehlth.SelectedItem != null)
                {
                    shift = cmbShiftMachinehlth.SelectedItem.ToString();
                }

                if (shift == string.Empty || shift == "Select")
                {
                    MessageBox.Show("Please Select Shift", "Alarm Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //cmbShift.Focus();
                    return;
                }

                DateTime start_time = Convert.ToDateTime(dtpFromDateMachinehlth.Text);
                DateTime end_time = Convert.ToDateTime(dtpToDateMachinehlth.Text);

                try
                {
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@Shift", shift),
                        new SqlParameter("@StartTime", start_time),
                        new SqlParameter("@EndTime", end_time)
                    };

                    DataTable dt = await SqlUtility.ExecuteQueryAsync("SP_GetMachineHealthReport", parameters);
                    dgvMachineHealth.DataSource = dt.DefaultView;
                }
                catch (Exception ex)
                {
                    Logger.WriteLog(Logger.LogType.Error, "InsertAlarmInfo", "", ex.Message, ex.ToString());
                }
            }
            catch (Exception)
            {

                //throw;
            }
        }


        private void btnSaveMachinehlth_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMachineHealth.DataSource != null)
                {

                    DataTable dt = ((DataView)dgvMachineHealth.DataSource).Table;
                    if (dt.Rows.Count > 0)
                    {
                        Thread t = new Thread((ThreadStart)(() =>
                        {
                            var saveFileDialog1 = new SaveFileDialog();
                            saveFileDialog1.Filter = "csv files (*.csv)|*.csv";
                            saveFileDialog1.Title = "Alarm Report";
                            saveFileDialog1.FilterIndex = 2;
                            saveFileDialog1.ShowDialog();
                            saveFileDialog1.RestoreDirectory = true;
                            if (saveFileDialog1.FileName.Length > 0)
                            {
                                writeCSV(dt, saveFileDialog1.FileName.ToString());
                            }

                        }));
                        t.SetApartmentState(ApartmentState.STA);
                        t.Start();
                        t.Join();
                    }
                    else
                    {
                        MessageBox.Show("No Data Available", "Machine Health Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("No Data Available", "Machine Health Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save alarm report");
            }
        }

        private void writeCSV(DataTable paramDset, string fileName)
        {
            StreamWriter sw = new StreamWriter(fileName, false);
            for (int i = 0; i < paramDset.Columns.Count; i++)
            {
                sw.Write(paramDset.Columns[i]);
                if (i < paramDset.Columns.Count - 1)
                {
                    sw.Write(",");
                }
            }
            sw.Write(sw.NewLine);
            foreach (DataRow dr in paramDset.Rows)
            {
                for (int i = 0; i < paramDset.Columns.Count; i++)
                {
                    if (!Convert.IsDBNull(dr[i]))
                    {
                        string value = dr[i].ToString();
                        if (value.Contains(','))
                        {
                            value = String.Format("\"{0}\"", value);
                            sw.Write(value);
                        }
                        else
                        {
                            sw.Write(dr[i].ToString());
                        }
                    }
                    if (i < paramDset.Columns.Count - 1)
                    {
                        sw.Write(",");
                    }
                }
                sw.Write(sw.NewLine);
            }
            sw.Close();
        }

        private void btnRestMachinehlth_Click(object sender, EventArgs e)
        {
            try
            {

                if (cmbShiftMachinehlth.Items.Contains("All"))
                {
                    cmbShiftMachinehlth.SelectedItem = "All";
                }
                else if (cmbShiftMachinehlth.Items.Count > 0)
                {
                    cmbShiftMachinehlth.SelectedIndex = 0;
                }

                // Reset date pickers to today's date
                dtpFromDateMachinehlth.Value = DateTime.Today;
                dtpToDateMachinehlth.Value = DateTime.Today;

                // Clear the DataGridView
                dgvMachineHealth.DataSource = null;


                cmbShiftMachinehlth.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to reset fields:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





        private async void btnloadMachineStatus_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpFromDateMachinestatus.Value.Date > DateTime.Now.Date || dtpToDateMachinestatus.Value.Date > DateTime.Now.Date)
                {
                    MessageBox.Show("Select valid date", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (dtpFromDateMachinestatus.Value.Date > dtpToDateMachinestatus.Value.Date || dtpToDateMachinestatus.Value.Date < dtpFromDateMachinestatus.Value.Date)
                {
                    MessageBox.Show("Select valid date", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                String shift = "";
                if (cmbshiftMachStatus.SelectedItem != null)
                {
                    shift = cmbshiftMachStatus.SelectedItem.ToString();
                }

                if (shift == string.Empty || shift == "Select")
                {
                    MessageBox.Show("Please Select Shift", "Alarm Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //cmbShift.Focus();
                    return;
                }

                DateTime start_time = Convert.ToDateTime(dtpFromDateMachinestatus.Text);
                DateTime end_time = Convert.ToDateTime(dtpToDateMachinestatus.Text);

                try
                {
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@Shift", shift),
                        new SqlParameter("@StartTime", start_time),
                        new SqlParameter("@EndTime", end_time)
                    };

                    DataTable dt = await SqlUtility.ExecuteQueryAsync("SP_GetMachineStatusReport", parameters);
                    dgvMachineStatus.DataSource = dt.DefaultView;
                }
                catch (Exception ex)
                {
                    Logger.WriteLog(Logger.LogType.Error, "InsertAlarmInfo", "", ex.Message, ex.ToString());
                }
            }
            catch (Exception)
            {

                //throw;
            }
        }

        private void btnSaveMachineStatus_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMachineStatus.DataSource != null)
                {

                    DataTable dt = ((DataView)dgvMachineStatus.DataSource).Table;
                    if (dt.Rows.Count > 0)
                    {
                        Thread t = new Thread((ThreadStart)(() =>
                        {
                            var saveFileDialog1 = new SaveFileDialog();
                            saveFileDialog1.Filter = "csv files (*.csv)|*.csv";
                            saveFileDialog1.Title = "Alarm Report";
                            saveFileDialog1.FilterIndex = 2;
                            saveFileDialog1.ShowDialog();
                            saveFileDialog1.RestoreDirectory = true;
                            if (saveFileDialog1.FileName.Length > 0)
                            {
                                writeCSV(dt, saveFileDialog1.FileName.ToString());
                            }

                        }));
                        t.SetApartmentState(ApartmentState.STA);
                        t.Start();
                        t.Join();
                    }
                    else
                    {
                        MessageBox.Show("No Data Available", "Machine Status Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("No Data Available", "Machine Status Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save Machine Status report");
            }
        }

        private void btnRestMachineStatus_Click(object sender, EventArgs e)
        {
            try
            {

                if (cmbshiftMachStatus.Items.Contains("All"))
                {
                    cmbshiftMachStatus.SelectedItem = "All";
                }
                else if (cmbshiftMachStatus.Items.Count > 0)
                {
                    cmbshiftMachStatus.SelectedIndex = 0;
                }

                // Reset date pickers to today's date
                dtpFromDateMachinestatus.Value = DateTime.Today;
                dtpToDateMachinestatus.Value = DateTime.Today;

                // Clear the DataGridView
                dgvMachineHealth.DataSource = null;


                cmbshiftMachStatus.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to reset fields:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





    }
}
