using CGS.Homing;
using DIO;
using ExceptionLib;
using Master;
using Master.AutoSequences;
using Master.CommonClass;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.UI.DataVisualization.Charting;
using System.Windows.Forms;
using System.Xml.Linq;

namespace UI.UI_Forms
{
    public partial class HomeScreen : Form
    {
        DateTime currentTime = DateTime.Now;

        public static string ShiftLAble;

        Image signal_on = Image.FromFile(@"ICO\signal_on.png");
        Image signal_off = Image.FromFile(@"ICO\signal_off.png");

        public HomeScreen()
        {
            InitializeComponent();
            float xRatio = (float)Screen.PrimaryScreen.Bounds.Width / GlobalVariable.OrginalFormWidth;
            float yRatio = (float)Screen.PrimaryScreen.Bounds.Height / GlobalVariable.OrginalFormHeight;
            GlobalVariable.ResizeAllControls(this, xRatio, yRatio);
            //ShiftLAble = lblShift.Text;
            label2.Left = (pnlMachineHealth.ClientSize.Width - label2.Width) / 2;
            label4.Left = (pnlMachineStatus.ClientSize.Width - label4.Width) / 2;
            label1.Left = (panel1.ClientSize.Width - label1.Width) / 2;
            pnlMachineStatus.Cursor = System.Windows.Forms.Cursors.Arrow;

            #region CONNECTION STATUS GRID
            conectionStatusGrid.AutoGenerateColumns = true; // or add manually
            conectionStatusGrid.DataSource = RefreshConnectionStatus();
            conectionStatusGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // GRID CUSTOMIZE
            conectionStatusGrid.Columns[0].FillWeight = 30; // 30%
            conectionStatusGrid.Columns[1].FillWeight = 50; // 50%
            conectionStatusGrid.Columns[2].FillWeight = 20; // 20%           

            // Optional: ensure Status column is image column
            if (conectionStatusGrid.Columns["Status"] is DataGridViewImageColumn col)
            {
                col.ImageLayout = DataGridViewImageCellLayout.Zoom;
            }

            conectionStatusGrid.DefaultCellStyle.SelectionBackColor = conectionStatusGrid.DefaultCellStyle.BackColor;
            conectionStatusGrid.DefaultCellStyle.SelectionForeColor = conectionStatusGrid.DefaultCellStyle.ForeColor;
            #endregion
        }


        public static class UITrigger
        {
            private static bool _UpdateProduction;
            public static bool UpdateProduction
            {
                get;
                set
                {
                    _UpdateProduction = value;
                    if (_UpdateProduction)
                    {
                        RefreshProductionGrid?.Invoke();
                    }
                }
            }
            public static event Action RefreshProductionGrid;
        }
        /// <summary>
        /// Home load function contain the things which needs to show at the time of form loading
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private int tab_index_GRR = 0;
        
        private void HomeScreen_Load(object sender, EventArgs e)
        {
            if (GlobalVariable.OperationMode.GRR != GlobalVariable.g_bMachineMode)
            {
                tabControl1.TabPages.Remove(GRR);
            }
            if (GlobalVariable.bautoseq_running && GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.GRR)
            {
                UpdateGRRData();
            }

            UITrigger.RefreshProductionGrid += () =>
            {
                if (DGV_Production.InvokeRequired)
                {
                    DGV_Production.Invoke(new Action(UpdateGrid));
                }
                else
                {
                    UpdateGrid();
                }
            }; 
            HomeScreen.UITrigger.UpdateProduction = true;
            //date.MaxDate = DateTime.Now;
            //date.Value = DateTime.Today;
            //comboShift.SelectedIndex = 0;            
            //string shift = GetShift(currentTime);
            ////lblShift.Text = $" {shift}";
            //GlobalVariable.CurrentShift = shift.Trim();
            //HomingSequence.StartHomingSequence();
            //CGS.Functions.Homing.Homing_Seq.Start_HomingConvSeq();
            tabLog.TabPages.Remove(StepTab);
            DGV_Production.ReadOnly = true;


        }

        private void UpdateGrid()
        {
            DGV_Production.Columns.Clear();
            DGV_Production.Columns.Add("S.No", "S.No");
            foreach (GlobalVariable.Production_Log col in Enum.GetValues(typeof(GlobalVariable.Production_Log)))
            {
                DGV_Production.Columns.Add(col.ToString(), col.ToString());
            }
            DGV_Production.DefaultCellStyle.BackColor = Color.White;
            int i = 0;
            foreach (string[] row in GlobalVariable.HomeScreen_Production)
            {
                i = i + 1;
                string[] arr = new string[row.Length + 1];
                arr = (new[] {(i).ToString()}).Concat(row).ToArray();
                DGV_Production.Rows.Add(arr);
            }
            if (DGV_Production.Rows.Count > 0)
            {
                if ((GlobalVariable.HomeScreen_Production[0])[(int)GlobalVariable.Production_Log.Result] == "OK")
                {
                    DGV_Production.Rows[0].DefaultCellStyle.BackColor = Color.LightGreen;
                    txt_Result.BackColor = Color.LightGreen;
                    txt_Result.Text = "PASS";
                }
                else
                {
                    DGV_Production.Rows[0].DefaultCellStyle.BackColor = Color.OrangeRed;
                    txt_Result.BackColor = Color.OrangeRed;
                    txt_Result.Text = "FAIL";
                }
            }
            HomeScreen.UITrigger.UpdateProduction = false;
        }


        /// <summary>
        /// Function to get shift according to the current time
        /// </summary>
        /// <param name="currentTime"></param>
        /// <returns></returns>
        private string GetShift(DateTime currentTime)
        {
            if (currentTime.Hour >= 0 && currentTime.Hour <= 8)
            {
                return $"A";
            }
            else if (currentTime.Hour >= 8 && currentTime.Hour < 16)
            {
                return $"B";
            }
            else
            {
                return $"C";
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public DataTable ConvertToTable(List<string[]> rows)
        {
            DataTable table = new DataTable();

            if (rows.Count == 0)
                return table;

            int columnCount = rows.Max(r => r.Length);
            string[] columns = new string[] { "CG_LL", "CG_RL", "CG_TW", "CG_BW", "HSG_LL", "HSG_RL", "HSG_TW", "HSG_BW" };
            // Create dynamic columns
            for (int i = 0; i < columns.Length; i++)
            {
                table.Columns.Add(columns[i]);
            }

            // Fill rows
            foreach (var arr in rows)
            {
                table.Rows.Add(arr.Cast<object>().ToArray());
            }

            return table;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                txtCycletime.Text = GlobalVariable.dGlobal_Cycle_time.ToString("F2");
                UpdateRunningLog();
                UpdateLiveAlarmGrid();
                UpdateMachineStatusLabels();
                if (GlobalVariable.bautoseq_running && GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.GRR)
                {
                    if (!GlobalVariable.GRR_Sequence_Completed)
                    {
                        UpdateGRRData();
                    }
                }
                if(GlobalVariable.g_bAlarm)
                {
                    tabLog.SelectedIndex = 1;
                }
                else
                {
                    if (tabLog.SelectedIndex == 1)
                        tabLog.SelectedIndex = 0;
                }
                //UpdateStepSequence();
                //conectionStatusGrid.DataSource = RefreshConnectionStatus();
                // to maintain the scroll position
                int scrollIndex = 0;
                if (conectionStatusGrid.FirstDisplayedScrollingRowIndex >= 0)
                    scrollIndex = conectionStatusGrid.FirstDisplayedScrollingRowIndex;

                conectionStatusGrid.DataSource = RefreshConnectionStatus();

                if (scrollIndex >= 0 && scrollIndex < conectionStatusGrid.Rows.Count)
                    conectionStatusGrid.FirstDisplayedScrollingRowIndex = scrollIndex;
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void UpdateGRRData()
        {
            try
            {
                if (GRR_Grid.InvokeRequired)
                {
                    GRR_Grid.BeginInvoke(new Action(UpdateGRRData));
                    return;
                }
                else
                {
                    GRR_Grid.DataSource = ConvertToTable(GlobalVariable.GRR_Data_List);
                }

            }
            catch (Exception ex)
            {
            }
        }

        private void UpdateMachineStatusLabels()
        {
            try
            {
                txtMachineMode.Text = GlobalVariable.g_bMachineMode.ToString();
                txtPasscnt.Text = GlobalVariable.dGlobal_Pass_count.ToString();
                txtFailcnt.Text = GlobalVariable.dGlobal_Reject_count.ToString();
                GlobalVariable.dGlobal_Total_count = GlobalVariable.dGlobal_Pass_count + GlobalVariable.dGlobal_Reject_count;
                if (GlobalVariable.dGlobal_Total_count > 0)
                    GlobalVariable.dGlobal_Yield_Count = (GlobalVariable.dGlobal_Pass_count / GlobalVariable.dGlobal_Total_count) * 100;
                txtOverallcnt.Text = GlobalVariable.dGlobal_Total_count.ToString();
                txtyYeldcnt.Text = Math.Round(GlobalVariable.dGlobal_Yield_Count, 2) + " %";
                //txtCycletime.Text = GlobalVariable.dGlobal_Cycle_time.ToString() + " S";

                txtUph.Text = "0.00";
                int uph = 0;
                if (GlobalVariable.dGlobal_Cycle_time > 0)
                {
                    uph =(int) (3600 / GlobalVariable.dGlobal_Cycle_time); //GlobalVariable.dGlobal_Total_count / (GlobalVariable.dGlobal_Cycle_time / 60);
                }
                txtUph.Text = uph.ToString("0.00");


                lblShift.Text = GlobalVariable.CurrentShift;
                lblDowntime.Text = GlobalVariable.MachineDowntime.ToString("0.00");
                lblIdletime.Text = GlobalVariable.MachineIdletime.ToString("0.00");
                lblRunTime.Text = GlobalVariable.MachineRuntime.ToString("0.00");
                GlobalVariable.MachineTotaltime = GlobalVariable.MachineDowntime + GlobalVariable.MachineIdletime + GlobalVariable.MachineRuntime;
                lblTotaltime.Text = GlobalVariable.MachineTotaltime.ToString("0.00");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "HomeScreen", "timer1_Tick", "Exception Error", ex.ToString());
                //throw;
            }
        }

        private void UpdateRunningLog()
        {
            if (lstRunningLog.InvokeRequired)
            {
                lstRunningLog.BeginInvoke(new Action(UpdateRunningLog));
                return;
            }
            try
            {
                var logs = ExceptionLib.Logger.RunningLog_lst.ToList();
                lstRunningLog.DataSource = null;
                logs.Reverse();
                lstRunningLog.DataSource = logs;
                lstRunningLog.Refresh();
                if (logs.Count > 0)
                {
                    lstRunningLog.TopIndex = 0;
                }
                //Application.DoEvents();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "HomeScreen", "", ex.Message, ex.ToString());
            }
        }
        private void UpdateStepSequence()
        {
            if (txt_LoadingStep.InvokeRequired || txt_WorkingStep.InvokeRequired || txt_RollingStep.InvokeRequired || txt_HomingStep.InvokeRequired)
            {
                if (txt_LoadingStep.InvokeRequired)
                    txt_LoadingStep.BeginInvoke(new Action(UpdateStepSequence));
                if (txt_WorkingStep.InvokeRequired)
                    txt_WorkingStep.BeginInvoke(new Action(UpdateStepSequence));
                if (txt_RollingStep.InvokeRequired)
                    txt_RollingStep.BeginInvoke(new Action(UpdateStepSequence));
                if (txt_HomingStep.InvokeRequired)
                    txt_HomingStep.BeginInvoke(new Action(UpdateStepSequence));
                return;
            }
            try
            {
                txt_LoadingStep.Text = CGS.Functions.Loading_Conveyor.iLodingConStep.ToString();
                txt_WorkingStep.Text = CGS.Functions.Working_Conveyor.iWorkingConStep.ToString();
                txt_RollingStep.Text = CGS.Functions.Rolling_Conveyor.iRollingConStep.ToString();
                txt_HomingStep.Text = CGS.Homing.Homing_Sequence.iHomingStep.ToString();
                //Application.DoEvents();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "HomeScreen", "", ex.Message, ex.ToString());
            }
        }
        private void UpdateLiveAlarmGrid()
        {
            try
            {

                DataTable table = new DataTable();
                table.Columns.Add("Date And Time", typeof(string));
                table.Columns.Add("Code and Description", typeof(string));
                //if (GlobalVariable.g_bAlarm)
                //{
                //    DataRow data = table.NewRow();
                //    var cellValue = AlarmErrorType.TimeStamp;
                //    data[0] = cellValue.ToString();
                //    var cellValue1 = AlarmErrorType.Alarm;
                //    data[1] = cellValue1.ToString();
                //    table.Rows.Add(data);
                //}


                if (GlobalVariable.g_lstAlarmInfo.Any(a => a.alarmHappen))
                {
                    // GlobalVariable.current_MCStatus = GlobalVariable.MachineStatus.Pause;

                    foreach (var alarm in GlobalVariable.g_lstAlarmInfo)
                    {
                        if (alarm.alarmHappen)
                        {
                            DataRow data = table.NewRow();
                            var cellValue = alarm.AlarmStartTime;
                            data[0] = cellValue.ToString();

                            string ErrorDes = "";
                            if (alarm.AlarmName != "")
                            {
                                ErrorDes = alarm.AlarmName + " - ";
                            }
                            ErrorDes = ErrorDes + alarm.AlarmMessage;

                            var cellValue1 = ErrorDes;
                            data[1] = cellValue1.ToString();
                            table.Rows.Add(data);
                        }
                    }
                }

                dgvAlarmlive.DataSource = table;
                dgvAlarmlive.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // GRID CUSTOMIZE
                dgvAlarmlive.Columns[0].FillWeight = 30; // 30%
                dgvAlarmlive.Columns[1].FillWeight = 70; // 50%
            }
            catch (Exception ex) { }
        }
        private DataTable RefreshConnectionStatus()
        {
            var table = new DataTable();
            table.Columns.Add("Type");
            table.Columns.Add("Device");
            table.Columns.Add("Status", typeof(Image));


            // CCDs
            foreach (var kv in ObjectList.CCDObj)
            {
                if (kv.Value != null)
                    table.Rows.Add("CCD", $"{kv.Value.ConnectionStrName}",
                    kv.Value.IsConnected ? signal_on : signal_off);
            }

            // Scanners
            foreach (var kv in ObjectList.ScnrObj)
            {
                if (kv.Value != null)
                    table.Rows.Add("Scanner", $"{kv.Value.ConnectionStrName}",
                    kv.Value.CheckConnectionPing() ? signal_on : signal_off);
            }

            // Robos
            foreach (var kv in ObjectList.RoboObj)
            {
                if (kv.Value != null)
                    table.Rows.Add("Robot", $"{kv.Value.ConnectionStrName}",
                    kv.Value.CheckConnectionPing() ? signal_on : signal_off);
            }

            // COMPORT

            foreach (var kv in ObjectList.COMObj)
            {
                table.Rows.Add("COM", $"{kv.Value.OPT_COM}",
                    kv.Value.OPT_Connection_Status ? signal_on : signal_off);
            }

            // MOTION CARD
            //**msraj: need to work
            bool motionCardConnectStatus = false;
            table.Rows.Add("Motion Card", "Advantech",
                    GlobalVariable.g_CardInitSucc ? signal_on : signal_off);

            //**devchange: Add extra rows as per needed

            return table;
        }


        private void button8_Click(object sender, EventArgs e)
        {
            //string shift = comboShift.Text;
            //if (comboShift.SelectedIndex > -1)
            //{


            //    if (shift == comboShift.Items[0].ToString())
            //    {
            //        MessageBox.Show("Invalid Shift","HomeScreen", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //    else
            //    {
            //        labelShift.Text = shift;
            //    }
            //}

        }

        /// <summary>
        /// while clicking reset button needs to reset  selected fields
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReset_Click(object sender, EventArgs e)
        {

            //string shift = GetShift(currentTime);
            //lblShift.Text = $" {shift}";
            //date.MaxDate = DateTime.Today;
            //date.MinDate = new DateTime(2000, 1, 1); 
            //date.Value = DateTime.Today;
            //comboShift.SelectedIndex = 0;
        }

        private void btnUnitSearch_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private async void Homing_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Robot_Reset_Sequence.Robot_Sequence_Running && !GlobalVariable.bautoseq_running)
                {
                    DialogResult result = MessageBox.Show("Do you want to start the Homing process?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    if (result == DialogResult.OK)
                    {
                        #region Running Log
                        await Logger.WriteLogasTask(Logger.LogType.Running, "HomeScreen", "Homing", "Homing Sequence Started", "");
                        #endregion
                        Homing.Enabled = false;
                        if (!ObjectList.Rolling_gantry_X.GetSingleMotionIOBit(Program.Advantech_PCIE.MotionIOBit.SVON))
                        {
                            CommonAlarmHandler.HandleError((int)DIDO.ECode.Disable_Error, DIDO.EAxis.Rolling_gantry_X.ToString());
                            Homing.Enabled = true;
                            return;
                        }
                        if (!ObjectList.Rolling_gantry_Y.GetSingleMotionIOBit(Program.Advantech_PCIE.MotionIOBit.SVON))
                        {
                            CommonAlarmHandler.HandleError((int)DIDO.ECode.Disable_Error, DIDO.EAxis.Rolling_gantry_Y.ToString());
                            Homing.Enabled = true;
                            return;
                        }
                        if (!ObjectList.Rolling_gantry_Z.GetSingleMotionIOBit(Program.Advantech_PCIE.MotionIOBit.SVON))
                        {
                            CommonAlarmHandler.HandleError((int)DIDO.ECode.Disable_Error, DIDO.EAxis.Rolling_gantry_Z.ToString());
                            Homing.Enabled = true;
                            return;
                        }
                        // return; //**devchange:comment this return after connecting to machine
                        GlobalVariable.bhomeseq_running = true;
                        GlobalVariable.b_gHoming = false;
                        //await Master.AutoSequences.HomingSequence.StartHomingSequence();
                        // Homing_Seq.Start_HomingConvSeq();
                        // await Homing_Seq.Start_HomingConvSeq();
                        //CGS.Homing.Homing_Seq.Start_HomingConvSeq();
                        //CGS.Homing.Homing_Seq.HomingSeq(CGS.Homing.Homing_Seq._cts.Token);
                        //await Task.Run(()=> Homing.Homing_Sequence.HomingSeq(CGS.Homing.Homing_Seq._cts.Token));
                        await Task.Run(() => CGS.Homing.Homing_Sequence.Start_HomingConvSeq());
                        //await Task.Run(() => CGS.Homing.Homing_Sequence.HomingSeq(CGS.Homing.Homing_Sequence._cts.Token));
                        GlobalVariable.bhomeseq_running = false;
                        GlobalVariable.bactive_machine = true;
                        if (GlobalVariable.b_gHoming)
                        {
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomeScreen", "Homing", "Homing Sequence Finished", "");
                            #endregion
                            MessageBox.Show("Homing Process Completed", "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        Homing.Enabled = true;
                    }
                }
                else
                {
                    if(Robot_Reset_Sequence.Robot_Sequence_Running)
                        MessageBox.Show("Robot reset function is executing!!");
                    else if(GlobalVariable.bautoseq_running)
                        MessageBox.Show("Stop Auto Sequence!!");
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        private void lblShift_TextChanged(object sender, EventArgs e)
        {
            //ShiftLAble = lblShift.Text;
        }

        private void conectionStatusGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdateGRR_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in GRR_Grid.Rows)
            {
                if (row.IsNewRow) continue;
                string line = string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString()?.Trim()));
                ObjectList.GRR_Log.Log_FilePath($"GRR_{DateTime.Now.ToString("dd_MM_yyyy_")}",line);
            }
            GRR_Grid.DataSource = null;
            GlobalVariable.GRR_Data_List.Clear();
            GRR_Grid.Rows.Clear();
            GlobalVariable.GRR_Data_Updated = true;
        }
    }
}
