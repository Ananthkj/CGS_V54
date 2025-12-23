using DIO;
using DynamicCylinders;
using ExceptionLib;
using HelperClassLib;
using IO_Stepper;
using Master.CommonClass;
using Program;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using UI.UI_Forms;
using static DIO.DIDO;

namespace Master
{

    /*****************************************************************************
   *                     MASTER GLOBAL VARIABLES CONFIGURATION                  *
   ******************************************************************************/


    public partial class GlobalVariable
    {

        public static bool PopubActive = false;
        public static int _Error_code = 0;
        public static string AckTime = string.Empty;
        public static string Ack_errcode = string.Empty;
        public static string Category = string.Empty;
        public static bool InvokeRequired = false;
        public static readonly string AlarmFileExtension = "csv";
        public static string xmlAlarmNode = "//Alarm//AlarmDetails";
        public static bool g_bAlarm = false;
        public static bool _PopupRequired = false;
        public static bool g_CardInitSucc = false;
        public static int Scanner_Timeout = 2000;
        public static bool g_HomingDone = false;
        public static int CCD_Timeout = 5000;
        public static bool[] AxisHomingStatus;
        public static bool b_gDryRun = true;
        public static SqlHelper sqlHelperConn;
        public static string SQL_ConnStr;
        public static string SW_Version;

        public static XmlDocument g_xmlDoc = new XmlDocument();
        public static string g_MachineName;
        public static string delimiter = ConfigurationManager.AppSettings["Delimiter"];
        public static int Robot_Timeout = 100000;

        public static float OrginalFormWidth = 1024;
        public static float OrginalFormHeight = 768;
        public static string CGPose_Closed_Loop = string.Empty;
        public static DIDO DIDO = new DIDO();

        public static Advantech_PCIE ComObj = new Advantech_PCIE(0, "ComObj");

        public static uint g_DOChanNum = 0;
        public static uint g_DIChanNum = 0;

        #region DIDO, AIAO, CONFIG, ALARM 

        // Here Array Count  need to pass based on the Input Count for Both DI and DO
        public static bool[] DI;
        public static bool[] DO;
        public static double[] AI;

        public static List<IOParam> lstInputConfig = new List<IOParam>();
        public static List<IOParam> lstOutputConfig = new List<IOParam>();
        public static List<IOParam> lstAnalogIntputConfig = new List<IOParam>();

        public static List<AxisParam> g_lstAxisConfig = new List<AxisParam>();

        /// <summary>
        /// Alarm information list
        /// </summary>
        public static List<ErrorManage> g_lstAlarmInfo = new List<ErrorManage>();

        // for Input status grid
        public static List<CardDLL.IInput> lst_Input = new List<CardDLL.IInput>();
        #endregion

        #region MACHINE DETAILS LOAD
        public static string g_sAppPath = Application.StartupPath;
        public static string Log_Path = Path.GetPathRoot(g_sAppPath) + @"TEAL_DATA";
        public static string RunningLogPath = GlobalVariable.Log_Path;//ConfigurationManager.AppSettings["LogFilePath"];
        public static string CurrentShift = string.Empty;
        public static decimal MachineDowntime = 0;
        public static decimal MachineIdletime = 0;
        public static decimal MachineRuntime = 0;
        public static decimal MachineTotaltime = 0;
        public static string MachineVersion = string.Empty;
        public static string Project = string.Empty;
        public static bool FFU_Bypass = false;

        public static int InputPortCfg = 0;
        public static int OutputPortCfg = 0;

        public static void LoadMachineDetails()
        {
            try
            {
                g_xmlDoc.Load(g_sAppPath + @"\Data\Config.txt");
                SQL_ConnStr = g_xmlDoc.DocumentElement.ChildNodes[8].InnerText;
                SW_Version = g_xmlDoc.DocumentElement.ChildNodes[9].InnerText;
                retry_popup = g_xmlDoc.DocumentElement.ChildNodes[10].InnerText == "true" ? true : false;
                MachineVersion = g_xmlDoc.DocumentElement.ChildNodes[11].InnerText;
                Project = g_xmlDoc.DocumentElement.ChildNodes[12].InnerText;
                FFU_Bypass = g_xmlDoc.DocumentElement.ChildNodes[13].InnerText == "true" ? true : false;
                g_MachineName = g_xmlDoc.DocumentElement.ChildNodes[5].InnerText;
                //Log_Path= g_xmlDoc.DocumentElement.ChildNodes[0].InnerText;
                //if (!string.IsNullOrEmpty(SQL_ConnStr))
                //{
                //    sqlHelperConn = new SqlHelper(SQL_ConnStr);
                //}
                InputPortCfg = Convert.ToInt32(g_xmlDoc.DocumentElement.ChildNodes[6].InnerText);
                OutputPortCfg = Convert.ToInt32(g_xmlDoc.DocumentElement.ChildNodes[7].InnerText);

                if (InputPortCfg == 0 || OutputPortCfg == 0)
                {
                    MessageBox.Show("Input or Output Port not Configured!!!");
                }
                //GlobalVariable.LoadAxes();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "GlobalVariable", "", ex.Message, ex.ToString());
                MessageBox.Show("Error: GlobalVariable_LoadMachineDetails()");
            }
        }
        #endregion

        #region (MACHINE,SEQUENCE) STATE VARIABLES, ENUMS

        public static int icount = 0;

        //MACHINE STATE
        public static bool b_gPause = false;
        public static bool b_gResume = false;
        public static bool b_gStop = false;
        public static bool b_gHomingDone = false;
        public static bool b_gHoming = false;

        //SEQUENCE STATE
        public static bool bmachine_ReadytoStart = false;
        public static bool bautoseq_running = false;
        public static bool bhomeseq_running = false;
        public static bool bactive_machine = false;

        #endregion

        #region MACHINE MODE AND STATUS ENUMS

        public enum OperationMode
        {
            DryRun
           , Production
           , GRR
           , CPK
           , Static
           , Dynamic
           , Dummy
        }

        public enum MachineStatus
        {
            Ideal,
            Running,
            Pause,
            Error,
            Stop,
            CloseApplication
        }

        public static OperationMode g_bMachineMode = OperationMode.Production;//OperationMode.Production;
        public static MachineStatus current_MCStatus = MachineStatus.Running;
        public static MachineStatus Machine_State = MachineStatus.Stop;
        public static OperationMode prev_g_bMachineMode = OperationMode.Production;
        //public static MachineStatus MachinStat = MachineStatus.Ideal;

        #endregion

        #region SAFETY BYPASS VARIABLES

        public static bool Safety_door_Bypass = false;
        public static bool Scanner_Bypass = false;
        public static bool Buzzer_Bypass = false;
        public static bool SFC_PDCA_Bypass = true;
        public static bool Robot_Bypass = false;
        public static bool CCD_Bypass = false;
        public static bool Roller_Bypass = false;
        public static bool UOP_Bypass = false;
        public static bool Hive_Bypass = false;

        #endregion

        #region MACHINE HOME SCREEN COUNT VARIABLES

        public static double dGlobal_Cycle_time = 0;
        public static double dGlobal_Pass_count = 0;
        public static double dGlobal_Reject_count = 0;
        public static double dGlobal_Total_count = 0;
        public static double dGlobal_Yield_Count = 0;

        #endregion

        #region CONTROL RESIZER
        public static void ResizeAllControls(Control parent, float xRatio, float yRatio)
        {
            try
            {
                if (parent == null) return;

                foreach (Control ctrl in parent.Controls)
                {
                    // Resize control
                    ctrl.Left = (int)(ctrl.Left * xRatio);
                    ctrl.Top = (int)(ctrl.Top * yRatio);
                    ctrl.Width = (int)(ctrl.Width * xRatio);
                    ctrl.Height = (int)(ctrl.Height * yRatio);

                    // Special handling for ComboBox
                    if (ctrl is ComboBox cmbctrl)
                    {
                        // Only set SelectedIndex if there are items
                        if (cmbctrl.Items.Count > 0)
                        {
                            cmbctrl.SelectedIndex = 0;
                        }

                        cmbctrl.DropDownStyle = ComboBoxStyle.DropDownList;
                    }

                    // Recursively resize child controls
                    if (ctrl.HasChildren)
                    {
                        ResizeAllControls(ctrl, xRatio, yRatio);
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion

        #region ALARM HANDLER AND ERROR MANAGER 

        public static bool[] Alarm_Popup = new bool[(int)ECode.TotalAlarm];

        public static bool LoadAlarmCode()
        {
            try
            {
                g_lstAlarmInfo.Clear();
                #region  Import alarm file contents
                List<ErrorManage> AlarmInfoTempList = new List<ErrorManage>();
                XmlDocument xmlConfig = new XmlDocument();
                XmlElement xmlElement;
                XmlNodeList xmlNodes;
                if (AlarmFileExtension == "csv")
                {
                    List<String[]> ls = new List<String[]>();
                    StreamReader fileReader = new StreamReader(g_sAppPath + @"\Data\AlarmInfo.csv", System.Text.Encoding.Default);
                    string strLine = "";
                    while (strLine != null)
                    {
                        strLine = fileReader.ReadLine();
                        if (strLine != null && strLine.Length > 0)
                        {
                            ls.Add(strLine.Split(','));
                        }
                    }

                    fileReader.Close();
                    for (int i = 1; i < ls.Count; i++)
                    {
                        //if (ls[i].Length >= 5)
                        //{
                        //    ErrorManage TempInfo = new ErrorManage();
                        //    TempInfo.AlarmCode = ls[i][1];
                        //    TempInfo.AlarmGroup = ls[i][2];
                        //    TempInfo.AlarmMessage = ls[i][3];
                        //    TempInfo.AlarmContent = ls[i][4];
                        //    AlarmInfoTempList.Add(TempInfo);
                        //}
                        ErrorManage TempInfo = new ErrorManage();
                        TempInfo.AlarmCode = ls[i][0];
                        //TempInfo.AlarmGroup = ls[i][2];
                        TempInfo.AlarmMessage = ls[i][2];
                        TempInfo.AlarmContent = ls[i][1];
                        Alarm_Popup[i-1] = ls[i][3] == "1" ? true : false;
                        AlarmInfoTempList.Add(TempInfo);

                    }
                }
                else
                {
                    if (File.Exists(Environment.CurrentDirectory + @"\Data\Config.xml"))
                    {
                        xmlConfig.Load(Environment.CurrentDirectory + @"\Data\Config.xml");

                        if (xmlConfig != null)
                        {
                            xmlElement = xmlConfig.DocumentElement;
                            xmlNodes = xmlElement.SelectNodes(xmlAlarmNode);
                            if (xmlNodes != null)
                            {
                                foreach (XmlNode node in xmlNodes)
                                {
                                    if (node.Attributes != null)
                                    {
                                        ErrorManage tempInfo = new ErrorManage();
                                        tempInfo.AlarmCode = node.Attributes["AlarmCode"].Value;
                                        tempInfo.AlarmGroup = node.Attributes["AlarmGroup"].Value;
                                        tempInfo.AlarmMessage = node.Attributes["AlarmMessage"].Value;
                                        tempInfo.AlarmContent = node.Attributes["AlarmComment"].Value;
                                        AlarmInfoTempList.Add(tempInfo);
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion

                #region Reorder by project enumeration definition

                if (AlarmInfoTempList.Count < ((int)DIDO.ECode.TotalAlarm))
                {
                    MessageBox.Show("AlarmInfo The number of file alarm message definitions is insufficient.", "hint", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    return false;
                }
                else
                {
                    bool bFind = false;
                    string sLackMsg = "";

                    for (int i = 0; i < ((int)DIDO.ECode.TotalAlarm); i++)
                    {
                        bFind = false;
                        for (int j = 0; j < AlarmInfoTempList.Count; j++)
                        {
                            if (AlarmInfoTempList[j].AlarmContent.Trim() == (DIDO.ECode.Start + i + 1).ToString())
                            {
                                g_lstAlarmInfo.Add(AlarmInfoTempList[j]);
                                bFind = true;
                                break;
                            }
                        }

                        if (!bFind)
                        {
                            sLackMsg += (DIDO.ECode.Start + i + 1).ToString() + "\n";
                        }

                    }
                    //foreach (var alarm in g_lstAlarmInfo)
                    //{
                    //    // initialize the Alarm show popup funcion    
                    //    alarm.AlarmShowPopUp += ErrorManage_AlarmShowPopUp;

                    //}
                    if (g_lstAlarmInfo.Count < ((int)DIDO.ECode.TotalAlarm))
                    {
                        MessageBox.Show("AlarmInfoThe number of valid definitions of file alarm information is insufficient and missing：\n" + sLackMsg, "hint", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                        return false;
                    }
                }
                #endregion

            }
            catch (Exception e)
            {
                MessageBox.Show("LoadAlarmCode()\r\nReport an error:" + e.Message + "\n\r\nPlease reopen the software", "hint", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                return false;
            }
            finally
            {

            }
            return true;
        }

        //private static void ErrorManage_AlarmShowPopUp(object sender, ErrorManage.AlarmEventArgs e)
        //{
        //    string ErrorStr = "";
        //    if (e.ErrName != "")
        //    {
        //        ErrorStr = e.ErrName + " - ";
        //    }
        //    ErrorStr = ErrorStr + e.ErrDesc;
        //    var popup = new AlarmPopup((int)(DIDO.ECode)Enum.Parse(typeof(DIDO.ECode), e.ErrEnum), ErrorStr);
        //    if (e.ErrHappen)
        //    {
        //        popup.ShowDialog();
        //        popup.Focus();
        //    }
        //    else
        //    {
        //        popup.Close();
        //    }
        //}


        public static string Color_Code = "HsgNDAP";
        public static int Color_Index = 0;

        public static void HandleGlobalError(CommonAlarmInfo info)
        {
            int errorcode = Convert.ToInt16(info.ErrorCode);
            GlobalVariable.AlarmTrigger((ECode)errorcode, true, 1, info.IOName);
        }
        public static ErrorManage errorManage = new ErrorManage();

        public static void AlarmTrigger(ECode eCode, bool _bMotion, int type, string name = "")
        {
            try
            {
                GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Error;
                GlobalVariable.g_bAlarm = true;
                GlobalVariable.b_gPause = true;

                //MainForm Mf = new MainForm();
                //Mf.btn_pause_auto_seq_Click(new object(), new EventArgs());

                GlobalVariable.g_lstAlarmInfo[(int)eCode].AlarmHappen = _bMotion;
                GlobalVariable.g_lstAlarmInfo[(int)eCode].AlarmName = GlobalVariable.g_lstAlarmInfo[(int)eCode].AlarmCode.ToString() + "_" + name;

                string ErrorDes = "";
                if (name != "")
                {
                    ErrorDes = name + " - ";
                }
                ErrorDes = /*GlobalVariable.g_lstAlarmInfo[(int)eCode].AlarmCode.ToString() + " - " +*/ ErrorDes + GlobalVariable.g_lstAlarmInfo[(int)eCode].AlarmMessage;
                Task.Run(() => InsertAlarmInfo(GlobalVariable.CurrentShift, ErrorDes, GlobalVariable.g_lstAlarmInfo[(int)eCode].AlarmCode, true));
                //errorManage.Alarm_AddInfo(GlobalVariable.CurrentShift, ErrorDes, GlobalVariable.g_lstAlarmInfo[(int)eCode].AlarmCode, true);

                if (type == 1)
                {
                    //var popup = new AlarmPopup((int)(DIDO.ECode)eCode, ErrorDes);
                    //popup.ShowDialog();
                    //popup.Focus();
                }
                if (GlobalVariable.Alarm_Popup[(int)eCode])
                {
                    var popup = new AlarmPopup((int)(DIDO.ECode)eCode, ErrorDes);
                    popup.TopMost = true;
                    popup.ShowDialog();
                    popup.Focus();
                }

                //if (type == 0)
                //{
                //    _PopupRequired = false;
                //    g_lstAlarmInfo[(int)eCode].AlarmHappen = _bMotion;
                //}
                //else if (type == 1)
                //{
                //    _PopupRequired = true;
                //    GlobalVariable.g_lstAlarmInfo[(int)eCode].AlarmHappen = _bMotion;
                //    var popup = new AlarmPopup(Convert.ToInt32((int)eCode), GlobalVariable.g_lstAlarmInfo[(int)eCode].AlarmMessage, DateTime.Now);
                //    popup.ShowDialog();
                //    popup.Focus();
                //}
                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Str_Pb_Ind);
                GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rst_Pb_Ind);
                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                {
                    GlobalVariable.b_gPause = true;
                }
                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();

                //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                //g_lstAlarmInfo[(int)eCodeAlarm_AddInfo(HomeScreen.ShiftLAble, g_lstAlarmInfo[(int)eCode].AlarmMessage, g_lstAlarmInfo[(int)eCode].AlarmCode, true);
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "GlobalVariable", "AlarmTrigger", ex.Message, ex.ToString());
            }
        }

        public static void SetSoftwareLimit(Advantech_PCIE Servo,double neglimit,double poslimit)
        {

            if (GlobalVariable.g_CardInitSucc)
            {
                //Servo.DisableSoftLimit();
                //Servo.SetSoftLimits(neglimit * Servo.Global_pulse,poslimit * Servo.Global_pulse);
                //Servo.EnableSoftLimit();
            }
        }

        public static void ShowAlarmMessage(int ErrCode, string Description)
        {
            try
            {

                AlarmPopup Almsg = new AlarmPopup(ErrCode, Description);
                Almsg.ShowDialog();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public static void ResetAllAlarms()
        {
            try
            {
                foreach (var alarm in g_lstAlarmInfo)
                {
                    alarm.ResetAlarm();
                }
                Alarm.alarm_happened = false;
                GlobalVariable.g_bAlarm = false;
                GlobalVariable.b_gPause = false;
                Safety.safety_error = true;
                GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Ideal;
            }
            catch (Exception ex)
            {

            }
        }
        private static async Task<bool> InsertAlarmInfo(string _shift, string _smsg, string _command, bool _bhappen = true)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@shift", _shift),
                    new SqlParameter("@AlarmType", "Critical"),
                    new SqlParameter("@ErrorCode", _command),
                    new SqlParameter("@ErrorDescription", _smsg)
            };

                await SqlUtility.ExecuteNonQueryAsyncNew("sp_InsertAlarmLogs", parameters);
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "InsertAlarmInfo", "", ex.Message, ex.ToString());
                return false;
            }
        }
        #endregion

        #region AXIS HELPERS

        //public static EnumerableRowCollection<DataRow> stepperRows;
        //public static EnumerableRowCollection<DataRow> ServoRows;
        //private static readonly string filePath = Environment.CurrentDirectory + @"\Data\AxisList.Csv";
        //public static DataTable LoadAxes()
        //{
        //    DataTable ds = new DataTable();
        //    try
        //    {
        //        ds = HelperClassLib.GetDataFromHelper.GetDataFromCSV(filePath);
        //        GlobalVariable.stepperRows = ds.AsEnumerable()
        //        .Where(row => !string.IsNullOrWhiteSpace(row.Field<string>("Stepper")));
        //        GlobalVariable.ServoRows = ds.AsEnumerable()
        //       .Where(row => !string.IsNullOrWhiteSpace(row.Field<string>("Servo")));

        //        return ds;
        //    }
        //    catch (Exception ex)
        //    {
        //        return ds;
        //    }
        //}
        #endregion

        #region TEXTBOX VALIDATORS

        public static void AllowOnlyDecimal_TextBox(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        public static void AllowOnlyNumber_TextBox(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        public static void ApplyTextBoxConfig(TextBox textBox, string configKey, KeyPressEventArgs e, bool allowDecimal, bool allowMinus)

        {
            int maxLength = int.Parse(ConfigurationManager.AppSettings[configKey]);
            char c = e.KeyChar;

            if (char.IsControl(c))
            {
                return;
            }

            int currentLength = textBox.Text.Length - textBox.SelectionLength;
            if (currentLength >= maxLength)
            {
                e.Handled = true;
                return;
            }

            if (char.IsDigit(c))
            {
                if (textBox.Text.Contains("."))
                {
                    int indexOfDecimal = textBox.Text.IndexOf(".");

                    int digitsAfterDecimal = textBox.Text.Length - indexOfDecimal - 1;

                    if (textBox.SelectionStart > indexOfDecimal && digitsAfterDecimal >= 2)
                    {
                        e.Handled = true;
                        return;

                    }
                }
                return;
            }

            if (allowDecimal && c == '.')
            {
                if (!textBox.Text.Contains(".") && textBox.SelectionStart != 0)
                {
                    return;
                }
                else
                    e.Handled = true;
                return;
            }

            if (allowMinus && c == '-')
            {
                if (textBox.SelectionStart == 0)
                {
                    return;
                }
                else
                {
                    e.Handled = true;
                }
                return;
            }
            e.Handled = true;
        }
        #endregion

        #region AUTOSEQ VARIABLES
        public static string[] CG_Inspect_Data = new string[30];
        public static string[] HSG_Pose1_Data = new string[30];
        public static string[] HSG_Pose2_Data = new string[30];
        public static string[] CG_Pose1_Data = new string[30];
        public static string[] CG_Pose2_Data = new string[30];
        public static string[] Robot_SEQ3_Data = new string[30];
        public static string[] Robot_SEQ4_Data = new string[30];
        public static string[] Robot_SEQ5_Data = new string[30];
        public static string[] GRR_Data = new string[8];
        public static string[] CPK_SN = new string[35];
        public static string[] GRR_SN = new string[35];
        public static List<string[]> GRR_Data_List = new List<string[]>();
        public static bool GRR_Data_Updated = false;
        public static bool GRR_Sequence_Completed = false;
        public static bool retry_popup = false;
        public enum Data_Points
        {
            Point_X1,
            Point_Y1,
            Point_Z1,
            Point_W1,
            Point_V1,
            Point_U1,
            Point_X2,
            Point_Y2,
            Point_Z2,
            Point_W2,
            Point_V2,
            Point_U2,
            Point_X3,
            Point_Y3,
            Point_Z3,
            Point_W3,
            Point_V3,
            Point_U3,
        }

        public enum Closed_Loop_Data
        {
            Point_X,
            Point_Y,
            Point_U,
            Point_V,
            Point_W,
        }

        public enum GRR_Data_Point
        {
            CG_LL,
            CG_RL,
            CG_TW,
            CG_BW,
            HSG_LL,
            HSG_RL,
            HSG_TW,
            HSG_BW
        }

        public enum Group_CCD_Trigger
        {
            OK,
            NG,
            CG_Inspect_Toss,
            ICE_Toss,
            HSG_Pose1_Toss,
            HSG_Pose2_Toss,
            CG_Pose1_Toss,
            CG_Pose2_Toss,
            Force_Toss,
            MLB_Toss,
            UOP_Toss,
            Vacuum_Toss,
            PDCA_Toss
        }
        public enum Production_Log
        {
            MLB_SN,
            Display_SN,
            Start_time,
            End_Time,
            CycleTime,
            Vendor_SW_Version,
            WipSN,
            CGS_Pallet_SN,
            MachineSN,
            Machine_Pass_fail,
            Final_X,
            Final_Y,
            Final_Z_north,
            Final_Z_south,
            Final_RX_W,
            Final_RY_V,
            Final_RZ_U,
            DELTA_X,
            DELTA_Y,
            DELTA_Z,
            Vision_Final_X,
            Vision_Final_Y,
            Vision_Final_Z,
            Vision_Final_Z_South,
            Vision_Final_Z_North,
            Pre_Install_C2C_X_Offset,
            Pre_Install_E2E_Y_Offset,
            Pre_Install_RZ_U,
            Pre_Install_RY_V,
            Vision_Pre_Install_X,
            Vision_Pre_Install_Y,
            Vision_Pre_Install_Z,
            Peak_Snap_Force,
            Repress,
            Min_Roll_Force_X,
            Average_Roll_Force_X,
            Max_Roll_Force_X,
            Roll_Distance_X,
            Roll_Time_X,
            Min_Roll_Force_Y,
            Average_Roll_Force_Y,
            Max_Roll_Force_Y,
            Roll_Distance_Y,
            Roll_Time_Y,
            SI_Error_Code,
            Snap_Pass_Fail,
            Vision_Pass_Fail,
            Unit_Color,
            North_ICE_Sharpness,
            South_ICE_Sharpness,
            Top_Brightness_Area,
            MLB_Brightness_Area,
            Bottom_Brightness_Area,
            Cam_1_2_HSG_Angle,
            Cam_4_5_HSG_Angle,
            Cam_3_HSG_Angle,
            Cam_6_HSG_Angle,
            HSG_Angle,
            T1_HSG_X1,
            T1_HSG_Y1,
            T2_HSG_X2,
            T2_HSG_Y2,
            T4_HSG_X3,
            T4_HSG_Y3,
            T5_HSG_X4,
            T5_HSG_Y4,
            CG_LL,
            CG_RL,
            CG_TW,
            CG_BW,
            HSG_LL,
            HSG_RL,
            HSG_TW,
            HSG_BW,
            CGS_MODEL_NO_RETEST,
            CGS_MODEL_DECISION,
            CGS_MODEL_ID,
            CGS_MODEL_VERSION,
            CGS_MODEL_ISSUE_FLAGS,
            CGS_MODEL_ROI_FLAGS,
            CGS_MODEL_RESPONSE_TIME,
            CGS_MODEL_RESPONSE_CODE,
            MODEL_SOB_NO_RETEST,
            MODEL_SOB_DECISION,
            MODEL_SOB_ID,
            MODEL_SOB_VERSION,
            MODEL_SOB_ISSUE_FLAGS,
            MODEL_SOB_ROI_FLAGS,
            MODEL_SOB_RESPONSE_TIME,
            MODEL_SOB_RESPONSE_CODE,
            CGS_AOI_VERSION,
            CGS_AOI_RESPONSE_TIME,
            CGS_AOI_SCORE_REGION_1,
            CGS_AOI_CATEGORY_REGION_1,
            CGS_AOI_CATEGORY_REGION_1_Proud,
            CGS_AOI_ALT_SCORE_REGION_1,
            CGS_AOI_ALT_CATEGORY_REGION_1,
            VibrationX,
            VibrationY,
            VibrationAng,
            MinGrey0,
            MaxGrey0,
            MeanGrey0,
            StdDevGrey0,
            Sharpness0,
            IQX0,
            IQXY0,
            IQAng0,
            MinGrey1,
            MaxGrey1,
            MeanGrey1,
            StdDevGrey1,
            Sharpness1,
            IQX1,
            IQXY1,
            IQAng1,
            MinGrey2,
            MaxGrey2,
            MeanGrey2,
            StdDevGrey2,
            Sharpness2,
            IQX2,
            IQXY2,
            IQAng2,
            MinGrey3,
            MaxGrey3,
            MeanGrey3,
            StdDevGrey3,
            Sharpness3,
            IQX3,
            IQXY3,
            IQAng3,
            MinGrey4,
            MaxGrey4,
            MeanGrey4,
            StdDevGrey4,
            Sharpness4,
            IQX4,
            IQXY4,
            IQAng4,
            MinGrey5,
            MaxGrey5,
            MeanGrey5,
            StdDevGrey5,
            Sharpness5,
            IQX5,
            IQXY5,
            IQAng5,
            OP,
            Mode,
            Test_Series_ID,
            Priority,
            FZ_MAX_FORCE,
            Trig_smartpress,
            openFmag,
            openTmag,
            closeFmag,
            closeTmag,
            RBT_Version,
            Max_X,
            Max_Y,
            Max_Z,
            Max_Tx,
            Max_Ty,
            Max_Tz,
            FCAM_Racetrack_Angle_Delta,
            FCAM_Racetrack_Y_Delta,
            Sphinx_Racetrack_Y_Delta,
            One_761Max_X,
            One_761Max_Y,
            One_761Max_Z,
            One_761Max_Tx,
            One_761Max_Ty,
            One_761Max_Tz,
            Close_Loop_Count1,
            Close_Loop_Count2,
            ICE_POS_X,
            ICE_POS_Y,
            ICE_POS_Z,
            ICE_POS_Rx_Angle,
            ICE_POS_Ry_Angle,
            ICE_POS_Rz_Angle,
            Angle,
            Distance1,
            Distance2,
            Distance3,
            RAC_D1,
            RAC_D2,
            RAC_D3,
            RAC_D4,
            RAC_D5,
            RAC_D6,
            RAC_D7,
            RAC_D8,
            RAC_D9,
            RAC_D10,
            Mode_Selection,
            Result
        }



        public static string[] Loading_Production_Log = new string[(int)Production_Log.Result + 1];
        public static string[] Working_Production_Log = new string[(int)Production_Log.Result + 1];
        public static string[] Rolling_Production_Log = new string[(int)Production_Log.Result + 1];
        public static string[] Loading_PDCA_Log = new string[(int)SFC_PDCA.AE_Parameters.End];
        public static string[] Working_PDCA_Log = new string[(int)SFC_PDCA.AE_Parameters.End];
        public static string[] Rolling_PDCA_Log = new string[(int)SFC_PDCA.AE_Parameters.End];
        public static List<string[]> HomeScreen_Production = new List<string[]>();
        public static string[,] HomeScreen_ProductionData = new string[35,(int)GlobalVariable.Production_Log.Result+1];

        public struct Production_Data
        {
            public string CG_Pallet_SN;
            public string Display_SN;
            public string WIP_SN;
            public string MLB_SN;
            public string Color_Code;
            public string Color_Name;
            public bool UOP_Check;
            public string Result;
            public Production_Data Clone()
            {
                return this;
            }
            public Production_Data Clear()
            {
                Production_Data reset = new Production_Data();
                return reset;
            }
        }

        public static Production_Data Loading_Product_Info = new Production_Data();
        public static Production_Data Working_Product_Info = new Production_Data();
        public static Production_Data Rolling_Product_Info = new Production_Data();
        public static bool Roller_Calibration_Started = false;
        #endregion


        public static string RemoveLastFolders(string path, int count)
        {
            var parts = path.Split(Path.DirectorySeparatorChar);
            if (count >= parts.Length)
                return path; // or return root (e.g., "D:\") depending on desired behavior

            var newParts = parts.Take(parts.Length - count);
            return string.Join(Path.DirectorySeparatorChar.ToString(), newParts);
        }

        public static List<DIDO.RobotInputs> lst_RobotInput = new List<DIDO.RobotInputs>();
        public static List<DIDO.RobotOutputs> lst_RobotOutput = new List<DIDO.RobotOutputs>();

        public static bool Homing_Check()
        {
            if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Press_maintain_lift_cyl_Down] &&
                GlobalVariable.DI[(int)EInput.Work_Conv_CG_Open_Cyl_BW] &&
                GlobalVariable.DI[(int)EInput.Work_Conv_Clamp_Cyl_Down] && GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Lift_Cyl_Down] &&
                GlobalVariable.DI[(int)EInput.Work_Conv_Stp_Cyl_Up] && GlobalVariable.DI[(int)EInput.Load_Conv_Stp_Cyl_Up] &&
                GlobalVariable.DI[(int)EInput.Rolling_Conv_Stp_Cyl_Up])
            {
                if (!GlobalVariable.Roller_Bypass)
                {
                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Press_maintain_rotary_cyl_Home] &&
                        GlobalVariable.DI[(int)EInput.Rolling_Conv_Clamping_cyl_Down])
                    {

                    }
                    else
                    {
                        return false;
                    }
                }
                //return true;
            }
            else
            {
                return false;
            }
            if (!GlobalVariable.Roller_Bypass)
            {
                double ActPos_X = 0;
                double ActPvel = 0;
                string actstatus = "";
                double ActPos_Y = 0;
                double ActPos_Z = 0;
                ObjectList.Rolling_gantry_X.GetCurrentPos(out ActPos_X, out actstatus, out ActPvel);
                ObjectList.Rolling_gantry_Y.GetCurrentPos(out ActPos_Y, out actstatus, out ActPvel);
                ObjectList.Rolling_gantry_Z.GetCurrentPos(out ActPos_Z, out actstatus, out ActPvel);
                if (Math.Abs(GlobalVariable.Receipe_Pressing_X[(int)GlobalVariable.Rolling_Pos.SafePosition] - ActPos_X) <= 0.01 &&
                    Math.Abs(GlobalVariable.Receipe_Pressing_Y[(int)GlobalVariable.Rolling_Pos.SafePosition] - ActPos_Y) <= 0.01 &&
                    Math.Abs(GlobalVariable.Receipe_Pressing_Y[(int)GlobalVariable.Rolling_Pos.SafePosition] - ActPos_Z) <= 0.01)
                {
                    return true;
                    //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Stp_Cyl_Down_Timeout_Error, true, 0);
                }
                else
                {
                    //if (Math.Abs(GlobalVariable.Receipe_Pressing_X[(int)GlobalVariable.Rolling_Pos.SafePosition] - ActPos_X) <= 0.01)
                    //{
                    //    CommonAlarmHandler.HandleError((int)ECode.Unsafe_Move, EAxis.Rolling_gantry_X.ToString());
                    //}
                    //if (Math.Abs(GlobalVariable.Receipe_Pressing_Y[(int)GlobalVariable.Rolling_Pos.SafePosition] - ActPos_Y) <= 0.01)
                    //{
                    //    CommonAlarmHandler.HandleError((int)ECode.Unsafe_Move, EAxis.Rolling_gantry_Y.ToString());
                    //}
                    //if (Math.Abs(GlobalVariable.Receipe_Pressing_Z[(int)GlobalVariable.Rolling_Pos.SafePosition] - ActPos_Z) <= 0.01)
                    //{
                    //    CommonAlarmHandler.HandleError((int)ECode.Unsafe_Move, EAxis.Rolling_gantry_Z.ToString());
                    //}
                }
            }
            else
            {
                return true;
            }
            return false;
        }

    } 
}
