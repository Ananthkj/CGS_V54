using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
//using Advantech;
//using Advantech.Motion;
using DIO;
using DynamicCylinders;
using ExceptionLib;
using IO_Stepper;
using static DIO.DIDO;

namespace Master.Functions
{
    public class GRRRolling
    {
        private static CancellationTokenSource _cts;
        public static int iGrrRollStep = 10;
        public static string StationName = "";
        public static string ModuleName = "GRRRolling";
        public static bool GRR_Roll_Seq_Start = false;

        public static async Task GRRRollConvSeq(CancellationToken ct)
        {
            try
            {
                //Dictionary<string, (dynamic Vision, string Command)> ccdCommands = new Dictionary<string, (dynamic Vision, string Command)>();
                StationName = "RollingConveyor";
                while (!ct.IsCancellationRequested)
                {
                    if (GlobalVariable.b_gPause)
                    {
                        return;
                    }
                    switch (iGrrRollStep)
                    {
                        #region Initially loading conveyor stopper cylinder up condition
                        case 10:
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Loading conveyor stopper cylinder lifts down", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Stp_Cyl_Down])
                            {
                                #region Action
                                Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend();
                                iGrrRollStep = 20;
                                #endregion
                            }
                            break;
                        #endregion
                        #region Rolling conveyor entry sensor detects the pallet	
                        case 20:
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Rolling conveyor entry sensor detects", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Ent_Pres_Sen])
                            {
                                iGrrRollStep = 30;
                            }
                            break;
                        #endregion
                        #region Rolling conveyor begins to rotate when it receive the sensor feedback	
                        case 30:
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Rolling conveyor rotates", "");
                            #endregion
                            //ServoList.RollingConveyor.Jog(0, GlobalVariable.g_lstAxisConfig[(int)EAxis.UnLoadingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.UnLoadingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.UnLoadingConveyor].DeAcc);
                            IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.RollingConveyor].Forward();
                            iGrrRollStep = 40;
                            break;
                        #endregion
                        #region Rolling conveyor stopper cylinder lift down	
                        case 40:
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Rolling conveyor rotates", "");
                            #endregion 
                            if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Stp_Cyl_Up])
                            {
                                #region Action
                                Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Retract();
                                iGrrRollStep = 50;
                                #endregion
                            }
                            break;
                        #endregion
                        #region Pallet with HSG moves to unloaded station	
                        case 50:
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Rolling conveyor rotates", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Pall_Inp_Sen])
                            {
                                #region Action

                                iGrrRollStep = 60;
                                #endregion
                            }
                            break;
                        #endregion
                        #region Rolling conveyor Pallet exit sensor detects the pallet(Pallet is taken manually)	
                        case 60:
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Rolling conveyor rotates", "");
                            #endregion
                            if (GlobalVariable.DI[(int)EInput.Rolling_Conv_Exit_Sen])
                            {
                                #region Action
                                await Task.Delay(6000);
                                iGrrRollStep = 70;
                                #endregion
                            }
                            break;
                        #endregion
                        #region Rolling conveyor stop rotating & stopper cylinder lifts up	
                        case 70:
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Rolling conveyor stop rotating", "");
                            #endregion
                            {
                                //ServoList.RollingConveyor.Stop();
                                IO_Stepper_Config.ConvStepperMotorObj[IO_Stepper_Config.EConvStepper.RollingConveyor].Stop();
                                Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Extend();
                            }
                            break;
                        #endregion
                        #region Check the Indication Light for Okay Or NG signal	
                        case 80:
                            #region Running Log
                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "", "");
                            #endregion
                            if (Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Rolling_Conveyor_Stopper_Cylinder].Cylinder_Retract())
                            {
                                GlobalVariable.DI[(int)EOutput.RH_OK_light_Ind] = true;
                            }
                            else
                            {
                                GlobalVariable.DI[(int)EOutput.LH_NG_light_Ind] = true;
                            }
                            #endregion
                            break;
                    }
                }
            }
            catch (Exception e)
            {
            }
        }
    }
}