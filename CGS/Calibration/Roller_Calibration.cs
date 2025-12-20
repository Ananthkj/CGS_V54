using DynamicCylinders;
using ExceptionLib;
using IO_Stepper;
using Master;
using Master.CommonClass;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DIO.DIDO;

namespace CGS.Calibration
{
    public class Roller_Calibration
    {

        private static CancellationTokenSource _cts;
        public static int iRollingCalibStep = 10;
        private static int iWorkConRotateSec = 5000; //millisec
        public static string StationName = "";
        public static string ModuleName = "CalibrationSequence";
        public static bool Rolling_Sequence_Start = false;
        public static bool Rolling_Sequence_Toss = false;
        public static int No_of_Times_Rolling = 3;
        public static int Rolling_Current_No = 0;
        public static Stopwatch SW_Exit_Timeout = new Stopwatch();
        public static void Start_RollingCalibSeq()
        {
            Rolling_Sequence_Start = false;
            Rolling_Sequence_Toss = false;
            _cts = new CancellationTokenSource();
            iRollingCalibStep = 100;
            Task.Run(() => RollingConvSeq(_cts.Token));
        }

        public static void Stop_RollingCalibSeq()
        {
            _cts?.Cancel();
            GlobalVariable.Roller_Calibration_Started = false;
           // GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Ideal;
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
                    await Task.Delay(100);
                    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                    {
                        switch (iRollingCalibStep)
                        {

                            #region Rolling conveyor Rotary cylinder retract
                            case 100:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 550: Rolling conveyor rotary cylinder retract", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Rotary_Cylinder].Cylinder_Retract())
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 550: Rolling conveyor rotary cylinder extend Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.Rolling_Conv_Pall_Pos_Cyl_clamp_Timeout_Error, true, 0);
                                    break;
                                }
                                iRollingCalibStep = 200;
                                break;
                            #endregion

                            #region Rolling Y Servo Moves to Pressing Position
                            case 200:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: Rolling Y Servo Moves to Pressing Position", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.Receipe_PressingPaper_Y[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_PressingPaper_YVel[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_PressingPaper_YAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_PressingPaper_YDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], 50000))
                                {
                                    iRollingCalibStep = 300;
                                }
                                //IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.UnLoadingConveyor].Forward();
                                break;
                            #endregion

                            #region Rolling Z Servo Moves Down
                            case 300:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 650:  Rolling Z Servo Moves Down", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Z.Move_Abs(GlobalVariable.Receipe_PressingPaper_Z[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_PressingPaper_ZVel[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_PressingPaper_ZAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_PressingPaper_ZDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], 50000))
                                {
                                    Rolling_Current_No = 0;
                                    iRollingCalibStep = 400;
                                }
                                break;
                            #endregion

                            #region Rolling X Servo Moves Forward and Backward
                            case 400:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 700: Rolling X Servo Moves Forward and Backward", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.Receipe_PressingPaper_X[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_PressingPaper_XVel[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_PressingPaper_XAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], GlobalVariable.Receipe_PressingPaper_XDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Forward], 50000))
                                {
                                    //await Task.Delay(100);
                                    if (ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.Receipe_PressingPaper_X[(int)GlobalVariable.Rolling_Pos.Rolling_X_Reverse], GlobalVariable.Receipe_PressingPaper_XVel[(int)GlobalVariable.Rolling_Pos.Rolling_X_Reverse], GlobalVariable.Receipe_PressingPaper_XAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Reverse], GlobalVariable.Receipe_PressingPaper_XDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_X_Reverse], 50000))
                                    {
                                        Rolling_Current_No++;
                                        iRollingCalibStep = 500;
                                    }
                                }
                                break;
                            #endregion

                            #region Check No. of times rolling
                            case 500:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 800: No.of Times Rolled in X: " + Rolling_Current_No.ToString(), "");
                                #endregion
                                if (Rolling_Current_No >= No_of_Times_Rolling)
                                {
                                    iRollingCalibStep = 600;
                                }
                                else
                                {
                                    iRollingCalibStep = 400;
                                }
                                break;
                            #endregion

                            #region Rolling X Servo Moves to Pressing Position
                            case 600:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 900:  Rolling X Servo Moves to Pressing Position", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.Receipe_PressingPaper_X[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_PressingPaper_XVel[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_PressingPaper_XAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_PressingPaper_XDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], 50000))
                                {
                                    iRollingCalibStep = 700;
                                }
                                break;
                            #endregion

                            #region Rolling Z Servo Moves Up
                            case 700:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000:  Rolling Z Servo Moves Up", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Z.Move_Abs(GlobalVariable.Receipe_PressingPaper_Z[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_PressingPaper_ZVel[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_PressingPaper_ZAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_PressingPaper_ZDeAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], 50000))
                                {
                                    iRollingCalibStep = 800;
                                }
                                break;
                            #endregion

                            #region Rolling Conveyor Pressure maintaining rotary cylinder rotates to 90 deg
                            case 800:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1050: Rolling Conveyor Pressure maintaining rotary cylinder rotates to 90 deg", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Rotary_Cylinder].Cylinder_Extend())
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1050: Rolling Conveyor Pressure maintaining rotary cylinder extend Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.Rolling_Conveyor_Rotary_Cyl_FW_Timeout_Error, true, 0);
                                    break;
                                }
                                iRollingCalibStep = 900;
                                break;
                            #endregion

                            #region Rolling Z Servo Moves Down
                            case 900:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1100:  Rolling Z Servo Moves Down", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Z.Move_Abs(GlobalVariable.Receipe_PressingPaper_Z[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_PressingPaper_ZVel[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_PressingPaper_ZAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_PressingPaper_ZDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], 50000))
                                {
                                    Rolling_Current_No = 0;
                                    iRollingCalibStep = 1000;
                                }
                                break;
                            #endregion

                            #region Rolling Y Servo Moves Forward and Backward
                            case 1000:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1200: Rolling Y Servo Moves Forward and Backward", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.Receipe_PressingPaper_Y[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_PressingPaper_YVel[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_PressingPaper_YAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], GlobalVariable.Receipe_PressingPaper_YDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Forward], 50000))
                                {
                                    //await Task.Delay(100);
                                    if (ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.Receipe_PressingPaper_Y[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Reverse], GlobalVariable.Receipe_PressingPaper_YVel[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Reverse], GlobalVariable.Receipe_PressingPaper_YAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Reverse], GlobalVariable.Receipe_PressingPaper_YDeAcc[(int)GlobalVariable.Rolling_Pos.Rolling_Y_Reverse], 50000))
                                    {
                                        Rolling_Current_No++;
                                        iRollingCalibStep = 1100;
                                    }
                                }
                                break;
                            #endregion

                            #region Check No. of times rolling
                            case 1100:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1300: No.of Times Rolled in Y: " + Rolling_Current_No.ToString(), "");
                                #endregion
                                if (Rolling_Current_No >= No_of_Times_Rolling)
                                {
                                    iRollingCalibStep = 1200;
                                }
                                else
                                {
                                    iRollingCalibStep = 1000;
                                }
                                break;
                            #endregion

                            #region Rolling Y Servo Moves to Safe Position
                            case 1200:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1400: Rolling X and Y Servo Moves to Safe Position", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.Receipe_PressingPaper_Y[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_PressingPaper_YVel[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_PressingPaper_YAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_PressingPaper_YDeAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], 50000))
                                {
                                    iRollingCalibStep = 1300;
                                }
                                break;
                            #endregion

                            #region Rolling Z Servo Moves Up
                            case 1300:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1500:  Rolling Z Servo Moves Up", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Z.Move_Abs(GlobalVariable.Receipe_PressingPaper_Z[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_PressingPaper_ZVel[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_PressingPaper_ZAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_PressingPaper_ZDeAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], 50000))
                                {
                                    Rolling_Current_No = 0;
                                    iRollingCalibStep = 1400;
                                }
                                break;
                            #endregion

                            #region Rolling Conveyor rotary cylinder rotates to home and Rolling X Servo Moves to Safe Position
                            case 1400:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1500: Rolling X Servo Moves to Safe Position", "");
                                #endregion
                                if (GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rolling_Conveyor_Pressure_Maintaining_Rotatory_Cylinder_Home) &&
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rolling_Conveyor_Pressure_Maintaining_Rotatory_Cylinder_Working) &&
                                    ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.Receipe_PressingPaper_X[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_PressingPaper_XVel[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_PressingPaper_XAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_PressingPaper_XDeAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], 50000))
                                {
                                    iRollingCalibStep = 1500;
                                }
                                break;
                            #endregion

                            #region Rolling Conveyor Pressure maintaining rotary cylinder rotates to home
                            case 1500:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1550: Rolling Conveyor Pressure maintaining rotary cylinder retract", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Rotary_Cylinder].Cylinder_Retract())
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1500: Rolling Conveyor Pressure maintaining rotary cylinder retract Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.Rolling_Conveyor_Rotary_Cyl_BW_Timeout_Error, true, 0);
                                    break;
                                }
                                iRollingCalibStep = 1600;
                                break;
                            #endregion

                            #region Rolling conveyor clamping cylinder retract
                            case 1600:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1600: Rolling conveyor clamping cylinder retract", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Clamp_Cylinder].Cylinder_Retract())
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1600: Rolling conveyor clamping cylinder retract Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.Rolling_Conv_Pall_Pos_Cyl_Unclamp_Timeout_Error, true, 0);
                                    break;
                                }
                                iRollingCalibStep = 1700;
                                break;
                            #endregion

                            #region Rolling conveyor lifter cylinder retract
                            case 1700:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1700: Rolling conveyor lifter cylinder retract", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Pallet_Lifting_cylinder].Cylinder_Retract())
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1700: Rolling conveyor lifter cylinder retract Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.Rolling_Conveyor_Lift_Cyl_Down_Timeout_Error, true, 0);
                                    break;
                                }
                                SW_Exit_Timeout.Restart();
                                iRollingCalibStep = 1800;
                                break;
                            #endregion

                            #region Check any pallet is in exit station for confirming to move pallet from rolling conveyor to exit station
                            case 1800:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1800: Check any pallet is in exit station for confirming to move pallet from rolling conveyor to exit station", "");
                                #endregion
                                if (!GlobalVariable.DI[(int)EInput.Rolling_Conv_Exit_Sen])
                                {
                                    iRollingCalibStep = 1900;
                                    break;
                                }
                                else if (SW_Exit_Timeout.ElapsedMilliseconds > 5000)
                                {
                                    MessageBox.Show("Remove the pallet from Exit station and Press Ok", "Warning", MessageBoxButtons.OK);
                                    iRollingCalibStep = 1800;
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
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1800: Rolling conveyor stopper cylinder retract Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.UnloadingConvStopperCyl_Dn_Timeout_Error, true, 0);
                                    break;
                                }
                                iRollingCalibStep = 2000;
                                break;
                            #endregion

                            #region Rolling conveyor start
                            case 2000:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 2000: Rolling conveyor start", "");
                                #endregion
                                //ObjectList.RollingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].DeAcc);
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].MoveForward();
                                iRollingCalibStep = 2100;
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
                                        iRollingCalibStep = 2200;
                                    }
                                }
                                else
                                {
                                    await Task.Delay(3000);
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2100: Stop rolling conveyor based on rolling conveyor pallet inplace sensor", "");
                                    #endregion
                                    //ObjectList.RollingConveyor.StopJog();
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                                    iRollingCalibStep = 2200;
                                }
                                break;
                            #endregion

                            #region Rolling conveyor stopper cylinder extend
                            case 2200:
                                if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Stp_Cyl_Down])
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 100: Rolling conveyor stopper cylinder extend", "");
                                    #endregion
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 100: Rolling conveyor stopper cylinder extend Timeout", "");
                                        #endregion
                                        //GlobalVariable.AlarmTrigger(ECode.UnloadingConvStopperCyl_Up_Timeout_Error, true, 0);
                                        break;
                                    }
                                }
                                Stop_RollingCalibSeq();
                                MessageBox.Show("Roller Calibration Completed");
                                break;
                                #endregion
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion
    }
}
