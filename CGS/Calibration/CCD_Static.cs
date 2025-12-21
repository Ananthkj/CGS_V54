using Advantech.Motion;
using DIO;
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
    public class CCD_Static
    {

        private static CancellationTokenSource _cts;
        public static int iCCDStaticStep = 10;
        private static int iWorkConRotateSec = 5000; //millisec
        public static string StationName = "";
        public static string ModuleName = "CalibrationSequence";
        public static string CG_Color = "CG_Black";
        public static Stopwatch SW_Timeout = new Stopwatch();
        private static int No_of_Triggers = 34;
        private static int Current_Trigger = 0;
        private static Master.CommonClass.CCD_Master CCD;
        private static Robot_Master Robot;

        public static void Start_CCDStaticSeq()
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
            _cts = new CancellationTokenSource();
            iCCDStaticStep = 100;
            Task.Run(() => CCDStaticSeq(_cts.Token));
        }

        public static void Stop_CCDStaticSeq()
        {
            _cts?.Cancel();
            if (_cts != null)
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = null;
            }
        }

        public static string Log_FileName = string.Empty;

        public static async Task CCDStaticSeq(CancellationToken ct)
        {

            //sent 6 dummy data to robot in robo command
            //robo gives 6 feedback data
            //sent this 6 data to vision
            //proccess repeats until calibration is over

            try
            {
                StationName = "CCDStatic";
                //await _semaphoreLoading.WaitAsync();
                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(100);
                    //if (!GlobalVariable.b_gPause)
                    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                        switch (iCCDStaticStep)
                        {
                            case 100:
                                if (Master.Robot.Robot_Mode_Selection(Master.Robot.RobotMode.Static))
                                {
                                    #region Next Case
                                    iCCDStaticStep = 150;
                                    #endregion
                                }
                                break;

                            case 150:
                                #region Interlock
                                if (GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Ent_Pres_Sen])
                                #endregion
                                {
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 100: Loading conveyor Entry Presense Condition Check", "");
                                    #endregion
                                    #region Action
                                    if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Retract() &&
                                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                    {
                                        CG_Color = "CG_Black";
                                        #region Next Case
                                        iCCDStaticStep = 200;
                                        #endregion
                                    }
                                    #endregion
                                }
                                break;

                            case 200:
                                #region Action
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].MoveForward();
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].MoveForward();
                                #endregion
                                SW_Timeout.Restart();
                                #region Next Case
                                iCCDStaticStep = 300;
                                #endregion
                                break;

                            case 300:
                                if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Inp_Sen])//check working conveyor entry sensor need to be add in interlock
                                {
                                    #region Action
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                    #endregion
                                    if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                    {
                                        #region Next Case
                                        iCCDStaticStep = 400;
                                        #endregion
                                    }
                                }
                                else if (SW_Timeout.ElapsedMilliseconds > 10000)
                                {
                                    CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, "Loading Conveyor & Working Conveyor");
                                    #region Action
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                    #endregion
                                    Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend();
                                    #region Next Case
                                    iCCDStaticStep = 100;
                                    #endregion
                                }
                                break;

                            #region Working conveyor Lifting cylinder extend
                            case 400:
                                if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Inp_Sen])//check working conveyor entry sensor need to be add in interlock
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 400: Working conveyor Lifting cylinder extend", "");
                                    #endregion
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder].Cylinder_Extend())
                                    {
                                        #region Logger
                                        await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 400: Lift Pallet Cylinder Extend Timeout", "");
                                        #endregion
                                        //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Lift_Cyl_Up_Timeout_Error, true, 0);
                                    }
                                    iCCDStaticStep = 500;
                                    break;
                                }
                                break;
                            #endregion

                            #region Working conveyor pallet clamping for positioning
                            case 500:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 500: Working Conveyor Clamping Cylinder Extend", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Clamp_Cylinder].Cylinder_Extend())
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 500: Working Conveyor Clamping Cylinder Extend Timeout", "");
                                    #endregion
                                    break;
                                    //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Pos_Cyl_Clamp_Timeout_Error, true, 0);
                                }
                                iCCDStaticStep = 600;
                                break;
                            #endregion

                            case 600:
                                Log_FileName = DateTime.Now.ToString("dd-MM-yyyy_HH_mm_ss");
                                if (CCD.CG_Inspect_Trigger())
                                {
                                    SW_Timeout.Restart();
                                    iCCDStaticStep = 700;
                                }
                                else
                                {
                                    //Need to add CCD Error
                                }
                                //if (ObjectList.CCD1.Send("CGInspect,Straight") || GlobalVariable.CCD_Bypass)
                                //{
                                //}
                                break;

                            case 700:
                                if (ObjectList.CCD1.Receive().Contains("CGInspect,1") || GlobalVariable.CCD_Bypass)
                                {
                                    ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                    CCD.CG_Inspect_Receive(ObjectList.CCD1.Receive());
                                    iCCDStaticStep = 800;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.CCD_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    DialogResult result = MessageBox.Show("Do you want to retry CG Inspect Trigger?", "Retry", MessageBoxButtons.YesNo);
                                    if (result == DialogResult.Yes)
                                    {
                                        iCCDStaticStep = 600;
                                    }
                                    else
                                    {
                                        iCCDStaticStep = 2500;
                                    }
                                }
                                break;

                            case 800:
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.ST1_0))
                                {
                                    SW_Timeout.Restart();
                                    iCCDStaticStep = 900;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                }
                                //if (ObjectList.Robot.Send("ST1_0,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;

                            case 900:
                                if (ObjectList.Robot.Receive().Contains("ST1_0,0,1"))
                                {
                                    iCCDStaticStep = 1000;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds > GlobalVariable.Robot_Timeout)
                                {
                                    Stop_CCDStaticSeq();
                                    MessageBox.Show("Sequence stopped due to Robot Timeout");
                                }
                                break;

                            case 1000:
                                if (GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.Robot_vaccum_detection_1) &&
                                   GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.Robot_vaccum_detection_2))
                                {
                                    iCCDStaticStep = 1100;
                                }
                                break;

                            case 1100:
                                if (GlobalVariable.DI[(int)DIDO.EInput.Robot_vaccum_detection_1] &&
                                    GlobalVariable.DI[(int)DIDO.EInput.Robot_vaccum_detection_2])
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: Wait until robot vaccuum 1 & 2 detection and extend CG Open cylinder", "");
                                    #endregion
                                    if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Open_Cylinder].Cylinder_Extend())
                                    {
                                        iCCDStaticStep = 1200;
                                    }
                                }
                                break;

                            case 1200:
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.ST1_1))
                                {
                                    SW_Timeout.Restart();
                                    iCCDStaticStep = 1300;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                }
                                //if (ObjectList.Robot.Send("ST1_1,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;

                            case 1300:
                                if (ObjectList.Robot.Receive().Contains("ST1_1,0,1"))
                                {
                                    iCCDStaticStep = 1400;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds > GlobalVariable.Robot_Timeout)
                                {
                                    Stop_CCDStaticSeq();
                                    MessageBox.Show("Sequence stopped due to Robot Timeout");
                                }
                                break;

                            case 1400:
                                if(CCD.ICE_Camera_Trigger("SN", GlobalVariable.Color_Code))
                                {
                                    SW_Timeout.Restart();
                                    iCCDStaticStep = 1500;
                                }
                                else
                                {
                                    //Need to CCD Error
                                }
                                //if (ObjectList.CCD1.Send("ICECamera,SN,Color,ICEImageFileName​") || GlobalVariable.CCD_Bypass)
                                //{
                                //}
                                break;

                            case 1500:
                                if (ObjectList.CCD1.Receive().Contains("ICECamera,1") || GlobalVariable.CCD_Bypass)
                                {
                                    ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                    iCCDStaticStep = 1600;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.CCD_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    DialogResult result = MessageBox.Show("Do you want to retry ICECamera Trigger?", "Retry", MessageBoxButtons.YesNo);
                                    if (result == DialogResult.Yes)
                                    {
                                        iCCDStaticStep = 1400;
                                    }
                                    else
                                    {
                                        iCCDStaticStep = 2500;
                                    }
                                }
                                break;

                            case 1600:
                                if(CCD.HSG_Pose1_Trigger("SN", GlobalVariable.Color_Code))
                                {
                                    SW_Timeout.Restart();
                                    iCCDStaticStep = 1700;
                                }
                                else
                                {
                                    //Need to CCD Error
                                }
                                //if (ObjectList.CCD1.Send("HSGPose,SN,Color,1​") || GlobalVariable.CCD_Bypass)
                                //{
                                //    ObjectList.CCD_Log.Log("Send : HSGPose,SN,Color,1​");
                                //}
                                break;

                            case 1700:
                                if (ObjectList.CCD1.Receive().Contains("HSGPose,1") || GlobalVariable.CCD_Bypass)
                                {
                                    ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                    CCD.HSG_Pose1_Receive(ObjectList.CCD1.Receive());
                                    iCCDStaticStep = 1800;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.CCD_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    DialogResult result = MessageBox.Show("Do you want to retry HSG Pose1 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                    if (result == DialogResult.Yes)
                                    {
                                        iCCDStaticStep = 1600;
                                    }
                                    else
                                    {
                                        iCCDStaticStep = 2500;
                                    }
                                }
                                break;

                            case 1800:
                                if(Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.ST1_2))
                                {
                                    SW_Timeout.Restart();
                                    iCCDStaticStep = 1900;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                }
                                //if (ObjectList.Robot.Send("ST1_2,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;

                            case 1900:
                                if (ObjectList.Robot.Receive().Contains("ST1_2,0,1"))
                                {
                                    iCCDStaticStep = 2000;
                                }
                                else if(SW_Timeout.ElapsedMilliseconds>GlobalVariable.Robot_Timeout)
                                {
                                    Stop_CCDStaticSeq();
                                    MessageBox.Show("Sequence stopped due to Robot Timeout");
                                }
                                break;

                            case 2000:
                                if(CCD.HSG_Pose2_Trigger("SN", GlobalVariable.Color_Code))
                                {
                                    SW_Timeout.Restart();
                                    iCCDStaticStep = 2100;
                                }
                                else
                                {
                                    //Need to add CCD Error
                                }
                                //if (ObjectList.CCD1.Send("HSGPose,SN,Color,2​") || GlobalVariable.CCD_Bypass)
                                //{
                                //    ObjectList.CCD_Log.Log("Send : HSGPose,SN,Color,2");
                                //}
                                break;

                            case 2100:
                                if (ObjectList.CCD1.Receive().Contains("HSGPose,1") || GlobalVariable.CCD_Bypass)
                                {
                                    ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                    CCD.HSG_Pose2_Receive(ObjectList.CCD1.Receive());
                                    iCCDStaticStep = 2200;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.CCD_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    DialogResult result = MessageBox.Show("Do you want to retry HSG Pose2 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                    if (result == DialogResult.Yes)
                                    {
                                        iCCDStaticStep = 2000;
                                    }
                                    else
                                    {
                                        iCCDStaticStep = 2500;
                                    }
                                }
                                break;

                            case 2200:
                                Robot.Robot_Static_Receive(ObjectList.Robot.Receive());
                                if (CCD.CG_Pose1_Trigger("SN", CG_Color, ""))
                                {
                                    SW_Timeout.Restart();
                                    iCCDStaticStep = 2300;
                                }
                                else
                                {
                                    //Need to add CCD error
                                }
                                //if (ObjectList.CCD1.Send("CGPose,SN,Color,1,posX,posY,posZ,posRX,posRY,posRZ, PoseNum, deltaX,deltaY,deltaZ,deltaRX,deltaRY,deltaRZ,​deltaX,deltaY,deltaZ,deltaRX,deltaRY,deltaRZ,") || GlobalVariable.CCD_Bypass)
                                //{
                                //    ObjectList.CCD_Log.Log("Send : CGPose,SN,Color,1,posX,posY,posZ,posRX,posRY,posRZ, PoseNum, deltaX,deltaY,deltaZ,deltaRX,deltaRY,deltaRZ,​deltaX,deltaY,deltaZ,deltaRX,deltaRY,deltaRZ​");
                                //}
                                break;

                            case 2300:
                               
                                if (ObjectList.CCD1.Receive().Contains("CGPose,1") || GlobalVariable.CCD_Bypass)
                                {
                                    ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                    CCD.CG_Pose1_Receive(ObjectList.CCD1.Receive());
                                    ObjectList.Static_Log.Log_FilePath(Log_FileName, GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_X1] + ","
                                                              + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Y1] + ","
                                                              + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Z1] + ","
                                                              + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_U1] + ","
                                                              + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_V1] + ","
                                                              + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_W1]);
                                    iCCDStaticStep = 2400;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.CCD_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    DialogResult result = MessageBox.Show("Do you want to retry CG Pose1 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                    if (result == DialogResult.Yes)
                                    {
                                        CG_Color = "CG_Black2";
                                        iCCDStaticStep = 2200;
                                    }
                                    else
                                    {
                                        iCCDStaticStep = 2500;
                                    }
                                }
                                break;

                            case 2400:
                                if (Current_Trigger > No_of_Triggers)
                                {
                                    Current_Trigger = 0;
                                    iCCDStaticStep = 2500;
                                }
                                else
                                {
                                    Current_Trigger++;
                                    iCCDStaticStep = 2200;
                                }
                                break;

                            case 2500:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: Wait until robot vaccuum 1 & 2 detection and extend CG Open cylinder", "");
                                #endregion
                                if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Open_Cylinder].Cylinder_Retract() &&
                                    GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.Robot_vaccum_detection_1) &&
                                    GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.Robot_vaccum_detection_2))
                                {
                                    iCCDStaticStep = 2600;
                                }
                                break;

                            case 2600:
                                if (GlobalVariable.DI[(int)DIDO.EInput.Robot_vaccum_detection_1] &&
                                    GlobalVariable.DI[(int)DIDO.EInput.Robot_vaccum_detection_2])
                                {
                                    if (Master.Robot.Robot_Mode_Selection(Master.Robot.RobotMode.Initialize, 50000))
                                    {
                                        iCCDStaticStep = 2700;
                                    }
                                }
                                break;

                            #region Working Conveyor Clamping Cylinder Retract
                            case 2700:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2700: Working Conveyor Clamping Cylinder Retract", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Clamp_Cylinder].Cylinder_Retract())
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 2700: Working Conveyor Clamping Cylinder Retract Timeout", "");
                                    #endregion
                                    break;
                                    //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Pos_Cyl_Unclamp_Timeout_Error, true, 0);
                                }
                                iCCDStaticStep = 2800;
                                break;
                            #endregion

                            #region Working conveyor Lift Pallet Cylinder Retract
                            case 2800:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2800: Working conveyor Lift Pallet Cylinder Retract", "");
                                #endregion
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder].Cylinder_Retract())
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 2800: Lift Pallet Cylinder Retract Timeout", "");
                                    #endregion
                                    break;
                                    //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Lift_Cyl_Down_Timeout_Error, true, 0);
                                }
                                SW_Timeout.Restart();
                                iCCDStaticStep = 2900;
                                break;
                            #endregion

                            case 2900:
                                if (!GlobalVariable.DI[(int)DIDO.EInput.Rolling_Conv_Exit_Sen])
                                {
                                    if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Retract() &&
                                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Retract())
                                    {
                                        iCCDStaticStep = 3000;
                                    }
                                }
                                else if (SW_Timeout.ElapsedMilliseconds > 10000)
                                {
                                    MessageBox.Show("Kindly remove pallet at Exit station");
                                    iCCDStaticStep = 2900;
                                }
                                break;

                            case 3000:
                                #region Action
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].MoveForward();
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].MoveForward();
                                #endregion
                                iCCDStaticStep = 3100;
                                break;

                            case 3100:
                                if (GlobalVariable.DI[(int)DIDO.EInput.Rolling_Conv_Exit_Sen] &&
                                   !GlobalVariable.DI[(int)DIDO.EInput.Rolling_Conv_Pall_Inp_Sen])
                                {
                                    #region Action
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                                    #endregion
                                    iCCDStaticStep = 3200;
                                }
                                break;

                            case 3200:
                                if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Extend() &&
                                    Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Extend() &&
                                    Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                {
                                    MessageBox.Show("Static Sequence Completed");
                                    iCCDStaticStep = 100;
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
