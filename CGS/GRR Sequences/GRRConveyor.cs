using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
//using Advantech;
using DIO;
using DynamicCylinders;
using ExceptionLib;
using IO_Stepper;
using static DIO.DIDO;

namespace Master.Functions
{
    public class GRRConveyor
    {
        private static CancellationTokenSource _cts;
        public static int iGrrConStep = 10;
        public static string StationName = "";
        public static string ModuleName = "GRR";
        public static bool GRR_Load_Seq_Start = false;

        public static async Task GRRLoadConvSeq(CancellationToken ct)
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
                    switch (iGrrConStep)
                    {
                        #region Initially loading conveyor stopper cylinder up condition, If not liftup homing need to be done, OP will check the indication lamp whether it is green(OK) or Orenge light(NOK), If NOK reset the machine then load the pallet
                        case 10:
                            if (GlobalVariable.DI[(int)EInput.Load_Conv_Stp_Cyl_Down])

                            {
                                #region Action
                                if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                {
                                    //GlobalVariable.AlarmTrigger(DIDO.ECode.LoadingConvStopperCyl_Up_Timeout_Error, true, 0);
                                }
                                #endregion
                            }
                            #region Next Case
                            iGrrConStep = 20;
                            #endregion
                            break;
                        #endregion

                        #region Loading conveyor pallet entry presence sensor detects the pallet	

                        case 20:
                            {
                                #region Interlock
                                if (GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Ent_Pres_Sen])
                                #endregion
                                {
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Loading conveyor Entry Presense Condition Check", "");
                                    #endregion
                                    #region Action
                                    //GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Load_Conv_Motor_FW_Cmd);
                                    //ServoList.loadingConveyor.Jog(0, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].DeAcc);
                                    IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.WorkingConveyor].Forward();
                                    #endregion
                                    //GlobalVariable.AlarmTrigger(ECode.Flip_Module_HSG_Pos_Cyl_FW_Timeout_Error, true, 0);
                                    #region Next Case
                                    iGrrConStep = 30;
                                    #endregion
                                }
                            }
                            break;
                        #endregion
                        #region  stop loading conveyor based load conveyor inplace sensor
                        case 30:

                            if (GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Inp_Sen])
                            {
                                #region Running Log
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Stop loading conveyor based on loading conveyor inplace sensor", "");
                                #endregion
                                //ServoList.loadingConveyor.Stop();
                                IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.LoadingConveyor].Stop();
                                iGrrConStep = 40;
                            }

                            else
                            {
                                await Task.Delay(1000);
                                //ServoList.loadingConveyor.Stop();
                                IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.LoadingConveyor].Forward();
                                iGrrConStep = 40;
                            }
                            break;
                        #endregion
                        #region Store the dummy WIP SN in one notepad, get the single SN from that notepad for each cycle, sholud run the 9 cycle, for GRR	
                        case 40:
                            {

                            }
                            break;
                        #endregion
                        #region Get the dummy WIP SN from notepad	
                        case 50:
                            {

                            }
                            break;
                        #endregion
                        #region Loading conveyor stopper cylinder lifts down	
                        case 60:
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Loading conveyor stopper cylinder lifts down", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Load_Conv_Stp_Cyl_Up])
                            {
                                Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Retract();
                                iGrrConStep = 60;
                            }
                            else
                            {
                                //GlobalVariable.AlarmTrigger(ECode.LoadingConvStopperCyl_Dn_Timeout_Error, true, 0);
                            }
                            break;
                        #endregion
                        # region Loading Conveyor motor starts rotating	
                        case 70:
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Loading Conveyor motor starts rotating", "");
                            #endregion
                            //ServoList.loadingConveyor.Jog(0, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].DeAcc);
                            IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.LoadingConveyor].Forward();
                            break;
                        #endregion
                        #region Pallet move to Working Conveyor & when the pallet cross the Working conveyor pallet entry sensor.	
                        case 80:
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Check pallet is in working conveyor", "");
                            #endregion
                            //ServoList.loadingConveyor.Jog(0, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].DeAcc);
                            //ServoList.WorkingConveyor.Jog(0, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].DeAcc);
                            IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.LoadingConveyor].Forward();
                            IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.WorkingConveyor].Forward();
                            iGrrConStep = 90;
                            break;
                        #endregion
                        #region Loading Conveyor motor stops	
                        case 90:
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Loading Conveyor motor stops", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Ent_Pres_Sen])
                            {
                                //ServoList.loadingConveyor.Stop();
                                IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.LoadingConveyor].Stop();
                            }
                            iGrrConStep = 90;
                            break;
                        #endregion
                        #region Loading Conveyor Stopper Cylinder Up	
                        case 100:
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Loading Conveyor Stopper Cylinder Up", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Work_Conv_Stp_Cyl_Down])
                            {
                                Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend();
                            }
                            else
                            {
                                //GlobalVariable.AlarmTrigger(ECode.LoadingConvStopperCyl_Dn_Timeout_Error, true, 0);
                            }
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
