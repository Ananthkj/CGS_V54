using DynamicCylinders;
using DynamicVacuums;
using ExceptionLib;
using HelperClassLib;
using Master;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI;
using UI.UI_Forms;
using VacuumHelperLib;
using static DIO.DIDO;
using static Master.GlobalVariable;
//using Advantech;

namespace CGS.Robot
{
    public class Robo_CG_Installation
    {
        private static CancellationTokenSource _cts;
        public static int iRobotStep = 10;
        public static int CPK_Iteration = 0;
        public static string StationName = "";
        public static string ModuleName = "AutoSequence";
        public static string CG_Barcode_Data = string.Empty;
        public static bool CG_Sequence_Start = false;
        public static bool CG_Sequence_Toss = false;
        public static bool CG_Install_Result = false;
        public static string[] Robot_Result = new string[30];
        public static bool Robot_Ready_To_Install = false;
        public static int CG_Close_Loop_Count1 = 1;
        public static int CG_Close_Loop_Count2 = 1;
        public static string CG_Pose1_Color = "CG_Black";
        public static string Tossing_Reason = "";
        private static Master.CommonClass.CCD_Master CCD;
        private static Master.Robot_Master Robot;
        public static void Start_Robot_CG_Install_Seq()
        {
            if (GlobalVariable.Project == "V54")
            {
                CCD = new CGS.Machine.V54.CCD_V54();
                Robot = new CGS.Machine.V54.Robot_V54();
            }
            else if (GlobalVariable.Project == "V57")
            {
                CCD = new CGS.Machine.V57.CCD_V57();
                Robot = new CGS.Machine.V57.Robot_V57();
            }
            CG_Sequence_Start = false;
            CG_Sequence_Toss = false;
            _cts = new CancellationTokenSource();
            iRobotStep = 100;
            Task.Run(() => CGInstallSequence(_cts.Token));
        }

        public static void Stop_Robot_CG_Install_Seq()
        {
            _cts?.Cancel();
            if (_cts != null)
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = null;
            }
        }

        public static Stopwatch SW_CGTimeout = new Stopwatch();
        public static string Robot_Data = string.Empty;
        public static string MLB_SN = string.Empty;
        private static int retrigger_count;
        private static int Max_No_of_ClosedLoop = 4;
        public static int GRR_Current_Count = 0;
        public static async Task CGInstallSequence(CancellationToken ct)
        {
            try
            {
                StationName = "RobotSequence";
                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(50);
                    //if (!GlobalVariable.b_gPause)
                    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                        switch (iRobotStep)
                        {
                            #region wait for robot sequence start command
                            case 100:
                                if (CG_Sequence_Start)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 100: CG Install sequence started", "");
                                    #endregion
                                    if (Robot_Bypass)
                                    {
                                        CG_Sequence_Start = false;
                                        iRobotStep = 100;
                                    }
                                    else
                                    {
                                        if (GlobalVariable.SFC_PDCA_Bypass)
                                        {
                                            MLB_SN = "";
                                            MLB_SN = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss");
                                            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Unit_Color] = GlobalVariable.Color_Code;
                                            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Unit_Color] = GlobalVariable.Color_Code;
                                        }
                                        else
                                        {
                                            MLB_SN = "";
                                            MLB_SN = "1234";
                                        }
                                        CG_Close_Loop_Count1 = 1;
                                        CG_Close_Loop_Count2 = 1;
                                        retrigger_count = 0;
                                        iRobotStep = 200;
                                    }
                                }
                                break;
                            #endregion

                            #region CG Inspect Trigger Takes Place to get the Robot Pick point for CG
                            case 200:
                                if (CCD.CG_Inspect_Trigger())//(GlobalVariable.CCD_Bypass || ObjectList.CCD1.Send("CGInspect,Straight"))
                                {
                                    GRR_Current_Count = 0;
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 200: CG Inspect Trigger Takes Place to get the Robot Pick point for CG", "");
                                    #endregion
                                    SW_CGTimeout.Restart();
                                    iRobotStep = 300;
                                }
                                else
                                {
                                    //Need to add CCD Error
                                }
                                break;
                            #endregion

                            #region CG Inspect Receive data
                            case 300:// Robot co-ordinates from cognex to be recieved
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (ObjectList.CCD1.Receive().Contains("CGInspect,1"))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 300: CG Inspect Received data", "");
                                        #endregion
                                        ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                        CCD.CG_Inspect_Receive(ObjectList.CCD1.Receive());
                                        iRobotStep = 400;
                                        break;
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 300: CG Inspect Received data timeout", "");
                                        #endregion
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry CG Inspect trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                iRobotStep = 200;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Inspect_Toss);
                                                Tossing_Reason = "CG_Inspect_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Inspect_Toss);
                                                Tossing_Reason = "CG_Inspect_Failure";
                                                retrigger_count = 0;
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                iRobotStep = 200;
                                                retrigger_count++;
                                                break;
                                            }
                                        }
                                        //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.CCD_Timeout_Error, true, 0);
                                    }
                                    else if (ObjectList.CCD1.Receive().Contains("CGInspect,-1") || ObjectList.CCD1.Receive().Contains("CGInspect,0") || ObjectList.CCD1.Receive().Contains("Error"))
                                    {
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry CG Inspect trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                iRobotStep = 200;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Inspect_Toss);
                                                Tossing_Reason = "CG_Inspect_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Inspect_Toss);
                                                Tossing_Reason = "CG_Inspect_Failure";
                                                retrigger_count = 0;
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                iRobotStep = 200;
                                                retrigger_count++;
                                                break;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iRobotStep = 400;
                                    break;
                                }
                                break;
                            #endregion

                            #region Robot Move from Home to CG INSPECT Pick Position
                            case 400://Replace the co-ordinates with the cognex data
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.SEQ1, MLB_SN))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 400: SEQ1 Robot Move from Home to CG INSPECT Pick Position", "");// to 90 Deg Flipping Point
                                    #endregion
                                    await Task.Delay(50);
                                    SW_CGTimeout.Restart();
                                    iRobotStep = 500;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                }
                                //if (ObjectList.Robot.Send("SEQ_1,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + MLB_SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;
                            #endregion

                            #region check robot seq1 completion
                            case 500:
                                string a = ObjectList.Robot.Receive();
                                if (ObjectList.Robot.Receive().Contains("SQ1,0,1,OK"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 500: Robot seq1 completed", "");
                                    #endregion
                                    if (Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side1].Vacuum_On_without_Sense() &&
                                        Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side2].Vacuum_On_without_Sense())
                                    {
                                        SW_CGTimeout.Restart();
                                        iRobotStep = 600;
                                    }
                                }
                                else if (ObjectList.Robot.Receive().Contains("SQ1,0,1,NG"))
                                {
                                    if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1] && !GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 X3-01 Robot");
                                    }
                                    else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 Robot");
                                    }
                                    else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-01 Robot");
                                    }
                                    SW_CGTimeout.Restart();
                                    Tossing_Reason = "Robot_Seq1_Vacuum_Failure";
                                    CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.Vacuum_Toss);
                                    CG_Sequence_Toss = true;
                                    iRobotStep = 3050;
                                }
                                else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.Robot_Timeout)
                                {
                                    #region Error Log
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 500: Robot Seq1 Response timeout error", "");
                                    #endregion
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 500: Robot seq1 timeout", "");
                                    #endregion
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Receive_TimeOut_Error, true, 0);
                                }
                                break;
                            #endregion

                            #region Wait until robot vaccuum 1 & 2 detection and extend CG Open cylinder
                            case 600:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1] && GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])//Need to replace with Robot Running bit
                                    {
                                        if (GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Working_Conveyor_CG_Open_Cylinder_Forward) &&
                                            GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Working_Conveyor_CG_Open_Cylinder_Backward) &&
                                            GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Working_Conveyor_CG_Bottom_Cylinder_Backward) &&
                                            GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Working_Conveyor_CG_Bottom_Cylinder_Forward))
                                        {
                                            #region Logger
                                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: Working conveyor CG Open cylinder extend", "");
                                            #endregion
                                            iRobotStep = 610;
                                        }
                                        SW_CGTimeout.Restart();
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > 5000)
                                    {// If vaccum not achieved then timeout has to be implemented
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 600: Robot Vacuum Feedback failure", "");
                                        #endregion
                                        if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1] && !GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                        {
                                            CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 X3-01 Robot");
                                        }
                                        else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1])
                                        {
                                            CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 Robot");
                                        }
                                        else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                        {
                                            CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-01 Robot");
                                        }
                                        iRobotStep = 500;
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: Working conveyor CG Open cylinder extend", "");
                                    #endregion
                                    if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Open_Cylinder].Cylinder_Extend() &&
                                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Bottom_Cylinder].Cylinder_Retract())
                                    {
                                        //if cylinder not actuated properly robo should not move o the CG postioning
                                        iRobotStep = 630;
                                    }
                                }
                                break;
                            #endregion

                            #region CG Open and Bottom cylinder extend and retract
                            case 610:
                                if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Open_Cylinder].Cylinder_Extend() &&
                                    Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Bottom_Cylinder].Cylinder_Retract())
                                {
                                    iRobotStep = 630;
                                }
                                break;
                            #endregion

                            #region Robot Move to 90 Deg Flipping Point
                            case 630://Replace the co-ordinates with the cognex data
                                ObjectList.Robot.ClearRcvdDta();
                                if ((GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1] && GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2]) || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
                                {
                                    if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.SEQ2, MLB_SN))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 630: Robot Move to 90 Deg Flipping Point", "");
                                        #endregion
                                        await Task.Delay(50);
                                        SW_CGTimeout.Restart();
                                        iRobotStep = 650;
                                    }
                                    else
                                    {
                                        GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                    }
                                }
                                else
                                {
                                    if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1] && !GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 X3-01 Robot");
                                    }
                                    else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 Robot");
                                    }
                                    else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-01 Robot");
                                    }
                                    CG_Sequence_Toss = true;
                                    CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.Vacuum_Toss);
                                    iRobotStep = 3050;
                                }
                                //if (ObjectList.Robot.Send("SEQ_2,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;
                            #endregion

                            #region check robot seq2 completion
                            case 650:
                                a = ObjectList.Robot.Receive();
                                if (ObjectList.Robot.Receive().Contains("SQ2,0,1,OK"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 650: Robot seq2 completed", "");
                                    #endregion
                                    retrigger_count = 0;
                                    iRobotStep = 700;
                                }
                                else if (ObjectList.Robot.Receive().Contains("SQ2,0,1,NG"))
                                {
                                    SW_CGTimeout.Restart();
                                    CG_Sequence_Toss = true;
                                    iRobotStep = 3050;
                                }
                                else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.Robot_Timeout)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 650: Robot Seq2 Response timeout error", "");
                                    #endregion
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Receive_TimeOut_Error, true, 0);
                                }
                                break;
                            #endregion

                            #region Send working scanner trigger command for Scanning CG barcode
                            case 700:
                                ObjectList.CGScanner.ClearRcvdDta();
                                if (!GlobalVariable.Scanner_Bypass)
                                {
                                    if (ObjectList.CGScanner.Send("+"))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 700: Send working scanner trigger command for Scanning CG barcode", "");
                                        #endregion
                                        SW_CGTimeout.Restart();
                                        ObjectList.CG_Scanner_Log.Log("Send : +");
                                        iRobotStep = 800;
                                    }
                                    else
                                    {
                                        await Task.Delay(300);
                                        iRobotStep = 700;
                                    }
                                }
                                else
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 700: Scanner Bypassed", "");
                                    #endregion
                                    iRobotStep = 900;
                                }
                                break;
                            #endregion

                            #region Receive scanned data of CG Barcode
                            case 800:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (ObjectList.CGScanner.Receive().Length > 0)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 800: Received scanned data of CG Barcode", "");
                                        #endregion
                                        ObjectList.CG_Scanner_Log.Log("Receive : " + ObjectList.CGScanner.Receive().Trim());
                                        CG_Barcode_Data = ObjectList.CGScanner.Receive();
                                        retrigger_count = 0;
                                        GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Display_SN] = ObjectList.CGScanner.Receive().Trim();
                                        GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Display_SN] = ObjectList.CGScanner.Receive().Trim();
                                        if(GlobalVariable.SFC_PDCA_Bypass)
                                            iRobotStep = 900;
                                        else
                                            iRobotStep = 810;

                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.Scanner_Timeout)
                                    {
                                        if (retrigger_count > 1)
                                        {
                                            retrigger_count = 0;
                                            //after no of triggers unable to get barcode data need to toss
                                            //Need to call robot tossing
                                            #region Logger
                                            await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 800: Scanner Timeout error", "");
                                            #endregion
                                            if (GlobalVariable.retry_popup)
                                            {
                                                DialogResult result = MessageBox.Show("Do you want to retry CG Barcode trigger?", "Retry", MessageBoxButtons.YesNo);
                                                if (result == DialogResult.Yes)
                                                {
                                                    iRobotStep = 700;
                                                }
                                                else
                                                {
                                                    Tossing_Reason = "MLB_Barcode_Failure";
                                                    CG_Sequence_Toss = true;
                                                    iRobotStep = 3050;
                                                }
                                            }
                                            else
                                            {
                                                retrigger_count = 0;
                                                Tossing_Reason = "MLB_Barcode_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            retrigger_count++;
                                            iRobotStep = 700;
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iRobotStep = 900;
                                    break;
                                }
                                break;
                            #endregion

                            #region SFC

                          

                            #region SFC query send for MLB SN
                            //If SFC data is not recieved then it has to be tossed
                            case 810:
                                if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production && !GlobalVariable.SFC_PDCA_Bypass)
                                {
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 810: SFC query send for MLB SN", "");
                                    if (ObjectList.SFC.Send("sfc_post@sn=" + CG_Barcode_Data + "&c=QUERY_RECORD&p=fgsn"))
                                    {
                                        ObjectList.Loading_SFC_Log.Log("Send : " + "sfc_post@sn=" + CG_Barcode_Data + "&c=QUERY_RECORD&p=fgsn");
                                        iRobotStep = 820;
                                        SW_CGTimeout.Restart();
                                    }
                                }
                                else
                                {
                                    if (GlobalVariable.SFC_PDCA_Bypass)
                                    {
                                        GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Unit_Color] = GlobalVariable.Color_Code;
                                        GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Unit_Color] = GlobalVariable.Color_Code;
                                        if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.CPK)
                                        {
                                            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.WipSN] = GlobalVariable.CPK_SN[CPK_Iteration];
                                            CPK_Iteration++;
                                            if (CPK_Iteration >= 34)
                                            {
                                                CPK_Iteration = 0;
                                            }
                                        }
                                        CPK_Iteration++;
                                    }
                                    iRobotStep = 900;
                                }
                                break;
                            #endregion

                            #region SFC query receive for MLB SN
                            case 820:
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 820: SFC query receive for MLB SN", "");
                                if (ObjectList.SFC.Receive().Contains("ok@{0 SFC_OKfgsn="))
                                {
                                    ObjectList.Loading_SFC_Log.Log("Receive : " + ObjectList.SFC.Receive().Trim());
                                    int start = ObjectList.SFC.Receive().IndexOf("=") + 1;
                                    int end = ObjectList.SFC.Receive().IndexOf("}", start);
                                    GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.MLB_SN] = ObjectList.SFC.Receive().Substring(start, end - start);
                                    GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.MLB_SN] = ObjectList.SFC.Receive().Substring(start, end - start);
                                    GlobalVariable.Working_Product_Info.MLB_SN = GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.MLB_SN];
                                    iRobotStep = 830;
                                }
                                else if (SW_CGTimeout.ElapsedMilliseconds > 5000)
                                {
                                    GlobalVariable.AlarmTrigger(ECode.SFC_Timeout_Error, true, 0);
                                }
                                break;
                            #endregion

                            #region SFC query send for WIP SN
                            //If SFC data is not recieved then it has to be tossed
                            case 830:
                                if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production && !GlobalVariable.SFC_PDCA_Bypass)
                                {
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 830: SFC query send for WIP SN", "");
                                    if (ObjectList.SFC.Send("sfc_post@c=QUERY_RECORD&sn=" + GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.MLB_SN] + "&p=fgsn"))
                                    {
                                        ObjectList.Loading_SFC_Log.Log("Send : " + "sfc_post@c=QUERY_RECORD&sn=" + GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.MLB_SN] + "&p=fgsn");
                                        iRobotStep = 840;
                                        SW_CGTimeout.Restart();
                                    }
                                }
                                else
                                {
                                    iRobotStep = 900;
                                }
                                break;
                            #endregion

                            #region SFC query receive for WIP SN
                            case 840:
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 840: Pallet SN SFC Receive Data", "");
                                if (ObjectList.SFC.Receive().Contains("ok@{0 SFC_OKfgsn="))
                                {
                                    ObjectList.Loading_SFC_Log.Log("Receive : " + ObjectList.SFC.Receive().Trim());
                                    int start = ObjectList.SFC.Receive().IndexOf("=") + 1;
                                    int end = ObjectList.SFC.Receive().IndexOf("}", start);
                                    GlobalVariable.Working_Product_Info.WIP_SN = ObjectList.SFC.Receive().Substring(start, end - start);
                                    iRobotStep = 850;
                                }
                                else if (SW_CGTimeout.ElapsedMilliseconds > 5000)
                                {
                                    GlobalVariable.AlarmTrigger(ECode.SFC_Timeout_Error, true, 0);
                                }
                                break;
                            #endregion

                            #region SFC query send for Color code
                            //If SFC data is not recieved then it has to be tossed
                            case 850:
                                if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production && !GlobalVariable.SFC_PDCA_Bypass)
                                {
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 850: SFC query send for Color code", "");
                                    if (ObjectList.SFC.Send("sfc_post@c=QUERY_RECORD&sn=" + GlobalVariable.Working_Product_Info.WIP_SN + "&p=clrc"))
                                    {
                                        ObjectList.Loading_SFC_Log.Log("Send : " + "sfc_post@c=QUERY_RECORD&sn=" + GlobalVariable.Working_Product_Info.WIP_SN + "&p=clrc");
                                        iRobotStep = 860;
                                        SW_CGTimeout.Restart();
                                    }
                                }
                                else
                                {
                                    iRobotStep = 900;
                                }
                                break;
                            #endregion

                            #region SFC query receive for Color code
                            case 860:
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 860: SFC query receive for Color code", "");
                                if (ObjectList.SFC.Receive().Contains("ok@{0 SFC_OKfgsn="))
                                {
                                    ObjectList.Loading_SFC_Log.Log("Receive : " + ObjectList.SFC.Receive().Trim());
                                    int start = ObjectList.SFC.Receive().IndexOf("=") + 1;
                                    int end = ObjectList.SFC.Receive().IndexOf("}", start);
                                    GlobalVariable.Working_Product_Info.Color_Code = ObjectList.SFC.Receive().Substring(start, end - start);
                                    int Color_Index = Array.IndexOf(Settings.Vision_settings.Select(row => row[1]).ToArray(), GlobalVariable.Working_Product_Info.Color_Code);
                                    GlobalVariable.Working_Product_Info.Color_Name = Settings.Vision_settings[Color_Index][2];
                                    GlobalVariable.Color_Code = Settings.Vision_settings[Color_Index][2];
                                    iRobotStep = 870;
                                }
                                else if (SW_CGTimeout.ElapsedMilliseconds > 5000)
                                {
                                    GlobalVariable.AlarmTrigger(ECode.SFC_Timeout_Error, true, 0);
                                }
                                break;
                            #endregion

                            #region SFC query send for UOP Check
                            //If SFC data is not recieved then it has to be tossed
                            case 870:
                                if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production && !GlobalVariable.SFC_PDCA_Bypass)
                                {
                                    if (!GlobalVariable.UOP_Bypass)
                                    {
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 850: SFC query send for Color code", "");
                                        if (ObjectList.SFC.Send(GlobalVariable.Working_Product_Info.WIP_SN + "@sfc_unit_check"))
                                        {
                                            ObjectList.Loading_SFC_Log.Log("Send : " + GlobalVariable.Working_Product_Info.WIP_SN + "@sfc_unit_check");
                                            iRobotStep = 880;
                                            SW_CGTimeout.Restart();
                                        }
                                    }
                                    else
                                    {
                                        iRobotStep = 900;
                                    }
                                }
                                else
                                {
                                    iRobotStep = 900;
                                }
                                break;
                            #endregion

                            #region SFC query receive for UOP Check
                            case 880:
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 860: SFC query receive for Color code", "");
                                if (ObjectList.SFC.Receive().Contains("unit_process_check="))
                                {
                                    ObjectList.Loading_SFC_Log.Log("Receive : " + ObjectList.SFC.Receive().Trim());
                                    int start = ObjectList.SFC.Receive().IndexOf("=") + 1;
                                    GlobalVariable.Working_Product_Info.UOP_Check = ObjectList.SFC.Receive().Substring(start).Trim() == "OK" ? true : false;
                                    if (!GlobalVariable.Working_Product_Info.UOP_Check)
                                    {
                                        CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.UOP_Toss);
                                        CG_Sequence_Toss = true;
                                        iRobotStep = 3050;
                                        break;
                                    }
                                    iRobotStep = 900;
                                }
                                else if (SW_CGTimeout.ElapsedMilliseconds > 5000)
                                {
                                    GlobalVariable.AlarmTrigger(ECode.SFC_Timeout_Error, true, 0);
                                }
                                break;
                            #endregion

                            #endregion

                            // If required AOIICE Camera Command to be added
                            #region CCD triggered for ICECamera
                            case 900:// Replace with the current running part for the color and SN in upcoming updation
                                if (CCD.ICE_Camera_Trigger(MLB_SN, GlobalVariable.Color_Code))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 900: CCD triggered for ICECamera", "");
                                    #endregion
                                    SW_CGTimeout.Restart();
                                    iRobotStep = 1000;
                                }
                                break;
                            #endregion

                            #region Response for ICECamera
                            case 1000:// based on Cognex feedback
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (ObjectList.CCD1.Receive().Contains("ICECamera,1") || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Dummy)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000: Recieved data for ICECamera", "");
                                        #endregion
                                        ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                        if (g_bMachineMode != GlobalVariable.OperationMode.Dummy)
                                        {
                                            CCD.ICE_Receive(ObjectList.CCD1.Receive().Trim());
                                        }
                                        iRobotStep = 1100;
                                        retrigger_count = 0;
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000: CCD Timeout error", "");
                                        #endregion
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry ICE Camera trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                iRobotStep = 900;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.ICE_Toss);
                                                Tossing_Reason = "ICE_Image_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.ICE_Toss);
                                                retrigger_count = 0;
                                                Tossing_Reason = "ICE_Image_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                retrigger_count++;
                                                iRobotStep = 900;
                                                break;
                                            }
                                        }
                                    }
                                    else if (ObjectList.CCD1.Receive().Contains("ICECamera,-") || ObjectList.CCD1.Receive().Contains("ICECamera,0"))
                                    {
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry CG Inspect trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                iRobotStep = 900;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.ICE_Toss);
                                                Tossing_Reason = "ICE_Image_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.ICE_Toss);
                                                Tossing_Reason = "ICE_Image_Failure";
                                                retrigger_count = 0;
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                iRobotStep = 900;
                                                retrigger_count++;
                                                break;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000: Recieved data for ICECamera", "");
                                    #endregion
                                    iRobotStep = 1100;
                                    break;
                                }
                                break;
                            #endregion

                            #region CCD trigger for HSGPose1
                            case 1100:
                                if (CCD.HSG_Pose1_Trigger(MLB_SN, GlobalVariable.Color_Code))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1100: CCD trigger for HSGPose1", "");
                                    #endregion
                                    SW_CGTimeout.Restart();
                                    iRobotStep = 1200;
                                }
                                else
                                {
                                    //CCD Error Trigger Need to add
                                }
                                break;
                            #endregion

                            #region Response for HSGPose1
                            //If HSG pose is not valid then it has to be tossed
                            case 1200:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (ObjectList.CCD1.Receive().Contains("HSGPose,1"))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1200: Recieved data for HSGPose1", "");
                                        #endregion
                                        ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                        CCD.HSG_Pose1_Receive(ObjectList.CCD1.Receive());
                                        retrigger_count = 0;
                                        iRobotStep = 1300;
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1100: CCD Timeout error", "");
                                        #endregion
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry HSG Pose1 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                iRobotStep = 1100;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.HSG_Pose1_Toss);
                                                Tossing_Reason = "HSG_Pose1_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.HSG_Pose1_Toss);
                                                Tossing_Reason = "HSG_Pose1_Failure";
                                                retrigger_count = 0;
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                iRobotStep = 1100;
                                                retrigger_count++;
                                                break;
                                            }
                                        }
                                    }
                                    else if (ObjectList.CCD1.Receive().Contains("HSGPose,-1") || ObjectList.CCD1.Receive().Contains("HSGPose,0"))
                                    {
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry HSG Pose1 trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                iRobotStep = 1100;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.HSG_Pose1_Toss);
                                                Tossing_Reason = "HSG_Pose1_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.HSG_Pose1_Toss);
                                                Tossing_Reason = "HSG_Pose1_Failure";
                                                retrigger_count = 0;
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                iRobotStep = 1100;
                                                retrigger_count++;
                                                break;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iRobotStep = 1300;
                                    break;
                                }
                                break;
                            #endregion

                            #region Robot Moves back to Picking point by rotating back to 90 Deg with Offset in Y axis for HSG Pose 1 Trigger 
                            case 1300:
                                if ((GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1] && GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2]) || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
                                {
                                    if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.SEQ3, MLB_SN))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1300: Robot Moves back to Picking point by rotating back to 90 Deg with Offset in Y axis for HSG Pose 1 Trigger", "");
                                        #endregion
                                        await Task.Delay(50);
                                        SW_CGTimeout.Restart();
                                        iRobotStep = 1500;
                                    }
                                    else
                                    {
                                        GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                    }
                                }
                                else
                                {
                                    if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1] && !GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 X3-01 Robot");
                                    }
                                    else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 Robot");
                                    }
                                    else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-01 Robot");
                                    }
                                    CG_Sequence_Toss = true;
                                    CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.Vacuum_Toss);
                                    iRobotStep = 3050;
                                }
                                //if (ObjectList.Robot.Send("SEQ_3,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + MLB_SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;
                            #endregion

                            #region Wait until robot is in motion - Not used
                            case 1400:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1400: Check robot is in motion", "");
                                #endregion
                                if (GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1])//Need to replace with Robot Running bit
                                {
                                    iRobotStep = 1500;
                                    SW_CGTimeout.Restart();
                                }
                                break;
                            #endregion  

                            #region Check robot seq3 completion
                            case 1500:
                                if (ObjectList.Robot.Receive().Contains("SQ3,0,1,OK"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1500: Robot seq3 completed", "");
                                    #endregion
                                    if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                        Robot.Robot_SEQ3_Receive(ObjectList.Robot.Receive());
                                    retrigger_count = 0;
                                    iRobotStep = 1600;
                                }
                                else if (ObjectList.Robot.Receive().Contains("SQ3,0,1,NG"))
                                {
                                    SW_CGTimeout.Restart();
                                    CG_Sequence_Toss = true;
                                    Tossing_Reason = "Robot_Seq3_Failure";
                                    iRobotStep = 3050;
                                }
                                else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.Robot_Timeout)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1500: Robot Seq3 Response timeout error", "");
                                    #endregion
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Receive_TimeOut_Error, true, 0);
                                }
                                break;
                            #endregion

                            #region CCD trigger for HSGPose2
                            case 1600:
                                if (CCD.HSG_Pose2_Trigger(MLB_SN, GlobalVariable.Color_Code))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1600: CCD trigger for HSGPose2", "");
                                    #endregion
                                    SW_CGTimeout.Restart();
                                    iRobotStep = 1700;
                                }
                                break;
                            #endregion

                            #region Response for HSGpose2
                            case 1700://need to toss if response is not ok
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (ObjectList.CCD1.Receive().Contains("HSGPose,1"))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1700: Received data for HSGpose2", "");
                                        #endregion
                                        ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                        CCD.HSG_Pose2_Receive(ObjectList.CCD1.Receive());
                                        CG_Pose1_Color = "CG_Black";
                                        iRobotStep = 1800;
                                        retrigger_count = 0;
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1700: HSGpose2 CCD Timeout error", "");
                                        #endregion
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry HSG Pose2 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                iRobotStep = 1600;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.HSG_Pose2_Toss);
                                                Tossing_Reason = "HSG_Pose2_Image_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.HSG_Pose2_Toss);
                                                Tossing_Reason = "HSG_Pose2_Image_Failure";
                                                retrigger_count = 0;
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                retrigger_count++;
                                                iRobotStep = 1600;
                                                break;
                                            }
                                        }
                                    }
                                    else if (ObjectList.CCD1.Receive().Contains("HSGPose,-1") || ObjectList.CCD1.Receive().Contains("HSGPose,0"))
                                    {
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry HSG Pose2 trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                iRobotStep = 1600;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.HSG_Pose2_Toss);
                                                Tossing_Reason = "HSG_Pose2_Image_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.HSG_Pose2_Toss);
                                                Tossing_Reason = "HSG_Pose2_Image_Failure";
                                                retrigger_count = 0;
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                iRobotStep = 1600;
                                                retrigger_count++;
                                                break;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iRobotStep = 1800;
                                    break;
                                }
                                break;
                            #endregion

                            #region CCD trigger for CG Pose 1 Alignment
                            case 1800:
                                if (CCD.CG_Pose1_Trigger(MLB_SN, CG_Pose1_Color, ""))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1800: CCD trigger for CG Pose 1 Alignment", "");
                                    #endregion
                                    SW_CGTimeout.Restart();
                                    iRobotStep = 1900;
                                }
                                break;
                            #endregion

                            #region Response for CGPose1 Alignment
                            case 1900:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (ObjectList.CCD1.Receive().Contains("CGPose,1"))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1900: Response for CG Pose 1 Alignment", "");
                                        #endregion
                                        ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                        CCD.CG_Pose1_Receive(ObjectList.CCD1.Receive());
                                        retrigger_count = 0;
                                        iRobotStep = 2000;
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1900: CG Pose 1 CCD Timeout error", "");
                                        #endregion
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry CG Pose1 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                CG_Pose1_Color = "CG_Black2";
                                                CG_Close_Loop_Count1++;
                                                iRobotStep = 1800;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Pose1_Toss);
                                                Tossing_Reason = "CG_Pose1_Image_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Pose1_Toss);
                                                Tossing_Reason = "CG_Pose1_Image_Failure";
                                                retrigger_count = 0;
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                CG_Close_Loop_Count1++;
                                                CG_Pose1_Color = "CG_Black2";
                                                retrigger_count++;
                                                iRobotStep = 1800;
                                                break;
                                            }
                                        }
                                    }
                                    else if (ObjectList.CCD1.Receive().Contains("CGPose,-1") || ObjectList.CCD1.Receive().Contains("CGPose,0"))
                                    {
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry CGPose1 trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                CG_Pose1_Color = "CG_Black2";
                                                CG_Close_Loop_Count1++;
                                                iRobotStep = 1800;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Pose1_Toss);
                                                Tossing_Reason = "CG_Pose1_Image_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Pose1_Toss);
                                                Tossing_Reason = "CG_Pose1_Image_Failure";
                                                retrigger_count = 0;
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                CG_Pose1_Color = "CG_Black2";
                                                CG_Close_Loop_Count1++;
                                                iRobotStep = 1800;
                                                retrigger_count++;
                                                break;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iRobotStep = 2000;
                                    break;
                                }
                                break;
                            #endregion

                            #region Robot Moves to CGPose1 Alightment Coordinates
                            case 2000:
                                ObjectList.Robot.ClearRcvdDta();
                                if ((GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1] && GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2]) || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
                                {
                                    if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.SEQ4, MLB_SN))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2000: Robot Moves to CGPose1 Alightment Coordinates", "");
                                        #endregion
                                        await Task.Delay(50);
                                        SW_CGTimeout.Restart();
                                        iRobotStep = 2200;
                                    }
                                    else
                                    {
                                        GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                    }

                                }
                                else
                                {
                                    if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1] && !GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 X3-01 Robot");
                                    }
                                    else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 Robot");
                                    }
                                    else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-01 Robot");
                                    }
                                    CG_Sequence_Toss = true;
                                    CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.Vacuum_Toss);
                                    iRobotStep = 3050;
                                }
                                //if (ObjectList.Robot.Send("SEQ_4,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;
                            #endregion

                            #region Wait until robot is in motion - Not Used
                            case 2100:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2100: Check robot is in motion", "");
                                #endregion
                                if (GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1])//Need to replace with Robot Running bit
                                {
                                    iRobotStep = 2200;
                                    SW_CGTimeout.Restart();
                                }
                                break;
                            #endregion

                            #region Check robot moved to CGPose1 Coordinates
                            case 2200:
                                if (ObjectList.Robot.Receive().Contains("SQ4,0,1,OK"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2200: SEQ4 Robot moved to CGPose1 Coordinates", "");
                                    #endregion
                                    if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                        Robot.Robot_SEQ4_Receive(ObjectList.Robot.Receive());
                                    retrigger_count = 0;
                                    iRobotStep = 2300;
                                }
                                else if (ObjectList.Robot.Receive().Contains("SQ4,0,1,NG"))
                                {
                                    SW_CGTimeout.Restart();
                                    Tossing_Reason = "Robot_Seq4_Failure";
                                    CG_Sequence_Toss = true;
                                    iRobotStep = 3050;
                                }
                                else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.Robot_Timeout)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2200: Robot Seq3 Response timeout error", "");
                                    #endregion
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Receive_TimeOut_Error, true, 0);
                                }
                                break;
                            #endregion

                            #region CCD trigger for CGPose2 Alignment
                            case 2300:
                                if (GlobalVariable.Project == "V54")
                                {
                                    Robot_Data = ",2,0,0,6.026,0,0,0,0,0,6.026,-1,0,0,0,0,0,0,0,0";
                                }
                                else if (GlobalVariable.Project == "V57")
                                {
                                    Robot_Data = ",3,0,0,3.357,0,0,0,0,0,3.357,-1,0,0,0,0,0,0,0,0";
                                }
                                if (CCD.CG_Pose2_Trigger(MLB_SN, GlobalVariable.Color_Code, GlobalVariable.Robot_SEQ5_Data, Robot_Data))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2300: CCD trigger for CGPose2 Alignment", "");
                                    #endregion
                                    iRobotStep = 2400;
                                    SW_CGTimeout.Restart();
                                }
                                else
                                {

                                }
                                break;
                            #endregion

                            #region Check for response of CG pose 2 alignment and check whether to install or not
                            case 2400:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (ObjectList.CCD1.Receive().Contains("CGPose,1"))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2400: Received data for CG pose 2 alignment", "");
                                        #endregion
                                        ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                        CCD.CG_Pose2_Receive(ObjectList.CCD1.Receive());
                                        if (CG_Close_Loop_Count2 < Max_No_of_ClosedLoop)
                                        {
                                            if (Robot.Closed_Loop_Check(GlobalVariable.Robot_SEQ5_Data, GlobalVariable.CG_Pose2_Data))
                                            {
                                                Robot_Ready_To_Install = true;
                                                Robot_Master.Robot_Ready_To_Install = "_1_0_0_0_0_0_0";
                                            }
                                            else
                                            {
                                                Robot_Ready_To_Install = false;
                                                Robot_Master.Robot_Ready_To_Install = "_0_0_0_0_0_0_0";
                                            }
                                        }
                                        else
                                        {
                                            CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Pose2_Toss);
                                            Tossing_Reason = "Robot_Seq4_Failure";
                                            CG_Sequence_Toss = true;
                                            iRobotStep = 3050;
                                        }
                                        iRobotStep = 2500;
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2400: CG pose 2 CCD Timeout error", "");
                                        #endregion
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry CG Pose2 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                iRobotStep = 2300;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Pose2_Toss);
                                                Tossing_Reason = "CG_Pose2_Image_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Pose2_Toss);
                                                Tossing_Reason = "CG_Pose1_Image_Failure";
                                                retrigger_count = 0;
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                retrigger_count++;
                                                iRobotStep = 2300;
                                                break;
                                            }
                                        }
                                    }
                                    else if (ObjectList.CCD1.Receive().Contains("CGPose,-1") || ObjectList.CCD1.Receive().Contains("CGPose,0"))
                                    {
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry CGPose2 trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                iRobotStep = 2300;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Pose2_Toss);
                                                Tossing_Reason = "CG_Pose2_Image_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Pose2_Toss);
                                                Tossing_Reason = "CG_Pose2_Image_Failure";
                                                retrigger_count = 0;
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                iRobotStep = 2300;
                                                retrigger_count++;
                                                break;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iRobotStep = 2500;
                                    break;
                                }
                                break;
                                #endregion

                            #region GRR Sequence Validation-Not in Use
                                if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.GRR)
                                {
                                    if (GRR_Current_Count >= 8)
                                    {

                                    }
                                    else
                                    {
                                        iRobotStep = 630;
                                        GRR_Current_Count++;
                                    }
                                }
                                else
                                {
                                    iRobotStep = 2500;
                                }
                            #endregion

                            #region Robot Moves to CG Pose 2 Alightment Coordinates - (Might Repeat for Close Loop)
                            case 2500:
                                if ((GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1] && GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2]) || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
                                {
                                    if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.SEQ5, MLB_SN))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2500: Robot Moves to CG Pose 2 Alightment Coordinates", "");
                                        #endregion
                                        await Task.Delay(50);
                                        SW_CGTimeout.Restart();
                                        iRobotStep = 2700;
                                    }
                                    else
                                    {
                                        GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                    }
                                }
                                else
                                {
                                    if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1] && !GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 X3-01 Robot");
                                    }
                                    else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 Robot");
                                    }
                                    else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-01 Robot");
                                    }
                                    CG_Sequence_Toss = true;
                                    CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.Vacuum_Toss);
                                    iRobotStep = 3050;
                                }
                                //if (ObjectList.Robot.Send("SEQ_5,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;
                            #endregion

                            #region Wait until robot is in motion - Not Used
                            case 2600:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2600: Check robot is in motion", "");
                                #endregion
                                if (GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1])//Need to replace with Robot Running bit
                                {
                                    iRobotStep = 2700;
                                    SW_CGTimeout.Restart();
                                }
                                break;
                            #endregion

                            #region Check robot moved to CG Pose2 Alignment as per CCD Data
                            case 2700:
                                if (ObjectList.Robot.Receive().Contains("SQ5,0,1,OK"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2700: Robot moved to CG Pose2 Alignment as per CCD Data", "");
                                    #endregion
                                    //if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                    //    iRobotStep = 2300;
                                    //else
                                    if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                        Robot.Robot_SEQ5_Receive(ObjectList.Robot.Receive());
                                    retrigger_count = 0;
                                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
                                    {
                                        Robot_Ready_To_Install = true;
                                    }
                                    if (Robot_Ready_To_Install)
                                    {
                                        iRobotStep = 2710;
                                    }
                                    else
                                    {
                                        CG_Close_Loop_Count2++;
                                        iRobotStep = 2300;
                                    }
                                }
                                else if (ObjectList.Robot.Receive().Contains("SQ5,0,1,NG") || ObjectList.Robot.Receive().Contains("SQ5,0,1,NA"))
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Force_Alarm, true, 0);
                                    CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.Force_Toss);
                                    Tossing_Reason = "Robot_Force_Toss_Failure";
                                    SW_CGTimeout.Restart();
                                    CG_Sequence_Toss = true;
                                    iRobotStep = 3050;
                                }
                                else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.Robot_Timeout)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2700: Robot Seq4 Response timeout error", "");
                                    #endregion
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Receive_TimeOut_Error, true, 0);
                                }
                                break;
                            #endregion

                            #region CG Pose2 trigger

                            #region CCD trigger for CGPose2 Alignment
                            case 2710:
                                if (GlobalVariable.Project == "V54")
                                {
                                    Robot_Data = ",3,0,0,0.3,0,0,0,0,0,0.3,-1,0,0,0,0,0,0,0,0";
                                }
                                else if (GlobalVariable.Project == "V57")
                                {
                                    Robot_Data = ",3,0,0,0.4,0,0,0,0,0,0.3,-1,0,0,0,0,0,0,0,0";
                                }
                                if (CCD.CG_Pose2_Trigger(MLB_SN, GlobalVariable.Color_Code, GlobalVariable.Robot_SEQ5_Data, Robot_Data))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2710: CCD trigger for CGPose2 Alignment", "");
                                    #endregion
                                    iRobotStep = 2720;
                                    SW_CGTimeout.Restart();
                                }
                                else
                                {

                                }
                                break;
                            #endregion

                            #region Check for response of CG pose 2 alignment and check whether to install or not
                            case 2720:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (ObjectList.CCD1.Receive().Contains("CGPose,1"))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2720: Received data for CG pose 2 alignment", "");
                                        #endregion
                                        ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                        CCD.CG_Pose2_Receive(ObjectList.CCD1.Receive());
                                        iRobotStep = 2800;
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2400: CCD Timeout error", "");
                                        #endregion
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry CG Pose2 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                iRobotStep = 2710;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Pose2_Toss);
                                                Tossing_Reason = "CG_Pose2_Image_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Pose2_Toss);
                                                Tossing_Reason = "CG_Pose2_Image_Failure";
                                                retrigger_count = 0;
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                retrigger_count++;
                                                iRobotStep = 2710;
                                                break;
                                            }
                                        }
                                    }
                                    else if (ObjectList.CCD1.Receive().Contains("CGPose,-1") || ObjectList.CCD1.Receive().Contains("CGPose,0"))
                                    {
                                        if (GlobalVariable.retry_popup)
                                        {
                                            DialogResult result = MessageBox.Show("Do you want to retry CGPose2 trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                iRobotStep = 2710;
                                            }
                                            else
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Pose2_Toss);
                                                Tossing_Reason = "CG_Pose2_Image_Failure";
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            if (retrigger_count > 1)
                                            {
                                                CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.CG_Pose2_Toss);
                                                Tossing_Reason = "CG_Pose2_Image_Failure";
                                                retrigger_count = 0;
                                                CG_Sequence_Toss = true;
                                                iRobotStep = 3050;
                                            }
                                            else
                                            {
                                                iRobotStep = 2710;
                                                retrigger_count++;
                                                break;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iRobotStep = 2800;
                                    break;
                                }
                                break;
                            #endregion
                            #endregion

                            #region Robot Moves Assembly Pose - Completes Assembly - Moves to Home
                            case 2800:
                                if ((GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1] && GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2]) || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
                                {
                                    if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.SEQ6, MLB_SN))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2800: Robot Moves Assembly Pose - Completes Assembly - Moves to Home", "");
                                        #endregion
                                        await Task.Delay(50);
                                        SW_CGTimeout.Restart();
                                        iRobotStep = 3000;
                                    }
                                    else
                                    {
                                        GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                    }
                                }
                                else
                                {
                                    if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1] && !GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 X3-01 Robot");
                                    }
                                    else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-00 Robot");
                                    }
                                    else if (!GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_2])
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "X3-01 Robot");
                                    }
                                    CG_Sequence_Toss = true;
                                    CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.Vacuum_Toss);
                                    iRobotStep = 3050;
                                }
                                //if (ObjectList.Robot.Send("SEQ_6,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;
                            #endregion

                            #region Wait until robot is in motion - Not Used
                            case 2900:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2900: Check robot is in motion", "");
                                #endregion
                                if (GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1])//Need to replace with Robot Running bit
                                {
                                    iRobotStep = 3000;
                                    SW_CGTimeout.Restart();
                                }
                                break;
                            #endregion

                            #region Check whether robot completed assembly and moved to home
                            case 3000:
                                if (ObjectList.Robot.Receive().Contains("SQ6,0,1,OK"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 3000: Robot completed assembly and moved to home", "");
                                    #endregion
                                    //if (Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side1].Blow_On() &&
                                    //    Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side2].Blow_On())
                                    //{
                                    //    await Task.Delay(200);
                                    //    if (Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side1].Both_Vacuum_and_Blow_Off() &&
                                    //       Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side1].Both_Vacuum_and_Blow_Off())
                                    //    {
                                    if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                        Robot.Robot_SEQ6_Receive(ObjectList.Robot.Receive().Trim());
                                    Robot_Result = ObjectList.Robot.Receive().Split(',');
                                    CG_Install_Result = Robot_Result[4].Trim() == "OK" ? true : false;
                                    iRobotStep = 3100;
                                    //    }
                                    //}
                                }
                                else if (ObjectList.Robot.Receive().Contains("SQ6,0,1,NG"))
                                {
                                    SW_CGTimeout.Restart();
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Force_Alarm_90N, true, 0);
                                    Tossing_Reason = "Robot_Seq6_Failure";
                                    GlobalVariable.Working_Product_Info.Result = "NG";
                                    CG_Sequence_Toss = true;
                                    iRobotStep = 3050;
                                }
                                else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.Robot_Timeout)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 3000: Robot Seq5 Response timeout error", "");
                                    #endregion
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Receive_TimeOut_Error, true, 0);
                                }
                                break;
                            #endregion

                            #region Robot Moves Assembly Pose - Completes Assembly - Moves to Home
                            case 3010:
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.SEQ7, MLB_SN))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 3010: Robot Moves to Home", "");
                                    #endregion
                                    await Task.Delay(50);
                                    SW_CGTimeout.Restart();
                                    iRobotStep = 3020;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                }
                                break;
                            #endregion

                            #region Check whether robot completed assembly and moved to home
                            case 3020:
                                if (ObjectList.Robot.Receive().Contains("SQ7,0,1"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 3020: Robot moved to home", "");
                                    #endregion
                                    iRobotStep = 3100;
                                }
                                else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.Robot_Timeout)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 3020: Robot Seq7 Response timeout error", "");
                                    #endregion
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Receive_TimeOut_Error, true, 0);
                                }
                                break;
                            #endregion

                            #region Robot Moves Assembly Pose - Completes Assembly - Moves to Home
                            case 3050:
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.SEQTOSS, MLB_SN))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 3050: Robot Moves to Tossing", "");
                                    #endregion
                                    await Task.Delay(50);
                                    SW_CGTimeout.Restart();
                                    ObjectList.Tossing_Log.Log(GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.CGS_Pallet_SN] + "," +
                                                               GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Display_SN] + "," +
                                                               GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.WipSN] + "," +
                                                               Tossing_Reason);
                                    if (string.IsNullOrEmpty(GlobalVariable.Working_Product_Info.Result))
                                    {
                                        GlobalVariable.Working_Product_Info.Result = "TOSS";
                                    }

                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, $"{GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.WipSN]}, {GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Display_SN]}, Tossing: {Tossing_Reason} ", "");
                                    #endregion
                                    iRobotStep = 3070;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                }
                                break;
                            #endregion

                            #region Check whether robot completed assembly and moved to home
                            case 3070:
                                //if (GlobalVariable.DI[(int)EInput.RBT_universal_input_6] && !GlobalVariable.DI[(int)EInput.Work_Conv_CG_Bottom_Cyl_FW])
                                //{
                                //    if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Bottom_Cylinder].Cylinder_Extend())
                                //    {
                                //        iRobotStep = 3070;
                                //    }
                                //}
                                if (ObjectList.Robot.Receive().Contains("SQTOSS,0,1"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 3070: Robot finished tossing", "");
                                    #endregion
                                    iRobotStep = 3100;
                                }
                                else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.Robot_Timeout)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 3070: Robot Seq tossing Response timeout error", "");
                                    #endregion
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Receive_TimeOut_Error, true, 0);
                                }
                                break;
                            #endregion

                            case 3100:
                                if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Open_Cylinder].Cylinder_Retract())
                                {
                                    string result = CG_Install_Result ? "OK" : "NG";
                                    if (CG_Install_Result || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
                                    {
                                        if (!GlobalVariable.CCD_Bypass)
                                            CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.OK);
                                        CG_Sequence_Toss = false;
                                    }
                                    else
                                    {
                                        if (!GlobalVariable.CCD_Bypass)
                                            CCD.Group_Cmd_Trigger(MLB_SN, Group_CCD_Trigger.NG);
                                        CG_Sequence_Toss = true;
                                    }
                                    if (GlobalVariable.Working_Product_Info.Result != "TOSS")
                                    {
                                        if (CG_Install_Result)
                                        {
                                            GlobalVariable.Working_Product_Info.Result = "OK";
                                        }
                                        else
                                        {
                                            GlobalVariable.Working_Product_Info.Result = "NG";
                                        }
                                    }
                                    GlobalVariable.Working_Production_Log[(int)Production_Log.Snap_Pass_Fail] = CG_Install_Result ? "1" : "0";
                                    GlobalVariable.Working_Production_Log[(int)Production_Log.Vision_Pass_Fail] = CG_Install_Result ? "1" : "0";
                                    GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Close_Loop_Count1] = CG_Close_Loop_Count1.ToString();
                                    GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Close_Loop_Count2] = CG_Close_Loop_Count2.ToString();
                                    GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.First_Close_Loop_Count] = CG_Close_Loop_Count1.ToString();
                                    GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Second_Close_Loop_Count] = CG_Close_Loop_Count2.ToString();
                                    Task.Run(() => Force_Graph.ImportGraph(MLB_SN + "_" + result));
                                    CG_Install_Result = false;
                                    Robot_Ready_To_Install = false;
                                    //if cylinder not actuated properly robo should not move o the CG postioning
                                    CG_Sequence_Start = false;
                                    iRobotStep = 100;
                                }
                                break;

                        }
                }
            }
            catch (Exception ex)
            {
            }
        }

    }
}
