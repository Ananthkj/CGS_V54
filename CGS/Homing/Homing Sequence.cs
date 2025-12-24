using CylinderHelperLib;
//using Advantech;
using DIO;
using DynamicCylinders;
using DynamicVacuums;
using ExceptionLib;
using IO_Stepper;
using Master;
using Master.CommonClass;
using Program;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DIO.DIDO;
//using System.Windows.Forms;

namespace CGS.Homing
{
    public class Homing_Sequence
    {
        private static CancellationTokenSource _cts;
        public static int iHomingStep = 100;
        public static string StationName = "";
        public static string ModuleName = "Homing";
        public static Stopwatch SW_Homing_Timeout = new Stopwatch();

        public static async Task Start_HomingConvSeq()
        {
            GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Pause;
            _cts = new CancellationTokenSource();
            iHomingStep = 5;
            await HomingSeq(_cts.Token);
            //HomingSeq(_cts.Token);
        }

        public static void Stop_HomingConvSeq()
        {
            _cts?.Cancel();
            if ( GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Pause)
            {
                if (!GlobalVariable.g_bAlarm)
                    GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Ideal;
            }
            if (_cts != null)
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = null;
            }
        }

        public static async Task HomingSeq(CancellationToken ct)
        {

            try
            {
                bool[] ioStatusArray = new bool[20];
                StationName = "Homing";
                //await _semaphoreLoading.WaitAsync();
                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(100);
                    switch (iHomingStep)
                    {
                        case 5:
                            if (!GlobalVariable.Scanner_Bypass)
                            {
                                if (!ObjectList.PalletScanner.IsConnected)
                                {
                                    ObjectList.PalletScanner.ConnectAsync();
                                }
                                if (!ObjectList.CGScanner.IsConnected)
                                {
                                    ObjectList.CGScanner.ConnectAsync();
                                }
                            }
                            SW_Homing_Timeout.Restart();
                            iHomingStep = 6;
                            break;

                        case 6:
                            if (!GlobalVariable.Scanner_Bypass)
                            {
                                if (!ObjectList.PalletScanner.IsConnected)
                                {
                                    if (SW_Homing_Timeout.ElapsedMilliseconds > 5000)
                                    {
                                        CommonAlarmHandler.HandleError((int)DIDO.ECode.Communication_Error, "Pallet_Scanner"); 
                                        Stop_HomingConvSeq();
                                        if (!ObjectList.CGScanner.IsConnected)
                                        {
                                            CommonAlarmHandler.HandleError((int)DIDO.ECode.Communication_Error, "CG_Scanner");
                                        }
                                    }
                                }
                                if (!ObjectList.CGScanner.IsConnected)
                                {
                                    if (SW_Homing_Timeout.ElapsedMilliseconds > 5000)
                                    {
                                        CommonAlarmHandler.HandleError((int)DIDO.ECode.Communication_Error, "CG_Scanner");
                                        if (!ObjectList.PalletScanner.IsConnected)
                                        {
                                            CommonAlarmHandler.HandleError((int)DIDO.ECode.Communication_Error, "Pallet_Scanner");
                                            Stop_HomingConvSeq();
                                        }
                                    }
                                }
                                if(ObjectList.PalletScanner.IsConnected && ObjectList.CGScanner.IsConnected)
                                {
                                    iHomingStep = 7;
                                    break;
                                }
                                break;
                            }
                            iHomingStep = 7;
                            break;

                        case 7:
                            if (!GlobalVariable.CCD_Bypass)
                            {
                                if (!ObjectList.CCD1.IsConnected)
                                {
                                    ObjectList.CCD1.ConnectAsync();
                                    SW_Homing_Timeout.Restart();
                                }
                                if (!ObjectList.CCD2.IsConnected)
                                {
                                    ObjectList.CCD2.ConnectAsync();
                                    SW_Homing_Timeout.Restart();
                                }
                            }
                            iHomingStep = 9;
                            break;

                        case 9:
                            if (!GlobalVariable.CCD_Bypass)
                            {
                                if (!ObjectList.CCD1.IsConnected)
                                {
                                    if(SW_Homing_Timeout.ElapsedMilliseconds>5000)
                                    {
                                        CommonAlarmHandler.HandleError((int)DIDO.ECode.Communication_Error, "Cognex_Server1");
                                        if(!ObjectList.CCD2.IsConnected)
                                        {
                                            CommonAlarmHandler.HandleError((int)DIDO.ECode.Communication_Error, "Cognex_Server2");
                                        }
                                        Stop_HomingConvSeq();
                                    }
                                    else
                                    {
                                        if (!ObjectList.CCD2.IsConnected)
                                        {
                                            if (SW_Homing_Timeout.ElapsedMilliseconds > 5000)
                                            {
                                                CommonAlarmHandler.HandleError((int)DIDO.ECode.Communication_Error, "Cognex_Server2");
                                                if (!ObjectList.CCD1.IsConnected)
                                                {
                                                    CommonAlarmHandler.HandleError((int)DIDO.ECode.Communication_Error, "Cognex_Server1");
                                                }
                                                Stop_HomingConvSeq();
                                            }
                                            else
                                            {
                                                iHomingStep = 9;
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                            iHomingStep = 10;
                            break;

                        #region Robot Homing Start
                        case 10:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 10: Robot Move from Home to CG INSPECT Pick Position to 90 Deg Flipping Point", "");
                            #endregion
                            if (!GlobalVariable.Robot_Bypass)
                            {
                                //ObjectList.Robot.ClearRcvdDta();
                                if (Master.Robot.Robot_Mode_Selection(Master.Robot.RobotMode.Initialize, 50000))
                                {
                                    Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side1].Both_Vacuum_and_Blow_Off();
                                    Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side2].Both_Vacuum_and_Blow_Off();
                                    iHomingStep = 12;
                                }
                                else
                                {
                                    iHomingStep = 10;
                                    MessageBox.Show("Robot Homing Failure.Homing Sequence Stopped!!");
                                    Stop_HomingConvSeq();
                                }
                                //if (ObjectList.Robot.Send("INITIALIZATION_MODE,1,0,Initialization_mode_Selected,1,999.999,999.999,999.999,999.999,999.999," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //    await Task.Delay(50);
                                //    iHomingStep = 2600;
                                //}
                            }
                            else
                            {
                                iHomingStep = 20;
                            }
                            break;
                        #endregion

                        #region Robot Receipe Write Data
                        case 12:
                            if (ObjectList.Robot.IsConnected)
                            {
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 12: Robot Receipe Write Data", "");
                                #endregion
                                Master.Robot.Robot_Mode_Selection(Master.Robot.RobotMode.Receipe, 10000, false);
                                Master.Robot.Receipe_Data_Write(false);
                                SW_Homing_Timeout.Restart();
                                iHomingStep = 15;
                            }
                            else
                            {
                            }
                            break;
                        #endregion

                        #region Robot Receipe Write Data Successfull
                        case 15:
                            if (ObjectList.Robot.IsConnected && ObjectList.RobotError.IsConnected)
                            {
                                if (ObjectList.Robot.Receive().Contains("RECIPE_MODE,0,1"))
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 12: Robot Receipe Write Data Successfull", "");
                                    #endregion
                                    iHomingStep = 20;
                                }
                                else if (ObjectList.RobotError.Receive().Contains("ERR"))
                                {
                                    MessageBox.Show("Robot Receipe Value Error");
                                    Stop_HomingConvSeq();
                                    iHomingStep = 10;
                                }
                                else if (SW_Homing_Timeout.ElapsedMilliseconds > 2000)
                                {
                                    MessageBox.Show("Robot Receipe Receive Timeout");
                                    Stop_HomingConvSeq();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Robot is not connected");
                            }
                            break;
                        #endregion

                        #region Roller Z Axis Homing
                        case 20:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 20: Roller Z Axis Homing", "");
                            #endregion
                            if (!GlobalVariable.Roller_Bypass)
                            {
                                if (!(ObjectList.Rolling_gantry_X.GetCurrentPosition() < -35))
                                {
                                    ObjectList.Rolling_gantry_Z.Set_Home_Vel(GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].HomingSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].DeAcc);
                                    if(await ObjectList.Rolling_gantry_Z.ManulHoming(Advantech.Motion.HomeDir.NegDir))
                                    {
                                        iHomingStep = 30;
                                    }
                                    else
                                    {
                                        ObjectList.Rolling_gantry_Z.Stop();
                                        Stop_HomingConvSeq();
                                    }
                                }
                                else
                                {
                                    CommonAlarmHandler.HandleError((int)ECode.Unsafe_Move, "Rolling_gantry_Z");
                                    iHomingStep = 10;
                                    Stop_HomingConvSeq();
                                }
                            }
                            else
                                iHomingStep = 30;
                            break;
                        #endregion

                        #region Check Roller Z Axis Homing Done
                        case 30:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 30: Check Roller Z Axis Homing Done", "");
                            #endregion
                            if (!GlobalVariable.Roller_Bypass)
                            {
                                if (ObjectList.Rolling_gantry_Z.ToGetStatus() != "STA_AX_BUSY")
                                {
                                    if (ObjectList.Rolling_gantry_Z.CheckHome())
                                    {
                                        iHomingStep = 40;
                                    }
                                }
                                else
                                {
                                    iHomingStep = 30;
                                }
                            }
                            else
                                iHomingStep = 40;
                            break;
                        #endregion

                        #region Roller X Axis and Y Axis Homing
                        case 40:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 40: Roller X Axis and Y Axis Homing", "");
                            #endregion
                            if (!GlobalVariable.Roller_Bypass)
                            {
                                //ObjectList.Rolling_gantry_Y.Jog(0, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].HomingSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc);
                                //ObjectList.Rolling_gantry_X.Jog(0, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].HomingSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc);
                                //await Task.Delay(200);
                                //ObjectList.Rolling_gantry_Y.Stop();
                                //ObjectList.Rolling_gantry_X.Stop();
                                //await Task.Delay(100);
                                ObjectList.Rolling_gantry_Y.Set_Home_Vel(GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].HomingSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc);
                                if (await ObjectList.Rolling_gantry_Y.ManulHoming(Advantech.Motion.HomeDir.NegDir))
                                {
                                    ObjectList.Rolling_gantry_X.Set_Home_Vel(GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].HomingSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc);
                                    if(await ObjectList.Rolling_gantry_X.ManulHoming(Advantech.Motion.HomeDir.PosiDir))
                                    {
                                        iHomingStep = 50;
                                    }
                                    else
                                    {
                                        ObjectList.Rolling_gantry_X.Stop();
                                        Stop_HomingConvSeq();
                                    }
                                }
                                else
                                {
                                    ObjectList.Rolling_gantry_Y.Stop();
                                    Stop_HomingConvSeq();
                                }
                             
                            }
                            else
                            {
                                iHomingStep = 50;

                            }
                            //ObjectList.Rolling_gantry_X.ManulHoming(Advantech.Motion.HomeDir.NegDir);
                            //ObjectList.Rolling_gantry_X.Homing(0);
                            //ObjectList.Rolling_gantry_Y.ManulHoming(Advantech.Motion.HomeDir.NegDir);
                            //ObjectList.Rolling_gantry_Y.Homing(0);
                            break;
                        #endregion

                        #region Check Roller X and Y Axis Homing Done
                        case 50:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 50: Check Roller X and Y Axis Homing Done", "");
                            #endregion
                            if (!GlobalVariable.Roller_Bypass)
                            {
                                if (ObjectList.Rolling_gantry_X.ToGetStatus() != "STA_AX_BUSY")
                                {
                                    if (ObjectList.Rolling_gantry_X.CheckHome())
                                    {
                                        if (ObjectList.Rolling_gantry_Y.ToGetStatus() != "STA_AX_BUSY")
                                        {
                                            if (ObjectList.Rolling_gantry_Y.CheckHome())
                                            {
                                                iHomingStep = 100;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    iHomingStep = 50;
                                }
                            }
                            else
                            {
                                iHomingStep = 100;
                            }
                            break;
                        #endregion

                        #region Clamping cylinder retract in Roller station
                        case 100:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 100: Rolling conveyor pallet position cylinder retract", "");
                            #endregion
                            if (!GlobalVariable.Roller_Bypass)
                            {
                                if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Clamp_Cylinder].Cylinder_Retract()
                                    && Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Rotary_Cylinder].Cylinder_Retract())
                                {
                                    //#region Error Log
                                    //await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 100: Rolling conveyor pallet position cylinder retract Timeout", "");
                                    //#endregion
                                    iHomingStep = 200;
                                    //GlobalVariable.AlarmTrigger(ECode.Rolling_Conv_Pall_Pos_Cyl_Unclamp_Timeout_Error, true, 0);
                                    break;
                                }
                                else
                                {
                                    Stop_HomingConvSeq();
                                    MessageBox.Show("Homing Sequence Stopped");
                                }
                            }
                            else
                            {
                                iHomingStep = 200;
                            }
                            break;
                        #endregion

                        #region Clamping cylinder retract in Working station
                        case 200:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 200: Working conveyor pallet position cylinder retract", "");
                            #endregion
                            if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Clamp_Cylinder].Cylinder_Retract()
                                && Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Open_Cylinder].Cylinder_Retract())
                            {
                                //#region Error Log
                                //await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 200: Working conveyor pallet position cylinder retract Timeout", "");
                                //#endregion
                                //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Pos_Cyl_Unclamp_Timeout_Error, true, 0);
                                iHomingStep = 300;
                                break;
                            }
                            else
                            {
                                Stop_HomingConvSeq();
                                MessageBox.Show("Homing Sequence Stopped");
                            }
                            break;
                        #endregion

                        #region Lifting cylinder retract in Rolling station
                        case 300:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 300: Rolling conveyor Lifting cylinder retract", "");
                            #endregion
                            if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Pallet_Lifting_cylinder].Cylinder_Retract())
                            {
                                #region Error Log
                                await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 300: Rolling conveyor Lifting cylinder retract Timeout", "");
                                #endregion
                                //GlobalVariable.AlarmTrigger(ECode.Rolling_Conveyor_Lift_Cyl_Down_Timeout_Error, true, 0);

                                Stop_HomingConvSeq();

                                MessageBox.Show("Homing Sequence Stopped");
                                break;
                            }
                            iHomingStep = 400;
                            break;
                        #endregion

                        #region Lifting cylinder retract in Working station
                        case 400:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 400: Working conveyor Lifting cylinder retract", "");
                            #endregion
                            if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder].Cylinder_Retract()
                                && Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Bottom_Cylinder].Cylinder_Extend())
                            {
                                //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Lift_Cyl_Down_Timeout_Error, true, 0);

                                iHomingStep = 500;
                                break;
                            }
                            else
                            {
                                #region Error Log
                                await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 400: Working conveyor Lifting cylinder retract Timeout", "");
                                #endregion
                                Stop_HomingConvSeq();
                                MessageBox.Show("Homing Sequence Stopped");
                            }
                            break;
                        #endregion

                        #region check any pallet is in exit station
                        case 500:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 500: Remove the pallet from Exit station", "");
                            #endregion
                            if (!GlobalVariable.DI[(int)EInput.Rolling_Conv_Exit_Sen])
                            {
                                iHomingStep = 600;
                            }
                            else
                            {
                                MessageBox.Show("Remove the pallet from Exit station and Press Ok", "Warning", MessageBoxButtons.OK);
                                iHomingStep = 500;
                            }
                            break;
                        #endregion

                        #region Check pallet is in roller station
                        case 600:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 500: Check pallet is in roller station", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen])
                            {
                                iHomingStep = 700;
                            }
                            else
                            {
                                iHomingStep = 1100;
                            }
                            break;
                        #endregion

                        #region Rolling conveyor stopper cylinder retract
                        case 700:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: Rolling conveyor stopper cylinder retract", "");
                            #endregion
                            if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Retract())
                            {

                                Stop_HomingConvSeq();
                                MessageBox.Show("Homing Sequence Stopped");
                                #region Error Log
                                await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 600: Rolling conveyor stopper cylinder retract Timeout", "");
                                #endregion
                                //GlobalVariable.AlarmTrigger(ECode.UnloadingConvStopperCyl_Dn_Timeout_Error, true, 0);
                                break;
                            }
                            iHomingStep = 800;
                            break;
                        #endregion

                        #region Move the pallet from rolling station to exit station
                        case 800:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 800: Rolling conveyor start", "");
                            #endregion
                            //ObjectList.RollingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].DeAcc);
                            StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].MoveForward();
                            iHomingStep = 900;
                            break;
                        #endregion

                        #region Check Pallet Reaches Exit station
                        case 900:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 900: Check Pallet Reaches Exit station", "");
                            #endregion
                            await Task.Delay(1000);
                            if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Exit_Sen] && !GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen])
                            {
                                //ObjectList.RollingConveyor.Stop();
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                                //MessageBox.Show("Remove the pallet from Exit station and Press Ok", "Warning", MessageBoxButtons.OK);
                                iHomingStep = 1000;
                            }
                            break;
                        #endregion

                        #region Check Pallet removed from Exit station
                        case 1000:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1000: Check Pallet removed from Exit station", "");
                            #endregion
                            if (!GlobalVariable.DI[(int)EInput.Rolling_Conv_Exit_Sen])
                            {
                                iHomingStep = 1100;
                            }
                            else
                            {
                                MessageBox.Show("Remove the pallet from Exit station and Press Ok", "Warning", MessageBoxButtons.OK);
                                iHomingStep = 1000;
                            }
                            break;
                        #endregion

                        #region Check pallet is in working station
                        case 1100:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000: Check pallet is in working station", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Inp_Sen])
                            {
                                iHomingStep = 1200;
                            }
                            else
                            {
                                iHomingStep = 1600;
                            }
                            break;
                        #endregion

                        #region Working conveyor stopper cylinder retract
                        case 1200:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1200: Working conveyor stopper cylinder retract", "");
                            #endregion
                            if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Retract()
                                && Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Retract())
                            {
                                //#region Error Log
                                //await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1200: Working conveyor stopper cylinder retract Timeout", "");
                                //#endregion
                                //GlobalVariable.AlarmTrigger(ECode.WorkingConvStopperCyl_Dn_Timeout_Error, true, 0);
                                iHomingStep = 1300;
                                break;
                            }
                            else
                            {
                                Stop_HomingConvSeq();
                                MessageBox.Show("Homing Sequence Stopped");
                            }
                            break;
                        #endregion

                        #region Move the pallet from Working station to exit station
                        case 1300:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1400: Rolling and Working conveyor start", "");
                            #endregion
                            //ObjectList.WorkingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].DeAcc);
                            //ObjectList.RollingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].DeAcc);
                            StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].MoveForward();
                            StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].MoveForward();
                            iHomingStep = 1400;
                            break;
                        #endregion

                        #region Check Pallet Reaches Exit station
                        case 1400:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1500: Check Pallet Reaches Exit station", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Exit_Sen] && !GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen] && !GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Inp_Sen] && !GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Ent_Pres_Sen])
                            {
                                //ObjectList.WorkingConveyor.Stop();
                                //ObjectList.RollingConveyor.Stop();
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                                //MessageBox.Show("Remove the pallet from Exit station and Press Ok", "Warning", MessageBoxButtons.OK);
                                iHomingStep = 1500;
                            }
                            break;
                        #endregion

                        #region Check Pallet removed from Exit station
                        case 1500:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 900: Check Pallet removed from Exit station", "");
                            #endregion
                            if (!GlobalVariable.DI[(int)EInput.Rolling_Conv_Exit_Sen])
                            {
                                iHomingStep = 1600;
                            }
                            else
                            {
                                MessageBox.Show("Remove the pallet from Exit station and Press Ok", "Warning", MessageBoxButtons.OK);
                                iHomingStep = 1500;
                            }
                            break;
                        #endregion

                        #region Check pallet is in Loading station
                        case 1600:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1600: Check pallet is in loading station", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Inp_Sen] || GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Ent_Pres_Sen])
                            {
                                iHomingStep = 1700;
                            }
                            else
                            {
                                iHomingStep = 2050;
                            }
                            break;
                        #endregion

                        #region Loading, Working and Rolling conveyor stopper cylinder retract
                        case 1700:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1700: Loading conveyor stopper cylinder retract", "");
                            #endregion
                            if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Retract()
                                && Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Retract()
                                && Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Retract())
                            {
                                //#region Error Log
                                //await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1700: Loading conveyor stopper cylinder retract Timeout", "");
                                //#endregion
                                iHomingStep = 1800;
                                //GlobalVariable.AlarmTrigger(ECode.LoadingConvStopperCyl_Dn_Timeout_Error, true, 0);
                                break;
                            }
                            else
                            {
                                Stop_HomingConvSeq();
                                MessageBox.Show("Homing Sequence Stopped");
                            }
                            break;
                        #endregion

                        #region Move the pallet from Loading station to exit station
                        case 1800:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 1800: Loading, Working and Rolling conveyor start", "");
                            #endregion
                            //ObjectList.loadingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].DeAcc);
                            //ObjectList.WorkingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].DeAcc);
                            //ObjectList.RollingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].DeAcc);
                            StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].MoveForward();
                            StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].MoveForward();
                            StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].MoveForward();
                            iHomingStep = 1900;
                            break;
                        #endregion

                        #region Check Pallet Reaches Exit station
                        case 1900:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1900: Check Pallet Reaches Exit station", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Exit_Sen] &&
                                !GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen] &&
                                !GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Ent_Pres_Sen] &&
                                !GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Inp_Sen] &&
                                !GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Ent_Pres_Sen] &&
                                !GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Inp_Sen])
                            {
                                //ObjectList.loadingConveyor.Stop();
                                //ObjectList.WorkingConveyor.Stop();
                                //ObjectList.RollingConveyor.Stop();
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                                //MessageBox.Show("Remove the pallet from Exit station and Press Ok", "Warning", MessageBoxButtons.OK);
                                iHomingStep = 2000;
                            }
                            break;
                        #endregion

                        #region Check Pallet removed from Exit station
                        case 2000:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2000: Check Pallet removed from Exit station", "");
                            #endregion
                            if (!GlobalVariable.DI[(int)EInput.Rolling_Conv_Exit_Sen])
                            {
                                iHomingStep = 2050;
                            }
                            else
                            {
                                MessageBox.Show("Remove the pallet from Exit station and Press Ok", "Warning", MessageBoxButtons.OK);
                                iHomingStep = 2000;
                            }
                            //else
                            //{
                            //    iHomingStep = 2000;
                            //}
                            break;
                        #endregion

                        #region Check Pallet removed from Exit station
                        case 2050:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2000: Check Pallet removed from Exit station", "");
                            #endregion
                            Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Retract();
                            Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Retract();
                            Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Retract();
                            StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].MoveForward();
                            StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].MoveForward();
                            StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].MoveForward();
                            await Task.Delay(2000);
                            StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                            StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                            StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                            iHomingStep = 2100;
                            //else
                            //{
                            //    iHomingStep = 2000;
                            //}
                            break;
                        #endregion

                        #region Loading conveyor stopper cylinder extend
                        case 2100:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2100: Loading conveyor stopper cylinder Extend", "");
                            #endregion
                            if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                            {
                                #region Error Log
                                await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 2100: Loading conveyor stopper cylinder Extend Timeout", "");
                                #endregion
                                    Stop_HomingConvSeq();
                                    MessageBox.Show("Homing Sequence Stopped");
                                //GlobalVariable.AlarmTrigger(ECode.LoadingConvStopperCyl_Up_Timeout_Error, true, 0);
                                //break;
                            }
                            iHomingStep = 2200;
                            break;
                        #endregion

                        #region Working conveyor stopper cylinder extend
                        case 2200:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2200: Working conveyor stopper cylinder Extend", "");
                            #endregion
                            if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                            {
                                #region Error Log
                                await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 2200: Working conveyor stopper cylinder Extend Timeout", "");
                                #endregion
                                Stop_HomingConvSeq();
                                MessageBox.Show("Homing Sequence Stopped");
                                //GlobalVariable.AlarmTrigger(ECode.WorkingConvStopperCyl_Up_Timeout_Error, true, 0);
                                break;
                            }
                            iHomingStep = 2300;
                            break;
                        #endregion

                        #region Rolling conveyor stopper cylinder extend
                        case 2300:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2300: Rolling conveyor stopper cylinder Extend", "");
                            #endregion
                            if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                            {
                                #region Error Log
                                await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 2300: Rolling conveyor stopper cylinder Extend Timeout", "");
                                #endregion
                                Stop_HomingConvSeq();
                                MessageBox.Show("Homing Sequence Stopped");
                                //GlobalVariable.AlarmTrigger(ECode.UnloadingConvStopperCyl_Up_Timeout_Error, true, 0);
                                break;
                            }
                            iHomingStep = 2400;
                            break;
                        #endregion

                        #region Rolling Z Servo Moves Up
                        case 2400:
                            if (!GlobalVariable.Roller_Bypass)
                            {
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2400:  Rolling Z Servo Moves Up", "");
                                #endregion
                                if (ObjectList.Rolling_gantry_Z.Move_Abs(GlobalVariable.Receipe_Pressing_Z[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_ZVel[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_ZAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_ZDeAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], 50000))
                                {
                                    iHomingStep = 2500;
                                }
                                else
                                {
                                    CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_Z.ToString());
                                }
                            }
                            else
                                iHomingStep = 3500;
                            break;
                        #endregion

                        #region Rolling Y Servo Moves to Safe Position
                        case 2500:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2500: Rolling X and Y Servo Moves to Safe Position", "");
                            #endregion
                            if (ObjectList.Rolling_gantry_Y.Move_Abs(GlobalVariable.Receipe_Pressing_Y[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_YVel[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_YAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_YDeAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], 50000))
                            {
                                iHomingStep = 2600;
                            }
                            else
                            {
                                CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_Y.ToString());
                            }
                            break;
                        #endregion

                        #region Rolling X Servo Moves to Safe Position
                        case 2600:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2600: Rolling X and Y Servo Moves to Safe Position", "");
                            #endregion
                            if (ObjectList.Rolling_gantry_X.Move_Abs(GlobalVariable.Receipe_Pressing_X[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_XVel[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_XAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], GlobalVariable.Receipe_Pressing_XDeAcc[(int)GlobalVariable.Rolling_Pos.SafePosition], 50000))
                            {
                                iHomingStep = 3500;
                            }
                            else
                            {
                                CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, EAxis.Rolling_gantry_X.ToString());
                            }
                            break;
                        #endregion

                        //#region Wait until robot is in motion
                        //case 2500:
                        //    if (GlobalVariable.DI[(int)EInput.Robot_vaccum_detection_1])//Need to replace with Robot Running bit
                        //    {
                        //        iHomingStep = 2600;
                        //        SW_Homing_Timeout.Restart();
                        //    }
                        //    break;
                        //#endregion


                        //#region Roller Z Axis Jogging to Negative Direction
                        //case 2700:
                        //    #region Logger
                        //    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2700: Roller Z Axis Jogging to Negative Direction", "");
                        //    #endregion
                        //    ObjectList.Rolling_gantry_Z.Jog(1, 5, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].DeAcc);
                        //    iHomingStep = 2800;
                        //    break;
                        //#endregion

                        //#region Roller Z Axis Check negative limit and Stop 
                        //case 2800:
                        //    ioStatusArray = ObjectList.Rolling_gantry_Z.ToGetMotionIOStatus();
                        //    if (ioStatusArray[(int)Advantech_PCIE.MotionIOBit.LMT_N])
                        //    {
                        //        #region Logger
                        //        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2800: Reached Negative Limit", "");
                        //        #endregion
                        //        ObjectList.Rolling_gantry_Z.Stop();
                        //        ObjectList.Rolling_gantry_Z.ResetAxis();
                        //        await Task.Delay(50);
                        //        ObjectList.Rolling_gantry_Z.ServoOn(true);
                        //        iHomingStep = 2900;
                        //    }
                        //    break;
                        //#endregion


                        //#region Roller Z Axis Jogging to Positive Direction
                        //case 3100:
                        //    #region Logger
                        //    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2700: Roller Z Axis Jogging to Positive Direction", "");
                        //    #endregion
                        //    ObjectList.Rolling_gantry_Z.Jog(0, 10, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].DeAcc);
                        //    iHomingStep = 3200;
                        //    break;
                        //#endregion

                        //#region Roller Z Axis Check negative limit and Stop 
                        //case 3200:
                        //    ioStatusArray = ObjectList.Rolling_gantry_Z.ToGetMotionIOStatus();
                        //    if (!ioStatusArray[(int)Advantech_PCIE.MotionIOBit.LMT_N])
                        //    {
                        //        #region Logger
                        //        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2800: Reached Negative Limit", "");
                        //        #endregion
                        //        ObjectList.Rolling_gantry_Z.Stop();
                        //        //ObjectList.Rolling_gantry_Z.ResetAxis();
                        //        await Task.Delay(1000);
                        //        //ObjectList.Rolling_gantry_Z.ServoOn(true);
                        //        iHomingStep = 3300;
                        //    }
                        //    break;
                        //#endregion

                        #region Homing Completed
                        case 3500:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 3300: Homing Completed", "");
                            #endregion
                            GlobalVariable.b_gHoming = true;
                            Stop_HomingConvSeq();
                            break;
                            #endregion
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }



    }
}
