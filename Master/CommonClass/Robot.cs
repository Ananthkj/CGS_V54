using Advantech;
using DIO;
using ExceptionLib;
using HelperClassLib;
using Master;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using static DIO.DIDO;

namespace Master
{
    public class Robot
    {
        public enum InputFormat
        {
            /// <summary>
            /// Sequence number
            /// </summary>
            Seq_No,
            /// <summary>
            /// Start Bit
            /// </summary>
            Start_Bit,
            /// <summary>
            /// End Bit
            /// </summary>
            End_Bit,
            /// <summary>
            /// Camera Status
            /// </summary>
            Cam_Status,
            /// <summary>
            /// X value for Camera Input
            /// </summary>
            Cam_X,
            /// <summary>
            /// Y value for Camera Input
            /// </summary>
            Cam_Y,
            /// <summary>
            /// Angle value for Camera Input
            /// </summary>
            Cam_A,
            /// <summary>
            /// Data1
            /// </summary>
            Data1,
            /// <summary>
            /// Data 2
            /// </summary>
            Data2,
            /// <summary>
            /// Data3
            /// </summary>
            Data3,
            /// <summary>
            /// DateTime format dd/MM/yyyy_HH:mm:ss:ffff
            /// </summary>
            DateTime,
            /// <summary>
            /// Input Suffix String
            /// </summary>
            InputSuffix,
            /// <summary>
            /// End Status
            /// </summary>
            EndSts
        }

        public enum OutputFormat
        {
            /// <summary>
            /// Sequence number
            /// </summary>
            Seq_No,
            /// <summary>
            /// Start Bit
            /// </summary>
            Start_Bit,
            /// <summary>
            /// End Bit
            /// </summary>
            End_Bit,
            /// <summary>
            /// Camera Status
            /// </summary>
            Cam_Status,
            /// <summary>
            /// Robot X-Axis Value
            /// </summary>
            Rbt_X,
            /// <summary>
            /// Robot Y-Axis Value
            /// </summary>
            Rbt_Y,
            /// <summary>
            /// Robot Angle
            /// </summary>
            Rbt_Z,
            /// <summary>
            /// U Co-ordinate
            /// </summary>
            Rbt_U,
            /// <summary>
            /// V Co-ordinate
            /// </summary>
            Rbt_V,
            /// <summary>
            /// W Co-ordinate
            /// </summary>
            Rbt_W,
            /// <summary>
            /// DateTime format dd/MM/yyyy_HH:mm:ss:ffff
            /// </summary>
            DateTime,
            /// <summary>
            /// Output Suffix String
            /// </summary>
            OutputSuffix,
            /// <summary>
            /// End Status
            /// </summary>
            EndSts
        }

        public static bool Reset_Robot_IO()
        {
            try
            {
                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Selection_Program1);
                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Selection_Program2);
                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Selection_Program4);
                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Pause_CMD);
                if (GlobalVariable.DI[(int)EInput.Robot_Error_FB] || GlobalVariable.DI[(int)EInput.Robot_Estop_On_FB])
                {
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Reset_CMD);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Stop_CMD);
                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Reset_CMD);
                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Stop_CMD);
                    Thread.Sleep(500);
                }
                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Reset_CMD);
                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Stop_CMD);
                if ((GlobalVariable.DI[(int)EInput.Robot_Ready_FB])
                    && !(GlobalVariable.DI[(int)EInput.Robot_Error_FB])
                    && !(GlobalVariable.DI[(int)EInput.Robot_Estop_On_FB]))
                {
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Stop_CMD);
                    Thread.Sleep(200);
                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Start_CMD);
                    Thread.Sleep(200);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Start_CMD);
                }
                else
                {
                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Start_CMD);
                    Thread.Sleep(200);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Start_CMD);
                    if (!GlobalVariable.DI[(int)EInput.Robot_Running_FB])
                    {
                        return false;
                    }
                }
                if (GlobalVariable.DI[(int)EInput.Robot_Running_FB])
                {
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Start_CMD);
                }
                else
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                //AddLog($"Error resetting/starting robot: {ex.Message}");
                return false;
            }
            finally
            {
                //_isExeInProgress = false;
            }

        }

        /// <summary>
        /// Robot Mode Selection
        /// </summary>
        /// 
        public enum RobotMode
        {
            Initialize,
            Automode,
            Manual,
            Calibration,
            Receipe,
            LocalTeach10,
            LocalTeach1,
            ToolTeach,
            Static,
            Dynamic,
            GRR,
            Press_Paper,
        }


        public enum RobotSequence
        {
            SEQ1,
            SEQ2,
            SEQ3,
            SEQ4,
            SEQ5,
            SEQ6,
            SEQ7,
            SEQTOSS,
            DY1_0,
            DY1_1,
            DY1_2,
            DY1_3,
            ST1_0,
            ST1_1,
            ST1_2,
            GRR1,
            GRR2,
            GRR3,
            GRR4,
            GRR5,

        }

        public static Stopwatch SW_Robot_Timeout = new Stopwatch();
        public static bool Robot_Mode_Selection(RobotMode Mode, int Timeout = 10000, bool popup = false)
        {
            if (GlobalVariable.DI[(int)EInput.Robot_Running_FB])
            {
                int RoboSelectionMode, RobotDummyMode;
                if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
                {
                    RoboSelectionMode = 1;
                    RobotDummyMode = 0;
                }
                else
                {
                    RobotDummyMode = 0;
                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Dummy)
                        RobotDummyMode = 1;
                    RoboSelectionMode = 0;
                }
                ObjectList.Robot.ClearRcvdDta();
                ObjectList.RobotError.ClearRcvdDta();
                switch (Mode)
                {
                    case RobotMode.Initialize:
                        if (ObjectList.Robot.Send($"INITIALIZATION_MODE,1,0,Initialization_mode_Selected,1,999.999,999.999,999.999," + $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
                        {
                        }
                        break;

                    case RobotMode.Automode:
                        if (ObjectList.Robot.Send($"AUTO_MODE,1,0,Auto_mode_Selected,999.999,{RoboSelectionMode},{RobotDummyMode},999.999," + $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
                        {

                        }
                        break;

                    case RobotMode.Manual:
                        if (ObjectList.Robot.Send($"MANUAL_MODE,1,0,Manual_mode_Selected,999.999,999.999,999.999,999.999," + $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
                        {

                        }
                        break;

                    case RobotMode.Calibration:
                        if (ObjectList.Robot.Send($"CALIBRATION_MODE,1,0,Calibration_mode_Selected,999.999,999.999,999.999,999.999," + $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
                        {

                        }
                        break;

                    case RobotMode.Receipe:
                        if (ObjectList.Robot.Send($"RECIPE_MODE,1,0,Recipe_mode_Selected,999.999,999.999,999.999,999.999," + $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
                        {

                        }
                        break;

                    case RobotMode.LocalTeach10:
                        if (ObjectList.Robot.Send($"LOCAL_TEACH_10_MODE,1,0,LOCAL_TEACH_10_mode_Selected,999.999,{RoboSelectionMode},999.999,999.999," + $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
                        {

                        }
                        break;

                    case RobotMode.LocalTeach1:
                        if (ObjectList.Robot.Send($"LOCAL_TEACH_1_MODE,1,0,LOCAL_TEACH_1_mode_Selected,999.999,{RoboSelectionMode},999.999,999.999," + $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
                        {

                        }
                        break;

                    case RobotMode.ToolTeach:
                        if (ObjectList.Robot.Send($"TOOL_TEACH_MODE,1,0,TOOL_TEACH_mode_Selected,999.999,{RoboSelectionMode},999.999,999.999," + $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
                        {

                        }
                        break;

                    case RobotMode.Static:
                        if (ObjectList.Robot.Send($"STATIC_MODE,1,0,STATIC_mode_Selected,999.999,{RoboSelectionMode},999.999,999.999," + $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
                        {

                        }
                        break;

                    case RobotMode.Dynamic:
                        if (ObjectList.Robot.Send($"DYNAMIC_MODE,1,0,DYNAMIC_mode_Selected,999.999,{RoboSelectionMode},999.999,999.999," + $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
                        {

                        }
                        break;

                    case RobotMode.GRR:
                        if (ObjectList.Robot.Send($"GRR_MODE,1,0,GRR_mode_Selected,999.999,{RoboSelectionMode},999.999,999.999," + $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
                        {

                        }
                        break;
                    case RobotMode.Press_Paper:
                        if (ObjectList.Robot.Send($"PRESS_PAPER_MODE,1,0,PRESS_PAPER_MODE_SELECTED,999.999,{RoboSelectionMode},999.999,999.999," + $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
                        {

                        }
                        break;

                }
                SW_Robot_Timeout.Restart();
                while (SW_Robot_Timeout.ElapsedMilliseconds < Timeout)
                {
                    
                    if (Mode != RobotMode.Initialize && Mode != RobotMode.LocalTeach10 && Mode != RobotMode.LocalTeach1 && Mode != RobotMode.ToolTeach  && Mode != RobotMode.Press_Paper)
                    {
                        if (ObjectList.Robot.Receive().Contains("OUT,END"))
                        {
                            if (popup)
                            {
                                MessageBox.Show(Mode.ToString() + " Mode Completed");
                            }
                            return true;
                        }
                        if (ObjectList.RobotError.Receive().Contains("ERR"))
                        {
                            GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                            return false;
                        }
                    }
                    else if(Mode== RobotMode.Initialize)
                    {
                        if (ObjectList.RobotError.Receive().Contains("ERR"))
                        {
                            GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                            return false;
                        }
                        if (ObjectList.Robot.Receive().Contains("INITIALATION_MODE,0,1"))
                        {
                            return true;
                        }
                    }
                    else if(Mode == RobotMode.LocalTeach10 || Mode == RobotMode.LocalTeach1 || Mode == RobotMode.ToolTeach || Mode == RobotMode.Press_Paper)
                    {
                        if (ObjectList.Robot.Receive().Contains("0,1"))
                        {
                            if (popup)
                            {
                                MessageBox.Show(Mode.ToString() + " Mode Completed");
                            }
                            return true;
                        }
                        if (ObjectList.RobotError.Receive().Contains("ERR"))
                        {
                            GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                            return false;
                        }
                    }
                }
            }
            else
            {
                GlobalVariable.AlarmTrigger(ECode.Robot_Alarm_Error, true, 0);
            }
            GlobalVariable.AlarmTrigger(ECode.Robot_Receive_TimeOut_Error, true, 0);
            return false;
        }

        public static string Robot_Data = string.Empty;

        public static void Receipe_Data_Write(bool popup)
        {
            string Robot_Receipe_Value = GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.RobotSpeed].ToString();

            string CG_Pick_Offset =      GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.CGSuctionOffset_X] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.CGSuctionOffset_Y] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.CGSuctionOffset_U];

            string Flipper_Pos_Offset =  GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.P8X] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.P8Y] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.P8Z] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.P8W] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.P8V] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.P8U];

            string ICE_Value          =  GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.ICEX] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.ICEY] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.ICEZ] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.ICERX] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.ICERY] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.ICERZ];

            string CG_Pre_Insert_Offset= GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.PREOffsetX] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.PREOffsetY] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.PREOffsetZ] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.PREOffsetRX] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.PREOffsetRY] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.PREOffsetRZ] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.PREOffsetX2] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.PREOffsetY2] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.PREOffsetZ2] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.PREOffsetRX2] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.PREOffsetRY2] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.PREOffsetRZ2];

            string CG_Snap_Adj_Data =    GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.X_T0] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.Y_T0] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.RX_T0] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.RY_T0] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.RZ_T0] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.KX_T0] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.KY_T0];

            string HSG_2_Adj_data   =    GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.HSG_POS_2_X] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.HSG_POS_2_Y] + "_" +
                                         GlobalVariable.Robot_Receipe_Data[(int)GlobalVariable.Robot_Receipe.HSG_POS_2_Z];


            if (ObjectList.Robot.Send(Robot_Receipe_Value + "," + CG_Pick_Offset + "," + Flipper_Pos_Offset+","+ ICE_Value + "," + CG_Pre_Insert_Offset + "," + CG_Snap_Adj_Data + "," + HSG_2_Adj_data + $",{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
            {
            }
            SW_Robot_Timeout.Restart();
            while (SW_Robot_Timeout.ElapsedMilliseconds < 5000)
            {
                if (ObjectList.Robot.Receive().Contains("RECIPE_MODE,0,1"))
                {
                    if (popup)
                    {
                        MessageBox.Show("Recipe Data Written Successfully");
                    }
                    return;
                }
                else if(ObjectList.RobotError.Receive().Contains("ERR"))
                {
                    if (popup)
                    {
                        MessageBox.Show("Recipe Data Written Successfully");
                    }
                    return;
                }
            }

        }

        public static string Robot_Ready_To_Install = "";

        public static bool Robot_Sequence_Selection(RobotSequence Mode,string SN="MLB_SN", int Timeout = 10000, bool popup = false)
        {
            if (GlobalVariable.DI[(int)EInput.Robot_Running_FB])
            {
                if(GlobalVariable.Robot_Bypass)
                {
                    return true;
                }
                ObjectList.Robot.ClearRcvdDta();
                ObjectList.RobotError.ClearRcvdDta();
                switch (Mode)
                {
                    case RobotSequence.SEQ1:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Ready_To_Install = "";
                            Robot_Data = GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U2];
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data=Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("SEQ_1,1,0,OK,"+ Robot_Data + ",999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQ2:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("SEQ_2,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQ3:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        if (ObjectList.Robot.Send("SEQ_3,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQ4:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_U2];
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("SEQ_4,1,0,OK,999," + Robot_Data + ",999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQ5:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U2] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z3] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U3]+ Robot_Ready_To_Install;
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("SEQ_5,1,0,OK,999,999," + Robot_Data + ",999.99|999.99,999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQ6:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U2] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z3] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U3] + Robot_Ready_To_Install;
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("SEQ_6,1,0,OK,999,999,999," + Robot_Data + ",999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQ7:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("SEQ_7,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQTOSS:
                        if (ObjectList.Robot.Send("SEQ_TOSS,1,0,NG,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.DY1_0:
                        Robot_Data =    GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                        GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                        GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                        GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U2];

                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("DY1_0,1,0,OK,"+Robot_Data+",999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.DY1_1:
                        if (ObjectList.Robot.Send("DY1_1,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.DY1_2:
                        if (ObjectList.Robot.Send("DY1_2,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.DY1_3:
                        if (ObjectList.Robot.Send("DY1_3,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.ST1_0:
                        Robot_Data =    GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U2];

                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        //ObjectList.Robot.Send("ST1_0,1,0,OK,999,999,999," + Robot_Data + ",999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END")
                        if (ObjectList.Robot.Send("ST1_0,1,0,OK,"+Robot_Data+",999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.ST1_1:
                        if (ObjectList.Robot.Send("ST1_1,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.ST1_2:
                        if (ObjectList.Robot.Send("ST1_2,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.GRR1:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U2];
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("GRR_1,1,0,OK," + Robot_Data + ",999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.GRR2:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("GRR_2,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.GRR3:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("GRR_3,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.GRR4:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_U2];
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("GRR_4,1,0,OK,999," + Robot_Data + ",999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.GRR5:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U2] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z3] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U3] + "_1_0_0_0_0_0_0";
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("GRR_5,1,0,OK,999,999," + Robot_Data + ",999.99|999.99,999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;


                }
            }
            else
            {
                if(!ObjectList.Robot.CheckConnectionPing())
                {
                    GlobalVariable.AlarmTrigger(ECode.Robot_Communication_Error, true, 0);
                }
                GlobalVariable.AlarmTrigger(ECode.Robot_Alarm_Error, true, 0);
            }
            return false;
        }

        public static void Robot_SEQ3_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("SQ3,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
        }

        public static void Robot_Static_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("ST1_2,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
        }

        public static void Robot_GRR_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("GRR3,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
        }

        public static void Robot_Dynamic_Receive(string Robot_Response)
        {
            if (Robot_Response.Contains("DY1_2,0,1"))
            {
                int index = Robot_Response.IndexOf("DY1_2,0,1");
                string robot_receive = Robot_Response.Substring(index);
                string[] received_data = robot_receive.Split(',');
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
            }
            else
            {
                int index = Robot_Response.IndexOf("DY1_3,0,1");
                string robot_receive = Robot_Response.Substring(index);
                string[] received_data = robot_receive.Split(',');
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
            }
        }

        public static void Robot_SEQ4_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("SQ4,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
        }

        public static void Robot_SEQ5_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("SQ5,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];

            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.ICE_POS_X] = received_data[11];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.ICE_POS_Y] = received_data[12];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.ICE_POS_Z] = received_data[13];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.ICE_POS_Rx_Angle] = received_data[14];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.ICE_POS_Ry_Angle] = received_data[15];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.ICE_POS_Rz_Angle] = received_data[16];

            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.ICE_POS_X] = received_data[11];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.ICE_POS_Y] = received_data[12];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.ICE_POS_Z] = received_data[13];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.ICE_POS_Rx_Angle] = received_data[14];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.ICE_POS_Ry_Angle] = received_data[15];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.ICE_POS_Rz_Angle] = received_data[16];
        }

        public static void Robot_SEQ6_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("SQ6,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_Z_north] = received_data[5];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_Z_south] = received_data[6];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_X] = received_data[11];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_Y] = received_data[12];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_RX_W] = received_data[16];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_RY_V] = received_data[15];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_RZ_U] = received_data[14];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Peak_Snap_Force] = received_data[7];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.openFmag] = received_data[20];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.openTmag] = received_data[21];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.closeFmag] = received_data[22];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.closeTmag] = received_data[23];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Max_X] = received_data[25];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Max_Y] = received_data[26];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Max_Z] = received_data[27];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Max_Tx] = received_data[28];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Max_Ty] = received_data[29];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Max_Tz] = received_data[30];

            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_Z_north] = received_data[5];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_Z_south] = received_data[6];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_X] = received_data[11];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_Y] = received_data[12];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_RX_W] = received_data[16];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_RY_V] = received_data[15];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_RZ_U] = received_data[14];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Peak_Snap_Force] = received_data[7];
        }

        public static void Robot_GRR4_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("GRR4,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
        }

        public static bool Closed_Loop_Check(string[] Robot_Response, string[] CCD_Response)
        {
            double X = Convert.ToDouble(Robot_Response[(int)GlobalVariable.Data_Points.Point_X1]) - Convert.ToDouble(CCD_Response[(int)GlobalVariable.Data_Points.Point_X1]);
            double Y = Convert.ToDouble(Robot_Response[(int)GlobalVariable.Data_Points.Point_Y1]) - Convert.ToDouble(CCD_Response[(int)GlobalVariable.Data_Points.Point_Y1]);
            double U = Convert.ToDouble(Robot_Response[(int)GlobalVariable.Data_Points.Point_U1]) - Convert.ToDouble(CCD_Response[(int)GlobalVariable.Data_Points.Point_U1]);
            double V = Convert.ToDouble(Robot_Response[(int)GlobalVariable.Data_Points.Point_V1]) - Convert.ToDouble(CCD_Response[(int)GlobalVariable.Data_Points.Point_V1]);
            double W = Convert.ToDouble(Robot_Response[(int)GlobalVariable.Data_Points.Point_W1]) - Convert.ToDouble(CCD_Response[(int)GlobalVariable.Data_Points.Point_W1]);
            if (GlobalVariable.Closed_Loop_Lower_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_X] < X && GlobalVariable.Closed_Loop_Upper_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_X] > X &&
                GlobalVariable.Closed_Loop_Lower_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_Y] < Y && GlobalVariable.Closed_Loop_Upper_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_Y] > Y &&
                GlobalVariable.Closed_Loop_Lower_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_U] < U && GlobalVariable.Closed_Loop_Upper_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_U] > U &&
                GlobalVariable.Closed_Loop_Lower_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_V] < V && GlobalVariable.Closed_Loop_Upper_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_V] > V &&
                GlobalVariable.Closed_Loop_Lower_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_W] < W && GlobalVariable.Closed_Loop_Upper_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_W] > W )// 0 - Lower Limit, 1- Upper Limit
            {
                return true;
            }
            return false;
        }


        /// <summary>
        /// Reset Robot Program to start SEQ from first
        /// </summary>
        /// <returns></returns>
        /// 
        public static bool RbtResetProgram()
        {
            try
            {
                Reset_Robot_IO();
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Robot", "", ex.Message, ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Robot Stop Program
        /// </summary>
        /// <returns></returns>
        public static bool RbtPauseProgram()
        {
            try
            {
                //GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.RBT_Opr_Right_Signl);
                //GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.RBT_Strt_Signl);
                //GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.RBT_EMG_Stp_Signl);
                //GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.RBT_Rst_Signl);
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Robot", "", ex.Message, ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Function to Start Robot
        /// </summary>
        /// <returns></returns>
        public static bool RbtStrtProgram()
        {
            try
            {
                //GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.RBT_Opr_Right_Signl);
                //GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.RBT_EMG_Stp_Signl);
                //GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.RBT_Rst_Signl);
                //GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.RBT_Strt_Signl);
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Robot", "", ex.Message, ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Used for Homing Robot
        /// </summary>
        /// <returns></returns>
        public static bool RobotHoming()
        {
            string _RobotCmd = string.Empty;
            string _RobotResult = string.Empty;

            try
            {
                //if (GlobalVariable.DI[(int)DIDO.EInput.GPO14_Rbt_In_Teach_Mode])
                //{
                //    Application.OpenForms[0].Invoke((MethodInvoker)delegate
                //    {
                //        MessageBox.Show("Check Robot is in Teach Mode.....", "Robot Connection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    });
                //    GlobalVariable.AlarmTrigger(DIDO.ECode.Robot_Mode_Error, true, 1);
                //    return false;
                //}
                //_RobotCmd = $"INITIALIZATION_MODE,1,0,Initialization_mode_Selected,1,999.999,999.999,999.999," +
                //                        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                ////_RobotResult = ObjectList.Robot.RobotSendandReceiveAsync(_RobotCmd, GlobalVariable.g_RobotretryCount).GetAwaiter().GetResult();
                //_RobotResult = ObjectList.Robot.RobotSendandReceivesync(_RobotCmd, GlobalVariable.g_RobotretryCount);

                //if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                //    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                //    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "INITIALIZATION_MODE")
                //{
                //    GlobalVariable.g_RobotResult = "1";
                //    GlobalVariable.LogSequence("Robot", "", "INITIALIZATION", "INITIALIZATION Completed");
                //}
                //else
                //{
                //    GlobalVariable.g_RobotResult = "0";
                //    GlobalVariable.LogSequence("Robot", "", "INITIALIZATION", "INITIALIZATION failed");
                //}

                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Robot", "", ex.Message, ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Used to Set Auto Mode
        /// </summary>
        /// <returns></returns>
        public static bool RobotAutoMode()
        {
            string _RobotCmd = string.Empty;
            string _RobotResult = string.Empty;
            int RoboSelectionMode;
            try
            {
                //if (GlobalVariable.DI[(int)DIDO.EInput.GPO14_Rbt_In_Teach_Mode])
                //{
                //    Application.OpenForms[0].Invoke((MethodInvoker)delegate
                //    {
                //        MessageBox.Show("Check Robot is in Teach Mode.....", "Robot Connection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    });
                //    GlobalVariable.AlarmTrigger(DIDO.ECode.Robot_Mode_Error, true, 1);
                //    return false;
                //}

                //if(GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
                //{
                //    RoboSelectionMode = 1;
                //}
                //else
                //{
                //    RoboSelectionMode = 0;
                //}

                //_RobotCmd = $"AUTO_MODE,1,0,Auto_mode_Selected,999.999,{RoboSelectionMode},999.999,999.999," +
                //        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                ////_RobotResult = ObjectList.Robot.RobotSendandReceiveAsync(_RobotCmd, GlobalVariable.g_RobotretryCount).GetAwaiter().GetResult();
                //_RobotResult = ObjectList.Robot.RobotSendandReceivesync(_RobotCmd, GlobalVariable.g_RobotretryCount, false, true);

                //if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "AUTO_MODE")
                //{
                //    GlobalVariable.LogSequence("Robot", "", "AUTOMODE", "AUTOMODE Completed");
                //}
                //else
                //{
                //    GlobalVariable.LogSequence("Robot", "", "AUTOMODE", "AUTOMODE failed");
                //}

                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Robot", "", ex.Message, ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Used to Set Calibration Mode
        /// </summary>
        /// <returns></returns>
        public static bool RobotCalibMode()
        {
            string _RobotCmd = string.Empty;
            string _RobotResult = string.Empty;
            try
            {
                //if (GlobalVariable.DI[(int)DIDO.EInput.GPO14_Rbt_In_Teach_Mode])
                //{
                //    Application.OpenForms[0].Invoke((MethodInvoker)delegate
                //    {
                //        MessageBox.Show("Check Robot is in Teach Mode.....", "Robot Connection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    });
                //    GlobalVariable.AlarmTrigger(DIDO.ECode.Robot_Mode_Error, true, 1);
                //    return false;
                //}

                //_RobotCmd = $"CALIBRATION_MODE,1,0,Calibration_mode_Selected,999.999,999.999,999.999,999.999," +
                //        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                ////_RobotResult = ObjectList.Robot.RobotSendandReceiveAsync(_RobotCmd, GlobalVariable.g_RobotretryCount).GetAwaiter().GetResult();
                //_RobotResult = ObjectList.Robot.RobotSendandReceivesync(_RobotCmd, GlobalVariable.g_RobotretryCount, false, true);

                //if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "CALIBRATION_MODE")
                //{
                //    GlobalVariable.LogSequence("Robot", "", "CALIBMODE", "Calibration Mode Completed");
                //}
                //else
                //{
                //    GlobalVariable.LogSequence("Robot", "", "CALIBMODE", "Calibration Mode failed");
                //}

                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Robot", "", ex.Message, ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Used to set Speed, PickDelay & PlaceDelay for Robot
        /// </summary>
        /// <returns></returns>
        public static bool RobotReceipeMode()
        {
            string _RobotCmd = string.Empty;
            string _RobotResult = string.Empty;
            string _RobotErr = string.Empty;
            try
            {
                //if (GlobalVariable.DI[(int)DIDO.EInput.GPO14_Rbt_In_Teach_Mode])
                //{
                //    Application.OpenForms[0].Invoke((MethodInvoker)delegate
                //    {
                //        MessageBox.Show("Check Robot is in Teach Mode.....", "Robot Connection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    });
                //    GlobalVariable.AlarmTrigger(DIDO.ECode.Robot_Mode_Error, true, 1);
                //    return false;
                //}

                //_RobotCmd = $"RECIPE_MODE,1,0,Recipe_mode_Selected,999.999,999.999,999.999,999.999," +
                //        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                ////_RobotCmd = $"RECIPE_MODE,1,0,Recipe_mode_Selected,{GlobalVariable.Recipe_RoboSpeed}," +
                ////    $"{GlobalVariable.Recipe_RoboPickDelay},{GlobalVariable.Recipe_RoboplaceDelay},999.999," +
                ////        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                ////_RobotResult = ObjectList.Robot.RobotSendandReceiveAsync(_RobotCmd, GlobalVariable.g_RobotretryCount).GetAwaiter().GetResult();
                //_RobotResult = ObjectList.Robot.RobotSendandReceivesync(_RobotCmd, GlobalVariable.g_RobotretryCount, false, true);
                //_RobotErr = ObjectList.RobotErr.Receive(600001);

                //_RobotCmd = $"{GlobalVariable.Recipe_RoboSpeed},1,1,999.999,999.999,999.999,999.999,999.999," +
                //        $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                ////_RobotCmd = $"{GlobalVariable.Recipe_RoboSpeed}," +
                ////    $"{GlobalVariable.Recipe_RoboPickDelay},{GlobalVariable.Recipe_RoboplaceDelay},999.999," +
                ////        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                //_RobotResult = ObjectList.Robot.RobotSendandReceivesync(_RobotCmd, GlobalVariable.g_RobotretryCount);
                //_RobotErr = ObjectList.RobotErr.Receive(600001);

                //if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "RECIPE_MODE")
                //{
                //    GlobalVariable.LogSequence("Robot", "", "RECIPEMODE", "Recipe Mode Completed");
                //}
                //else
                //{
                //    GlobalVariable.LogSequence("Robot", "", "RECIPEMODE", "Recipe Mode failed");
                //}

                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Robot", "", ex.Message, ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Rejection Method for Robot
        /// </summary>
        /// <returns></returns>
        public static bool RobotTossingSeq()
        {
            string _RobotCmd = string.Empty;
            string _RobotResult = string.Empty;
            string _RobotErr = string.Empty;
            try
            {
                //_RobotCmd = $"SEQ_TOSS,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                //                    "$\"{DateTime.Now.ToString(\"dd/MM/yyyy_HH:mm:ss:ffff\")},IN,END";

                ////_RobotResult = ObjectList.Robot.RobotSendandReceiveAsync(_RobotCmd, GlobalVariable.g_RobotretryCount).GetAwaiter().GetResult();
                //_RobotResult = ObjectList.Robot.RobotSendandReceivesync(_RobotCmd, GlobalVariable.g_RobotretryCount);
                //_RobotErr = ObjectList.RobotErr.Receive(600001);

                //if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                //    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                //    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "SEQ_TOSS")
                //{
                //    GlobalVariable.g_RobotResult = "1";
                //    GlobalVariable.LogSequence("Robot", "", "Tossing Seq", "Tossing Sequence Completed");
                //}
                //else
                //{
                //    GlobalVariable.g_RobotResult = "0";
                //    GlobalVariable.LogSequence("Robot", "", "Tossing Seq", "Tossing Sequence failed");
                //}

                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Robot", "", ex.Message, ex.ToString());
                return false;
            }
        }
    }
}