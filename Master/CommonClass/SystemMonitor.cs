using Advantech;
using CGS.Functions;
using DIO;
using ExceptionLib;
using HelperClassLib;
using Master;
using Master.AutoSequences;
using Program;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UI.UI_Forms;
using UIForms;
using static DIO.DIDO;

namespace Master
{
    public class IOChecks
    {
        public int IOEInput { get; set; }
        public int IOECode { get; set; }
        public bool ShowPopup { get; set; }
        public bool NCCondition { get; set; }
        public string ErrDes { get; set; }
    }

    public static class SystemMonitor
    {
        public static bool active_sequence = false;
        public static bool autoseq_running = false;
        public static bool autoseq_pause = false;
        //public static bool tower_lamp_thread_lock = false;
        public static int tower_lamp_flickering_time = 5000; //in milli sec
        public static int tower_lamp_flickering_time1 = 3000; //in milli sec
        public static List<IOChecks> IOChecksList = new List<IOChecks>();
        //public static CancellationTokenSource _cts_Sequence;
        //private static List<Func<Task>> _methodsToRun;
        //private static readonly object _lock = new object();
        public static System.Threading.Timer System_Monitor_thread;
        public static bool System_Monitor_thread_lock = false;
        public static ExceptionLib.ErrorManage er1 = new ExceptionLib.ErrorManage();

        public static void System_Monitor_BG_thread()
        {

            System_Monitor_thread_lock = false;
            GlobalVariable.ComObj.ResetAxisError_All_Axis(true);
            GlobalVariable.ComObj.ServoOn_All_Axis(true);
            //GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.MC_Lmp_On_Sigl);
            //**devchange: uncomment below lines after getting SQL con
            //GlobalVariable.helper = new SqlHelper(GlobalVariable.SQL_ConnStr);

            //**devchange: uncomment below lines after connected to machine
            //Task.Run(() => UpdateMachineStatus());
            Task.Run(() => GetIOChecksList());
            System_Monitor_thread = new System.Threading.Timer(_ =>
            {
                _ = System_Monitor_BG(null);
            }, null, 100, 100);
        }


        public static async Task System_Monitor_BG(object sender)
        {
            if (!System_Monitor_thread_lock)
            {
                System_Monitor_thread_lock = true;

                //check card open if not dont check anything below that
                if (!GlobalVariable.g_CardInitSucc && !GlobalVariable.g_lstAlarmInfo[(int)ECode.Motion_Time_out_Error].AlarmHappen)
                {
                    GlobalVariable.AlarmTrigger(ECode.Motion_Time_out_Error, true, 1);
                    System_Monitor_thread_lock = false;
                    return;
                }
                //if ((Working_Conveyor.Working_Conv_Seq_Start || Working_Conveyor.Working_Conv_Seq_Toss) && Loading_Conveyor.Loading_Conv_Seq_Start && (Rolling_Conveyor.Rolling_Sequence_Start|| Rolling_Conveyor.Rolling_Sequence_Toss))
                //{
                //    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.RH_OK_light_Ind);
                //    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.RH_NG_light_Ind);
                //}
                //else
                //{
                //    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.RH_OK_light_Ind);
                //    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.RH_NG_light_Ind);
                //}
                    //GlobalVariable.DI = GlobalVariable.ComObj.DI_RefreshValue(GlobalVariable.DI.Length, GlobalVariable.InputPortCfg, GlobalVariable.DI);

                    //#region START PUSH BUTTON
                    //if (GlobalVariable.DI[(int)DIDO.EInput.Str_Pb])
                    //{
                    //    if (!GlobalVariable.bautoseq_running)
                    //    {
                    //        MainForm.StartAutoSequence();
                    //    }
                    //    else if (GlobalVariable.current_MCStatus == GlobalVariable.MachineStatus.Pause)
                    //    {
                    //        //MainForm.StartAutoSequence();
                    //        GlobalAutoSequenceExecutor.Resume();
                    //    }
                    //    else
                    //    {
                    //        GlobalAutoSequenceExecutor.Pause();
                    //    }
                    //}
                    //#endregion

                    //#region STOP PUSH BUTTON   
                    //if (!GlobalVariable.DI[(int)DIDO.EInput.Stp_PB])  //**devchange: Stop Pushbutton enum
                    //{
                    //    Master.AutoSequences.GlobalAutoSequenceExecutor.Stop();
                    //    //GlobalVariable.b_gPause = true;
                    //}
                    //#endregion


                    //await Tower_Lamp_Handler();

                if (ObjectList.RobotError.Receive().Contains("ERR"))
                {
                    ObjectList.RobotError.ClearRcvdDta();
                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.Robot_Error_Command, true, 0);
                }
                if (GlobalVariable.DI[(int)EInput.Robot_Error_FB] || GlobalVariable.DI[(int)EInput.Robot_Safety_FB])
                {
                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.Robot_Alarm_Error, true, 0);
                }
                //#region ESTOP PUSH BUTTON
                //if (!GlobalVariable.DI[(int)DIDO.EInput.E_Stop_Button_Sfty_Fb])
                //{
                //    GlobalVariable.AlarmTrigger(ECode.Emg_Pressed_Error, true, 1);
                //}
                //#endregion

                System_Monitor_thread_lock = false;
            }
        }


        private static void GetIOChecksList()
        {
            try
            {
                string filePath = "IOChecks.csv";

                string[] csvLines;

                if (File.Exists(filePath))
                {
                    csvLines = File.ReadAllLines(filePath);

                    if (csvLines.Length > 0)
                    {
                        for (int i = 1; i < csvLines.Length; i++)
                        {
                            string[] data = csvLines[i].Split(',');

                            var IOs = new IOChecks
                            {
                                //(int)(DIDO.EInput)Enum.Parse(typeof(DIDO.EInput), GetString("SenseExtendEnumName")),
                                IOEInput = (int)(DIDO.EInput)Enum.Parse(typeof(DIDO.EInput), Convert.ToString(data[0])),
                                IOECode = (int)(DIDO.ECode)Enum.Parse(typeof(DIDO.ECode), Convert.ToString(data[0])),
                                ShowPopup = Convert.ToBoolean(data[2]),
                                NCCondition = Convert.ToBoolean(data[3]),
                                ErrDes = Convert.ToString(data[3])
                            };

                            IOChecksList.Add(IOs);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "SystemMonitor", "GetIOChecksList", ex.Message, ex.StackTrace);
                // throw;
            }
        }

        public static bool AnyActiveAlarms()
        {
            return GlobalVariable.g_lstAlarmInfo.Any(a => a.AlarmHappen);
        }

        public static int Machine_Status()
        {
            //GlobalVariable.ComObj.DI_RefreshValue(GlobalVariable.DI.Length);
            //if (GlobalVariable.DI[(int)DIDO.EInput.Emg_Button_1_FB] || !GlobalVariable.DI[(int)DIDO.EInput.Saf_Rel_FB])
            //{
            //    GlobalVariable.b_gStop = true;
            //    GlobalVariable.ComObj.ServoOFF_All_Axis();
            //    return 1;       //  Red - Buzzer
            //}

            foreach (var check in IOChecksList)
            {
                if (!GlobalVariable.DI[(int)check.IOEInput])
                {
                    GlobalVariable.AlarmTrigger((ECode)(int)check.IOECode, true, Convert.ToInt16(check.ShowPopup));
                    return 1;       //  Red - Buzzer
                }
            }

            if (GlobalVariable.DI[(int)DIDO.EInput.Rst_Pb])
            {
                //GlobalVariable.ComObj.ServoOFF_All_Axis();
                if (GlobalVariable.bautoseq_running)
                {
                    GlobalAutoSequenceExecutor.Resume();
                }
                GlobalVariable.ComObj.ResetAxisError_All_Axis();
                GlobalVariable.ResetAllAlarms();
                return 4;       //  Yellow
            }

            if (GlobalVariable.bhomeseq_running)
                return 5;        // Yellow - Blinking

            if (GlobalVariable.bactive_machine)
                return 4;        // Yellow - steady - Machine ready

            if (GlobalVariable.bautoseq_running)
                return 3;        //  Green

            if (!GlobalVariable.b_gHomingDone)
                return 2;        //  Red




            return -1;
        }

        public static async Task Tower_Lamp_Handler()
        {
            //int machine_status = 1;
            //string machine_status = "";
            //machine_status = Machine_Status();
            switch (GlobalVariable.Machine_State)
            {
                case GlobalVariable.MachineStatus.Error:  // Red with Buzzer

                    if (GlobalVariable.Buzzer_Bypass)
                        CommonTowerLamp(true, false, false, false);
                    else
                        CommonTowerLamp(true, false, false, true);
                    await Task.Delay(tower_lamp_flickering_time);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Twr_Lmp_Buzz);
                    break;
                case GlobalVariable.MachineStatus.Stop: // Red
                    CommonTowerLamp(true, false, false, false);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.RH_OK_light_Ind);
                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.RH_NG_light_Ind);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.LH_OK_light_Ind);
                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.LH_NG_light_Ind);
                    break;
                case GlobalVariable.MachineStatus.Running: // Green
                    CommonTowerLamp(false, true, false, false);
                    if (GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Inp_Sen] && GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Ent_Pres_Sen])
                    {
                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.RH_OK_light_Ind);
                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.RH_NG_light_Ind);
                    }
                    else
                    {
                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.RH_OK_light_Ind);
                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.RH_NG_light_Ind);
                    }
                    if (!GlobalVariable.DI[(int)EInput.Rolling_Conv_Exit_Sen])
                    {
                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.LH_OK_light_Ind);
                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.LH_NG_light_Ind);
                    }
                    else
                    {
                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.LH_OK_light_Ind);
                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.LH_NG_light_Ind);
                    }
                    break;
                case GlobalVariable.MachineStatus.Ideal: // Yellow
                    CommonTowerLamp(false, false, true, false);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.RH_OK_light_Ind);
                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.RH_NG_light_Ind);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.LH_OK_light_Ind);
                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.LH_NG_light_Ind);
                    break;
                case GlobalVariable.MachineStatus.Pause: // Yellow Blinking
                    CommonTowerLamp(false, false, true, false);
                    await Task.Delay(tower_lamp_flickering_time1);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Twr_Lmp_YE);
                    break;
            }
        }

        public static void CommonTowerLamp(bool red, bool green, bool yellow, bool buzzer)
        {
            try
            {
                //** devchange : change the Enum according to the specific Machine
                GlobalVariable.DIDO.WriteOPS(red, (int)EOutput.Twr_Lmp_Red);
                GlobalVariable.DIDO.WriteOPS(green, (int)EOutput.Twr_Lmp_Grn);
                GlobalVariable.DIDO.WriteOPS(yellow, (int)EOutput.Twr_Lmp_YE);
                GlobalVariable.DIDO.WriteOPS(buzzer, (int)EOutput.Twr_Lmp_Buzz);

            }
            catch (Exception)
            {
                //throw;
            }
        }

        public static async Task UpdateMachineStatus()
        {
            try
            {
                DateTime lastRun = DateTime.Now;
                while (true)
                {
                    DateTime now = DateTime.Now;
                    if ((now - lastRun).TotalMinutes >= 10)
                    {
                        SqlParameter[] param = null;

                        GlobalVariable.sqlHelperConn = new SqlHelper(GlobalVariable.SQL_ConnStr);

                        param = new SqlParameter[]
                            {
                                new SqlParameter("@shift", GlobalVariable.CurrentShift),
                                new SqlParameter("@Date", DateTime.Now.ToString("MM-dd-yyyy")),
                                new SqlParameter("@PassCount", GlobalVariable.dGlobal_Pass_count),
                                new SqlParameter("@FailCount", GlobalVariable.dGlobal_Reject_count),
                                new SqlParameter("@Yield", GlobalVariable.dGlobal_Yield_Count),
                                new SqlParameter("@OverallCount", GlobalVariable.dGlobal_Total_count),
                                new SqlParameter("@CycleTime", GlobalVariable.dGlobal_Cycle_time)
                            };
                        GetDatasets(CommandType.StoredProcedure, "sp_UpdateMachineStatus", param);

                        //GlobalVariable.helper.ExecuteScalar("sp_UpdateMachineStatus", System.Data.CommandType.StoredProcedure, param);


                        lastRun = now;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "SystemMonitor", "UpdateMachineStatus", ex.Message, ex.StackTrace);
                //throw;
            }
        }

        public static DataSet GetDatasets(CommandType cmdType, string cmdText, params SqlParameter[] commandParameters)
        {
            DataSet objDs = default;
            try
            {

                var db = new SqlConnection(GlobalVariable.SQL_ConnStr);
                var cmd = new SqlCommand();
                cmd.CommandTimeout = 120;
                SqlDataAdapter objAdap;

                PrepareCommands(cmd, db, default, cmdType, cmdText, commandParameters);
                objAdap = new SqlDataAdapter(cmd);
                objDs = new DataSet();
                objDs.Clear();
                objAdap.Fill(objDs);
                return objDs;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "SystemMonitor", "GetDatasets", ex.Message, ex.StackTrace);
                return objDs;
                // throw ex;
            }

        }

        private static void PrepareCommands(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, CommandType cmdType, string cmdText, SqlParameter[] cmdParms)
        {
            if (conn.State != ConnectionState.Open)
            {
                conn.Open();
            }

            cmd.Connection = conn;
            cmd.CommandText = cmdText;
            if (trans != null)
            {
                cmd.Transaction = trans;
            }

            cmd.CommandType = cmdType;
            if (cmdParms != null)
            {
                foreach (SqlParameter parm in cmdParms)
                {
                    if (parm != null)
                    {
                        cmd.Parameters.Add(parm);
                    }
                }
            }
        }
    }
}
