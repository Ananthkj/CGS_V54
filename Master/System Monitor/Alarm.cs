using Advantech;
using DIO;
using DIO;
using ExceptionLib;
using Master.CommonClass;
using Program;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static DIO.DIDO;

namespace Master.CommonClass
{
    public class Alarm
    {
        public static CancellationTokenSource _cts;
        public static int iAlarmStep = 100;
        public static void Start_Alarm()
        {
            _cts = new CancellationTokenSource();
            iAlarmStep = 100;
            Task.Run(() => Alarm_Monitor(_cts.Token));
        }

        public static void Stop_Alarm()
        {
            _cts?.Cancel();
            if (_cts != null)
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = null;
            }
        }
        public static bool alarm_happened = false;
        public static bool FFU_Bypass = true;

        public static async Task Alarm_Monitor(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    if (GlobalVariable.g_CardInitSucc)
                    {
                        await Task.Delay(100);
                        //switch (iAlarmStep)
                        //{
                        //    case 100:
                                if (GlobalVariable.DI[(int)DIDO.EInput.FFU_Fan_Err_Fb]|| GlobalVariable.FFU_Bypass)
                                {
                                    iAlarmStep = 200;
                                }
                                else
                                {
                                    if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.FFU_Error].AlarmHappen)
                                    {
                                        alarm_happened = true;
                                        GlobalVariable.AlarmTrigger(DIDO.ECode.FFU_Error, true, 0);
                                    }
                                }
                                //break;

                            //case 200:
                                if (!StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].AxisEnabled)
                                {
                                    if (GlobalVariable.DI[(int)DIDO.EInput.Load_Conv_Motor_Alm_Sigl])
                                    {
                                        iAlarmStep = 300;
                                    }
                                    else
                                    {
                                        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.DriveError_Error].AlarmHappen)
                                        {
                                            alarm_happened = true;
                                            CommonAlarmHandler.HandleError((int)DIDO.ECode.DriveError_Error, "Loading_Conveyor_Stepper");
                                            //break;
                                        }
                                    }
                                }
                                else
                                {
                                    if (StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].AlarmHappen)
                                    {
                                        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.DriveError_Error].AlarmHappen)
                                        {
                                            alarm_happened = true;
                                            CommonAlarmHandler.HandleError((int)DIDO.ECode.DriveError_Error, "Loading_Conveyor_Stepper");
                                            //break;
                                        }
                                    }
                                    iAlarmStep = 300;
                                }
                                //break;

                            //case 300:
                                if (!StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].AxisEnabled)
                                {
                                    if (GlobalVariable.DI[(int)DIDO.EInput.Work_Conv_Motor_Alm_Sigl])
                                    {
                                        iAlarmStep = 400;
                                    }
                                    else
                                    {
                                        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.DriveError_Error].AlarmHappen)
                                        {
                                            alarm_happened = true;
                                            CommonAlarmHandler.HandleError((int)DIDO.ECode.DriveError_Error, "Working_Conveyor_Stepper");
                                        }
                                    }
                                }
                                else
                                {
                                    if (StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].AlarmHappen)
                                    {
                                        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.DriveError_Error].AlarmHappen)
                                        {
                                            alarm_happened = true;
                                            CommonAlarmHandler.HandleError((int)DIDO.ECode.DriveError_Error, "Working_Conveyor_Stepper");
                                            //break;
                                        }
                                    }
                                    iAlarmStep = 400;
                                }
                                //break;

                            //case 400:
                                if (!StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].AxisEnabled)
                                {
                                    if (GlobalVariable.DI[(int)DIDO.EInput.Rolling_Conv_Motor_Alm_Sigl])
                                    {
                                        iAlarmStep = 500;
                                    }
                                    else
                                    {
                                        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.DriveError_Error].AlarmHappen)
                                        {
                                            alarm_happened = true;
                                            CommonAlarmHandler.HandleError((int)DIDO.ECode.DriveError_Error, "Rolling_Conveyor_Stepper");
                                        }
                                    }
                                }
                                else
                                {
                                    if (StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].AlarmHappen)
                                    {
                                        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.DriveError_Error].AlarmHappen)
                                        {
                                            alarm_happened = true;
                                            CommonAlarmHandler.HandleError((int)DIDO.ECode.DriveError_Error, "Rolling_Conveyor_Stepper");
                                            //break;
                                        }
                                    }
                                    iAlarmStep = 500;
                                }
                                //break;

                            //case 500:
                                if (!GlobalVariable.Roller_Bypass)
                                {
                                    if (!ObjectList.Rolling_gantry_X.ToGetStatus().Contains("ERROR"))
                                    {
                                        if (!GlobalVariable.bhomeseq_running)
                                        {
                                            if (!ObjectList.Rolling_gantry_X.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_N))
                                            {
                                                if (!ObjectList.Rolling_gantry_X.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_P))
                                                {
                                                    iAlarmStep = 600;
                                                }
                                                else
                                                {
                                                    alarm_happened = true;
                                                    CommonAlarmHandler.HandleError((int)DIDO.ECode.PosLimit_Error, DIDO.EAxis.Rolling_gantry_X.ToString());
                                                }
                                            }
                                            else
                                            {
                                                alarm_happened = true;
                                                CommonAlarmHandler.HandleError((int)DIDO.ECode.NegLimit_Error, DIDO.EAxis.Rolling_gantry_X.ToString());
                                            }
                                        }
                                        else
                                        {
                                            iAlarmStep = 600;
                                        }
                                    }
                                    else
                                    {
                                        alarm_happened = true;
                                        CommonAlarmHandler.HandleError((int)DIDO.ECode.DriveError_Error, DIDO.EAxis.Rolling_gantry_X.ToString());
                                    }
                                }
                                else
                                {
                                    iAlarmStep = 600;
                                }
                                //break;

                            //case 600:
                                if (!GlobalVariable.Roller_Bypass)
                                {
                                    if (!ObjectList.Rolling_gantry_Y.ToGetStatus().Contains("ERROR"))
                                    {
                                        if (!GlobalVariable.bhomeseq_running)
                                        {
                                            if (!ObjectList.Rolling_gantry_Y.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_N))
                                            {
                                                if (!ObjectList.Rolling_gantry_Y.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_P))
                                                {
                                                    iAlarmStep = 700;
                                                }
                                                else
                                                {
                                                    alarm_happened = true;
                                                    CommonAlarmHandler.HandleError((int)DIDO.ECode.PosLimit_Error, DIDO.EAxis.Rolling_gantry_Y.ToString());
                                                }
                                            }
                                            else
                                            {
                                                alarm_happened = true;
                                                CommonAlarmHandler.HandleError((int)DIDO.ECode.NegLimit_Error, DIDO.EAxis.Rolling_gantry_Y.ToString());
                                            }
                                        }
                                        else
                                        {
                                            iAlarmStep = 700;
                                        }
                                    }
                                    else
                                    {
                                        alarm_happened = true;
                                        CommonAlarmHandler.HandleError((int)DIDO.ECode.DriveError_Error, DIDO.EAxis.Rolling_gantry_Y.ToString());
                                    }
                                }
                                else
                                {
                                    iAlarmStep = 700;
                                }
                                //break;

                            //case 700:
                                if (!GlobalVariable.Roller_Bypass)
                                {
                                    if (!ObjectList.Rolling_gantry_Z.ToGetStatus().Contains("ERROR"))
                                    {
                                        if (!GlobalVariable.bhomeseq_running)
                                        {
                                            if (!ObjectList.Rolling_gantry_Z.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_N))
                                            {
                                                if (!ObjectList.Rolling_gantry_Z.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_P))
                                                {
                                                    iAlarmStep = 800;
                                                }
                                                else
                                                {
                                                    alarm_happened = true;
                                                    CommonAlarmHandler.HandleError((int)DIDO.ECode.PosLimit_Error, DIDO.EAxis.Rolling_gantry_Z.ToString());
                                                }
                                            }
                                            else
                                            {
                                                alarm_happened = true;
                                                CommonAlarmHandler.HandleError((int)DIDO.ECode.NegLimit_Error, DIDO.EAxis.Rolling_gantry_Z.ToString());
                                            }
                                        }
                                        else
                                        {
                                            iAlarmStep = 100;
                                        }
                                    }
                                    else
                                    {
                                        alarm_happened = true;
                                        CommonAlarmHandler.HandleError((int)DIDO.ECode.DriveError_Error, DIDO.EAxis.Rolling_gantry_Z.ToString());
                                    }
                                }
                                else
                                {
                                    iAlarmStep = 800;
                                }
                                //break;

                            //case 800:
                                if (GlobalVariable.bautoseq_running)
                                {
                                    if (!GlobalVariable.Scanner_Bypass)
                                    {
                                        if (!ObjectList.PalletScanner.CheckConnectionPing())
                                        {
                                            CommonAlarmHandler.HandleError((int)DIDO.ECode.Communication_Error, "Pallet_Scanner");
                                            alarm_happened = true;
                                        }
                                        else
                                        {
                                            iAlarmStep = 900;
                                        }
                                    }
                                }
                                else
                                {
                                    iAlarmStep = 1000;
                                }
                                //break;

                            //case 900:
                                if (GlobalVariable.bautoseq_running)
                                {
                                    if (!GlobalVariable.Scanner_Bypass)
                                    {
                                        if (!ObjectList.CGScanner.CheckConnectionPing())
                                        {
                                            CommonAlarmHandler.HandleError((int)DIDO.ECode.Communication_Error, "CG_Scanner");
                                            alarm_happened = true;
                                        }
                                        else
                                        {
                                            iAlarmStep = 1000;
                                        }
                                    }
                                }
                                else
                                {
                                    iAlarmStep = 1000;
                                }
                                //break;

                            //case 1000:
                                if (GlobalVariable.bautoseq_running)
                                {
                                    if (!GlobalVariable.CCD_Bypass)
                                    {
                                        if (!ObjectList.CCD1.IsConnected)
                                        {
                                            CommonAlarmHandler.HandleError((int)DIDO.ECode.Communication_Error, "Cognex_Server1");
                                            alarm_happened = true;
                                        }
                                        else
                                        {
                                            iAlarmStep = 1100;
                                        }
                                    }
                                }
                                else
                                {
                                    iAlarmStep = 1100;
                                }
                                //break;

                            //case 1100:
                                if (GlobalVariable.bautoseq_running)
                                {
                                    if (!GlobalVariable.CCD_Bypass)
                                    {
                                        if (!ObjectList.CCD2.IsConnected)
                                        {
                                            CommonAlarmHandler.HandleError((int)DIDO.ECode.Communication_Error, "Cognex_Server2");
                                            alarm_happened = true;
                                        }
                                        else
                                        {
                                            iAlarmStep = 1200;
                                        }
                                    }
                                }
                                else
                                {
                                    iAlarmStep = 1200;
                                }
                                //break;

                            //case 1200:
                                if (!GlobalVariable.Robot_Bypass)
                                {
                                    if (ObjectList.Robot.IsConnected)
                                    {
                                        if (!GlobalVariable.DI[(int)EInput.Robot_Running_FB] && !Robot_Reset_Sequence.Robot_Sequence_Running)
                                        {
                                            if (!ObjectList.RobotStatus.Send($"HI,1,0,Initialization_mode_Selected,1,999.999,999.999,999.999," + $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END"))
                                            {
                                                if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.Robot_Communication_Error].AlarmHappen)
                                                {
                                                    GlobalVariable.AlarmTrigger(DIDO.ECode.Robot_Communication_Error,true, 0);
                                                }
                                                //ObjectList.Robot.Disconnect();
                                                //ObjectList.RobotError.Disconnect();
                                                //ObjectList.RobotStatus.Disconnect();
                                                alarm_happened = true;
                                                //break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.Robot_Communication_Error].AlarmHappen && !Robot_Reset_Sequence.Robot_Sequence_Running)
                                        {
                                            GlobalVariable.AlarmTrigger(DIDO.ECode.Robot_Communication_Error, true, 0);
                                        }
                                        //break;
                                        //if (!Robot_Reset_Sequence.Robot_Sequence_Running)
                                        //{
                                        //    CommonAlarmHandler.HandleError((int)DIDO.ECode.Communication_Error, "Robot");
                                        //    break;
                                        //}
                                    }
                                }
                                iAlarmStep = 100;
                                //break;

                            //case 1300:
                            //    if (!GlobalVariable.CCD_Bypass)
                            //    {
                            //        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.Camera1_Communication_Error].AlarmHappen)
                            //        {
                            //            if (!ObjectList.Camera1.CheckConnectionPingServer())
                            //            {
                            //                GlobalVariable.AlarmTrigger(ECode.Camera1_Communication_Error, true, 0);
                            //                alarm_happened = true;
                            //            }
                            //        }
                            //        else
                            //        {
                            //            iAlarmStep = 1400;
                            //        }
                            //    }
                            //    else
                            //    {
                            //        iAlarmStep = 1400;
                            //    }
                            //    iAlarmStep = 1400;
                            //    break;

                            //case 1400:
                            //    if (!GlobalVariable.CCD_Bypass)
                            //    {
                            //        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.Camera2_Communication_Error].AlarmHappen)
                            //        {
                            //            if (!ObjectList.Camera2.CheckConnectionPingServer())
                            //            {
                            //                GlobalVariable.AlarmTrigger(ECode.Camera2_Communication_Error, true, 0);
                            //                alarm_happened = true;
                            //            }
                            //        }
                            //        else
                            //        {
                            //            iAlarmStep = 1500;
                            //        }
                            //    }
                            //    else
                            //    {
                            //        iAlarmStep = 1500;
                            //    }
                            //    iAlarmStep = 1500;
                            //    break;

                            //case 1500:
                            //    if (!GlobalVariable.CCD_Bypass)
                            //    {
                            //        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.Camera3_Communication_Error].AlarmHappen)
                            //        {
                            //            if (!ObjectList.Camera3.CheckConnectionPingServer())
                            //            {
                            //                GlobalVariable.AlarmTrigger(ECode.Camera3_Communication_Error, true, 0);
                            //                alarm_happened = true;
                            //            }
                            //        }
                            //        else
                            //        {
                            //            iAlarmStep = 1600;
                            //        }
                            //    }
                            //    else
                            //    {
                            //        iAlarmStep = 1600;
                            //    }
                            //    iAlarmStep = 1600;
                            //    break;

                            //case 1600:
                            //    if (!GlobalVariable.CCD_Bypass)
                            //    {
                            //        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.Camera4_Communication_Error].AlarmHappen)
                            //        {
                            //            if (!ObjectList.Camera4.CheckConnectionPingServer())
                            //            {
                            //                GlobalVariable.AlarmTrigger(ECode.Camera4_Communication_Error, true, 0);
                            //                alarm_happened = true;
                            //            }
                            //        }
                            //        else
                            //        {
                            //            iAlarmStep = 1700;
                            //        }
                            //    }
                            //    else
                            //    {
                            //        iAlarmStep = 1700;
                            //    }
                            //    iAlarmStep = 1700;
                            //    break;

                            //case 1700:
                            //    if (!GlobalVariable.CCD_Bypass)
                            //    {
                            //        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.Camera5_Communication_Error].AlarmHappen)
                            //        {
                            //            if (!ObjectList.Camera5.CheckConnectionPingServer())
                            //            {
                            //                GlobalVariable.AlarmTrigger(ECode.Camera5_Communication_Error, true, 0);
                            //                alarm_happened = true;
                            //            }
                            //        }
                            //        else
                            //        {
                            //            iAlarmStep = 1800;
                            //        }
                            //    }
                            //    else
                            //    {
                            //        iAlarmStep = 1800;
                            //    }
                            //    iAlarmStep = 1800;
                            //    break;

                            //case 1800:
                            //    if (!GlobalVariable.CCD_Bypass)
                            //    {
                            //        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.Camera6_Communication_Error].AlarmHappen)
                            //        {
                            //            if (!ObjectList.Camera6.CheckConnectionPingServer())
                            //            {
                            //                GlobalVariable.AlarmTrigger(ECode.Camera6_Communication_Error, true, 0);
                            //                alarm_happened = true;
                            //            }
                            //        }
                            //        else
                            //        {
                            //            iAlarmStep = 1900;
                            //        }
                            //    }
                            //    else
                            //    {
                            //        iAlarmStep = 1900;
                            //    }
                            //    iAlarmStep = 1900;
                            //    break;

                            //case 1900:
                            //    if (!GlobalVariable.CCD_Bypass)
                            //    {
                            //        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.Camera7_Communication_Error].AlarmHappen)
                            //        {
                            //            if (!ObjectList.Camera7.CheckConnectionPingServer())
                            //            {
                            //                GlobalVariable.AlarmTrigger(ECode.Camera7_Communication_Error, true, 0);
                            //                alarm_happened = true;
                            //            }
                            //        }
                            //        else
                            //        {
                            //            iAlarmStep = 100;
                            //        }
                            //    }
                            //    else
                            //    {
                            //        iAlarmStep = 100;
                            //    }
                            //    iAlarmStep = 100;
                            //    break;

                        }

                    }
                //}
            }
            catch (Exception ex)
            {
                Stop_Alarm();
                await Task.Delay(50);
                Start_Alarm();
            }
        }
    }
}
