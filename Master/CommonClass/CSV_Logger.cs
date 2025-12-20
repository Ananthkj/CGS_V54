using Advantech.Motion;
using ExceptionLib;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ExceptionLib.Logger;

namespace Master.CommonClass
{
    public class CSV_Logger
    {
        private static object m_OBJLog = new object();
        public string directorypath { get; private set; }
        public string column_headers { get; private set; }
        public string Minimum_headers { get; private set; }
        public string Maximum_headers { get; private set; }
        public string Min_Tol_headers { get; private set; }
        public string Max_Tol_headers { get; private set; }
        public string Norm_headers { get; private set; }

        public string File_Format { get; private set; }

        public CSV_Logger(string path, string headers, string file_format,string LSL_Headers="", string USL_headers="",string norm_Headers="",string Tol_min_headers="", string Tol_max_headers = "")
        {
            directorypath = path;
            column_headers = headers;
            File_Format = file_format;
            Minimum_headers = LSL_Headers;
            Maximum_headers = USL_headers;
            Norm_headers = norm_Headers;
            Min_Tol_headers = Tol_min_headers;
            Max_Tol_headers = Tol_max_headers;
        }

        public bool Log(string data)
        {
            try
            {
                if (File_Format == "csv")
                {
                    string TimeStamp = DateTime.Now.ToString("dd-MM-yyyy_hh:mm:ss");

                    Process[] processes = Process.GetProcessesByName("excel");
                    foreach (Process process in processes)
                    {
                        if (process.MainWindowTitle.Contains(DateTime.Now.ToString("dd_MM_yyyy_HH_" + GlobalVariable.CurrentShift) + ".csv"))
                        {
                            process.Kill();
                           Thread.Sleep(100);
                        }
                    }

                    if (!Directory.Exists(directorypath))
                    {
                        Directory.CreateDirectory(directorypath);
                    }
                    if (!File.Exists(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".csv"))
                    {
                        using (StreamWriter writer = File.CreateText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".csv"))
                        {
                            writer.WriteLine("Date_Time," + column_headers);
                            if(!string.IsNullOrEmpty(Minimum_headers) && !string.IsNullOrEmpty(Maximum_headers) && !string.IsNullOrEmpty(Norm_headers) && !string.IsNullOrEmpty(Min_Tol_headers) && !string.IsNullOrEmpty(Max_Tol_headers))
                            {
                                writer.WriteLine("USL," + Maximum_headers);
                                writer.WriteLine("Norm," + Norm_headers);
                                writer.WriteLine("LSL," + Minimum_headers);
                                writer.WriteLine("Tor(+)," + Max_Tol_headers);
                                writer.WriteLine("Tor(-)," + Min_Tol_headers);
                            }
                            Thread.Sleep(50);
                        }

                        using (StreamWriter writer = File.AppendText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".csv"))
                        {
                            writer.WriteLine(TimeStamp + "," + data);
                            return true;
                        }
                    }
                    else
                    {
                        using (StreamWriter writer = File.AppendText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".csv"))
                        {
                            writer.WriteLine(TimeStamp + "," + data);
                            return true;
                        }
                    }
                }
                else if (File_Format == "txt")
                {
                    string TimeStamp = DateTime.Now.ToString("dd-MM-yyyy_hh:mm:ss");

                    Process[] processes = Process.GetProcessesByName("excel");
                    foreach (Process process in processes)
                    {
                        if (process.MainWindowTitle.Contains(DateTime.Now.ToString("dd_MM_yyyy_HH_" + GlobalVariable.CurrentShift) + ".txt"))
                        {
                            process.Kill();
                        }
                    }

                    if (!Directory.Exists(directorypath))
                    {
                        Directory.CreateDirectory(directorypath);
                    }
                    if (!File.Exists(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".txt"))
                    {
                        using (StreamWriter writer = File.CreateText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".txt"))
                        {
                            writer.WriteLine("Date_Time," + "___" + column_headers);
                            Thread.Sleep(50);
                        }

                        using (StreamWriter writer = File.AppendText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".txt"))
                        {
                            writer.WriteLine(TimeStamp + "___" + data + "\n");
                            return true;
                        }
                    }
                    else
                    {
                        using (StreamWriter writer = File.AppendText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".txt"))
                        {
                            writer.WriteLine(TimeStamp + "___" + data + "\n");
                            return true;
                        }
                    }
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public bool Log_FilePath(string filename,string data)
        {
            try
            {
                if (File_Format == "csv")
                {
                    string TimeStamp = DateTime.Now.ToString("dd-MM-yyyy_hh:mm:ss");

                    Process[] processes = Process.GetProcessesByName("excel");
                    foreach (Process process in processes)
                    {
                        if (process.MainWindowTitle.Contains((filename+"_" + GlobalVariable.CurrentShift) + ".csv"))
                        {
                            process.Kill();
                            Thread.Sleep(100);
                        }
                    }

                    if (!Directory.Exists(directorypath))
                    {
                        Directory.CreateDirectory(directorypath);
                    }
                    if (!File.Exists(directorypath + filename + "_" + GlobalVariable.CurrentShift + ".csv"))
                    {
                        using (StreamWriter writer = File.CreateText(directorypath + filename + "_" + GlobalVariable.CurrentShift + ".csv"))
                        {
                            writer.WriteLine("Date_Time," + column_headers);
                            Thread.Sleep(50);
                        }

                        using (StreamWriter writer = File.AppendText(directorypath + filename + "_" + GlobalVariable.CurrentShift + ".csv"))
                        {
                            writer.WriteLine(TimeStamp + "," + data);
                            return true;
                        }
                    }
                    else
                    {
                        using (StreamWriter writer = File.AppendText(directorypath + filename + "_" + GlobalVariable.CurrentShift + ".csv"))
                        {
                            writer.WriteLine(TimeStamp + "," + data);
                            return true;
                        }
                    }
                }
                else if (File_Format == "txt")
                {
                    string TimeStamp = DateTime.Now.ToString("dd-MM-yyyy_hh:mm:ss");

                    Process[] processes = Process.GetProcessesByName("excel");
                    foreach (Process process in processes)
                    {
                        if (process.MainWindowTitle.Contains(DateTime.Now.ToString(filename + "_" + GlobalVariable.CurrentShift) + ".txt"))
                        {
                            process.Kill();
                        }
                    }

                    if (!Directory.Exists(directorypath))
                    {
                        Directory.CreateDirectory(directorypath);
                    }
                    if (!File.Exists(directorypath + filename + "_" + GlobalVariable.CurrentShift + ".txt"))
                    {
                        using (StreamWriter writer = File.CreateText(directorypath + filename + "_" + GlobalVariable.CurrentShift + ".txt"))
                        {
                            writer.WriteLine("Date_Time," + "___" + column_headers);
                            Thread.Sleep(50);
                        }

                        using (StreamWriter writer = File.AppendText(directorypath + filename + "_" + GlobalVariable.CurrentShift + ".txt"))
                        {
                            writer.WriteLine(TimeStamp + "___" + data + "\n");
                            return true;
                        }
                    }
                    else
                    {
                        using (StreamWriter writer = File.AppendText(directorypath + filename + "_" + GlobalVariable.CurrentShift + ".txt"))
                        {
                            writer.WriteLine(TimeStamp + "___" + data + "\n");
                            return true;
                        }
                    }
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> WriteLogasTask(LogType logType, string moduleName, string stationName, string errMsg, string errorMessage)
        {
            try
            {
                 //await Logger.WriteLogasTask(logType, moduleName, stationName, errMsg, errorMessage);
                string _list = "[" + DateTime.Now.ToString() + "] | " + logType.ToString() + " | " + moduleName + " | " + stationName + " | " + errMsg;
                AddTotheArrayList(_list);


                string data = moduleName + "," + stationName + "," + errMsg + "," + errorMessage;
                if (File_Format == "csv")
                {
                    string TimeStamp = DateTime.Now.ToString("dd-MM-yyyy_hh:mm:ss");

                    Process[] processes = Process.GetProcessesByName("excel");
                    foreach (Process process in processes)
                    {
                        if (process.MainWindowTitle.Contains(DateTime.Now.ToString("dd_MM_yyyy_HH_" + GlobalVariable.CurrentShift) + ".csv"))
                        {
                            process.Kill();
                            await Task .Delay(100);
                        }
                    }

                    if (!Directory.Exists(directorypath))
                    {
                        Directory.CreateDirectory(directorypath);
                    }

                    if (!File.Exists(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".csv"))
                    {
                        using (StreamWriter writer = File.CreateText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".csv"))
                        {
                            writer.WriteLine("Date_Time," + column_headers);
                            await Task.Delay(50);
                        }

                        using (StreamWriter writer = File.AppendText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".csv"))
                        {
                            writer.WriteLine(TimeStamp + "," + data);
                            return true;
                        }
                    }
                    else
                    {
                        using (StreamWriter writer = File.AppendText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".csv"))
                        {
                            writer.WriteLine(TimeStamp + "," + data);
                            return true;
                        }
                    }
                }
                else if (File_Format == "txt")
                {
                    string TimeStamp = DateTime.Now.ToString("dd-MM-yyyy_hh:mm:ss");

                    Process[] processes = Process.GetProcessesByName("excel");
                    foreach (Process process in processes)
                    {
                        if (process.MainWindowTitle.Contains(DateTime.Now.ToString("dd_MM_yyyy_HH_" + GlobalVariable.CurrentShift) + ".txt"))
                        {
                            process.Kill();
                            await Task.Delay(100);
                        }
                    }

                    if (!Directory.Exists(directorypath))
                    {
                        Directory.CreateDirectory(directorypath);
                    }
                    if (!File.Exists(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".txt"))
                    {
                        using (StreamWriter writer = File.CreateText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".txt"))
                        {
                            writer.WriteLine("Date_Time," + "___" + column_headers);
                            Thread.Sleep(50);
                        }

                        using (StreamWriter writer = File.AppendText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".txt"))
                        {
                            writer.WriteLine(TimeStamp + "___" + data + "\n");
                            return true;
                        }
                    }
                    else
                    {
                        using (StreamWriter writer = File.AppendText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + "_" + GlobalVariable.CurrentShift + ".txt"))
                        {
                            writer.WriteLine(TimeStamp + "___" + data + "\n");
                            return true;
                        }
                    }
                }
                else
                {
                    return true;
                }


            }
            catch (Exception ex)
            {
                return false;
            }


        }

        
        public static void AddTotheArrayList(string _sloginfo)
        {
            try
            {
                //lock (m_OBJLog)
                //{
                    if (RunningLog_lst.Count > 20)
                    {
                        RunningLog_lst.Clear();
                    }
                //}

                RunningLog_lst.Add(_sloginfo);
            }
            catch (Exception ex)
            {

            }
        }

        #region Lock free
        private static readonly ConcurrentQueue<string> RunningLog_lst_new = new ConcurrentQueue<string>();
        public static void AddTotheArrayList_new(string sloginfo)
        {
            RunningLog_lst_new.Enqueue(sloginfo); 
            if (RunningLog_lst_new.Count > 20)
            {
                RunningLog_lst_new.TryDequeue(out _);
            }
        }
        #endregion

        public static bool SaveGridToCsv(DataGridView gridView, string filePath)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    // Write header row
                    for (int i = 0; i < gridView.Columns.Count; i++)
                    {
                        sw.Write(EscapeCsv(gridView.Columns[i].HeaderText));
                        if (i < gridView.Columns.Count - 1)
                            sw.Write(",");
                    }
                    sw.WriteLine();

                    // Write data rows
                    foreach (DataGridViewRow row in gridView.Rows)
                    {
                        if (row.IsNewRow) continue;

                        for (int i = 0; i < gridView.Columns.Count; i++)
                        {
                            string value = row.Cells[i].Value?.ToString() ?? "";
                            sw.Write(EscapeCsv(value));

                            if (i < gridView.Columns.Count - 1)
                                sw.Write(",");
                        }
                        sw.WriteLine();
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
        private static string EscapeCsv(string value)
        {
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
            {
                value = value.Replace("\"", "\"\"");
                value = $"\"{value}\"";
            }
            return value;
        }

        public static string[][] PDCA_DATA_TO_VARAIBLES_FROM_CSV(string filePath)
        {
            try
            {
                string[] lines = File.ReadAllLines(filePath);

                if (lines.Length == 0)
                    return null;

                // Split header to get column count
                string[] headers = SplitCsvLine(lines[0]);
                int columnCount = headers.Length;
                int rowCount = lines.Length - 1;

                string[][] columnArrays = new string[columnCount][];

                // Initialize column arrays
                for (int col = 0; col < columnCount; col++)
                    columnArrays[col] = new string[rowCount];

                // Read data rows
                for (int row = 1; row < lines.Length; row++)
                {
                    string[] values = SplitCsvLine(lines[row]);

                    for (int col = 0; col < columnCount; col++)
                    {
                        columnArrays[col][row - 1] =
                            col < values.Length ? values[col] : "";
                    }
                }

                return columnArrays;
            }
            catch
            {
                return null;
            }
        }
        private static string[] SplitCsvLine(string line)
        {
            List<string> values = new List<string>();
            bool inQuotes = false;
            StringBuilder value = new StringBuilder();

            foreach (char c in line)
            {
                if (c == '\"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    values.Add(value.ToString());
                    value.Clear();
                }
                else
                {
                    value.Append(c);
                }
            }

            values.Add(value.ToString());
            return values.ToArray();
        }



    }

}
