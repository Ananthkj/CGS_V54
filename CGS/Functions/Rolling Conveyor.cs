//using Advantech;
using DynamicCylinders;
using ExceptionLib;
using IO_Stepper;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
//using System.Windows.Forms;
using static DIO.DIDO;
using Master;
using System.Windows.Forms;
using Master.CommonClass;
using UI.UI_Forms;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace CGS.Functions
{
    public class Rolling_Conveyor
    {

        private static CancellationTokenSource _cts;
        public static int iRollingConStep = 10;
        public static string StationName = "";
        public static string ModuleName = "AutoSequence";
        public static bool Rolling_Sequence_Start = false;
        public static bool Rolling_Sequence_Toss = false;
        public static int No_of_Times_Rolling = 3;
        public static int Rolling_Current_No = 0;
        public static Stopwatch SW_Exit_Timeout = new Stopwatch();
        public static double Rolling_X_Time = 0;
        public static double Rolling_Y_Time = 0;
        public static void Start_RollingConvSeq()
        {
            Rolling_Sequence_Start = false;
            Rolling_Sequence_Toss = false;
            _cts = new CancellationTokenSource();
            iRollingConStep = 100;
            Task.Run(() => RollingConvSeq(_cts.Token));
        }

        public static void Stop_RollingConvSeq()
        {
            _cts?.Cancel();
            if (_cts != null)
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = null;
            }
        }


        #region Rolling Conv Autoseq
        public static async Task RollingConvSeq(CancellationToken ct)
        {
            try
            {
                StationName = "RollingConveyor";
                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(10);
                    //if (!GlobalVariable.b_gPause)
                    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                        switch (iRollingConStep)
                        {
                            #region Rolling conveyor stopper cylinder extend
                            case 100:
                                if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Stp_Cyl_Down])
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 100: Rolling conveyor stopper cylinder extend", "");
                                    #endregion
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                    {
                                        #region Error Log
                                        await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 100: Rolling conveyor stopper cylinder extend Timeout", "");
                                        #endregion
                                        //GlobalVariable.AlarmTrigger(ECode.UnloadingConvStopperCyl_Up_Timeout_Error, true, 0);
                                        break;
                                    }
                                }
                                iRollingConStep = 200;
                                break;
                            #endregion

                            #region Waiting for Pallet Input
                            case 200:
                                if (Rolling_Sequence_Start || Rolling_Sequence_Toss)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.RunningLog, ModuleName, StationName, "Step 200: Rolling sequence started", "");
                                    #endregion
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].MoveForward();
                                    SW_Exit_Timeout.Restart();
                                    iRollingConStep = 300;
                                }
                                if(Working_Conveyor.Working_Conv_Seq_Start || Working_Conveyor.Working_Conv_Seq_Toss || Loading_Conveyor.Loading_Conv_Seq_Start)
                                {
                                    if (!SW_Cycle_Time.IsRunning)
                                    {
                                        SW_Cycle_Time.Restart();
                                    }
                                }
                                else if(!Working_Conveyor.Working_Conv_Seq_Start && !Working_Conveyor.Working_Conv_Seq_Toss && !Loading_Conveyor.Loading_Conv_Seq_Start)
                                {
                                    if(SW_Cycle_Time.IsRunning)
                                    {
                                        SW_Cycle_Time.Stop();
                                    }
                                }
                                break;
                            #endregion

                            #region Check whether pallet reaches rolling conveyor and stop the rolling conveyor 
                            case 300:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen] && GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Ent_Pres_Sen]) //Need to check any feedback to be validated
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 300: Stopped Rolling Conveyor", "");
                                        #endregion
                                        await Task.Delay(200);
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                                        if (GlobalVariable.Roller_Bypass || Rolling_Sequence_Toss)
                                        {
                                            iRollingConStep = 1800;
                                        }
                                        else
                                        {
                                            Start_Acquisition_X = false;
                                            Start_Acquisition_Y = false;
                                            Roll_Force_X.Clear();
                                            Roll_Force_Y.Clear();
                                            SW_Exit_Timeout.Restart();
                                            iRollingConStep = 400;
                                        }
                                    }
                                    else if (SW_Exit_Timeout.ElapsedMilliseconds > 5000)
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, "Rolling Conveyor");
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                                        iRollingConStep = 200;
                                    }
                                }
                                else
                                {
                                    await Task.Delay(3000);
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 300: Stopped Rolling Conveyor", "");
                                    #endregion
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                                    iRollingConStep = 400; 
                                    if (GlobalVariable.Roller_Bypass || Rolling_Sequence_Toss)
                                    {
                                        iRollingConStep = 1800;
                                    }
                                }
                                break;
                            #endregion

                            #region Rolling conveyor lifter cylinder extend
                            case 400:
                                if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen] || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)// Need to check any feedback to be validated
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 400: Rolling conveyor lifter cylinder extend", "");
                                    #endregion
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Pallet_Lifting_cylinder].Cylinder_Extend())
                                    {
                                        #region Error Log
                                        await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 400: Rolling conveyor lifter cylinder extend Timeout", "");
                                        #endregion
                                        //GlobalVariable.AlarmTrigger(ECode.Rolling_Conveyor_Lift_Cyl_Up_Timeout_Error, true, 0);
                                        break;
                                    }
                                    iRollingConStep = 500;
                                }
                                break;
                            #endregion

                            #region Rolling conveyor clamping cylinder extend
                            case 500:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 500: Rolling conveyor clamping cylinder extend", "");
                                #endregion
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Clamp_Cylinder].Cylinder_Extend())
                                    {
                                        #region Error Log
                                        await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 500: Rolling conveyor clamping cylinder extend Timeout", "");
                                        #endregion
                                        //GlobalVariable.AlarmTrigger(ECode.Rolling_Conv_Pall_Pos_Cyl_clamp_Timeout_Error, true, 0);
                                        break;
                                    }
                                    iRollingConStep = 550;
                                }
                                else
                                {
                                    if (GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Pressure_Maintaining_Cylinder_Positioning_Up) &&
                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rolling_Conveyor_Pressure_Maintaining_Cylinder_Positioning_Down))
                                    {
                                        iRollingConStep = 550;
                                    }
                                }
                                break;
                            #endregion

                            #region Rolling conveyor Rotary cylinder retract
                            case 550:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 550: Rolling conveyor rotary cylinder retract", "");
                                #endregion
                                if (GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Stopper_Cylinder_Down) &&
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rolling_Conveyor_Stopper_Cylinder_Up) &&
                                    !Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Rotary_Cylinder].Cylinder_Retract())
                                {
                                    #region Error Log
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 550: Rolling conveyor rotary cylinder extend Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.Rolling_Conv_Pall_Pos_Cyl_clamp_Timeout_Error, true, 0);
                                    break;
                                }
                                iRollingConStep = 600;
                                break;
                            #endregion

                            #region Rolling Y Servo Moves to Pressing Position
                            case 600:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: Rolling Y Servo Moves to Pressing Position", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.Receipe_Pressing_Y[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_Pressing_YVel[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_Pressing_YAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_Pressing_YDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], 50000))
                                {
                                    iRollingConStep = 650;
                                }
                                else
                                {
                                    if (GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_Y.ToString());
                                }
                                //IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.UnLoadingConveyor].Forward();
                                break;
                            #endregion

                            #region Rolling Z Servo Moves Down
                            case 650:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 650:  Rolling Z Servo Moves Down", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Z.Move_Abs(GlobalVariable.Receipe_Pressing_Z[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_Pressing_ZVel[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_Pressing_ZAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_Pressing_ZDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], 50000))
                                {
                                    Rolling_Current_No = 0;
                                    iRollingConStep = 700;
                                    Start_Loadcell_DAQ();
                                    SW_Exit_Timeout.Restart();
                                }
                                else
                                {
                                    if (GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_Z.ToString());
                                }
                                break;
                            #endregion

                            #region Rolling X Servo Moves Forward
                            case 700:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 700: Rolling X Servo Moves Forward", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.Receipe_Pressing_X[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_Pressing_XVel[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_Pressing_XAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_Pressing_XDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], 50000))
                                {
                                    iRollingConStep = 750;
                                    //await Task.Delay(100);
                                }
                                else
                                {
                                    if (GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_X.ToString());
                                }
                                break;
                            #endregion

                            #region Rolling X Servo Moves Backward
                            case 750:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 750: Rolling X Servo Moves Backward", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.Receipe_Pressing_X[(int)GlobalVariable.Rolling_Pos.Rolling_X_Reverse], GlobalVariable.Receipe_Pressing_XVel[(int)GlobalVariable.Rolling_Pos.Rolling_X_Reverse], GlobalVariable.Receipe_Pressing_XAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Reverse], GlobalVariable.Receipe_Pressing_XDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Reverse], 50000))
                                {
                                    Rolling_Current_No++;
                                    iRollingConStep = 800;
                                }
                                else
                                {
                                    if (GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_X.ToString());
                                }
                                break;
                            #endregion

                            #region Check No. of times rolling
                            case 800:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 800: No.of Times Rolled in X: " + Rolling_Current_No.ToString(), "");
                                #endregion
                                if (Rolling_Current_No >= No_of_Times_Rolling)
                                {
                                    Start_Acquisition_X = false;
                                    SW_Exit_Timeout.Stop();
                                    TimeSpan Ts = SW_Exit_Timeout.Elapsed;
                                    Rolling_X_Time = Math.Round(Ts.TotalSeconds, 2);
                                    iRollingConStep = 900;
                                }
                                else
                                {
                                    Start_Acquisition_X = true;
                                    iRollingConStep = 700;
                                }
                                break;
                            #endregion

                            #region Rolling X Servo Moves to Pressing Position
                            case 900:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 900:  Rolling X Servo Moves to Pressing Position", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.Receipe_Pressing_X[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_Pressing_XVel[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_Pressing_XAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_Pressing_XDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], 50000))
                                {
                                    iRollingConStep = 1000;
                                }
                                else
                                {
                                    if (GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_X.ToString());
                                }
                                break;
                            #endregion

                            #region Rolling Z Servo Moves Up
                            case 1000:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000:  Rolling Z Servo Moves Up", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Z.Move_Abs(GlobalVariable.Receipe_Pressing_Z[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_ZVel[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_ZAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_ZDeAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], 50000))
                                {
                                    Rolling_Current_No = 0;
                                    iRollingConStep = 1050;
                                }
                                else
                                {
                                    if (GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_Z.ToString());
                                }
                                break;
                            #endregion

                            #region Rolling Conveyor Pressure maintaining rotary cylinder rotates to 90 deg
                            case 1050:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1050: Rolling Conveyor Pressure maintaining rotary cylinder rotates to 90 deg", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Rotary_Cylinder].Cylinder_Extend())
                                {
                                    #region Error Log
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1050: Rolling Conveyor rotary cylinder extend Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.Rolling_Conveyor_Rotary_Cyl_FW_Timeout_Error, true, 0);
                                    break;
                                }
                                iRollingConStep = 1100;
                                break;
                            #endregion

                            #region Rolling Z Servo Moves Down
                            case 1100:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1100:  Rolling Z Servo Moves Down", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Z.Move_Abs(GlobalVariable.Receipe_Pressing_Z[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_Pressing_ZVel[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_Pressing_ZAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_Pressing_ZDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], 50000))
                                {
                                    Rolling_Current_No = 0;
                                    iRollingConStep = 1200;
                                    SW_Exit_Timeout.Restart();
                                }
                                else
                                {
                                    if (GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_Z.ToString());
                                }
                                break;
                            #endregion

                            #region Rolling Y Servo Moves Forward
                            case 1200:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1200: Rolling Y Servo Moves Forward", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.Receipe_Pressing_Y[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_Pressing_YVel[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_Pressing_YAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_Pressing_YDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], 50000))
                                {
                                    iRollingConStep = 1250;
                                }
                                else
                                {
                                    if (GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_Y.ToString());
                                }
                                break;
                            #endregion

                            #region Rolling Y Servo Moves Backward
                            case 1250:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1250: Rolling Y Servo Moves Backward", "");
                                #endregion
                                //await Task.Delay(100);
                                if (ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.Receipe_Pressing_Y[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Reverse], GlobalVariable.Receipe_Pressing_YVel[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Reverse], GlobalVariable.Receipe_Pressing_YAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Reverse], GlobalVariable.Receipe_Pressing_YDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Reverse], 50000))
                                {
                                    Rolling_Current_No++;
                                    iRollingConStep = 1300;
                                }
                                else
                                {
                                    if (GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_Y.ToString());
                                }
                                break;
                            #endregion

                            #region Check No. of times rolling
                            case 1300:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1300: No.of Times Rolled in Y: " + Rolling_Current_No.ToString(), "");
                                #endregion
                                if (Rolling_Current_No >= No_of_Times_Rolling)
                                {
                                    iRollingConStep = 1400;
                                    Start_Acquisition_Y = false;
                                    SW_Exit_Timeout.Stop();
                                    TimeSpan Ts = SW_Exit_Timeout.Elapsed;
                                    Rolling_Y_Time = Math.Round(Ts.TotalSeconds, 2);
                                    Stop_Loadcell_DAQ();
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Min_Roll_Force_X]=Roll_Force_X.Min().ToString("F3");
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Max_Roll_Force_X] = Roll_Force_X.Max().ToString("F3");
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Average_Roll_Force_X] = Roll_Force_X.Average().ToString("F3");
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Min_Roll_Force_Y] = Roll_Force_Y.Min().ToString("F3");
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Max_Roll_Force_Y] = Roll_Force_Y.Max().ToString("F3");
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Average_Roll_Force_Y] = Roll_Force_Y.Average().ToString("F3");
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Roll_Time_X] = Rolling_X_Time.ToString();
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Roll_Time_Y] = Rolling_Y_Time.ToString();
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Roll_Distance_X] = Math.Abs(GlobalVariable.Receipe_Pressing_X[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward] - GlobalVariable.Receipe_Pressing_X[(int)GlobalVariable.Rolling_Pos.Rolling_X_Reverse]).ToString();
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Roll_Distance_Y] = Math.Abs(GlobalVariable.Receipe_Pressing_Y[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward] - GlobalVariable.Receipe_Pressing_Y[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Reverse]).ToString(); 
                                    
                                    GlobalVariable.Rolling_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Min_Roll_Force_X] = Roll_Force_X.Min().ToString("F3");
                                    GlobalVariable.Rolling_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Max_Roll_Force_X] = Roll_Force_X.Max().ToString("F3");
                                    GlobalVariable.Rolling_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Average_Roll_Force_X] = Roll_Force_X.Average().ToString("F3");
                                    GlobalVariable.Rolling_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Min_Roll_Force_Y] = Roll_Force_Y.Min().ToString("F3");
                                    GlobalVariable.Rolling_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Max_Roll_Force_Y] = Roll_Force_Y.Max().ToString("F3");
                                    GlobalVariable.Rolling_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Average_Roll_Force_Y] = Roll_Force_Y.Average().ToString("F3");
                                    GlobalVariable.Rolling_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Roll_Time_X] = Rolling_X_Time.ToString();
                                    GlobalVariable.Rolling_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Roll_Time_Y] = Rolling_Y_Time.ToString();
                                    GlobalVariable.Rolling_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Roll_Distance_X] = Math.Abs(GlobalVariable.Receipe_Pressing_X[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward] - GlobalVariable.Receipe_Pressing_X[(int)GlobalVariable.Rolling_Pos.Rolling_X_Reverse]).ToString();
                                    GlobalVariable.Rolling_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Roll_Distance_Y] = Math.Abs(GlobalVariable.Receipe_Pressing_Y[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward] - GlobalVariable.Receipe_Pressing_Y[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Reverse]).ToString();

                                }
                                else
                                {
                                    Start_Acquisition_Y = true;
                                    iRollingConStep = 1200;
                                }
                                break;
                            #endregion

                            #region Rolling Y Servo Moves to Safe Position
                            case 1400:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1400: Rolling X and Y Servo Moves to Safe Position", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.Receipe_Pressing_Y[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_YVel[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_YAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_YDeAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], 50000))
                                {
                                    iRollingConStep = 1450;
                                }
                                else
                                {
                                    if (GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_Y.ToString());
                                }
                                break;
                            #endregion

                            #region Rolling Z Servo Moves Up
                            case 1450:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1500:  Rolling Z Servo Moves Up", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Z.Move_Abs(GlobalVariable.Receipe_Pressing_Z[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_ZVel[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_ZAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_ZDeAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], 50000))
                                {
                                    Rolling_Current_No = 0;
                                    iRollingConStep = 1500;
                                }
                                else
                                {
                                    if (GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_Y.ToString());
                                }
                                break;
                            #endregion

                            #region Rolling Conveyor rotary cylinder rotates to home and Rolling X Servo Moves to Safe Position
                            case 1500:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1500: Rolling X Servo Moves to Safe Position", "");
                                #endregion
                                if (GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Pressure_Maintaining_Rotatory_Cylinder_Home) &&
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rolling_Conveyor_Pressure_Maintaining_Rotatory_Cylinder_Working))
                                {
                                    iRollingConStep = 1550;
                                    break;
                                }
                                break;
                            #endregion

                            #region Rolling Conveyor Pressure maintaining rotary cylinder rotates to home
                            case 1550:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1550: Rolling Conveyor Pressure maintaining rotary cylinder retract", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Rotary_Cylinder].Cylinder_Retract())
                                {
                                    #region Error Log
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1500: Rolling Conveyor Pressure maintaining rotary cylinder retract Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.Rolling_Conveyor_Rotary_Cyl_BW_Timeout_Error, true, 0);
                                    break;
                                }
                                iRollingConStep = 1600;
                                break;
                            #endregion

                            #region Rolling conveyor clamping cylinder retract
                            case 1600:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1600: Rolling conveyor clamping cylinder retract", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Clamp_Cylinder].Cylinder_Retract())
                                {
                                    #region Error Log
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1600: Rolling conveyor clamping cylinder retract Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.Rolling_Conv_Pall_Pos_Cyl_Unclamp_Timeout_Error, true, 0);
                                    break;
                                }
                                iRollingConStep = 1700;
                                break;
                            #endregion

                            #region Rolling conveyor lifter cylinder retract
                            case 1700:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1700: Rolling conveyor lifter cylinder retract", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Pallet_Lifting_cylinder].Cylinder_Retract())
                                {
                                    #region Error Log
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1700: Rolling conveyor lifter cylinder retract Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.Rolling_Conveyor_Lift_Cyl_Down_Timeout_Error, true, 0);
                                    break;
                                }
                                SW_Exit_Timeout.Restart();
                                iRollingConStep = 1800;
                                break;
                            #endregion

                            #region Check any pallet is in exit station for confirming to move pallet from rolling conveyor to exit station
                            case 1800:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1800: Check any pallet is in exit station for confirming to move pallet from rolling conveyor to exit station", "");
                                #endregion
                                if (!GlobalVariable.DI[(int)EInput.Rolling_Conv_Exit_Sen])
                                {
                                    iRollingConStep = 1900;
                                    break;
                                }
                                else if (SW_Exit_Timeout.ElapsedMilliseconds > 5000)
                                {
                                    MessageBox.Show("Remove the pallet from Exit station and Press Ok", "Warning", MessageBoxButtons.OK);
                                    iRollingConStep = 1800;
                                }
                                break;
                            #endregion

                            #region Rolling conveyor stopper cylinder retract
                            case 1900:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1900: Rolling conveyor stopper cylinder retract", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Retract())
                                {
                                    #region Error Log
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1900: Rolling conveyor stopper cylinder retract Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.UnloadingConvStopperCyl_Dn_Timeout_Error, true, 0);
                                    break;
                                }
                                if (!Rolling_Sequence_Toss && !GlobalVariable.Roller_Bypass)
                                {
                                    if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                    {
                                        if (Roll_Force_X.Min() < GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Min_Limit] ||
                                           Roll_Force_Y.Min() < GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Min_Limit])
                                        {
                                            GlobalVariable.AlarmTrigger(ECode.Loadcell_Minimum_Limit_Reached, true, 0);
                                        }
                                        if (Roll_Force_X.Max() > GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Max_Limit] ||
                                           Roll_Force_Y.Max() > GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Max_Limit])
                                        {
                                            GlobalVariable.AlarmTrigger(ECode.Loadcell_Maximum_Limit_Reached, true, 0);
                                        }
                                    }
                                }
                                iRollingConStep = 2000;
                                break;
                            #endregion

                            #region Rolling conveyor start
                            case 2000:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 2000: Rolling conveyor start", "");
                                #endregion
                                //ObjectList.RollingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].DeAcc);
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].MoveForward();
                                iRollingConStep = 2100;
                                break;
                            #endregion

                            #region Stop rolling conveyor based on rolling conveyor pallet inplace sensor
                            case 2100:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (!GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen])//check working conveyor entry sensor need to be add in interlock
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2100: Stop rolling conveyor based on rolling conveyor pallet inplace sensor", "");
                                        #endregion
                                        //ObjectList.RollingConveyor.StopJog();
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                                        if (Rolling_Sequence_Toss)
                                        {
                                            GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.LH_OK_light_Ind);
                                            GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.LH_NG_light_Ind);
                                            GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Machine_Pass_fail] = "0";
                                            GlobalVariable.Rolling_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Machine_Pass_fail] = "0";
                                            GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Result] = "NG";
                                            //GlobalVariable.dGlobal_Reject_count += 1;
                                        }
                                        else
                                        {
                                            GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.LH_OK_light_Ind);
                                            GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.LH_NG_light_Ind);
                                            GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Machine_Pass_fail] = "1";
                                            GlobalVariable.Rolling_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Machine_Pass_fail] = "1";
                                            GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Result] = "OK";
                                            GlobalVariable.dGlobal_Pass_count += 1;
                                        }
                                        Update_Cycle_Time(); 
                                        GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.CycleTime]= GlobalVariable.dGlobal_Cycle_time.ToString();
                                        GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.End_Time] = DateTime.Now.ToString("dd-MM-yyyy HH:mm");
                                        GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Vendor_SW_Version] = "TEAL V1.0";
                                        GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Mode_Selection] = GlobalVariable.g_bMachineMode.ToString();
                                        if (GlobalVariable.Rolling_Product_Info.Result != "TOSS")
                                        {
                                            if(GlobalVariable.OperationMode.Production == GlobalVariable.g_bMachineMode)
                                                ObjectList.Production_Log.Log(ProductionLog(GlobalVariable.Rolling_Production_Log));
                                            else if(GlobalVariable.OperationMode.CPK == GlobalVariable.g_bMachineMode)
                                                ObjectList.CPK_Log.Log_FilePath("CPK",ProductionLog(GlobalVariable.Rolling_Production_Log));
                                            if (GlobalVariable.HomeScreen_Production.Count < 32)
                                            {
                                                GlobalVariable.HomeScreen_Production.Insert(0, (string[])GlobalVariable.Rolling_Production_Log.Clone());
                                            }
                                            else
                                            {
                                                GlobalVariable.HomeScreen_Production.RemoveAt(GlobalVariable.HomeScreen_Production.Count-1);
                                                GlobalVariable.HomeScreen_Production.Insert(0, (string[])GlobalVariable.Rolling_Production_Log.Clone());
                                            }
                                            HomeScreen.UITrigger.UpdateProduction = true;
                                            if (GlobalVariable.OperationMode.Production == GlobalVariable.g_bMachineMode)
                                                ObjectList.PDCA_Log.Log(Production_PDCA_Log(GlobalVariable.Rolling_PDCA_Log));
                                        }
                                        GlobalVariable.Rolling_Product_Info.Clear();
                                        iRollingConStep = 2200;
                                    }
                                }
                                else
                                {
                                    await Task.Delay(1500);
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2100: Stop rolling conveyor based on rolling conveyor pallet inplace sensor", "");
                                    #endregion
                                    //ObjectList.RollingConveyor.StopJog();
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                                    GlobalVariable.dGlobal_Pass_count += 1;
                                    iRollingConStep = 2200;
                                    Update_Cycle_Time();
                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.LH_OK_light_Ind);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.LH_NG_light_Ind);
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.CycleTime] = GlobalVariable.dGlobal_Cycle_time.ToString();
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.End_Time] = DateTime.Now.ToString("dd-MM-yyyy HH:mm");
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Vendor_SW_Version] = "TEAL V1.0";
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Result] = "OK";
                                    GlobalVariable.Rolling_Production_Log[(int)GlobalVariable.Production_Log.Mode_Selection] = GlobalVariable.g_bMachineMode.ToString();
                                    ObjectList.Production_Log.Log(ProductionLog(GlobalVariable.Rolling_Production_Log));
                                    if (GlobalVariable.HomeScreen_Production.Count < 32)
                                    {
                                        GlobalVariable.HomeScreen_Production.Insert(0, (string[])GlobalVariable.Rolling_Production_Log.Clone());
                                    }
                                    else
                                    {
                                        GlobalVariable.HomeScreen_Production.RemoveAt(GlobalVariable.HomeScreen_Production.Count-1);
                                        GlobalVariable.HomeScreen_Production.Insert(0, (string[])GlobalVariable.Rolling_Production_Log.Clone());
                                    }
                                    HomeScreen.UITrigger.UpdateProduction = true;
                                }
                                break;
                            #endregion

                            case 2200:
                                if (ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.Receipe_Pressing_X[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_XVel[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_XAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_XDeAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], 50000))
                                {
                                    Rolling_Sequence_Start = false;
                                    Rolling_Sequence_Toss = false;
                                    GlobalVariable.Rolling_Production_Log = new string[(int)Master.GlobalVariable.Production_Log.Result + 1];
                                    iRollingConStep = 100;
                                }
                                else
                                {
                                    if (GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_X.ToString());
                                }
                                break;
                        }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion

        public static Stopwatch SW_Cycle_Time = new Stopwatch();

        public static void Update_Cycle_Time()
        {
            if (!SW_Cycle_Time.IsRunning)
            {
                SW_Cycle_Time.Restart();
            }
            else
            {
                SW_Cycle_Time.Stop();
                TimeSpan Ts = SW_Cycle_Time.Elapsed;
                GlobalVariable.dGlobal_Cycle_time = Math.Round(Ts.TotalSeconds, 2);//SW_Cycle_Time.ElapsedMilliseconds / 1000;
                SW_Cycle_Time.Restart();
            }
        }

        public static string ProductionLog(string[] Production_Data)
        {
            string Production_log = string.Empty;

            for (int i = 0; i < (int)Master.GlobalVariable.Production_Log.Result+1; i++)
            {
                if (i > 0)
                    Production_log = Production_log + "," + Production_Data[i];
                else
                    Production_log = Production_Data[i];
            }
            return Production_log;
        }
        public static int attributes = 10;
        public static string Production_PDCA_Log(string[] Production_Data)
        {
            string Production_log = string.Empty;

            for (int i = 0; i < (int)SFC_PDCA.AE_Parameters.End; i++)
            {
                if (i < attributes)
                {
                    Production_log = Production_log + GlobalVariable.Rolling_Product_Info.WIP_SN + "@attr@" + GlobalVariable.Production_PDCA_Parameter[i] + "@" + Production_Data[i] + "@" + "\r\n";
                }
                else
                {
                    Production_log = Production_log + GlobalVariable.Rolling_Product_Info.WIP_SN + "@pdata@" + GlobalVariable.Production_PDCA_Parameter[i] + "@" + Production_Data[i] + "@" + GlobalVariable.Production_PDCA_Min[i] + "@" + GlobalVariable.Production_PDCA_Max[i] + "@" + GlobalVariable.Production_PDCA_Unit[i] + "\r\n";
                }
            }
            return Production_log;
        }


        private static CancellationTokenSource _cts_Loadcell_DAQ;

        public static void Start_Loadcell_DAQ()
        {
            GlobalVariable.ComObj.RefreshAISetup(true);
            _cts_Loadcell_DAQ = new CancellationTokenSource();
            Task.Run(() => Loadcell_DAQ(_cts_Loadcell_DAQ.Token));
        }

        public static void Stop_Loadcell_DAQ()
        {
            _cts_Loadcell_DAQ?.Cancel();
            if (_cts_Loadcell_DAQ != null)
            {
                _cts_Loadcell_DAQ?.Cancel();
                _cts_Loadcell_DAQ?.Dispose();
                _cts_Loadcell_DAQ = null;
            }
        }

        public static bool Start_Acquisition_X = false;
        public static List<double> Roll_Force_X = new List<double>();
        public static bool Start_Acquisition_Y = false;
        public static List<double> Roll_Force_Y = new List<double>();
        public static double Loadcell_X = 0;
        public static double Loadcell_Y = 0;
        public static async Task Loadcell_DAQ(CancellationToken ct)
        {
            while(!ct.IsCancellationRequested)
            {
                await Task.Delay(50);
                if(Start_Acquisition_X)
                {
                    Loadcell_X= /*(*/GlobalVariable.ComObj.RefreshAIvalues()[(int)DIO.DIDO.Analog_Input.AI0_Roller_Load_Cell] + ((GlobalVariable.ComObj.RefreshAIvalues()[(int)DIO.DIDO.Analog_Input.AI0_Roller_Load_Cell] * GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Offset]) + GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Interception]) /**((GlobalVariable.ComObj.RefreshAIvalues()[(int)DIO.DIDO.Analog_Input.AI0_Roller_Load_Cell] * 0.01) + 4.9)GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Offset]) + GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Interception]*/;
                    //if(Loadcell_X> GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Min_Limit]+0.1)
                    //Console.WriteLine(Loadcell_X);
                    Roll_Force_X.Add(Loadcell_X);
                }
                if(Start_Acquisition_Y)
                {
                    Loadcell_Y = /*(*/GlobalVariable.ComObj.RefreshAIvalues()[(int)DIO.DIDO.Analog_Input.AI0_Roller_Load_Cell] + ((GlobalVariable.ComObj.RefreshAIvalues()[(int)DIO.DIDO.Analog_Input.AI0_Roller_Load_Cell] * GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Offset]) + GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Interception]) /**((GlobalVariable.ComObj.RefreshAIvalues()[(int)DIO.DIDO.Analog_Input.AI0_Roller_Load_Cell] * 0.01) + 4.9)GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Offset]) + GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Interception]*/;
                    //if (Loadcell_Y > GlobalVariable.Load_Cell_Offset[(int)GlobalVariable.LoadCell_Offset.Min_Limit])
                    Roll_Force_Y.Add(Loadcell_Y);
                }
            }
        }

        #region Rolling Conv Autoseq old
        //public static async Task RollingConvSeq(CancellationToken ct)
        //{
        //    try
        //    {
        //        StationName = "RollingConveyor";
        //        while (!ct.IsCancellationRequested)
        //        {
        //            if (GlobalVariable.b_gPause)
        //            {
        //                return;
        //            }
        //            // await _semaphoreUnloading.WaitAsync();
        //            switch (iRollingConStep)
        //            {
        //                #region Initially Rolling conveyor stopper cylinder lift up condition	
        //                case 10:
        //                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Stp_Cyl_Down])
        //                    {
        //                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Extend();
        //                    }
        //                    //condtion to be checked by else loop
        //                    iRollingConStep = 20;
        //                    break;
        //                #endregion

        //                #region Rolling Conveyor motor begins to rotate	
        //                case 20:
        //                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Ent_Pres_Sen] || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                        {
        //                            await Task.Delay(iWorkConRotateSec);
        //                        }
        //                        else
        //                        {
        //                            ObjectList.RollingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].DeAcc);
        //                            //error code to be implemented
        //                        }
        //                        iRollingConStep = 30;
        //                    }
        //                    break;
        //                #endregion

        //                #region Once pallet is reaches working conveyor/lifting platform, Rolling Conveyor Pallet Inplace Sensor detect the pallet	
        //                case 30:
        //                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen])
        //                    {
        //                        iRollingConStep = 40;
        //                    }
        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        iRollingConStep = 40;
        //                    }
        //                    break;
        //                #endregion

        //                #region Rolling Conveyor motor stops.	
        //                case 40:
        //                    ObjectList.RollingConveyor.Stop();
        //                    iRollingConStep = 50;
        //                    break;
        //                #endregion

        //                #region  Pallet is lifted up with the help of lifter cylinder (lift-up module) 	
        //                case 50:
        //                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Press_maintain_lift_cyl_Down])
        //                    {
        //                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Pallet_Lifting_cylinder].Cylinder_Extend();
        //                    }
        //                    iRollingConStep = 60;
        //                    break;
        //                #endregion

        //                #region Rolling Conveyor Pallet Positioning Cylinder Clamp the pallet	
        //                case 60:

        //                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen])
        //                    {
        //                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Clamp_Cylinder].Cylinder_Extend();
        //                    }
        //                    iRollingConStep = 70;
        //                    break;
        //                #endregion

        //                #region Rolling conveyor BG Open Cylinder
        //                case 70:
        //                    if (GlobalVariable.DI[(int)DIO.DIDO.EInput.Rolling_Conv_Clamping_cyl_Up])
        //                    {
        //                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Clamp_Cylinder].Cylinder_Extend();
        //                        //Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Pall_Pos_Cylinder_Clamping].Cylinder_Extend();
        //                        iRollingConStep = 80;
        //                        break;
        //                    }
        //                    break;
        //                #endregion

        //                #region  Roller Module Z axis Servo moves down
        //                case 80:
        //                    ObjectList.RollingConveyor.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].DeAcc, 5000);
        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        iRollingConStep = 90;
        //                    }
        //                    break;
        //                #endregion

        //                #region Roller Rotary Cylinder Short Side
        //                //case 90:
        //                //    #region Feedback
        //                //    if (!GlobalVariable.DI[(int)DIO.DIDO.EInput.Rolling_Conv_Stp_Cyl_Down])
        //                //    {
        //                //        #region Sensor Feedback Error
        //                //        GlobalVariable.AlarmTrigger(ECode.Motion_Time_out_Error, true, 1);
        //                //        break;
        //                //        #endregion
        //                //    }
        //                //    #endregion
        //                //    #region Roller Module Z axis Servo moves down
        //                //    ObjectList.RollingConveyor.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].DeAcc, 5000);
        //                //    #endregion
        //                //    #region Next Case
        //                //    iWorkingConStep = 110;
        //                //    #endregion
        //                //    break;
        //                #endregion

        //                #region  Roller roll allong long side of CG(X-orientation 3 times) with the help  of Roller module
        //                case 90:
        //                    #region Action
        //                    ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc, 5000);
        //                    #endregion
        //                    #region Action
        //                    ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc, 5000);
        //                    #endregion
        //                    #region Action                                                     
        //                    ObjectList.RollingConveyor.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc, 5000);
        //                    #endregion
        //                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Press_maintain_lift_cyl_Down])
        //                    {
        //                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Clamp_Cylinder_Up);
        //                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Rotary_Cylinder_Working);
        //                        #region Action                                                     
        //                        ObjectList.RollingConveyor.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc, 5000);
        //                        #endregion
        //                        #region Action                                                     
        //                        ObjectList.RollingConveyor.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc, 5000);
        //                        #endregion
        //                        #region Action                                                     
        //                        ObjectList.RollingConveyor.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc, 5000);
        //                        #endregion
        //                    }
        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        #region Action
        //                        ObjectList.RollingConveyor.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc, 5000);
        //                        #endregion
        //                        #region Action
        //                        ObjectList.RollingConveyor.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc, 5000);
        //                        #endregion
        //                        #region Action                                                     
        //                        ObjectList.RollingConveyor.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc, 5000);
        //                        #endregion
        //                        if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Press_maintain_lift_cyl_Down])
        //                        {
        //                            GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Clamp_Cylinder_Up);
        //                            GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Rotary_Cylinder_Working);
        //                            #region Action                                                     
        //                            ObjectList.RollingConveyor.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc, 5000);
        //                            #endregion
        //                            #region Action                                                     
        //                            ObjectList.RollingConveyor.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc, 5000);
        //                            #endregion
        //                            #region Action                                                     
        //                            ObjectList.RollingConveyor.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc, 5000);
        //                            #endregion

        //                        }
        //                    }
        //                    #region Action
        //                    #region Next Case
        //                    iRollingConStep = 100;
        //                    #endregion
        //                    break;
        //                #endregion
        //                #region  Roller Module Z axis Servo moves UP
        //                case 100:
        //                    #region Action
        //                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Press_maintain_lift_cyl_Down])
        //                    {
        //                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Pallet_Lifting_cylinder_Up);

        //                    }
        //                    #endregion
        //                    #region Feedback
        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        #region Sensor Feedback Error
        //                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Pallet_Lifting_cylinder_Up);
        //                        break;
        //                        #endregion
        //                    }
        //                    #endregion
        //                    #region Next Case
        //                    iRollingConStep = 110;
        //                    #endregion
        //                    break;
        //                #endregion
        //                #region Roller roll along short side 
        //                case 110:
        //                    #region Action
        //                    ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc, 5000);
        //                    #endregion
        //                    #region Action
        //                    ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc, 5000);
        //                    #region Action
        //                    ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc, 5000);
        //                    #endregion
        //                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Press_maintain_rotary_cyl_Work])
        //                    {
        //                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Rotary_Cylinder_Home);
        //                        #region Action
        //                        ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc, 5000);
        //                        #endregion
        //                        #region Action
        //                        ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc, 5000);
        //                        #endregion
        //                        #region Action
        //                        ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc, 5000);
        //                        #endregion
        //                    }
        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        #region Action
        //                        ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc, 5000);
        //                        #endregion
        //                        #region Action
        //                        ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc, 5000);
        //                        #region Action
        //                        ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc, 5000);
        //                        #endregion
        //                        if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Press_maintain_rotary_cyl_Work])
        //                        {
        //                            GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Rotary_Cylinder_Home);
        //                            #region Action
        //                            ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc, 5000);
        //                            #endregion
        //                            #region Action
        //                            ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc, 5000);
        //                            #endregion
        //                            #region Action
        //                            ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.position, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc, 5000);
        //                            #endregion
        //                        }
        //                    }
        //                    #region Next Case
        //                    iRollingConStep = 120;
        //                    #endregion
        //                    break;
        //                #endregion
        //                #region Roller module move up to home position 
        //                case 120:

        //                    #region Action
        //                    if (GlobalVariable.DI[(int)DIO.DIDO.EInput.Rolling_Conv_Press_maintain_lift_cyl_Down])
        //                    {
        //                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Pallet_Lifting_cylinder_Up);
        //                    }
        //                    #endregion
        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Pallet_Lifting_cylinder_Up);
        //                    }
        //                    #endregion
        //                    #region Next Case
        //                    iRollingConStep = 130;
        //                    #endregion
        //                    break;
        //                #endregion
        //                #region  Rolling conveyor pallet position cylinder unclamp
        //                case 130:
        //                    #region Action
        //                    Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Clamp_Cylinder].Cylinder_Retract();
        //                    #endregion
        //                    #region Next Case
        //                    iRollingConStep = 140;
        //                    #endregion
        //                    break;
        //                #endregion
        //                #region Rolling Conveyor Pallet lifting Cylinder down
        //                case 140:
        //                    #region Interlock
        //                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Pallet_Lifting_cylinder_Down);
        //                    #endregion

        //                    #region next case
        //                    iRollingConStep = 150;
        //                    #endregion
        //                    break;
        //                #endregion
        //                #endregion
        //                #region  After pallet moves down stopper cylinder lift Down
        //                case 150:

        //                    if (GlobalVariable.DI[(int)DIO.DIDO.EInput.Rolling_Conv_Press_maintain_lift_cyl_Down])
        //                    {
        //                        #region Action

        //                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Stopper_Cylinder_Down);
        //                        #endregion
        //                    }

        //                    #endregion
        //                    #region Next Case
        //                    iRollingConStep = 190;
        //                    #endregion
        //                    break;
        //                #endregion

        //                #region Rolling conveyor motor start rotates and it moves to moves to unloading status
        //                case 160:

        //                    ObjectList.RollingConveyor.Jog(1, 50.00, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].Acc);

        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        ObjectList.RollingConveyor.Jog(1, 50.00, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].Acc);
        //                    }
        //                    iRollingConStep = 170;
        //                    break;
        //                #endregion

        //                #region Rolling Conveyor Exit Sensor detect the pallet	
        //                case 170:
        //                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen])
        //                    {
        //                        #region Next Case
        //                        iRollingConStep = 180;
        //                        #endregion
        //                    }
        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        #region Next Case
        //                        iRollingConStep = 180;
        //                        #endregion
        //                    }
        //                    break;
        //                #endregion

        //                #region Rolling conveyor stopper cylinder lift up	
        //                case 180:
        //                    #region
        //                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Stopper_Cylinder_Up);
        //                    #endregion
        //                    break;
        //                #endregion

        //                #region Rolling conveyor motor stops
        //                case 190:
        //                    #region
        //                    ObjectList.RollingConveyor.StopJog();
        //                    #endregion
        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        ObjectList.RollingConveyor.StopJog();
        //                    }
        //                    break;
        //                #endregion

        //                #region Check the Indication Light for Okay Or NG signal	
        //                case 200:
        //                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.RH_OK_light_Ind);
        //                    break;
        //                    #endregion
        //            }
        //        }

        //    }
        //    catch (Exception e)
        //    {
        //        throw;
        //    }
        //    finally
        //    {

        //    }
        //}
        #endregion
    }
}
