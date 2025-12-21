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
    public class CCD_Dynamic
    {

        private static CancellationTokenSource _cts;
        public static int iCCDDynamicStep = 10;
        private static int iWorkConRotateSec = 5000; //millisec
        public static string StationName = "";
        public static string ModuleName = "CalibrationSequence";
        public static string CG_Color = "CG_Black";
        public static Stopwatch SW_Timeout = new Stopwatch();
        private static int No_of_Triggers = 33;
        private static int Current_Trigger = 0;
        private static Master.CommonClass.CCD_Master CCD;
        private static Robot_Master Robot;
        public static void Start_CCDDynamicSeq()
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
            iCCDDynamicStep = 100;
            Task.Run(() => CCDDynamicSeq(_cts.Token));
        }

        public static void Stop_CCDDynamicSeq()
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
        public static async Task CCDDynamicSeq(CancellationToken ct)
        {

            //sent 6 dummy data to robot in robo command
            //robo gives 6 feedback data
            //sent this 6 data to vision
            //proccess repeats until calibration is over

            try
            {
                StationName = "CCDDynamic";
                //await _semaphoreLoading.WaitAsync();
                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(100);
                    //if (!GlobalVariable.b_gPause)
                    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                        switch (iCCDDynamicStep)
                        {
                            case 100:
                                if (Master.Robot.Robot_Mode_Selection(Master.Robot.RobotMode.Dynamic))
                                {
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 100: Robot dynamic mode started", "");
                                    #endregion
                                    #region Next Case
                                    iCCDDynamicStep = 150;
                                    #endregion
                                }
                                break;

                            case 150:
                                #region Interlock
                                if (GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Ent_Pres_Sen])
                                #endregion
                                {
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 150: Loading conveyor Entry Presense Condition Check", "");
                                    #endregion
                                    #region Action
                                    if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Retract() &&
                                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                    {
                                        CG_Color = "CG_Black";
                                        #region Next Case
                                        iCCDDynamicStep = 200;
                                        #endregion
                                    }
                                    #endregion
                                }
                                break;

                            case 200:
                                #region Action
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].MoveForward();
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].MoveForward();
                                //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].MoveForward();
                                //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].MoveForward();
                                #endregion
                                #region Running Log
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 200: Turn on Loading and working conveyor", "");
                                #endregion
                                SW_Timeout.Restart();
                                #region Next Case
                                iCCDDynamicStep = 300;
                                #endregion
                                break;

                            case 300:
                                if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Inp_Sen])//check working conveyor entry sensor need to be add in interlock
                                {
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 300: Turn off working conveyor based on pallet inplace sensor", "");
                                    #endregion
                                    await Task.Delay(200);
                                    #region Action
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                    //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                    //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                    #endregion
                                    if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                    {
                                        #region Next Case
                                        iCCDDynamicStep = 400;
                                        #endregion
                                    }
                                }
                                else if (SW_Timeout.ElapsedMilliseconds > 10000)
                                {
                                    CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, "Loading Conveyor & Working Conveyor");
                                    #region Action
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                    //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                    //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                    #endregion
                                    Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend();
                                    #region Next Case
                                    iCCDDynamicStep = 100;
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
                                    iCCDDynamicStep = 500;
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
                                    //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Pos_Cyl_Clamp_Timeout_Error, true, 0);
                                }
                                iCCDDynamicStep = 600;
                                break;
                            #endregion

                            case 600:
                                Log_FileName = DateTime.Now.ToString("dd-MM-yyyy_HH_mm_ss");
                                if(CCD.CG_Inspect_Trigger())
                                {
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: CG Inspect Trigger", "");
                                    #endregion
                                    SW_Timeout.Restart();
                                    iCCDDynamicStep = 700;
                                }
                                else
                                {
                                    //Need to add CCD Error
                                }
                                //if (ObjectList.CCD1.Send("CGInspect,Straight") || GlobalVariable.CCD_Bypass)
                                //{
                                //    ObjectList.CCD_Log.Log("Send : CGInspect,Straight");
                                //}
                                break;

                            case 700:
                                if (ObjectList.CCD1.Receive().Contains("CGInspect,1") || GlobalVariable.CCD_Bypass)
                                {
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 700: CG Inspect Trigger Response received", "");
                                    #endregion
                                    ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                    CCD.CG_Inspect_Receive(ObjectList.CCD1.Receive());
                                    iCCDDynamicStep = 800;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.CCD_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    DialogResult result = MessageBox.Show("Do you want to retry CGInspect Trigger?", "Retry", MessageBoxButtons.YesNo);
                                    if(result == DialogResult.Yes)
                                    {
                                        iCCDDynamicStep = 600;
                                    }
                                    else
                                    {
                                        iCCDDynamicStep = 2700;
                                    }
                                }
                                break;

                            case 800:
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.DY1_0))
                                {
                                    SW_Timeout.Restart();
                                    iCCDDynamicStep = 900;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                }
                                //if (ObjectList.Robot.Send("DY1_0,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;

                            case 900:
                                if (ObjectList.Robot.Receive().Contains("DY1_0,0,1"))
                                {
                                    iCCDDynamicStep = 1000;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.Robot_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    Stop_CCDDynamicSeq();
                                    MessageBox.Show("Sequence stopped due to Robot timeout");
                                }
                                break;

                            case 1000:
                                if (GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.Robot_vaccum_detection_1) &&
                                   GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.Robot_vaccum_detection_2))
                                {
                                    iCCDDynamicStep = 1100;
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
                                        iCCDDynamicStep = 1200;
                                    }
                                }
                                break;

                            case 1200:
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.DY1_1))
                                {
                                    iCCDDynamicStep = 1300;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                }
                                //if (ObjectList.Robot.Send("DY1_1,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;

                            case 1300:
                                if (ObjectList.Robot.Receive().Contains("DY1_1,0,1"))
                                {
                                    iCCDDynamicStep = 1400;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.Robot_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    Stop_CCDDynamicSeq();
                                    MessageBox.Show("Sequence stopped due to Robot timeout");
                                }
                                break;

                            case 1400:
                                if(CCD.ICE_Camera_Trigger("SN",GlobalVariable.Color_Code))
                                {
                                    SW_Timeout.Restart();
                                    iCCDDynamicStep = 1500;
                                }
                                else
                                {
                                    //Need to add CCD error
                                }
                                //if (ObjectList.CCD1.Send("ICECamera,SN,Color,ICEImageFileName​") || GlobalVariable.CCD_Bypass)
                                //{
                                //    ObjectList.CCD_Log.Log("Send : ICECamera,SN,Color,ICEImageFileName");
                                //}
                                break;

                            case 1500:
                                if (ObjectList.CCD1.Receive().Contains("ICECamera,1") || GlobalVariable.CCD_Bypass)
                                {
                                    ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                    iCCDDynamicStep = 1600;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.CCD_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    DialogResult result = MessageBox.Show("Do you want to retry ICECamera Trigger?", "Retry", MessageBoxButtons.YesNo);
                                    if (result == DialogResult.Yes)
                                    {
                                        iCCDDynamicStep = 1400;
                                    }
                                    else
                                    {
                                        iCCDDynamicStep = 2700;
                                    }
                                }
                                break;

                            case 1600:
                                if(CCD.HSG_Pose1_Trigger("SN", GlobalVariable.Color_Code))
                                {
                                    SW_Timeout.Restart();
                                    iCCDDynamicStep = 1700;
                                }
                                else
                                {
                                    //Need to add CCD Error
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
                                    iCCDDynamicStep = 1800;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.CCD_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    DialogResult result = MessageBox.Show("Do you want to retry HSG Pose1 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                    if (result == DialogResult.Yes)
                                    {
                                        iCCDDynamicStep = 1600;
                                    }
                                    else
                                    {
                                        iCCDDynamicStep = 2700;
                                    }
                                }
                                break;

                            case 1800:
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.DY1_2))
                                {
                                    iCCDDynamicStep = 1900;
                                    SW_Timeout.Restart();
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                }
                                //if (ObjectList.Robot.Send("DY1_2,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;

                            case 1900:
                                if (ObjectList.Robot.Receive().Contains("DY1_2,0,1"))
                                {
                                    Robot.Robot_Dynamic_Receive(ObjectList.Robot.Receive());
                                    iCCDDynamicStep = 2000;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.Robot_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    Stop_CCDDynamicSeq();
                                    MessageBox.Show("Sequence stopped due to Robot timeout");
                                }
                                break;

                            case 2000:
                                if(CCD.HSG_Pose2_Trigger("SN", GlobalVariable.Color_Code))
                                {
                                    SW_Timeout.Restart();
                                    iCCDDynamicStep = 2100;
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
                                    iCCDDynamicStep = 2200;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.CCD_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    DialogResult result = MessageBox.Show("Do you want to retry HSG Pose2 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                    if (result == DialogResult.Yes)
                                    {
                                        iCCDDynamicStep = 2000;
                                    }
                                    else
                                    {
                                        iCCDDynamicStep = 2700;
                                    }
                                }
                                break;

                            case 2200:
                                if (CCD.CG_Pose1_Trigger("SN", CG_Color,""))
                                {
                                    SW_Timeout.Restart();
                                    iCCDDynamicStep = 2300;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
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
                                    ObjectList.Dynamic_Log.Log_FilePath(Log_FileName, GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_X1] + ","
                                                              + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Y1] + ","
                                                              + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Z1] + ","
                                                              + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_U1] + ","
                                                              + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_V1] + ","
                                                              + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_W1]);
                                    iCCDDynamicStep = 2400;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.CCD_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    DialogResult result = MessageBox.Show("Do you want to retry CG Pose1 Trigger?", "Retry", MessageBoxButtons.YesNo);
                                    if (result == DialogResult.Yes)
                                    {
                                        iCCDDynamicStep = 2200;
                                        CG_Color = "CG_Black2";
                                    }
                                    else
                                    {
                                        iCCDDynamicStep = 2700;
                                    }
                                }
                                break;

                            case 2400:
                                if (Robot.Robot_Sequence_Selection(Robot_Master.RobotSequence.DY1_3))
                                {
                                    SW_Timeout.Restart();
                                    iCCDDynamicStep = 2500;
                                }
                                else
                                {
                                    GlobalVariable.AlarmTrigger(ECode.Robot_Error_Command, true, 0);
                                }
                                //if (ObjectList.Robot.Send("DY1_3,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                //{
                                //}
                                break;

                            case 2500:
                                if (ObjectList.Robot.Receive().Contains("DY1_3,0,1"))
                                {
                                    Robot.Robot_Dynamic_Receive(ObjectList.Robot.Receive());
                                    iCCDDynamicStep = 2600;
                                }
                                else if (SW_Timeout.ElapsedMilliseconds >= GlobalVariable.Robot_Timeout)
                                {
                                    //GlobalVariable.AlarmTrigger(DIO.DIDO.ECode.timeout, true, 0);
                                    Stop_CCDDynamicSeq();
                                    MessageBox.Show("Sequence stopped due to Robot timeout");
                                }
                                break;

                            case 2600:
                                if (Current_Trigger >= No_of_Triggers)
                                {
                                    Current_Trigger = 0;
                                    iCCDDynamicStep = 2700;
                                }
                                else
                                {
                                    Current_Trigger++;
                                    iCCDDynamicStep = 2200;
                                }
                                break;

                            case 2700:
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: Wait until robot vaccuum 1 & 2 detection and extend CG Open cylinder", "");
                                #endregion
                                if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_CG_Open_Cylinder].Cylinder_Retract() &&
                                    GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.Robot_vaccum_detection_1) &&
                                    GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.Robot_vaccum_detection_2))
                                {
                                    iCCDDynamicStep = 2800;
                                }
                                break;

                            case 2800:
                                if (GlobalVariable.DI[(int)DIDO.EInput.Robot_vaccum_detection_1] &&
                                    GlobalVariable.DI[(int)DIDO.EInput.Robot_vaccum_detection_2])
                                {
                                    if (Master.Robot.Robot_Mode_Selection(Master.Robot.RobotMode.Initialize, 50000))
                                    {
                                        iCCDDynamicStep = 2900;
                                    }
                                }
                                break;

                            #region Working Conveyor Clamping Cylinder Retract
                            case 2900:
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
                                iCCDDynamicStep = 3000;
                                break;
                            #endregion

                            #region Working conveyor Lift Pallet Cylinder Retract
                            case 3000:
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
                                iCCDDynamicStep = 3100;
                                break;
                            #endregion

                            case 3100:
                                if (!GlobalVariable.DI[(int)DIDO.EInput.Rolling_Conv_Exit_Sen])
                                {
                                    if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Retract() &&
                                        Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Retract())
                                    {
                                        iCCDDynamicStep = 3200;
                                    }
                                }
                                else if (SW_Timeout.ElapsedMilliseconds > 10000)
                                {
                                    MessageBox.Show("Kindly remove pallet at Exit station");
                                    iCCDDynamicStep = 3100;
                                }
                                break;

                            case 3200:
                                #region Action
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].MoveForward();
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].MoveForward();
                                //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].MoveForward();
                                //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].MoveForward();
                                #endregion
                                iCCDDynamicStep = 3300;
                                break;

                            case 3300:
                                if (GlobalVariable.DI[(int)DIDO.EInput.Rolling_Conv_Exit_Sen] &&
                                   !GlobalVariable.DI[(int)DIDO.EInput.Rolling_Conv_Pall_Inp_Sen])
                                {
                                    #region Action
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                                    //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                                    //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                                    #endregion
                                    iCCDDynamicStep = 3400;
                                }
                                break;

                            case 3400:
                                if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Extend() &&
                                    Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Extend() &&
                                    Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                {
                                    MessageBox.Show("Dynamic Sequence Completed");
                                    iCCDDynamicStep = 100;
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
