using Master;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Excel = Microsoft.Office.Interop.Excel;

namespace UI.UI_Forms
{
    public partial class Force_Graph : Form
    {
        public Force_Graph()
        {
            InitializeComponent();
            //Form1.ImportGraph("ROBOT_RH");
            //Form1.ImportGraph("ROBOT");
        }


        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        public string localgraphVariable = "";
        public string filePath = ""; // Store file path
        private System.Data.DataTable dataTable = new DataTable();
        public static Force_Graph form = new Force_Graph();

        public static string filename = string.Empty;
        public static string result = string.Empty;
        public static async Task ImportGraph(string graphVariable,string status="OK")
        {
            form.filePath = "D:\\Data\\Snap\\" + DateTime.Now.ToString("yyyyMMdd") ;
            if (Directory.Exists(form.filePath))
            {
                string lastModifiedFile = form.filePath + "\\Robot_Point_log_" + graphVariable+".csv";
                filename = "Robot_Point_log_" + graphVariable + ".csv";
                result = graphVariable;
                if (lastModifiedFile != null)
                {
                    form.filePath = lastModifiedFile;
                    form.ReadExcelData();
                    form.PlotGraph();
                }
            }
        }
        private OleDbConnection returnConnection(string fileName)
        {
            return new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + fileName + "; Jet OLEDB:Engine Type=5;Extended Properties=\"Excel 8.0;\"");
        }
        private DataTable loadSingleSheet(string fileName)
        {
            DataTable sheetData = new DataTable();
            using (OleDbConnection conn = this.returnConnection(fileName))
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
        private void ReadExcelData()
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
                dataTable = loadSingleSheet(@filePath);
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
        private void PlotGraph()
        {
            Chart chart = (Chart)this.Controls["chart1"];
            chart.Series.Clear();
            chart.Legends.Clear();
            Legend legendLocal = new Legend("LocalLegend");
            legendLocal.Docking = Docking.Left;
            legendLocal.Alignment = StringAlignment.Center;
            chart.Legends.Add(legendLocal);
            string[] seriesNames = { "LocalPos(X) mm", "LocalPos(Y) mm", "LocalPos(Z) mm", "LocalPos(U) deg", "LocalPos(V) deg", "LocalPos(W) deg" };
            Series series = new Series();
            for (int i = 8; i <= 13; i++)
            {
                series = new Series(seriesNames[i - 8])
                {
                    ChartType = SeriesChartType.Spline,
                    Legend = "LocalLegend"
                };
                if (i == 10)
                {
                    series.Color = Color.DarkBlue;
                }
                series.MarkerSize = 15;
                //series.YAxisType = AxisType.Primary;
                foreach (DataRow row in dataTable.Rows)
                {
                    series.Points.AddXY(Convert.ToDouble(row[0]), Convert.ToDouble(row[i]));
                }
                chart.Series.Add(series);
            }

            Legend legendForce = new Legend("ForceLegend");
            legendForce.Docking = Docking.Right;
            legendForce.Alignment = StringAlignment.Center;
            chart.Legends.Add(legendForce);
            string[] seriesNames1 = { "Force(Fx) N", "Force(Fy) N", "Force(Fz) N", "Tx N.dm", "Ty N.dm", "Tz N.dm" };
            for (int i = 2; i <= 7; i++)
            {
                Series series1 = new Series(seriesNames1[i - 2])
                {
                    ChartType = SeriesChartType.Spline,
                    Legend = "ForceLegend"
                };
                if (i == 4)
                {
                    series1.Color = Color.DarkRed;
                }
                series1.MarkerSize = 15;
                series1.ChartArea = series.ChartArea;
                series1.YAxisType = AxisType.Secondary;
                foreach (DataRow row in dataTable.Rows)
                {
                    series1.Points.AddXY(Convert.ToDouble(row[0]), Convert.ToDouble(row[i]));
                }
                series1.MarkerSize =5;
                chart.Series.Add(series1);
            }
            chart.ChartAreas[0].AxisX.ScaleView.MinSize = 0;
            chart.ChartAreas[0].AxisY2.Enabled = AxisEnabled.True;
            chart.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chart.ChartAreas[0].AxisY.MajorGrid.Enabled = false;
            chart.ChartAreas[0].AxisY2.MajorGrid.Enabled = false;
            chart.ChartAreas[0].AxisX.IsReversed = false;
            chart.ChartAreas[0].AxisY.IsReversed = false;
            chart.ChartAreas[0].AxisY2.IsReversed = false;

            chart.ChartAreas[0].AxisX.Interval = 1D;
            chart.ChartAreas[0].AxisX.Maximum = double.NaN;
            chart.ChartAreas[0].AxisX.Minimum = 0;
            chart.ChartAreas[0].AxisX.RoundAxisValues();
            chart.ChartAreas[0].RecalculateAxesScale();

            chart.ChartAreas[0].AxisY.Interval = 1D;
            chart.ChartAreas[0].AxisY.Maximum = 10D;
            chart.ChartAreas[0].AxisY.Minimum = -2D;
            chart.ChartAreas[0].AxisY.Title = "Position";
            chart.ChartAreas[0].AxisY.Crossing = double.NaN;
            chart.ChartAreas[0].AxisY2.Crossing = double.NaN;

            chart.ChartAreas[0].AxisY2.Interval = 10D;
            chart.ChartAreas[0].AxisY2.Maximum = 100D;
            chart.ChartAreas[0].AxisY2.Minimum = -20D;
            chart.Dock = DockStyle.Fill;
            //chart.ChartAreas[0].InnerPlotPosition.Width = 400;
            //chart.ChartAreas[0].InnerPlotPosition.Height = 400;
            Thread.Sleep(5000); 
            chart.Titles.Clear();   // remove old titles
            string filename = form.filePath.Split('\\').Last();
            chart.Titles.Add(filename);
            chart.Titles[0].Font = new Font("Arial", 12, FontStyle.Bold);
            chart.Titles[0].Alignment = ContentAlignment.MiddleCenter;
            chart.Width = 800;
            chart.Height = 800;
            chart1 = chart;
            SaveGraphImage(chart);
        }
        private void SaveGraphImage(Chart chart)
        {
            try
            {
                // Get chart control
                //Chart chart = (Chart)this.Controls["chart1"];

                // Create directory if not exists
                string folderPath = GlobalVariable.Log_Path + @"\Chart_Graph\";
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                folderPath = GlobalVariable.Log_Path+@"\Chart_Graph\"+ DateTime.Now.ToString("yyyyMMdd")+@"\";
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                // Save file with timestamp
                string filePath = Path.Combine(folderPath, $"V54_TEAL_CGS_{result}.png");
                chart.SaveImage(filePath, ChartImageFormat.Png);
                //if (filename.Length > 5)
                //{
                //    Process[] processes = Process.GetProcessesByName("wps");
                //    foreach (Process process in processes)
                //    {
                //        if (process.MainWindowTitle.Contains(filename))
                //        {
                //            process.Kill();
                //            Thread.Sleep(100);
                //        }
                //    }
                //}
                //MessageBox.Show($"Graph saved successfully at:\n{filePath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error saving graph: " + ex.Message);
            }
        }

        public static async Task ImportGraph_Testing(string graphVariable)
        {
            form.filePath = "D:\\Data\\Snap\\" + DateTime.Now.ToString("yyyyMMdd");
            if (Directory.Exists(form.filePath))
            {
                string lastModifiedFile = form.filePath + "\\"+graphVariable;
                if (lastModifiedFile != null)
                {
                    form.filePath = lastModifiedFile;
                    form.ReadExcelData();
                    form.PlotGraph();
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //ImportGraph("ROBOT_RH");
            ImportGraph_Testing(textBox1.Text);
        }
    }
}
