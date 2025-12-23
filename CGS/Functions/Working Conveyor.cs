//using Advantech;
using CylinderHelperLib;
using DynamicCylinders;
using ExceptionLib;
using IO_Stepper;
using Master.CommonClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static DIO.DIDO;
using static Master.GlobalVariable;
using Master;
using CGS.Robot;
using System.Diagnostics;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace CGS.Functions
{
    public class Working_Conveyor
    {
        private static CancellationTokenSource _cts;
        public static int iWorkingConStep = 50;
        public static string StationName = "";
        public static string ModuleName = "AutoSequence";
        public static bool Working_Conv_Seq_Start = false;
        public static bool Working_Conv_Seq_Toss = false;
        public static Stopwatch SW_Working_Timeout = new Stopwatch();
        public static void Start_WorkingConvSeq()
        {
            Working_Conv_Seq_Start = false;
            Working_Conv_Seq_Toss = false;
            _cts = new CancellationTokenSource();
            iWorkingConStep = 50;
            Task.Run(() => WorkingConvSeq(_cts.Token));
        }

        public static void Stop_WorkingConvSeq()
        {
            _cts?.Cancel();
            if (_cts != null)
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = null;
            }
        }

        public static async Task WorkingConvSeq(CancellationToken ct)
        {
            try
            {
                Dictionary<string, (dynamic Vision, string Command)> ccdCommands = new Dictionary<string, (dynamic Vision, string Command)>();
                StationName = "WorkingConveyor";
                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(10);
                    //if (!GlobalVariable.b_gPause)
                    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                        switch (iWorkingConStep)
                        {
                            case 50:
                                #region InterLock
                                if (GlobalVariable.DI[(int)EInput.Work_Conv_Stp_Cyl_Down])
                                #endregion
                                {
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 50: Initially Working conveyor stopper cylinder lift up condition", "");
                                    #endregion
                                    #region Action
                                    if(!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                    {
                                        break;
                                    }
                                    //{
                                    //    //GlobalVariable.AlarmTrigger(DIDO.ECode.LoadingConvStopperCyl_Up_Timeout_Error, true, 0);
                                    //}
                                    #endregion
                                }
                                iWorkingConStep = 100;
                                break;

                            #region Wait for input flag from Loading conveyor
                            case 100:
                                if (Working_Conv_Seq_Start || Working_Conv_Seq_Toss)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 100: Working conveyor sequence started", "");
                                    #endregion
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].MoveForward();
                                    SW_Working_Timeout.Restart();
                                    iWorkingConStep = 200;
                                }
                                break;
                            #endregion

                            #region Stop working conveyor based on working conveyor pallet inplace sensor
                            case 200:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Inp_Sen] && GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Ent_Pres_Sen])//check working conveyor entry sensor need to be add in interlock
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 200: Stop working conveyor based on pallet inplace sensor", "");
                                        #endregion
                                        //ObjectList.WorkingConveyor.StopJog();
                                        await Task.Delay(200);
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                        if (Working_Conv_Seq_Toss)
                                        {
                                            iWorkingConStep = 900;// If working conveyor pallet need to toss it directly goes to case where it check any pallet is available at rolling conveyor
                                        }
                                        else
                                        {
                                            iWorkingConStep = 300;
                                        }
                                    }
                                    else if (SW_Working_Timeout.ElapsedMilliseconds > 5000)
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, "Working Conveyor");
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                        iWorkingConStep = 100;
                                    }
                                }
                                else
                                {
                                    await Task.Delay(1500);
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 200: Stop working conveyor based on pallet inplace sensor", "");
                                    #endregion
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                    iWorkingConStep = 300;
                                }
                                break;
                            #endregion

                            #region Working conveyor Lifting cylinder extend
                            case 300:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Inp_Sen] && GlobalVariable.DI[(int)EInput.Load_Conv_Stp_Cyl_Up])//check working conveyor entry sensor need to be add in interlock
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 300: Working conveyor Lifting cylinder extend", "");
                                        #endregion
                                        if (!GlobalVariable.DI[(int)EInput.Work_Conv_CG_Open_Cyl_FW] && GlobalVariable.DI[(int)EInput.Work_Conv_CG_Open_Cyl_BW])
                                        {
                                            if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder].Cylinder_Extend())
                                            {
                                                #region Error Log
                                                await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 300: Lift Pallet Cylinder Extend Timeout", "");
                                                #endregion
                                                break;
                                                //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Lift_Cyl_Up_Timeout_Error, true, 0);
                                            }
                                            iWorkingConStep = 400;
                                            break;
                                        }
                                        else
                                        {
                                            CommonAlarmHandler.HandleError((int)ECode.Cyl_UnSafe_Extend, Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder.ToString());
                                            break;
                                        }
                                    }
                                }
                                else
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 300: Working conveyor Lifting cylinder extend", "");
                                    #endregion
                                    if (!GlobalVariable.DI[(int)EInput.Work_Conv_CG_Open_Cyl_FW] && GlobalVariable.DI[(int)EInput.Work_Conv_CG_Open_Cyl_BW])
                                    {
                                        if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder].Cylinder_Extend())
                                        {
                                            #region Error Log
                                            await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 300: Lift Pallet Cylinder Extend Timeout", "");
                                            #endregion
                                            break;
                                            //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Lift_Cyl_Up_Timeout_Error, true, 0);
                                        }
                                    }
                                    else
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.Cyl_UnSafe_Extend, Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder.ToString());
                                        break;
                                    }
                                    iWorkingConStep = 400;
                                }
                                break;
                            #endregion

                            #region Working conveyor pallet clamping for positioning
                            case 400:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 400: Working Conveyor Clamping Cylinder Extend", "");
                                #endregion
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Clamp_Cylinder].Cylinder_Extend())
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 400: Working Conveyor Clamping Cylinder Extend Timeout", "");
                                        #endregion
                                        break;
                                        //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Pos_Cyl_Clamp_Timeout_Error, true, 0);
                                    }
                                    iWorkingConStep = 450;
                                }
                                else
                                {
                                    if (GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Working_Conveyor_Clamping_Cylinder_Up) &&
                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Working_Conveyor_Clamping_Cylinder_Down))
                                    {
                                        iWorkingConStep = 500;
                                    }
                                }
                                break;
                            #endregion

                            #region Working conveyor pallet clamping for positioning
                            case 450:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 450: Working Conveyor CG Bottom Cylinder Extend", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Bottom_Cylinder].Cylinder_Extend())
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 450: Working Conveyor CG Bottom Cylinder Extend Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Pos_Cyl_Clamp_Timeout_Error, true, 0);
                                }
                                iWorkingConStep = 500;
                                break;
                            #endregion

                            #region Start CG Installation seq
                            case 500:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 500: Start CG Installation Seq", "");
                                #endregion
                                if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun 
                                    || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production 
                                    || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.CPK
                                    || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Dummy)
                                {
                                    if (!Robot_Bypass)
                                    {
                                        Robo_CG_Installation.CG_Sequence_Start = true;
                                    }
                                }
                                else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.GRR)
                                {
                                    if (!Robot_Bypass)
                                    {
                                        GRR_Robo_CG_Installation.CG_Sequence_Start = true;
                                    }
                                }
                                iWorkingConStep = 550;
                                break;
                            #endregion

                            #region Working Conveyor stopper cylinder retract
                            case 550:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 550: Working Conveyor Stopper Cylinder retract", "");
                                #endregion
                                //if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.CPK)
                                //{
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Retract())
                                {
                                    #region Error Log
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 300: Lift Pallet Cylinder Extend Timeout", "");
                                    #endregion
                                    break;
                                    //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Lift_Cyl_Up_Timeout_Error, true, 0);
                                }
                                //}
                                iWorkingConStep = 600;
                                break;
                            #endregion

                            #region Check completion of CG Installation Seq
                            case 600:
                                if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun 
                                    || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production 
                                    || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.CPK
                                    || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Dummy)
                                {
                                    if (!Robo_CG_Installation.CG_Sequence_Start)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: CG Installation Sequence completed", "");
                                        #endregion
                                        iWorkingConStep = 700;
                                    }
                                }
                                else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.GRR)
                                {
                                    if (!GRR_Robo_CG_Installation.CG_Sequence_Start)
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: CG Installation Sequence completed", "");
                                        #endregion
                                        iWorkingConStep = 700;
                                    }
                                }
                                break;
                            #endregion

                            #region Working Conveyor Clamping Cylinder Retract
                            case 700:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 700: Working Conveyor Clamping Cylinder Retract", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Clamp_Cylinder].Cylinder_Retract())
                                {
                                    #region Error Log
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 700: Working Conveyor Clamping Cylinder Retract Timeout", "");
                                    #endregion
                                    iWorkingConStep = 700;
                                    break;
                                    //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Pos_Cyl_Unclamp_Timeout_Error, true, 0);
                                }
                                iWorkingConStep = 750;
                                break;
                            #endregion

                            #region Working conveyor Lift Pallet Cylinder Retract
                            case 750:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 800: Working conveyor Lift Pallet Cylinder Retract", "");
                                #endregion
                                if (!GlobalVariable.DI[(int)EInput.Work_Conv_CG_Open_Cyl_FW] && GlobalVariable.DI[(int)EInput.Work_Conv_CG_Open_Cyl_BW])
                                {
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder].Cylinder_Retract())
                                    {
                                        #region Error Log
                                        await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 800: Lift Pallet Cylinder Retract Timeout", "");
                                        #endregion
                                        break;
                                        //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Lift_Cyl_Down_Timeout_Error, true, 0);
                                    }
                                }
                                else
                                {
                                    CommonAlarmHandler.HandleError((int)ECode.Cyl_UnSafe_Retract, Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder.ToString());
                                    break;
                                }
                                iWorkingConStep = 800;
                                break;
                            #endregion

                            #region Working conveyor CG Bottom for positioning
                            case 800:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 750: Working Conveyor CG Bottom Cylinder Retract", "");
                                #endregion
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Bottom_Cylinder].Cylinder_Extend())
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 750: Working Conveyor CG Bottom Cylinder Retract Timeout", "");
                                        #endregion
                                        //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Pos_Cyl_Clamp_Timeout_Error, true, 0);
                                    }
                                }
                                iWorkingConStep = 900;
                                break;
                            #endregion

                            #region Check rolling seq is in idle and extend rolling stopper cylinder
                            case 900:
                                if (!Rolling_Conveyor.Rolling_Sequence_Start && !Rolling_Conveyor.Rolling_Sequence_Toss)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 900: Rolling conveyor stopper cylinder extend", "");
                                    #endregion
                                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Stp_Cyl_Down])
                                    {
                                        if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                        {
                                            #region Error Log
                                            await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 900: Rolling conveyor stopper cylinder extend Timeout", "");
                                            #endregion
                                            //GlobalVariable.AlarmTrigger(ECode.UnloadingConvStopperCyl_Up_Timeout_Error, true, 0);
                                        }
                                    }

                                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun
                                        || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production 
                                        || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.CPK
                                        || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Dummy)
                                    {
                                        if (Robo_CG_Installation.CG_Sequence_Toss || Working_Conv_Seq_Toss)
                                        {
                                            Rolling_Conveyor.Rolling_Sequence_Toss = true;
                                        }
                                        else
                                        {
                                            Rolling_Conveyor.Rolling_Sequence_Start = true;
                                        }
                                    }

                                    else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.GRR)
                                    {
                                        if (GRR_Robo_CG_Installation.CG_Sequence_Toss || Working_Conv_Seq_Toss)
                                        {
                                            GlobalVariable.Roller_Bypass = true;
                                            Rolling_Conveyor.Rolling_Sequence_Toss = true;
                                        }
                                        else
                                        {
                                            GlobalVariable.Roller_Bypass = true;
                                            Rolling_Conveyor.Rolling_Sequence_Start = true;
                                        }
                                    }
                                    iWorkingConStep = 1050;
                                }
                                break;
                            #endregion

                            #region retract working conveyor stopper cylinder - Not in Use
                            case 1000:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000: Working conveyor stopper cylinder down", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Retract())
                                {
                                    #region Error Log
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1000: Working conveyor stopper cylinder Retract Timeout", "");
                                    #endregion
                                    break;
                                    //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Stp_Cyl_Down_Timeout_Error, true, 0);
                                }
                                iWorkingConStep = 1050;
                                break;
                            #endregion

                            #region Check Rolling conveyor Safety Condition
                            case 1050:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1050: Check Rolling conveyor Safety Condition", "");
                                #endregion
                                if (!GlobalVariable.Roller_Bypass && GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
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
                                        Math.Abs(GlobalVariable.Receipe_Pressing_Z[(int)GlobalVariable.Rolling_Pos.SafePosition] - ActPos_Z) <= 0.01 &&
                                        GlobalVariable.DI[(int)EInput.Rolling_Conv_Press_maintain_rotary_cyl_Home])
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1050: Check Rolling conveyor Safety Condition OK", "");
                                        #endregion
                                        iWorkingConStep = 1100;
                                        //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Stp_Cyl_Down_Timeout_Error, true, 0);
                                    }
                                    else
                                    {
                                        if (Math.Abs(GlobalVariable.Receipe_Pressing_X[(int)GlobalVariable.Rolling_Pos.SafePosition] - ActPos_X) <= 0.01)
                                        {
                                            CommonAlarmHandler.HandleError((int)ECode.Unsafe_Move, EAxis.Rolling_gantry_X.ToString());
                                        }
                                        if (Math.Abs(GlobalVariable.Receipe_Pressing_Y[(int)GlobalVariable.Rolling_Pos.SafePosition] - ActPos_Y) <= 0.01)
                                        {
                                            CommonAlarmHandler.HandleError((int)ECode.Unsafe_Move, EAxis.Rolling_gantry_Y.ToString());
                                        }
                                        if (Math.Abs(GlobalVariable.Receipe_Pressing_Z[(int)GlobalVariable.Rolling_Pos.SafePosition] - ActPos_Z) <= 0.01)
                                        {
                                            CommonAlarmHandler.HandleError((int)ECode.Unsafe_Move, EAxis.Rolling_gantry_Z.ToString());
                                        }
                                        if (!GlobalVariable.DI[(int)EInput.Rolling_Conv_Press_maintain_rotary_cyl_Home])
                                        {
                                            CommonAlarmHandler.HandleError((int)ECode.Cyl_UnSafe_Retract, Cylinder_config.Cylinders.Rolling_Conveyor_Rotary_Cylinder.ToString());
                                        }
                                        break;
                                    }
                                }
                                else
                                {
                                    iWorkingConStep = 1100;
                                }
                                break;
                            #endregion

                            #region move pallet from working conveyor to rolling conveyor
                            case 1100:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1100: move pallet from working conveyor to rolling conveyor", "");
                                #endregion
                                //ObjectList.WorkingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].DeAcc);
                                //ObjectList.RollingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].DeAcc);
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].MoveForward();
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].MoveForward();
                                SW_Working_Timeout.Restart();
                                iWorkingConStep = 1200;
                                break;
                            #endregion

                            #region Stop working conveyor based on working conveyor pallet inplace sensor
                            case 1200:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Ent_Pres_Sen] && GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen]) //check working conveyor entry sensor need to be add in interlock
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1200: Stop working conveyor based on working conveyor pallet inplace sensor", "");
                                        #endregion
                                        //ObjectList.WorkingConveyor.Stop();
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                        iWorkingConStep = 50;
                                        Working_Conv_Seq_Start = false;
                                        Working_Conv_Seq_Toss = false;
                                        Robo_CG_Installation.CG_Sequence_Toss = false;
                                        GRR_Robo_CG_Installation.CG_Sequence_Toss = false;
                                        #region Move Data from Working Conveyor to Rolling Conveyor
                                        Array.Copy(GlobalVariable.Working_Production_Log, GlobalVariable.Rolling_Production_Log, GlobalVariable.Working_Production_Log.Length);
                                        Array.Copy(GlobalVariable.Working_PDCA_Log, GlobalVariable.Rolling_PDCA_Log, GlobalVariable.Working_PDCA_Log.Length);
                                        GlobalVariable.Rolling_Product_Info = GlobalVariable.Working_Product_Info.Clone();
                                        GlobalVariable.Working_Product_Info.Clear();
                                        #endregion

                                    }
                                    else if (SW_Working_Timeout.ElapsedMilliseconds > 5000)
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, "Working Conveyor");
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                        iWorkingConStep = 1200;
                                    }
                                }
                                else
                                {
                                    await Task.Delay(1500);
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1200: Stop working conveyor based on working conveyor pallet inplace sensor", "");
                                    #endregion
                                    //ObjectList.WorkingConveyor.Stop();
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                    iWorkingConStep = 50;
                                    Working_Conv_Seq_Start = false;
                                    Working_Conv_Seq_Toss = false;
                                    Robo_CG_Installation.CG_Sequence_Toss = false;
                                    GRR_Robo_CG_Installation.CG_Sequence_Toss = false;
                                }
                                break;
                                #endregion
                        }
                }
            }
            catch (Exception ex)
            {

            }
        }


        #region Working Conv Autoseq Old
        //public static async Task WorkingConvSeq(CancellationToken ct)
        //{
        //    try
        //    {
        //        Dictionary<string, (dynamic Vision, string Command)> ccdCommands = new Dictionary<string, (dynamic Vision, string Command)>();
        //        StationName = "WorkingConveyor";
        //        while (!ct.IsCancellationRequested)
        //        {
        //            if (GlobalVariable.b_gPause)
        //            {
        //                return;
        //            }
        //            switch (iWorkingConStep)

        //            {

        //                #region Initially Working Conveyor Stopper Cylinder Up condition
        //                case 10:
        //                    #region
        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1: Stopper Cylinder Extend", "");
        //                    #endregion
        //                    #region
        //                    Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend();

        //                    iWorkingConStep = 20; // Go to verification
        //                    #endregion
        //                    break;
        //                #endregion

        //                #region Working Conveyor motor begins to rotate( while detect the pallet entry sensor)	
        //                case 20:

        //                    if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Ent_Pres_Sen])
        //                    {
        //                        ObjectList.WorkingConveyor.Jog(0, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].DeAcc, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].Acc);
        //                        iWorkingConStep = 30; // Proceed to start conveyor motor

        //                    }
        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        ObjectList.WorkingConveyor.Jog(0, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].DeAcc, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].Acc);
        //                        iWorkingConStep = 30;
        //                    }
        //                    break;
        //                #endregion

        //                #region Once pallet is reaches working conveyor/lifting platform, Working Conveyor Pallet Inplace Sensor detect the pallet

        //                case 30:

        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2: Conveyor Motor Start", "");

        //                    if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Inp_Sen])
        //                    {

        //                        #region next case
        //                        iWorkingConStep = 40;
        //                        #endregion
        //                    }
        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        Task.Delay(5000);
        //                        #region next case
        //                        iWorkingConStep = 40;
        //                        #endregion
        //                    }
        //                    break;
        //                #endregion

        //                #region Working Conveyor motor stops.	

        //                case 40:
        //                    #region
        //                    ObjectList.WorkingConveyor.StopJog();
        //                    #endregion
        //                    iWorkingConStep = 50;
        //                    break;
        //                #endregion

        //                #region Pallet is lifted up with the help of lifter cylinder (lift-up module) 
        //                case 50:
        //                    #region
        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 5: Lift Pallet Cylinder Extend", "");
        //                    Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder].Cylinder_Extend();
        //                    #endregion
        //                    #region
        //                    if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Lift_Cyl_Up])
        //                    {

        //                        iWorkingConStep = 60; // Clamp pallet next
        //                        break;
        //                    }
        //                    #endregion

        //                    break;
        //                #endregion

        //                #region Working Conveyor Pallet Positioning Cylinder Clamp the pallet
        //                case 60:

        //                    #region
        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 5: Lift Pallet Cylinder Extend", "");
        //                    Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Clamp_Cylinder].Cylinder_Extend();
        //                    #endregion
        //                    #region
        //                    if (GlobalVariable.DI[(int)EInput.Work_Conv_Clamp_Cyl_Up])
        //                    {

        //                        iWorkingConStep = 70; // Clamp pallet next
        //                        break;
        //                    }
        //                    #endregion

        //                    break;

        //                #endregion

        //                // Step 7: CCD1,2,4,5 will trigger the CG inspect  to check the CG postion, If inspection is ok go to nxt step	
        //                #region
        //                case 70:

        //                    //await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 6: Clamp Pallet Cylinder Extend", "");
        //                    //await ServoList.Vision1.SendAndReceiveAsync("Vision1ReceiveString");
        //                    //await ServoList.Vision2.SendAndReceiveAsync("Vision2ReceiveString");
        //                    //await ServoList.Vision4.SendAndReceiveAsync("Vision3RecieveString");
        //                    //await ServoList.Vision5.SendAndReceiveAsync("Vision4RecieveString");
        //                    //iWorkingConStep = 80;

        //                    //if(GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    //{
        //                    //    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 6: Clamp Pallet Cylinder Extend", "");
        //                    //    await ServoList.Vision1.SendAndReceiveAsync("Vision1ReceiveString");
        //                    //    await ServoList.Vision2.SendAndReceiveAsync("Vision2ReceiveString");
        //                    //    await ServoList.Vision4.SendAndReceiveAsync("Vision3RecieveString");
        //                    //    await ServoList.Vision5.SendAndReceiveAsync("Vision4RecieveString");
        //                    //    iWorkingConStep = 80;
        //                    //}
        //                    break;
        //                #endregion

        //                #region If CCD1,2,4,5 inspection NOK,check 3 times or else Product moves to tossing (refer tossing sequence)	
        //                case 80:
        //                    #region
        //                    GlobalVariable.g_VisionCmd = "";
        //                    #endregion
        //                    iWorkingConStep = 90;
        //                    break;
        //                #endregion

        //                #region  Robo move to CG picking position	
        //                case 90:
        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 9: Robot Move to CG Picking Position", "");
        //                    GlobalVariable.g_RobotCmd = "SEQ1";
        //                    iWorkingConStep = 100;
        //                    break;

        //                #endregion

        //                #region Robot move down and suck the CG surface through vacuum(-10)
        //                case 100:

        //                    iWorkingConStep = 110;
        //                    break;
        //                #endregion

        //                #region Robot moves to CG picking position (action)

        //                case 110:

        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 9: Robot Move to CG Picking Position", "");


        //                    iWorkingConStep = 120;

        //                    break;

        //                #endregion

        //                #region Confirm robot position sensor
        //                case 120:
        //                    {

        //                        iWorkingConStep = 130;

        //                    }

        //                    break;
        //                #endregion

        //                #region Robot moves down and vacuum
        //                case 130:
        //                    iWorkingConStep = 140;
        //                    break;
        //                #endregion

        //                #region If barcode scanning NOK, Product moves to tossing (refer tossing sequence)
        //                case 140:

        //                    //if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Ent_Pres_Sen])

        //                    //{

        //                    iWorkingConStep = 150;

        //                    //}



        //                    break;
        //                #endregion

        //                #region CG open cylinder forward & clamp open (action)

        //                case 150:

        //                    if (GlobalVariable.DI[(int)EInput.Work_Conv_CG_Open_Cyl_FW])
        //                    {
        //                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Working_Conveyor_Clamp_Cylinder_Up);
        //                    }


        //                    iWorkingConStep = 160;


        //                    break;
        //                #endregion

        //                #region Then start the  Hsg pose 1 inspecation, Software provide commend for cognex CCD 7 triggered for ICE inspection(overall HSG)	
        //                case 160:
        //                    {
        //                        iWorkingConStep = 170;
        //                    }
        //                    break;
        //                #endregion

        //                #region after CCD7 inspection, Software provide commend for cognex camera's triggers at same time(CCD1,2,3,4,5,6), refer cognex document for lights	
        //                case 170:
        //                    //await ServoList.Vision7.SendAndReceiveAsync("Vision1ReceiveString");
        //                    {
        //                        iWorkingConStep = 180;
        //                    }

        //                    break;
        //                #endregion

        //                #region If Hsg Pose 1 will be pass & move to Hsg pose 2, orelse moves to tossing sequence  (refer tossing sequence)	

        //                case 180:

        //                    iWorkingConStep = 190;
        //                    break;
        //                #endregion

        //                #region Hsg pose 2 inspecation will start	

        //                case 190:

        //                    iWorkingConStep = 200;
        //                    break;
        //                #endregion

        //                #region Robo end effector with CG rotates to original position 90 to 0 degree and offset in Y direction	

        //                case 200:

        //                    iWorkingConStep = 210; // Start Hsg pose 1 inspection

        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        iWorkingConStep = 210;
        //                    }
        //                    break;
        //                #endregion

        //                #region Software provide commend for cognex CCD1,2,3,4,5,6 triggered but considered only CCD1 & 4 for inspection	

        //                case 210:

        //                    //await ServoList.Vision1.SendAndReceiveAsync("Vision1ReceiveString");
        //                    //await ServoList.Vision2.SendAndReceiveAsync("Vision2ReceiveString");
        //                    //await ServoList.Vision3.SendAndReceiveAsync("Vision3RecieveString");
        //                    //await ServoList.Vision4.SendAndReceiveAsync("Vision4RecieveString");
        //                    //await ServoList.Vision5.SendAndReceiveAsync("Vision5RecieveString");
        //                    //await ServoList.Vision7.SendAndReceiveAsync("vision6RecieveString");
        //                    //iWorkingConStep = 220;
        //                    //if(b_gDryRun)
        //                    //{
        //                    //    await ServoList.Vision1.SendAndReceiveAsync("Vision1ReceiveString");
        //                    //    await ServoList.Vision2.SendAndReceiveAsync("Vision2ReceiveString");
        //                    //}

        //                    break;
        //                #endregion

        //                #region If Hsg Pose 2 will be pass Then CG Pose 1 inspection will start, Orelse moves to tossing	

        //                case 220:

        //                    iWorkingConStep = 230;
        //                    break;
        //                #endregion

        //                #region Software provide commend for cognex CCD1,2,4,5 take the endeffactor fudicial mark & CG corners in CG pose1 inspection	
        //                case 230:

        //                    //await ServoList.Vision1.SendAndReceiveAsync("Vision1ReceiveString");
        //                    //await ServoList.Vision2.SendAndReceiveAsync("Vision2ReceiveString");
        //                    ////await ServoList.Vision3.SendAndReceiveAsync("Vision1ReceiveString");
        //                    //await ServoList.Vision4.SendAndReceiveAsync("Vision4ReceiveString");
        //                    //await ServoList.Vision5.SendAndReceiveAsync("Vision5ReceiveString");

        //                    //iWorkingConStep = 240;


        //                    break;
        //                #endregion

        //                #region CG Pose 2 inspection will start	
        //                case 240:

        //                    ObjectList.CCD2.Send("Vision2ReceiveString");
        //                    {

        //                        iWorkingConStep = 250; // Hsg pose 2 inspection next

        //                    }
        //                    break;
        //                #endregion

        //                // Step 25: Robo end effector with CG back to exact snap position using CCD 1,2 & 4,5 calculation  feedback	
        //                #region 
        //                case 250:

        //                    iWorkingConStep = 260;

        //                    break;
        //                #endregion

        //                #region verification: Check Hsg pose 2 Then Software provide commend for cognex CCD1,2,3,4,5,6 triggers at same time	
        //                case 260:
        //                    {

        //                        iWorkingConStep = 270; // Robot rotate CG back 90 to 0 degree

        //                    }


        //                    break;
        //                #endregion

        //                #region Robot rotates CG 90 to 0 with Y offset (action)
        //                case 270:

        //                    iWorkingConStep = 280;

        //                    break;
        //                #endregion

        //                #region  Robo end effector pre-presses the HSG top edge. If the force sensed by the sensor is less than 40N	
        //                case 280:

        //                    iWorkingConStep = 290;

        //                    break;
        //                #endregion

        //                #region The CG attach is completely matched with the HGS slot, and then the CG and HSG are buckled together with a buckle force of 90N	

        //                case 290:
        //                    iWorkingConStep = 300;

        //                    break;
        //                #endregion

        //                #region Working Conveyor CG Open Cylinder Backward, CG will be clamped in pallet	
        //                case 300:

        //                    if (GlobalVariable.DI[(int)EInput.Work_Conv_CG_Open_Cyl_BW])

        //                    {
        //                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Working_Conveyor_Pallet_Lifting_Cylinder_Up);
        //                        iWorkingConStep = 310;

        //                    }

        //                    break;
        //                #endregion

        //                #region Robo end effector vacuum will discharge & moves to home position	
        //                case 310:
        //                    iWorkingConStep = 32;

        //                    break;
        //                #endregion

        //                #region Working Conveyor Pallet Positioning Cylinder Unclamp 	

        //                case 320:
        //                    if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Lift_Cyl_Up])
        //                    {
        //                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Clamp_Cylinder].Cylinder_Retract();
        //                        iWorkingConStep = 330;
        //                    }
        //                    break;
        //                #endregion

        //                #region Working Conveyor Palllet Lifting Cylinder Down	

        //                case 330:
        //                    if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Lift_Cyl_Up])
        //                    {
        //                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder].Cylinder_Retract();
        //                        iWorkingConStep = 340;
        //                    }

        //                    break;
        //                #endregion

        //                #region After Pallet moves down, Stopper cylinder moves down	
        //                case 340:

        //                    if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Lift_Cyl_Down])
        //                    {
        //                        //GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Working_Conveyor_Stopper_Cylinder_Down);
        //                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Retract();
        //                        // Robot move down to snap cover glass
        //                    }
        //                    else
        //                    {
        //                        iWorkingConStep = 350;
        //                    }
        //                    break;
        //                #endregion

        //                #region Working Conveyor motor start rotates and it transfer to Unloading Conveyor	
        //                case 350:
        //                    if (GlobalVariable.DI[(int)EInput.Work_Conv_Stp_Cyl_Down])
        //                    {
        //                        ObjectList.WorkingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].DeAcc);
        //                        iWorkingConStep = 360;
        //                    }
        //                    break;
        //                #endregion

        //                #region Once reaches the pallet for unloading conveyor pallet inplace sensor,
        //                case 360:

        //                    if (b_gDryRun)
        //                    {
        //                        iWorkingConStep = 370;
        //                    }
        //                    else if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen])
        //                    {
        //                        iWorkingConStep = 370;
        //                    }

        //                    break;
        //                #endregion

        //                #region Working conveyor stopper cylinder lift up	

        //                case 370:

        //                    if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Lift_Cyl_Down])
        //                    {
        //                        //GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Working_Conveyor_Stopper_Cylinder_Up);
        //                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Retract();
        //                        iWorkingConStep = 380;
        //                    }

        //                    break;
        //                #endregion

        //                #region Working Conveyor motor stops.	

        //                case 380:

        //                    ObjectList.WorkingConveyor.Stop();

        //                    iWorkingConStep = 390; // Buckle CG and HSG with 90N force

        //                    break;
        //                #endregion

        //                #region Pallet with HSG moves to unloading conveyor	

        //                case 390:
        //                    if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Ent_Pres_Sen])
        //                    {
        //                        //GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Stopper_Cylinder_Down);
        //                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Retract();
        //                    }

        //                    break;
        //                    #endregion

        //            }
        //        }

        //    }


        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //    finally
        //    {
        //        //_semaphoreWorking.Release();
        //    }
        //}

        #endregion//Old
    }
}
