using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.UI.DataVisualization.Charting;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace Master.CommonClass
{
    public class Force_Graph
    {
        public static string filePath = string.Empty;
        public static async Task ImportGraph_RH(string graphVariable)
        {
            //using (OpenFileDialog openFileDialog = new OpenFileDialog())
            //{
            //    //openFileDialog.Filter = "Excel Files|*.xlsx;*.xls";
            //    //if (openFileDialog.ShowDialog() == DialogResult.OK)
            //    //{
            //    //    filePath = openFileDialog.FileName;
            //    //    MessageBox.Show("File Imported Successfully!");
            //    //    if (string.IsNullOrEmpty(filePath))
            //    //    {
            //    //        MessageBox.Show("Please import an Excel file first.");
            //    //        return;
            //    //    }
            //    //    filePath = File.ReadLines("D:\\ROBOT and VISION\\Force_Log\\ROBOT_LH\\" + DateTime.Now.ToString("dd_MM_yyyy") + ".csv").ToString();
            //    //    ReadExcelData();
            //    //    PlotGraph();
            //    //}

            //}
            //form.filePath = "D:\\ROBOT and VISION\\Force_Log\\ROBOT_LH\\" + DateTime.Now.ToString("yyyyMMdd") + "\\" + DateTime.Now.ToString() + ".csv";
            filePath = "D:\\ROBOT and VISION\\Force_Log\\ROBOT_RH\\" + DateTime.Now.ToString("yyyyMMdd") + "\\";
            //var directory = new DirectoryInfo(form.filePath);
            //var myFile = (from f in directory.GetFiles("*.csv") orderby f.LastWriteTime descending select f).First();
            //form.filePath = form.filePath + "\\" + myFile.Name;
            //form.ReadExcelData();
            //form.PlotGraph();
            if (Directory.Exists(filePath))
            {
                //string[] files = Directory.GetFiles(filePath);
                string lastModifiedFile = filePath + graphVariable + ".csv";
                //string lastModifiedFile = null;
                //int last_index = files.Length - 1;
                //lastModifiedFile = files[last_index];
                if (lastModifiedFile != null)
                {
                    filePath = lastModifiedFile;
                    ReadExcelData_RH();
                    PlotGraph_RH();
                }
            }
        }
        private static OleDbConnection returnConnection_RH(string fileName)
        {
            return new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + fileName + "; Jet OLEDB:Engine Type=5;Extended Properties=\"Excel 8.0;\"");
        }
        private static DataTable loadSingleSheet_RH(string fileName)
        {
            DataTable sheetData = new DataTable();
            using (OleDbConnection conn = returnConnection_RH(fileName))
            {
                conn.Open();
                DataTable dt = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                string sheetName = dt.Rows[0].ItemArray[2].ToString();
                OleDbDataAdapter sheetAdapter = new OleDbDataAdapter("select * from [" + sheetName + "]", conn);
                sheetAdapter.Fill(sheetData);
                conn.Close();
            }
            return sheetData;

        }
        private static System.Data.DataTable dataTable = new DataTable();
        private static void ReadExcelData_RH()
        {
            try
            {
                Thread.Sleep(1000);
                Excel.Application excelApp = new Excel.Application();
                Excel.Workbook workbook = excelApp.Workbooks.Open(filePath);
                Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];
                Excel.Range range = worksheet.UsedRange;
                //DataTable dataTable1 = worksheet.Cre
                dataTable.Clear();
                dataTable.Columns.Clear();
                dataTable = loadSingleSheet_RH(@filePath);
                workbook.Close(false);
                excelApp.Quit();


                //Excel.Application excelApp = new Excel.Application();
                //Excel.Workbook workbook = excelApp.Workbooks.Open(filePath);
                //Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];
                //Excel.Range range = worksheet.UsedRange;

                //dataTable.Clear();
                //dataTable.Columns.Clear();
                //dataTable.Columns.Add("Time", typeof(DateTime));
                //dataTable.Columns.Add("Y1", typeof(double));
                //dataTable.Columns.Add("Y2", typeof(double));
                //dataTable.Columns.Add("Y3", typeof(double));


                //for (int row = 3; row <= range.Rows.Count; row++) // Assuming first row is header
                //{
                //    double excelTime = Convert.ToDouble((range.Cells[row, 1] as Excel.Range).Value2);
                //    DateTime time = DateTime.FromOADate(excelTime);
                //    double y1 = Convert.ToDouble((range.Cells[row, 2] as Excel.Range).Value2);
                //    double y2 = Convert.ToDouble((range.Cells[row, 3] as Excel.Range).Value2);
                //    double y3 = Convert.ToDouble((range.Cells[row, 4] as Excel.Range).Value2);

                //    dataTable.Rows.Add(time, y1, y2, y3);
                //}

                //workbook.Close(false);
                //excelApp.Quit();
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error reading Excel: " + ex.Message);
            }
        }

        private static void PlotGraph_RH()
        {
            Chart chart = (Chart)this.Controls["chart2"];
            chart.Series.Clear();
            string[] seriesNames = { "LocalPos(X) mm", "LocalPos(Y) mm", "LocalPos(Z) mm", "LocalPos(U) deg", "LocalPos(V) deg", "LocalPos(W) deg" };

            //, "LocalPos(X) mm", "LocalPos(Y) mm", "LocalPos(Z) mm", "LocalPos(U) deg", "LocalPos(V) deg", "LocalPos(W) deg" };
            Series series = new Series();
            for (int i = 8; i <= 13; i++)
            {
                series = new Series(seriesNames[i - 8])
                {
                    ChartType = SeriesChartType.Spline
                };

                foreach (DataRow row in dataTable.Rows)
                {
                    series.Points.AddXY(Convert.ToDouble(row[0]), Convert.ToDouble(row[i]));
                }
                chart.Series.Add(series);
            }
            string[] seriesNames1 = { "Force(Fx) N", "Force(Fy) N", "Force(Fz) N", "Tx N.dm", "Ty N.dm", "Tz N.dm" };
            for (int i = 2; i <= 7; i++)
            {
                Series series1 = new Series(seriesNames1[i - 2])
                {
                    ChartType = SeriesChartType.Spline
                };
                series1.ChartArea = series.ChartArea;
                series1.YAxisType = AxisType.Secondary;
                foreach (DataRow row in dataTable.Rows)
                {
                    series1.Points.AddXY(Convert.ToDouble(row[0]), Convert.ToDouble(row[i]));
                }
                chart.Series.Add(series1);
            }
            chart.ChartAreas[0].AxisX.ScaleView.MinSize = 0;
            chart.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chart.ChartAreas[0].AxisY.MajorGrid.Enabled = false;

            chart.ChartAreas[0].AxisX.Interval = 1D;
            chart.ChartAreas[0].AxisX.Maximum = 6D;
            chart.ChartAreas[0].AxisX.Minimum = 0D;


            chart.ChartAreas[0].AxisY.Interval = 5D;
            chart.ChartAreas[0].AxisY.Maximum = 75D;
            chart.ChartAreas[0].AxisY.Minimum = -10D;

            chart.ChartAreas[0].AxisY2.Interval = 5D;
            chart.ChartAreas[0].AxisY2.Maximum = 35D;
            chart.ChartAreas[0].AxisY2.Minimum = -5D;
            Thread.Sleep(5000);
            SaveGraphImage_RH(chart);
        }

        private static void SaveGraphImage_RH(Chart chart_RH)
        {
            try
            {
                // Get chart control
                //Chart chart = (Chart)this.Controls["chart2"];

                // Create directory if not exists
                string folderPath = @"D:\Nova\Graph_data";
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                folderPath = @"D:\Nova\Graph_data\ROBOT_RH";
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                // Save file with timestamp
                string filePath = Path.Combine(folderPath, $"Chart_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                chart_RH.SaveImage(filePath, ChartImageFormat.Png);

                //MessageBox.Show($"Graph saved successfully at:\n{filePath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error saving graph: " + ex.Message);
            }
        }
    }
}
