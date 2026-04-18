using CGS.Functions;
using DIO;
using DynamicCylinders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static DIO.DIDO;

namespace Master.CommonClass
{
    public class Safety
    {
        public static CancellationTokenSource _cts_safety;
        public static int iSafetyStep = 100;
        public static void Start_Safety()
        {
            _cts_safety = new CancellationTokenSource();
            iSafetyStep = 100;
            Task.Run(() => Safety_Monitor(_cts_safety.Token));
        }

        public static void Stop_Safety()
        {
            if (_cts_safety != null)
            {
                _cts_safety?.Cancel();
                _cts_safety?.Dispose();
                _cts_safety = null;
            }
        }
        public static bool safety_error = false;
        public static bool emergency_pressed = false;
        public static async Task Safety_Monitor(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    if (GlobalVariable.g_CardInitSucc)
                    {
                        await Task.Delay(100);
                        //switch (iSafetyStep)
                        //{
                            //case 100:
                                if (!GlobalVariable.Safety_door_Bypass)
                                {
                                    if (GlobalVariable.DI[(int)DIDO.EInput.Door_switch_sfty_Fb])
                                    {
                                        iSafetyStep = 200;
                                    }
                                    else
                                    {
                                        if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.SafetyDoor_open_Error].AlarmHappen)
                                        {
                                            GlobalVariable.AlarmTrigger(DIDO.ECode.SafetyDoor_open_Error, true, 0);
                                        }
                                        else
                                        {
                                            iSafetyStep = 200;
                                            //break;
                                        }
                                        if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running || GlobalVariable.bautoseq_running)
                                        {

                                            GlobalVariable.b_gPause = true;

                                            GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Pause_CMD);
                                            GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Continue_CMD);

                                            ObjectList.Rolling_gantry_X.PauseAxis();
                                            ObjectList.Rolling_gantry_Y.PauseAxis();
                                            ObjectList.Rolling_gantry_Z.PauseAxis();

                                            GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Pause;


                                    //CGS.Functions.Loading_Conveyor.Stop_LoadingConvSeq();
                                    //CGS.Functions.Working_Conveyor.Stop_WorkingConvSeq();
                                    //CGS.Robot.Robo_CG_Installation.Stop_Robot_CG_Install_Seq();
                                    //CGS.Robot.GRR_Robo_CG_Installation.Stop_Robot_CG_Install_GRR_Seq();
                                    //CGS.Functions.Rolling_Conveyor.Stop_RollingConvSeq();
                                    //CGS.Homing.Homing_Sequence.Stop_HomingConvSeq();
                                    //CGS.Calibration.CCD_Dynamic.Stop_CCDDynamicSeq();
                                    //CGS.Calibration.CCD_Static.Stop_CCDStaticSeq();
                                    //Robot_Reset_Sequence.Start_Robot_Reset();
                                }

                                //GlobalVariable.bautoseq_running = false;
                                //CGS.Calibration.Roller_Calibration.Stop_RollingCalibSeq();
                                //CGS.Homing.Homing_Sequence.Stop_HomingConvSeq();
                                //CGS.Calibration.RoboVisionCalib_Seq.Stop_RoboVisionCalibSeq();
                                //Robot_Reset_Sequence.Stop_Robot_Reset();
                                //GlobalVariable.b_gHoming = false;
                                //emergency_pressed = true;
                                //safety_error = true;


                                GlobalVariable.bautoseq_running = false;
                                emergency_pressed = true;
                                safety_error = true;
                                    }
                                }
                                else
                                {
                                    iSafetyStep = 200;
                                }
                                //break;

                            //case 200:
                                if (GlobalVariable.DI[(int)DIDO.EInput.E_Stop_Button_Sfty_Fb])
                                {
                                    iSafetyStep = 300;
                                }
                                else
                                {
                                    if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.Emg_Pressed_Error].AlarmHappen||GlobalVariable.Machine_State==GlobalVariable.MachineStatus.Ideal)
                                    {
                                        if (!GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Lift_Cyl_Up])
                                        {
                                            Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder].Cylinder_Retract();
                                        }
                                        if (!GlobalVariable.DI[(int)EInput.Rolling_Conv_Press_maintain_lift_cyl_Up])
                                        {
                                            Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Pallet_Lifting_cylinder].Cylinder_Retract();
                                        }
                                        GlobalVariable.AlarmTrigger(DIDO.ECode.Emg_Pressed_Error, true, 0);
                                    }
                                    else
                                    {
                                        iSafetyStep = 200;
                                        //break;
                                    }
                                    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running || GlobalVariable.bautoseq_running)
                                    {

                                        GlobalVariable.b_gPause = true;

                                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Pause_CMD);
                                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Continue_CMD);

                                        ObjectList.Rolling_gantry_X.PauseAxis();
                                        ObjectList.Rolling_gantry_Y.PauseAxis();
                                        ObjectList.Rolling_gantry_Z.PauseAxis();

                                        GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Pause;

                            }
                                    GlobalVariable.bautoseq_running = false;
                                    emergency_pressed = true;
                                    safety_error = true;
                                }
                                //break;

                            //case 300:
                                if (GlobalVariable.DI[(int)DIDO.EInput.Main_Air_Press_Fb])
                                {
                                    iSafetyStep = 100;
                                    safety_error = false;
                                }
                                else
                                {
                                    if (!GlobalVariable.g_lstAlarmInfo[(int)ECode.MainAir_FB_Error].AlarmHappen)
                                    {
                                        GlobalVariable.AlarmTrigger(DIDO.ECode.MainAir_FB_Error, true, 0);
                                    }
                                    else
                                    {
                                        iSafetyStep = 100;
                                    }
                                    safety_error = true;
                                }
                                //break;
                        }

                    }
                //}
            }
            catch (Exception ex)
            {
                Stop_Safety();
                await Task.Delay(100);
                Start_Safety();
            }
        }
    }
}
