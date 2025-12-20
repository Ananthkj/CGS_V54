using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ExceptionLib;
using static DIO.DIDO;
using static Master.GlobalVariable;
using CGS_V54;
using DynamicCylinders;
//using Advantech;
using System.Security.AccessControl;
using IO_Stepper;
using CGS_V54.Robot;

namespace Master.Functions
{
    public class GRRWorking
    {
        private static CancellationTokenSource _cts;
        public static int iGRRWorkingStep = 10;
        public static string StationName = "";
        public static string ModuleName = "GRRWorking";
        public static bool GRR_Working_Seq_Start = false;
        public static int count = 0;

        public static async Task WorkingConvSeq(CancellationToken ct)
        {
            try
            {
                Dictionary<string, (dynamic Vision, string Command)> ccdCommands = new Dictionary<string, (dynamic Vision, string Command)>();
                StationName = "WorkingConveyor";
                while (!ct.IsCancellationRequested)
                {
                    if (GlobalVariable.b_gPause)
                    {
                        return;
                    }
                    switch (iGRRWorkingStep)
                    {
                        #region Initially Working Conveyor Stopper Cylinder Up condition	
                        case 10:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 10: Working conveyor sequence started", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Work_Conv_Stp_Cyl_Down])
                            {
                                await Task.Delay(1000);
                                if (!GlobalVariable.DI[(int)EInput.Work_Conv_Stp_Cyl_Down])
                                {
                                    //GlobalVariable.AlarmTrigger(ECode.WorkingConvStopperCyl_Up_Timeout_Error, true, 0);
                                }
                                iGRRWorkingStep = 20;
                            }
                            break;
                        #endregion
                        #region Working Conveyor motor begins to rotate( while detect the pallet entry sensor)	
                        case 20:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 10: Working conveyor  motor rotates", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Ent_Pres_Sen])
                            {
                                IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.WorkingConveyor].Forward();
                                //ServoList.WorkingConveyor.Jog(0, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].DeAcc);
                            }
                            break;
                        #endregion
                        #region Once pallet is reaches working conveyor/lifting platform, Working Conveyor Pallet Inplace Sensor detect the pallet	
                        case 30:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 30:  pallet is reaches working conveyor", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Inp_Sen])
                            {
                                iGRRWorkingStep = 40;
                            }
                            else
                            {
                                //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Pos_Cyl_Clamp_Timeout_Error, true, 0);
                            }
                            break;
                        #endregion
                        #region Working Conveyor motor stops.	
                        case 40:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 40:  Working Conveyor motor stops.", "");
                            #endregion
                            IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.RollingConveyor].Stop();
                            //ServoList.WorkingConveyor.Stop();
                            iGRRWorkingStep = 50;
                            break;
                        #endregion
                        #region Pallet is lifted up with the help of lifter cylinder (lift-up module) 	
                        case 50:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 50: Pallet cylinder lifts up.", "");
                            #endregion
                            if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder].Cylinder_Extend())
                            {
                                Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Pallet_Lifting_Cylinder].Cylinder_Extend();
                                iGRRWorkingStep = 60;
                                //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Lift_Cyl_Up_Timeout_Error, true, 0);
                            }
                            break;
                        #endregion
                        #region Working Conveyor Pallet Positioning Cylinder Clamp the pallet	
                        case 60:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 60:Working Conveyor Pallet Positioning Cylinder Clamp", "");
                            #endregion
                            if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Clamp_Cylinder].Cylinder_Extend())
                            {
                                Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Clamp_Cylinder].Cylinder_Extend();
                                iGRRWorkingStep = 60;
                            }
                            break;
                        #endregion
                        #region CCD 1,2,4,5 will trigger the CG inspect  to check the CG postion, If inspection is ok go to nxt step	
                        case 70:
                            if (!Robo_CG_Installation.CG_Sequence_Start)
                            {
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 70:CCD 1,2,4,5 will trigger the CG inspect ", "");
                                #endregion
                                iGRRWorkingStep = 80;
                            }
                            break;
                        #endregion
                        #region robot sequence completes
                        case 80:
                            if (!Robo_CG_Installation.CG_Sequence_Start)
                            {
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 80:   ", "");
                                #endregion
                                iGRRWorkingStep = 90;
                            }
                            break;
                        #region repeat 9 times
                        case 81:
                            if (Robo_CG_Installation.CG_Sequence_Start)
                            {
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 80:   ", "");
                                #endregion
                                iGRRWorkingStep = 80;
                                if (count < 9)
                                {
                                    Robo_CG_Installation.CG_Sequence_Start = true;
                                    count++;
                                }

                            }
                            break;
                        #endregion
                        #endregion
                        #region Working Conveyor Palllet Positioning Cylinder Unclamp 	
                        case 90:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 700: Working Conveyor Clamping Cylinder Retract", "");
                            #endregion
                            if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Clamp_Cylinder].Cylinder_Retract())
                            {
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 700: Working Conveyor Clamping Cylinder Retract Timeout", "");
                                #endregion
                                //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Pos_Cyl_Unclamp_Timeout_Error, true, 0);
                            }
                            iGRRWorkingStep = 100;
                            break;
                        #endregion
                        #region Working Conveyor Palllet Lifting Cylinder Down	
                        case 100:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 100: Working Conveyor Down", "");
                            #endregion
                            if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Clamp_Cylinder].Cylinder_Retract())
                            {
                                #region Logger
                                await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 100: Working Conveyor Clamping Cylinder Retract Timeout", "");
                                #endregion
                                //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Pall_Pos_Cyl_Unclamp_Timeout_Error, true, 0);
                            }
                            else
                            {
                                Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Clamp_Cylinder].Cylinder_Retract();
                                iGRRWorkingStep = 110;
                            }
                            break;
                        #endregion
                        #region After Pallet moves down, Stopper cylinder moves down
                        case 110:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 110: Stopper cylinder moves down", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Work_Conv_Stp_Cyl_Up])
                            {
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 110: Rolling conveyor stopper cylinder extend Timeout", "");
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.UnloadingConvStopperCyl_Up_Timeout_Error, true, 0);
                                }
                            }
                            else
                            {
                                iGRRWorkingStep = 110;
                            }
                            break;
                        #endregion
                        #region Working Conveyor motor start rotates and it transfer to Unloading Conveyor	
                        case 120:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 120: Working conveyor stopper cylinder down", "");
                            #endregion
                            //ServoList.WorkingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].DeAcc);
                            //ServoList.RollingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.UnLoadingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.UnLoadingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.UnLoadingConveyor].DeAcc);
                            IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.WorkingConveyor].Forward();
                            IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.RollingConveyor].Forward();
                            iGRRWorkingStep = 120;
                            break;
                        #endregion
                        #region Once cross the pallet for unloading conveyor pallet entry sensor
                        case 130:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 130: Once cross the pallet for unloading conveyor", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Ent_Pres_Sen])
                            {

                                iGRRWorkingStep = 140;
                            }
                            break;
                        #endregion
                        #region Working conveyor stopper cylinder lift up	
                        case 140:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 140: Once cross the pallet for unloading conveyor", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Stp_Cyl_Down])
                            {
                                Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Extend();
                            }
                            break;
                        #endregion
                        #region Working Conveyor motor stops.	
                        case 150:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 150: Working Conveyor motor stops.", "");
                            #endregion
                            IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.WorkingConveyor].Stop();
                            //ServoList.WorkingConveyor.Stop();
                            break;
                        #endregion
                        #region Pallet with HSG moves to unloading conveyor	
                        case 160:
                            #region Logger
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 160: Pallet with HSG moves to unloading conveyor", "");
                            #endregion
                            break;
                            #endregion

                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
    }
}