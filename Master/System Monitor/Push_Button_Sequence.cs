using DIO;
using DIO;
using ExceptionLib;
using HelperClassLib;
using Master;
using Master.CommonClass;
using Program;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DIO.DIDO;
using static Master.GlobalVariable;

namespace Master.CommonClass
{
    public class Push_Button_Sequence
    {
        public static CancellationTokenSource _cts;
        public static int iPushButtonStep = 100;
        public static void Start_Push_Button_Seq()
        {
            _cts = new CancellationTokenSource();
            iPushButtonStep = 100;
            Task.Run(() => Push_Button_Monitor(_cts.Token));
        }

        public static void Stop_Push_Button_Seq()
        {
            if (_cts != null)
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = null;
            }
        }
        public static bool safety_error = false;
        public static async Task Push_Button_Monitor(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    if (GlobalVariable.g_CardInitSucc)
                    {
                        await Task.Delay(50);
                        //switch (iPushButtonStep)
                        //{
                        //    case 100:
                                if (GlobalVariable.DI[(int)EInput.Str_Pb])
                                {
                                    if (!bhomeseq_running)
                                    {
                                        if (GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Running)
                                        {
                                            if (GlobalVariable.b_gHoming && !Robot_Reset_Sequence.Robot_Sequence_Running && !GlobalVariable.bautoseq_running && GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                            {
                                                if (Homing_Check())
                                                {
                                                    if (GlobalVariable.g_bMachineMode == OperationMode.Production
                                                        || GlobalVariable.g_bMachineMode == OperationMode.CPK
                                                        || GlobalVariable.g_bMachineMode == OperationMode.DryRun
                                                        || GlobalVariable.g_bMachineMode == OperationMode.Dummy)
                                                    {
                                                        if (!GlobalVariable.Robot_Bypass)
                                                        {
                                                            if (!Master.Robot.Robot_Mode_Selection(Master.Robot.RobotMode.Automode))
                                                            {
                                                                MessageBox.Show("Robot Mode Selection Failure");
                                                                return;
                                                            }
                                                        }
                                                        #region Running Log
                                                        await Logger.WriteLogasTask(Logger.LogType.Running, "MainForm", "Start Click", "Auto Sequence Started", "");
                                                        #endregion
                                                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Str_Pb_Ind);
                                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rst_Pb_Ind);
                                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                                                        CGS.Functions.Loading_Conveyor.Start_LoadingConvSeq();
                                                        CGS.Functions.Working_Conveyor.Start_WorkingConvSeq();
                                                        CGS.Robot.Robo_CG_Installation.Start_Robot_CG_Install_Seq();
                                                        CGS.Functions.Rolling_Conveyor.Start_RollingConvSeq();
                                                        GlobalVariable.bautoseq_running = true;
                                                        GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Running;
                                                    }
                                                    else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.GRR)
                                                    {
                                                        if (!GlobalVariable.Robot_Bypass)
                                                        {
                                                            if (!Master.Robot.Robot_Mode_Selection(Master.Robot.RobotMode.GRR))
                                                            {
                                                                MessageBox.Show("Robot Mode Selection Failure");
                                                                return;
                                                            }
                                                        }
                                                        #region Running Log
                                                        await Logger.WriteLogasTask(Logger.LogType.Running, "MainForm", "Start Click", "Auto Sequence Started", "");
                                                        #endregion
                                                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Str_Pb_Ind);
                                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rst_Pb_Ind);
                                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                                                        CGS.Functions.Loading_Conveyor.Start_LoadingConvSeq();
                                                        CGS.Functions.Working_Conveyor.Start_WorkingConvSeq();
                                                        CGS.Robot.GRR_Robo_CG_Installation.Start_Robot_CG_Install_GRR_Seq();
                                                        CGS.Functions.Rolling_Conveyor.Start_RollingConvSeq();
                                                        GlobalVariable.bautoseq_running = true;
                                                        GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Running;
                                                    }
                                                    else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Static)
                                                    {
                                                        #region Running Log
                                                        await Logger.WriteLogasTask(Logger.LogType.Running, "Push_Button_Sequence", "Push_Button_Monitor", "Auto Sequence Started", "");
                                                        #endregion
                                                        if (!GlobalVariable.Robot_Bypass)
                                                        {
                                                            if (!ObjectList.Robot.IsConnected)
                                                            {
                                                                MessageBox.Show("Robot Connection Failure");
                                                                return;
                                                            }
                                                        }
                                                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Str_Pb_Ind);
                                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rst_Pb_Ind);
                                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                                                        CGS.Calibration.CCD_Static.Start_CCDStaticSeq();
                                                        GlobalVariable.bautoseq_running = true;
                                                        GlobalVariable.Machine_State = MachineStatus.Running;
                                                    }
                                                    else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Dynamic)
                                                    {
                                                        #region Running Log
                                                        await Logger.WriteLogasTask(Logger.LogType.Running, "Push_Button_Sequence", "Push_Button_Monitor", "Auto Sequence Started", "");
                                                        #endregion
                                                        if (!GlobalVariable.Robot_Bypass)
                                                        {
                                                            if (!ObjectList.Robot.IsConnected)
                                                            {
                                                                MessageBox.Show("Robot Connection Failure");
                                                                return;
                                                            }
                                                        }
                                                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Str_Pb_Ind);
                                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rst_Pb_Ind);
                                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                                                        CGS.Calibration.CCD_Dynamic.Start_CCDDynamicSeq();
                                                        GlobalVariable.bautoseq_running = true;
                                                        GlobalVariable.Machine_State = MachineStatus.Running;
                                                    }
                                                }
                                                else
                                                {
                                                    GlobalVariable.b_gHoming = false;
                                                    MessageBox.Show("Homing not Done");
                                                }
                                            }
                                            else
                                            {
                                                if (GlobalVariable.bautoseq_running && GlobalVariable.b_gHoming && GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                                                {
                                                    #region Running Log
                                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Push_Button_Sequence", "Push_Button_Monitor", "Auto Sequence Resumed", "");
                                                    #endregion
                                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Str_Pb_Ind);
                                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rst_Pb_Ind);
                                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                                                    GlobalVariable.b_gPause = false;
                                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Pause_CMD);
                                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Continue_CMD);
                                                    Thread.Sleep(100);
                                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Continue_CMD);
                                                    ObjectList.Rolling_gantry_X.ResumeAxis();
                                                    ObjectList.Rolling_gantry_Y.ResumeAxis();
                                                    ObjectList.Rolling_gantry_Z.ResumeAxis();
                                                    if (GlobalVariable.g_bMachineMode == OperationMode.Dynamic)
                                                    {
                                                        CGS.Calibration.CCD_Dynamic.SW_Timeout.Start();
                                                    }
                                                    else if (GlobalVariable.g_bMachineMode == OperationMode.Static)
                                                    {
                                                        CGS.Calibration.CCD_Static.SW_Timeout.Start();
                                                    }
                                                    else if (GlobalVariable.g_bMachineMode == OperationMode.Production 
                                                            || GlobalVariable.g_bMachineMode == OperationMode.CPK 
                                                            || GlobalVariable.g_bMachineMode == OperationMode.DryRun 
                                                            || GlobalVariable.g_bMachineMode == OperationMode.Dummy)
                                                    {
                                                        CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.Start();
                                                        CGS.Functions.Working_Conveyor.SW_Working_Timeout.Start();
                                                        CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.Start();
                                                        CGS.Robot.Robo_CG_Installation.SW_CGTimeout.Start();
                                                    }
                                                    else if (GlobalVariable.g_bMachineMode == OperationMode.GRR)
                                                    {
                                                        CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.Start();
                                                        CGS.Functions.Working_Conveyor.SW_Working_Timeout.Start();
                                                        CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.Start();
                                                        CGS.Robot.GRR_Robo_CG_Installation.SW_CGTimeout.Start();
                                                    }
                                                    GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Running;
                                                }
                                                else if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Error)
                                                {
                                                    MessageBox.Show("Machine is in Error");
                                                }
                                                else if (!GlobalVariable.b_gHoming)
                                                {
                                                    MessageBox.Show("Homing not Done");
                                                }
                                                else if (Robot_Reset_Sequence.Robot_Sequence_Running)
                                                {
                                                    MessageBox.Show("Robot reset program is running!!!!");
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        MessageBox.Show("Homing Sequence is Running!!!");
                                    }
                                }
                                iPushButtonStep = 200;
                                //break;

                            //case 200:
                                if (GlobalVariable.DI[(int)EInput.Rst_Pb])
                                {
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Str_Pb_Ind);
                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rst_Pb_Ind);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Push_Button_Sequence", "Push_Button_Monitor", "Auto Sequence Paused", "");
                                    #endregion
                                    if (!ObjectList.Rolling_gantry_X.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.SVON) || ObjectList.Rolling_gantry_X.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.ALM) ||
                                        !ObjectList.Rolling_gantry_Y.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.SVON) || ObjectList.Rolling_gantry_Y.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.ALM) ||
                                        !ObjectList.Rolling_gantry_Z.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.SVON) || ObjectList.Rolling_gantry_Z.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.ALM) ||
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].AlarmHappen ||
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].AlarmHappen ||
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].AlarmHappen)
                                    {
                                        ObjectList.Rolling_gantry_X.ResetAxis();
                                        ObjectList.Rolling_gantry_Y.ResetAxis();
                                        ObjectList.Rolling_gantry_Z.ResetAxis();
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].AlarmReset();
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].AlarmReset();
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].AlarmReset();
                                        await Task.Delay(500);
                                        ObjectList.Rolling_gantry_X.ServoOn(true);
                                        ObjectList.Rolling_gantry_Y.ServoOn(true);
                                        ObjectList.Rolling_gantry_Z.ServoOn(true);
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].StepperON();
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].StepperON();
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].StepperON();
                                    }
                                    //GlobalVariable.ComObj.ResetAxisError_All_Axis();
                                    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                                    {
                                        GlobalVariable.b_gPause = true;
                                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Pause_CMD);
                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Continue_CMD);
                                        ObjectList.Rolling_gantry_X.PauseAxis();
                                        ObjectList.Rolling_gantry_Y.PauseAxis();
                                        ObjectList.Rolling_gantry_Z.PauseAxis();
                                        if (GlobalVariable.g_bMachineMode == OperationMode.Dynamic)
                                        {
                                            if (CGS.Calibration.CCD_Dynamic.SW_Timeout.IsRunning)
                                            {
                                                CGS.Calibration.CCD_Dynamic.SW_Timeout.Stop();
                                            }
                                        }
                                        else if (GlobalVariable.g_bMachineMode == OperationMode.Static)
                                        {
                                            if (CGS.Calibration.CCD_Static.SW_Timeout.IsRunning)
                                            {
                                                CGS.Calibration.CCD_Static.SW_Timeout.Stop();
                                            }
                                        }
                                        else if (GlobalVariable.g_bMachineMode == OperationMode.Production
                                                 || GlobalVariable.g_bMachineMode == OperationMode.CPK
                                                 || GlobalVariable.g_bMachineMode == OperationMode.DryRun
                                                 || GlobalVariable.g_bMachineMode == OperationMode.Dummy)
                                        {
                                            if (CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.IsRunning)
                                            {
                                                CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.Stop();
                                            }
                                            if (CGS.Functions.Working_Conveyor.SW_Working_Timeout.IsRunning)
                                            {
                                                CGS.Functions.Working_Conveyor.SW_Working_Timeout.Stop();
                                            }
                                            if (CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.IsRunning)
                                            {
                                                CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.Stop();
                                            }
                                            if (CGS.Robot.Robo_CG_Installation.SW_CGTimeout.IsRunning)
                                            {
                                                CGS.Robot.Robo_CG_Installation.SW_CGTimeout.Stop();
                                            }
                                        }
                                        else if (GlobalVariable.g_bMachineMode == OperationMode.GRR)
                                        {
                                            if (CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.IsRunning)
                                            {
                                                CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.Stop();
                                            }
                                            if (CGS.Functions.Working_Conveyor.SW_Working_Timeout.IsRunning)
                                            {
                                                CGS.Functions.Working_Conveyor.SW_Working_Timeout.Stop();
                                            }
                                            if (CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.IsRunning)
                                            {
                                                CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.Stop();
                                            }
                                            if (CGS.Robot.GRR_Robo_CG_Installation.SW_CGTimeout.IsRunning)
                                            {
                                                CGS.Robot.GRR_Robo_CG_Installation.SW_CGTimeout.Stop();
                                            }
                                        }
                                    }
                                    //GlobalVariable.ComObj.ServoOn_All_Axis(true);
                                    //await Task.Delay(500);
                                    //ObjectList.Rolling_gantry_X.ServoOn(true);
                                    //ObjectList.Rolling_gantry_Y.ServoOn(true);
                                    //ObjectList.Rolling_gantry_Z.ServoOn(true);
                                    GlobalVariable.ResetAllAlarms();
                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Main_Air_Valve_On_Sigl);
                                    if (!GlobalVariable.g_bAlarm)
                                        GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Ideal;
                                    if (Safety.emergency_pressed && !Robot_Reset_Sequence.Robot_Sequence_Running)
                                    {
                                        Robot_Reset_Sequence.Start_Robot_Reset();
                                    }
                                    Safety.emergency_pressed = false;
                                    Safety.safety_error = false;
                                    Alarm.alarm_happened = false;
                                }
                                //else if (GlobalVariable.DI[(int)EInput.Rst_Pb])
                                //{
                                //    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Str_Pb_Ind);
                                //    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rst_Pb_Ind);
                                //    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                                //    if (!ObjectList.Rolling_gantry_X.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.SVON) || ObjectList.Rolling_gantry_X.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.ALM) ||
                                //        !ObjectList.Rolling_gantry_Y.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.SVON) || ObjectList.Rolling_gantry_Y.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.ALM) ||
                                //        !ObjectList.Rolling_gantry_Z.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.SVON) || ObjectList.Rolling_gantry_Z.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.ALM))
                                //    {
                                //        ObjectList.Rolling_gantry_X.ResetAxis();
                                //        ObjectList.Rolling_gantry_Y.ResetAxis();
                                //        ObjectList.Rolling_gantry_Z.ResetAxis();
                                //        await Task.Delay(500);
                                //        ObjectList.Rolling_gantry_X.ServoOn(true);
                                //        ObjectList.Rolling_gantry_Y.ServoOn(true);
                                //        ObjectList.Rolling_gantry_Z.ServoOn(true);
                                //    }
                                //    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                                //    {
                                //        #region Running Log
                                //        await Logger.WriteLogasTask(Logger.LogType.Running, "Push_Button_Sequence", "Push_Button_Monitor", "Auto Sequence Paused", "");
                                //        #endregion
                                //        GlobalVariable.b_gPause = true;
                                //        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Pause_CMD);
                                //        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Continue_CMD);
                                //        ObjectList.Rolling_gantry_X.PauseAxis();
                                //        ObjectList.Rolling_gantry_Y.PauseAxis();
                                //        ObjectList.Rolling_gantry_Z.PauseAxis();
                                //        if (GlobalVariable.g_bMachineMode == OperationMode.Dynamic)
                                //        {
                                //            if (CGS.Calibration.CCD_Dynamic.SW_Timeout.IsRunning)
                                //            {
                                //                CGS.Calibration.CCD_Dynamic.SW_Timeout.Stop();
                                //            }
                                //        }
                                //        if (GlobalVariable.g_bMachineMode == OperationMode.Static)
                                //        {
                                //            if (CGS.Calibration.CCD_Static.SW_Timeout.IsRunning)
                                //            {
                                //                CGS.Calibration.CCD_Static.SW_Timeout.Stop();
                                //            }
                                //        }
                                //        if (GlobalVariable.g_bMachineMode == OperationMode.Production || GlobalVariable.g_bMachineMode == OperationMode.DryRun)
                                //        {
                                //            if (CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.IsRunning)
                                //            {
                                //                CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.Stop();
                                //            }
                                //            if (CGS.Functions.Working_Conveyor.SW_Working_Timeout.IsRunning)
                                //            {
                                //                CGS.Functions.Working_Conveyor.SW_Working_Timeout.Stop();
                                //            }
                                //            if (CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.IsRunning)
                                //            {
                                //                CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.Stop();
                                //            }
                                //            if (CGS.Robot.Robo_CG_Installation.SW_CGTimeout.IsRunning)
                                //            {
                                //                CGS.Robot.Robo_CG_Installation.SW_CGTimeout.Stop();
                                //            }
                                //        }
                                //        else if (GlobalVariable.g_bMachineMode == OperationMode.GRR)
                                //        {
                                //            if (CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.IsRunning)
                                //            {
                                //                CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.Stop();
                                //            }
                                //            if (CGS.Functions.Working_Conveyor.SW_Working_Timeout.IsRunning)
                                //            {
                                //                CGS.Functions.Working_Conveyor.SW_Working_Timeout.Stop();
                                //            }
                                //            if (CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.IsRunning)
                                //            {
                                //                CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.Stop();
                                //            }
                                //            if (CGS.Robot.GRR_Robo_CG_Installation.SW_CGTimeout.IsRunning)
                                //            {
                                //                CGS.Robot.GRR_Robo_CG_Installation.SW_CGTimeout.Stop();
                                //            }
                                //        }
                                //    }
                                //    GlobalVariable.ResetAllAlarms();
                                //    Safety.emergency_pressed = false;
                                //    Safety.safety_error = false;
                                //    Alarm.alarm_happened = false;
                                //    GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Ideal;
                                //}
                                iPushButtonStep = 300;
                                //break;

                            //case 300:
                                if (!GlobalVariable.DI[(int)EInput.Stp_PB])
                                {
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Str_Pb_Ind);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rst_Pb_Ind);
                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Stp_Pb_Ind);
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Push_Button_Sequence", "Push_Button_Monitor", "Auto Sequence Paused", "");
                                    #endregion
                                    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                                    {
                                        GlobalVariable.b_gPause = true;
                                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Pause_CMD);
                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Continue_CMD);
                                        ObjectList.Rolling_gantry_X.PauseAxis();
                                        ObjectList.Rolling_gantry_Y.PauseAxis();
                                        ObjectList.Rolling_gantry_Z.PauseAxis();
                                        if (GlobalVariable.g_bMachineMode == OperationMode.Dynamic)
                                        {
                                            if (CGS.Calibration.CCD_Dynamic.SW_Timeout.IsRunning)
                                            {
                                                CGS.Calibration.CCD_Dynamic.SW_Timeout.Stop();
                                            }
                                        }
                                        if (GlobalVariable.g_bMachineMode == OperationMode.Static)
                                        {
                                            if (CGS.Calibration.CCD_Static.SW_Timeout.IsRunning)
                                            {
                                                CGS.Calibration.CCD_Static.SW_Timeout.Stop();
                                            }
                                        }
                                        if (GlobalVariable.g_bMachineMode == OperationMode.Production 
                                            || GlobalVariable.g_bMachineMode == OperationMode.CPK 
                                            || GlobalVariable.g_bMachineMode == OperationMode.DryRun 
                                            || GlobalVariable.g_bMachineMode == OperationMode.Dummy)
                                        {
                                            if (CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.IsRunning)
                                            {
                                                CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.Stop();
                                            }
                                            if (CGS.Functions.Working_Conveyor.SW_Working_Timeout.IsRunning)
                                            {
                                                CGS.Functions.Working_Conveyor.SW_Working_Timeout.Stop();
                                            }
                                            if (CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.IsRunning)
                                            {
                                                CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.Stop();
                                            }
                                            if (CGS.Robot.Robo_CG_Installation.SW_CGTimeout.IsRunning)
                                            {
                                                CGS.Robot.Robo_CG_Installation.SW_CGTimeout.Stop();
                                            }
                                        }
                                    }
                                    if (!GlobalVariable.g_bAlarm)
                                        GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Ideal;
                                }
                                iPushButtonStep = 400;
                                //break;

                            //case 400:
                                if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun && GlobalVariable.bautoseq_running)
                                {
                                    if (GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Ent_Pres_Sen] || GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Inp_Sen] /*||*/
                                        //GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Ent_Pres_Sen] || GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Inp_Sen]
                                        /*GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Ent_Pres_Sen] || GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen]*/)
                                    {
                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Str_Pb_Ind);
                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rst_Pb_Ind);
                                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Stp_Pb_Ind);
                                        if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                                        {
                                            #region Running Log
                                            await Logger.WriteLogasTask(Logger.LogType.Running, "Push_Button_Sequence", "Push_Button_Monitor", "Machine Paused Due to sensor sensed in Dryrun", "");
                                            #endregion
                                            GlobalVariable.b_gPause = true;
                                            GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Pause_CMD);
                                            GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Continue_CMD);
                                            ObjectList.Rolling_gantry_X.PauseAxis();
                                            ObjectList.Rolling_gantry_Y.PauseAxis();
                                            ObjectList.Rolling_gantry_Z.PauseAxis();
                                            if (GlobalVariable.g_bMachineMode == OperationMode.Dynamic)
                                            {
                                                if (CGS.Calibration.CCD_Dynamic.SW_Timeout.IsRunning)
                                                {
                                                    CGS.Calibration.CCD_Dynamic.SW_Timeout.Stop();
                                                }
                                            }
                                            if (GlobalVariable.g_bMachineMode == OperationMode.Static)
                                            {
                                                if (CGS.Calibration.CCD_Static.SW_Timeout.IsRunning)
                                                {
                                                    CGS.Calibration.CCD_Static.SW_Timeout.Stop();
                                                }
                                            }
                                            if (GlobalVariable.g_bMachineMode == OperationMode.Production || GlobalVariable.g_bMachineMode == OperationMode.DryRun)
                                            {
                                                if (CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.IsRunning)
                                                {
                                                    CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.Stop();
                                                }
                                                if (CGS.Functions.Working_Conveyor.SW_Working_Timeout.IsRunning)
                                                {
                                                    CGS.Functions.Working_Conveyor.SW_Working_Timeout.Stop();
                                                }
                                                if (CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.IsRunning)
                                                {
                                                    CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.Stop();
                                                }
                                                if (CGS.Robot.Robo_CG_Installation.SW_CGTimeout.IsRunning)
                                                {
                                                    CGS.Robot.Robo_CG_Installation.SW_CGTimeout.Stop();
                                                }
                                            }
                                        }
                                        if (!GlobalVariable.g_bAlarm)
                                            GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Ideal;
                                    }
                                }
                                iPushButtonStep = 100;
                                //break;
                        }
                    }
                //}
            }
            catch (Exception ex)
            {
            }
        }
    }
}
