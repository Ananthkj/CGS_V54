using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Master.System_Monitor
{
    internal class Class1
    {

        //private void btnLoadPrdata_Click(object sender, EventArgs e)
        //{
        //    //try
        //    //{
        //    //    String shift = "";
        //    //    if (dtpFromDatePrdata.Value > DateTime.Now.Date || dtpToDatePrdata.Value > DateTime.Now.Date)
        //    //    {
        //    //        MessageBox.Show("Please Select valid Date", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    //        dtpToDatePrdata.Focus();
        //    //        return;
        //    //    }
        //    //    if (dtpFromDatePrdata.Value.Date > dtpToDatePrdata.Value.Date || dtpToDatePrdata.Value.Date < dtpFromDatePrdata.Value.Date)
        //    //    {
        //    //        MessageBox.Show("Please Select valid Date", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    //        dtpToDatePrdata.Focus();
        //    //        return;
        //    //    }
        //    //    if (cmbShiftPrdata.SelectedItem != null)
        //    //    {
        //    //        shift = cmbShiftPrdata.SelectedItem.ToString();
        //    //    }

        //    //    if (shift == string.Empty)
        //    //    {
        //    //        MessageBox.Show("Please Select Shift", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    //        cmbShiftPrdata.Focus();
        //    //        return;
        //    //    }

        //    //    String BarCode = "";
        //    //    BarCode = txtBarcodePrdata.Text.Trim();

        //    //    if (BarCode == string.Empty || BarCode == "")
        //    //    {
        //    //        MessageBox.Show("Please Enter Barcode", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    //        txtBarcodePrdata.Focus();
        //    //        return;
        //    //    }
        //    //    MessageBox.Show("No Data Available", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    //}
        //    //catch (Exception)
        //    //{

        //    //    throw;
        //    //}
        //    try
        //    {
        //        string From_Date = dtpFromDatePrdata.Value.ToString("dd_MM_yyyy_HH");
        //        string To_Date = dtpToDatePrdata.Value.ToString("dd_MM_yyyy_HH");

        //        LoadCsvLogsToGrid(From_Date, To_Date, GlobalVariable.Log_Path + @"\Production_Log\", Report_Grid, cmbShiftPrdata.Text.ToString());
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }

        //}
        //public static DataTable resultTable = new DataTable();
        //public static void LoadCsvLogsToGrid(string fromDateTimeStr, string toDateTimeStr, string folderPath, DataGridView gridView, string shift)
        //{
        //    DateTime fromDateTime;
        //    DateTime toDateTime;

        //    // Parse strings to DateTime
        //    if (!DateTime.TryParseExact(fromDateTimeStr, "dd_MM_yyyy_HH", CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDateTime) ||
        //        !DateTime.TryParseExact(toDateTimeStr, "dd_MM_yyyy_HH", CultureInfo.InvariantCulture, DateTimeStyles.None, out toDateTime))
        //    {
        //        MessageBox.Show("Invalid date format. Use dd_MM_yyyy_HH (e.g., 06_09_2025_11)");
        //        return;
        //    }

        //    resultTable = new DataTable();
        //    bool columnsLoaded = false;

        //    if (!Directory.Exists(folderPath))
        //    {
        //        MessageBox.Show("Folder path does not exist.");
        //        return;
        //    }

        //    //var files = Directory.GetFiles(folderPath, "*_Log.csv");
        //    var files = Directory.GetFiles(folderPath, "*.csv");

        //    foreach (var file in files)
        //    {
        //        string fileName = Path.GetFileNameWithoutExtension(file); // e.g., 09_06_2025_12_Log
        //        string[] parts = fileName.Split('_');

        //        if (parts.Length >= 4 &&
        //            int.TryParse(parts[0], out int day) &&
        //            int.TryParse(parts[1], out int month) &&
        //            int.TryParse(parts[2], out int year) &&
        //            int.TryParse(parts[3], out int hour))
        //        {
        //            // Adjust if filename is MM_DD_YYYY_HH instead of DD_MM_YYYY_HH
        //            DateTime fileDateTime = new DateTime(year, month, day, hour, 0, 0);
        //            if (shift == "ALL")
        //            {
        //                if (fileDateTime >= fromDateTime && fileDateTime <= toDateTime)
        //                {
        //                    string[] lines = File.ReadAllLines(file);
        //                    if (lines.Length == 0) continue;

        //                    // Load column headers
        //                    if (!columnsLoaded)
        //                    {
        //                        string[] headers = lines[0].Split(',');
        //                        foreach (string header in headers)
        //                        {
        //                            resultTable.Columns.Add(header.Trim());
        //                        }
        //                        columnsLoaded = true;
        //                    }

        //                    // Load data rows
        //                    foreach (string line in lines.Skip(1))
        //                    {
        //                        string[] fields = line.Split(',');
        //                        if (fields.Length == resultTable.Columns.Count)
        //                        {
        //                            resultTable.Rows.Add(fields);
        //                        }
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                if (fileDateTime >= fromDateTime && fileDateTime <= toDateTime && parts[4] == shift)
        //                {
        //                    string[] lines = File.ReadAllLines(file);
        //                    if (lines.Length == 0) continue;

        //                    // Load column headers
        //                    if (!columnsLoaded)
        //                    {
        //                        string[] headers = lines[0].Split(',');
        //                        foreach (string header in headers)
        //                        {
        //                            resultTable.Columns.Add(header.Trim());
        //                        }
        //                        columnsLoaded = true;
        //                    }

        //                    // Load data rows
        //                    foreach (string line in lines.Skip(1))
        //                    {
        //                        string[] fields = line.Split(',');
        //                        if (fields.Length == resultTable.Columns.Count)
        //                        {
        //                            resultTable.Rows.Add(fields);
        //                        }
        //                    }
        //                }

        //            }
        //        }
        //    }

        //    // Bind to DataGridView
        //    gridView.DataSource = resultTable;
        //    if (resultTable.Rows.Count == 0)
        //    {
        //        MessageBox.Show("No Data To Display !");
        //    }

        //}
        //private void btnSavePrdata_Click(object sender, EventArgs e)
        //{
        //    if (resultTable.Rows.Count == 0)
        //    {
        //        MessageBox.Show("No Data To Save !");
        //        return;
        //    }
        //    SaveFileDialog saveFileDialog1 = new SaveFileDialog
        //    {
        //        Filter = "csv files (*.csv)|*.csv",
        //        Title = "Production Data",
        //        FilterIndex = 2,
        //        RestoreDirectory = true
        //    };
        //    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
        //    {
        //        if (!string.IsNullOrEmpty(saveFileDialog1.FileName))
        //        {
        //            GridView.EXPORT_GRIDVIEW_TO_CSV(Report_Grid, saveFileDialog1.FileName);
        //            // writeCSV(dt, saveFileDialog1.FileName);
        //        }
        //    }
        //    //MessageBox.Show("No Data Available", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
        //}

        //private void btnResetPrdata_Click(object sender, EventArgs e)
        //{
        //    try
        //    {

        //        Report_Grid.DataSource = null;

        //        //if (cmbShiftPrdata.Items.Contains("All"))
        //        //{
        //        //    cmbShiftPrdata.SelectedItem = "All";
        //        //}
        //        //else if (cmbShiftPrdata.Items.Count > 0)
        //        //{
        //        //    cmbShiftPrdata.SelectedIndex = 0;
        //        //}

        //        dtpFromDatePrdata.Value = DateTime.Today;
        //        dtpToDatePrdata.Value = DateTime.Today;
        //        ////**devchange:uncomment this and need to bind data
        //        //dgvProdData.DataSource = new DataTable();
        //        //cmbShiftPrdata.Focus();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Failed to reset fields:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
    }
}
