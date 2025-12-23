using DynamicCylinders;
using DynamicVacuums;
using ExceptionLib;
using HelperClassLib;
using Master;
using Master.CommonClass;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI.UI_Forms;
using VacuumHelperLib;
using static DIO.DIDO;
using static Master.GlobalVariable;
//using Advantech;

namespace CGS.Robot
{
    public class GRR_Robo_CG_Installation
    {
        private static CancellationTokenSource _cts;
        public static int iGRRRobotStep = 100;
        public static string StationName = "";
        public static string ModuleName = "AutoSequence";
        public static string CG_Barcode_Data = string.Empty;
        public static string CG_Color = "CG_Black";
        public static bool CG_Sequence_Start = false;
        public static bool CG_Sequence_Toss = false;
        private static Master.CommonClass.CCD_Master CCD;
        private static Robot_Master Robot;
        public static void Start_Robot_CG_Install_GRR_Seq()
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
            iGRRRobotStep = 100;
            Task.Run(() => GRR_Robot_Sequence(_cts.Token));
        }

        public static void Stop_Robot_CG_Install_GRR_Seq()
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
        public static int GRR_Current_Count = 0;
        public static async Task GRR_Robot_Sequence(CancellationToken ct)
        {
            try
            {
                StationName = "RobotSequence";
                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(100);
                    //if (!GlobalVariable.b_gPause)
                    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                        switch (iGRRRobotStep)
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
                                        iGRRRobotStep = 100;
                                    }
                                    else
                                    {
                                        if (GlobalVariable.SFC_PDCA_Bypass)
                                        {
                                            MLB_SN = "Robot_" + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss");
                                        }
                                        else
                                        {
                                            MLB_SN = "1234";
                                        }
                                        GlobalVariable.GRR_Data_Updated = false;
                                        GlobalVariable.GRR_Sequence_Completed = false;
                                        GlobalVariable.GRR_Data_List.Clear();
                                        GlobalVariable.GRR_Data = new string[GlobalVariable.GRR_Data.Length];
                                        iGRRRobotStep = 200;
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
                                    iGRRRobotStep = 300;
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
                                        iGRRRobotStep = 400;
                                        break;
                                    }
                                    if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 300: CG Inspect Received data timeout", "");
                                        #endregion
                                        DialogResult result = MessageBox.Show("Do you want to retry CG Inspect trigger?", "Retry", MessageBoxButtons.YesNo);
                                        if (result == DialogResult.Yes)
                                        {
                                            iGRRRobotStep = 200;
                                        }
                                        else
                                        {
                                            CG_Sequence_Toss = true;
                                            iGRRRobotStep = 3050;
                                        }
                                        //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.CCD_Timeout_Error, true, 0);
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iGRRRobotStep = 400;
                                    break;
                                }
                                break;
                            #endregion

                            #region Robot Move from Home to CG INSPECT Pick Position
                            case 400://Replace the co-ordinates with the cognex data
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.GRR1, MLB_SN))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 400: SEQ1 Robot Move from Home to CG INSPECT Pick Position", "");// to 90 Deg Flipping Point
                                    #endregion
                                    await Task.Delay(50);
                                    SW_CGTimeout.Restart();
                                    iGRRRobotStep = 500;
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
                                if (ObjectList.Robot.Receive().Contains("GRR1,0,1,OK"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 500: Robot seq1 completed", "");
                                    #endregion
                                    if (Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side1].Vacuum_On_without_Sense() &&
                                        Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side2].Vacuum_On_without_Sense())
                                    {
                                        SW_CGTimeout.Restart();
                                        iGRRRobotStep = 600;
                                    }
                                }
                                else if (ObjectList.Robot.Receive().Contains("GRR1,0,1,NG"))
                                {
                                    SW_CGTimeout.Restart();
                                    CG_Sequence_Toss = true;
                                    iGRRRobotStep = 3050;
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
                                        if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Open_Cylinder].Cylinder_Extend())
                                        {
                                            #region Logger
                                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: Working conveyor CG Open cylinder extend", "");
                                            #endregion
                                            iGRRRobotStep = 630;
                                        }
                                        SW_CGTimeout.Restart();
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > 5000)
                                    {// If vaccum not achieved then timeout has to be implemented
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 600: Robot Vacuum Feedback failure", "");
                                        #endregion
                                        CommonAlarmHandler.HandleError((int)ECode.Vac_TimeoutEcode, "Robot 1 & 2");
                                        iGRRRobotStep = 500;
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: Working conveyor CG Open cylinder extend", "");
                                    #endregion
                                    if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Open_Cylinder].Cylinder_Extend())
                                    {
                                        //if cylinder not actuated properly robo should not move o the CG postioning
                                        iGRRRobotStep = 630;
                                    }
                                }
                                break;
                            #endregion

                            #region Robot Move to 90 Deg Flipping Point
                            case 630://Replace the co-ordinates with the cognex data
                                ObjectList.Robot.ClearRcvdDta();
                                GlobalVariable.GRR_Data = new string[GlobalVariable.GRR_Data.Length];
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.GRR2, MLB_SN))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 630: Robot Move to 90 Deg Flipping Point", "");
                                    #endregion
                                    await Task.Delay(50);
                                    SW_CGTimeout.Restart();
                                    iGRRRobotStep = 650;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                }
                                //if (ObjectList.Robot.Send("SEQ_2,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;
                            #endregion

                            #region check robot seq2 completion
                            case 650:
                                a = ObjectList.Robot.Receive();
                                if (ObjectList.Robot.Receive().Contains("GRR2,0,1,OK"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 650: Robot seq2 completed", "");
                                    #endregion
                                    iGRRRobotStep = 700;
                                }
                                else if (ObjectList.Robot.Receive().Contains("GRR2,0,1,NG"))
                                {
                                    SW_CGTimeout.Restart();
                                    CG_Sequence_Toss = true;
                                    iGRRRobotStep = 3050;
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
                                        SW_CGTimeout.Restart() ;
                                        ObjectList.CG_Scanner_Log.Log("Send : +");
                                        iGRRRobotStep = 800;
                                    }
                                    else
                                    {
                                        await Task.Delay(300);
                                        iGRRRobotStep = 700;
                                    }
                                }
                                else
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 700: Scanner Bypassed", "");
                                    #endregion
                                    iGRRRobotStep = 900;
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
                                        ObjectList.CCD_Log.Log("Receive : " + ObjectList.CGScanner.Receive().Trim());
                                        CG_Barcode_Data = ObjectList.CGScanner.Receive();
                                        iGRRRobotStep = 900;
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.Scanner_Timeout)
                                    {
                                        if (retrigger_count > 2)
                                        {
                                            retrigger_count = 0;
                                            //after no of triggers unable to get barcode data need to toss
                                            //Need to call robot tossing
                                            #region Logger
                                            await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 800: Scanner Timeout error", "");
                                            #endregion
                                            DialogResult result = MessageBox.Show("Do you want to retry CG Barcode trigger?", "Retry", MessageBoxButtons.YesNo);
                                            if (result == DialogResult.Yes)
                                            {
                                                iGRRRobotStep = 700;
                                            }
                                            else
                                            {
                                                CG_Sequence_Toss = true;
                                                iGRRRobotStep = 3050;
                                            }
                                        }
                                        else
                                        {
                                            retrigger_count++;
                                            iGRRRobotStep = 700;
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iGRRRobotStep = 900;
                                    break;
                                }
                                break;
                            #endregion

                            #region SFC

                            #region SFC query send
                            //If SFC data is not recieved then it has to be tossed
                            case 810:
                                if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production && !GlobalVariable.SFC_PDCA_Bypass)
                                {
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 810: Pallet SN SFC Send Data", "");
                                    ObjectList.SFC.ClearRcvdDta();
                                    if (ObjectList.SFC.Send(""))
                                    {
                                        ObjectList.Loading_SFC_Log.Log("Send : ");
                                        iGRRRobotStep = 820;
                                    }
                                }
                                else
                                {
                                    iGRRRobotStep = 900;
                                }
                                break;
                            #endregion

                            #region SFC query receive
                            case 820:
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 820: Pallet SN SFC Receive Data", "");
                                if (ObjectList.SFC.Receive().Contains("ok@{"))
                                {
                                    ObjectList.Loading_SFC_Log.Log("Receive : " + ObjectList.SFC.Receive().Trim());
                                    iGRRRobotStep = 900;
                                }
                                break;
                            #endregion

                            #endregion

                            // If required AOIICE Camera Command to be added
                            #region CCD triggered for ICECamera
                            case 900:// Replace with the current running part for the color and SN in upcoming updation
                                if (CCD.ICE_Camera_Trigger("123", GlobalVariable.Color_Code))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 900: CCD triggered for ICECamera", "");
                                    #endregion
                                    SW_CGTimeout.Restart();
                                    iGRRRobotStep = 1000;
                                }
                                break;
                            #endregion

                            #region Response for ICECamera
                            case 1000:// based on Cognex feedback
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (ObjectList.CCD1.Receive().Contains("ICECamera,1"))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000: Recieved data for ICECamera", "");
                                        #endregion
                                        ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                        iGRRRobotStep = 1100;
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000: CCD Timeout error", "");
                                        #endregion
                                        DialogResult result = MessageBox.Show("Do you want to retry ICE Camera trigger?", "Retry", MessageBoxButtons.YesNo);
                                        if (result == DialogResult.Yes)
                                        {
                                            iGRRRobotStep = 900;
                                        }
                                        else
                                        {
                                            CG_Sequence_Toss = true;
                                            iGRRRobotStep = 3050;
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000: Recieved data for ICECamera", "");
                                    #endregion
                                    iGRRRobotStep = 1100;
                                    break;
                                }
                                break;
                            #endregion

                            #region CCD trigger for HSGPose1
                            case 1100:
                                if (CCD.HSG_Pose1_Trigger("SN", GlobalVariable.Color_Code))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1100: CCD trigger for HSGPose1", "");
                                    #endregion
                                    SW_CGTimeout.Restart();
                                    iGRRRobotStep = 1200;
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
                                        iGRRRobotStep = 1300;
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1100: CCD Timeout error", "");
                                        #endregion
                                        DialogResult result = MessageBox.Show("Do you want to retry HSG Pose1 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                        if (result == DialogResult.Yes)
                                        {
                                            iGRRRobotStep = 1100;
                                        }
                                        else
                                        {
                                            CG_Sequence_Toss = true;
                                            iGRRRobotStep = 3050;
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iGRRRobotStep = 1300;
                                    break;
                                }
                                break;
                            #endregion

                            #region Robot Moves back to Picking point by rotating back to 90 Deg with Offset in Y axis for HSG Pose 1 Trigger 
                            case 1300:
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.GRR3, MLB_SN))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1300: Robot Moves back to Picking point by rotating back to 90 Deg with Offset in Y axis for HSG Pose 1 Trigger", "");
                                    #endregion
                                    await Task.Delay(50);
                                    SW_CGTimeout.Restart();
                                    iGRRRobotStep = 1500;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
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
                                    iGRRRobotStep = 1500;
                                    SW_CGTimeout.Restart();
                                }
                                break;
                            #endregion  

                            #region Check robot seq3 completion
                            case 1500:
                                if (ObjectList.Robot.Receive().Contains("GRR3,0,1,OK"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1500: Robot seq3 completed", "");
                                    #endregion
                                    Robot.Robot_GRR_Receive(ObjectList.Robot.Receive());
                                    iGRRRobotStep = 1600;
                                }
                                else if (ObjectList.Robot.Receive().Contains("GRR3,0,1,NG"))
                                {
                                    SW_CGTimeout.Restart();
                                    CG_Sequence_Toss = true;
                                    iGRRRobotStep = 3050;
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
                                if (CCD.HSG_Pose2_Trigger("SN", GlobalVariable.Color_Code))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1600: CCD trigger for HSGPose2", "");
                                    #endregion
                                    SW_CGTimeout.Restart();
                                    iGRRRobotStep = 1700;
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
                                        CCD.GRR_HSG_Pose2_Receive(ObjectList.CCD1.Receive());
                                        iGRRRobotStep = 1800;
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1700: HSGpose2 CCD Timeout error", "");
                                        #endregion
                                        DialogResult result = MessageBox.Show("Do you want to retry HSG Pose2 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                        if (result == DialogResult.Yes)
                                        {
                                            iGRRRobotStep = 1600;
                                        }
                                        else
                                        {
                                            CG_Sequence_Toss = true;
                                            iGRRRobotStep = 3050;
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iGRRRobotStep = 1800;
                                    break;
                                }
                                break;
                            #endregion

                            #region CCD trigger for CG Pose 1 Alignment
                            case 1800:
                                if (CCD.CG_Pose1_Trigger("SN", CG_Color, ""))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1800: CCD trigger for CG Pose 1 Alignment", "");
                                    #endregion
                                    SW_CGTimeout.Restart();
                                    iGRRRobotStep = 1900;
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
                                        CCD.GRR_CG_Pose1_Receive(ObjectList.CCD1.Receive());
                                        GlobalVariable.GRR_Data_List.Insert(GlobalVariable.GRR_Data_List.Count,GlobalVariable.GRR_Data);
                                        iGRRRobotStep = 2000;
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1900: CG Pose 1 CCD Timeout error", "");
                                        #endregion
                                        DialogResult result = MessageBox.Show("Do you want to retry CG Pose1 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                        if (result == DialogResult.Yes)
                                        {
                                            iGRRRobotStep = 1800;
                                            CG_Color = "CG_Black2";
                                                
                                        }
                                        else
                                        {
                                            CG_Sequence_Toss = true;
                                            iGRRRobotStep = 3050;
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iGRRRobotStep = 2000;
                                    break;
                                }
                                break;
                            #endregion

                            #region Robot Moves to CGPose1 Alightment Coordinates
                            case 2000:
                                ObjectList.Robot.ClearRcvdDta();
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.GRR4, MLB_SN))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2000: Robot Moves to CGPose1 Alightment Coordinates", "");
                                    #endregion
                                    await Task.Delay(50);
                                    SW_CGTimeout.Restart();
                                    iGRRRobotStep = 2200;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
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
                                    iGRRRobotStep = 2200;
                                    SW_CGTimeout.Restart();
                                }
                                break;
                            #endregion

                            #region Check robot moved to CGPose1 Coordinates
                            case 2200:
                                if (ObjectList.Robot.Receive().Contains("GRR4,0,1,OK"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2200: SEQ4 Robot moved to CGPose1 Coordinates", "");
                                    #endregion
                                    Robot.Robot_GRR4_Receive(ObjectList.Robot.Receive());
                                    //ObjectList.GRR_Log.Log( GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.CG_LL] + ","
                                    //                          + GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.CG_RL] + ","
                                    //                          + GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.CG_TW] + ","
                                    //                          + GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.CG_BW] + ","
                                    //                          + GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.HSG_LL] + ","
                                    //                          + GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.HSG_RL] + ","
                                    //                          + GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.HSG_TW] + ","
                                    //                          + GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.HSG_BW]);
                                    iGRRRobotStep = 2450;
                                }
                                else if (ObjectList.Robot.Receive().Contains("GRR4,0,1,NG"))
                                {
                                    SW_CGTimeout.Restart();
                                    CG_Sequence_Toss = true;
                                    iGRRRobotStep = 3050;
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
                                if (CCD.CG_Pose2_Trigger("SN", GlobalVariable.Color_Code, GlobalVariable.Robot_SEQ4_Data, Robot_Data))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2300: CCD trigger for CGPose2 Alignment", "");
                                    #endregion
                                    iGRRRobotStep = 2400;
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
                                        iGRRRobotStep = 2450;
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2400: CG pose 2 CCD Timeout error", "");
                                        #endregion
                                        DialogResult result = MessageBox.Show("Do you want to retry CG Pose2 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                        if (result == DialogResult.Yes)
                                        {
                                            iGRRRobotStep = 2300;
                                        }
                                        else
                                        {
                                            CG_Sequence_Toss = true;
                                            iGRRRobotStep = 3050;
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iGRRRobotStep = 2500;
                                    break;
                                }
                                break;
                            #endregion

                            #region GRR Sequence Validation
                            case 2450:
                                if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.GRR)
                                {
                                    if (GRR_Current_Count >= 8)
                                    {
                                        GlobalVariable.GRR_Sequence_Completed = true;
                                        iGRRRobotStep = 2500;
                                    }
                                    else
                                    {
                                        iGRRRobotStep = 630;
                                        GRR_Current_Count++;
                                    }
                                }
                                else
                                {
                                    iGRRRobotStep = 2500;
                                }
                                break;
                            #endregion

                            #region Robot Moves to CG Pose 2 Alightment Coordinates - (Might Repeat for Close Loop)
                            case 2500:
                                if (GlobalVariable.GRR_Data_Updated)
                                {
                                    if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.GRR5, MLB_SN))
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2500: Robot Moves to CG Pose 2 Alightment Coordinates", "");
                                        #endregion
                                        await Task.Delay(50);
                                        SW_CGTimeout.Restart();
                                        iGRRRobotStep = 2700;
                                    }
                                    else
                                    {
                                        GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                    }
                                }
                                else
                                {
                                    SW_CGTimeout.Restart();
                                    iGRRRobotStep = 2500;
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
                                    iGRRRobotStep = 2700;
                                    SW_CGTimeout.Restart();
                                }
                                break;
                            #endregion

                            #region Check robot moved to CG Pose2 Alignment as per CCD Data
                            case 2700:
                                if (ObjectList.Robot.Receive().Contains("GRR5,0,1,OK"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2700: Robot moved to CG Pose2 Alignment as per CCD Data", "");
                                    #endregion
                                    //if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                    //    iGRRRobotStep = 2300;
                                    //else
                                    iGRRRobotStep = 3100;
                                }
                                else if (ObjectList.Robot.Receive().Contains("GRR5,0,1,NG"))
                                {
                                    SW_CGTimeout.Restart();
                                    CG_Sequence_Toss = true;
                                    iGRRRobotStep = 3050;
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
                                    Robot_Data = ",2,0,0,6.026,0,0,0,0,0,6.026,-1,0,0,0,0,0,0,0,0";
                                }
                                else if (GlobalVariable.Project == "V57")
                                {
                                    Robot_Data = ",2,0,0,6.026,0,0,0,0,0,6.026,-1,0,0,0,0,0,0,0,0";
                                }
                                if (CCD.CG_Pose2_Trigger("SN", GlobalVariable.Color_Code, GlobalVariable.Robot_SEQ4_Data, Robot_Data))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2710: CCD trigger for CGPose2 Alignment", "");
                                    #endregion
                                    iGRRRobotStep = 2720;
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
                                        //if (GlobalVariable.CGPose_Closed_Loop == "2")
                                        //{
                                        iGRRRobotStep = 2800;
                                        //}
                                        //else
                                        //{
                                        //    iGRRRobotStep = 2500;
                                        //}
                                    }
                                    else if (SW_CGTimeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2400: CCD Timeout error", "");
                                        #endregion
                                        DialogResult result = MessageBox.Show("Do you want to retry CG Pose2 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                        if (result == DialogResult.Yes)
                                        {
                                            iGRRRobotStep = 2710;
                                        }
                                        else
                                        {
                                            CG_Sequence_Toss = true;
                                            iGRRRobotStep = 3050;
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(300);
                                    iGRRRobotStep = 2800;
                                    break;
                                }
                                break;
                            #endregion
                            #endregion

                            #region Robot Moves Assembly Pose - Completes Assembly - Moves to Home
                            case 2800:
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.SEQ6, MLB_SN))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2800: Robot Moves Assembly Pose - Completes Assembly - Moves to Home", "");
                                    #endregion
                                    await Task.Delay(50);
                                    SW_CGTimeout.Restart();
                                    iGRRRobotStep = 3000;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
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
                                    iGRRRobotStep = 3000;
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
                                    iGRRRobotStep = 3100;
                                    //    }
                                    //}
                                }
                                else if (ObjectList.Robot.Receive().Contains("SQ6,0,1,NG"))
                                {
                                    SW_CGTimeout.Restart();
                                    CG_Sequence_Toss = true;
                                    iGRRRobotStep = 3050;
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
                                    iGRRRobotStep = 3020;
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
                                    iGRRRobotStep = 3100;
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
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.GRR5, MLB_SN))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2500: Robot Moves to CG Pose 2 Alightment Coordinates", "");
                                    #endregion
                                    await Task.Delay(50);
                                    SW_CGTimeout.Restart();
                                    iGRRRobotStep = 2700;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                }
                                break;
                            #endregion

                            #region Check whether robot completed assembly and moved to home
                            case 3070:
                                if (ObjectList.Robot.Receive().Contains("GRR5,0,1,OK"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2700: Robot moved to CG Pose2 Alignment as per CCD Data", "");
                                    #endregion
                                    //if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                    //    iGRRRobotStep = 2300;
                                    //else
                                    iGRRRobotStep = 3100;
                                }
                                else if (ObjectList.Robot.Receive().Contains("GRR5,0,1,NG"))
                                {
                                    SW_CGTimeout.Restart();
                                    CG_Sequence_Toss = true;
                                    iGRRRobotStep = 3050;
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

                            case 3100:
                                if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Open_Cylinder].Cylinder_Retract())
                                {
                                    //await Task.Run(() => Force_Graph.ImportGraph(MLB_SN));
                                    MLB_SN = "";
                                    //if cylinder not actuated properly robo should not move o the CG postioning
                                    CG_Sequence_Start = false;
                                    iGRRRobotStep = 100;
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
