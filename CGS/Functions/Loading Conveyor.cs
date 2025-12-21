//using Advantech;
using DIO;
using DynamicCylinders;
using ExceptionLib;
using IO_Stepper;
using Master;
using Master.CommonClass;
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

namespace CGS.Functions
{
    public class Loading_Conveyor
    {
        private static CancellationTokenSource _cts;
        public static int iLodingConStep = 100;
        public static string LoadingScannerReceiveString = "";
        private static int iLoadConRotateSec = 5000; //millisec
        public static string StationName = "";
        public static string ModuleName = "AutoSequence";
        public static Stopwatch SW_Loading_Timeout = new Stopwatch();
        public static bool Loading_Conv_Seq_Start = false;
        public static bool Loading_Conv_Seq_Toss = false;
        public static int retrigger_count = 0;
        public static void Start_LoadingConvSeq()
        {
            Loading_Conv_Seq_Toss = false;
            _cts = new CancellationTokenSource();
            iLodingConStep = 100;
            Task.Run(() => LoadingConvSeq(_cts.Token));
        }

        public static void Stop_LoadingConvSeq()
        {
            _cts?.Cancel();
            if (_cts != null)
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = null;
            }
        }

        #region Loading Conv Autoseq
        public static async Task LoadingConvSeq(CancellationToken ct)
        {
            try
            {
                StationName = "LoadingConveyor";
                //await _semaphoreLoading.WaitAsync();
                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(100);
                    //if (!GlobalVariable.b_gPause)

                    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                        switch (iLodingConStep)
                        {
                            #region Loading conveyor stopper cylinder extend
                            case 100:
                                #region Running Log
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 100: Initially Loading conveyor stopper cylinder lift up condition", "");
                                #endregion
                                #region Initial Variable Clear functions
                                Array.Clear(GlobalVariable.Loading_Production_Log, 0, GlobalVariable.Loading_Production_Log.Length);
                                Array.Clear(GlobalVariable.Loading_PDCA_Log, 0, GlobalVariable.Loading_PDCA_Log.Length);
                                #endregion
                                Production_Log_Initial();
                                if (!GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Inp_Sen])
                                {
                                    #region Action
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                    {
                                        break;
                                    }
                                    #region Next Case
                                    iLodingConStep = 200;
                                    #endregion

                                }
                                else
                                {
                                    Loading_Conv_Seq_Toss = true;
                                    #region Next Case
                                    iLodingConStep = 950;
                                    #endregion
                                }
                                #endregion
                                break;
                            #endregion

                            #region Loading conveyor entry presence check
                            case 200:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    #region Interlock
                                    if (GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Ent_Pres_Sen])
                                    #endregion
                                    {
                                        #region Running Log
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 200: Loading conveyor Entry Presense Condition Check", "");
                                        #endregion
                                        #region Action
                                        //GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Load_Conv_Motor_FW_Cmd);
                                        //ObjectList.loadingConveyor.Jog(0, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].DeAcc);
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].MoveForward();
                                        #endregion
                                        SW_Loading_Timeout.Restart();
                                        #region Next Case
                                        iLodingConStep = 300;
                                        #endregion
                                    }
                                }
                                else
                                {
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 200: Loading conveyor Entry Presense Condition Check", "");
                                    #endregion
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].MoveForward();
                                    #region Next Case
                                    iLodingConStep = 300;
                                    #endregion
                                }
                                break;
                            #endregion

                            #region stop loading conveyor based on loading conveyor inplace sensor
                            case 300:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Inp_Sen] && GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Ent_Pres_Sen])
                                    {
                                        #region Running Log
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 300: Stopped loading conveyor based on loading conveyor inplace sensor", "");
                                        #endregion
                                        await Task.Delay(100);
                                        //ObjectList.loadingConveyor.Stop();
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                        Loading_Conv_Seq_Start = true;
                                        GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Start_time] = DateTime.Now.ToString("dd-MM-yyyy HH:mm");
                                        iLodingConStep = 400;
                                    }
                                    else if(SW_Loading_Timeout.ElapsedMilliseconds>5000)
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, "Loading Conveyor");
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                        iLodingConStep = 200;
                                    }

                                }
                                else
                                {
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 300: Stopped loading conveyor based on loading conveyor inplace sensor", "");
                                    #endregion
                                    await Task.Delay(1500);
                                    GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Start_time] = DateTime.Now.ToString("dd-MM-yyyy HH:mm");
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                    Loading_Conv_Seq_Start = true;
                                    iLodingConStep = 400;
                                }
                                break;
                            #endregion

                            #region Barcode Scan Trigger Command Sent
                            case 400:
                                #region Running Log
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 400: Scan the Pallet Barcode", "");
                                #endregion

                                if (!GlobalVariable.Scanner_Bypass)
                                {
                                    if (ObjectList.PalletScanner.IsConnected)
                                    {
                                        if (ObjectList.PalletScanner.Send("+"))
                                        {
                                            ObjectList.Pallet_Scanner_Log.Log("Send : +");
                                            SW_Loading_Timeout.Restart();
                                            iLodingConStep = 600;
                                        }
                                    }
                                    else
                                    {
                                        iLodingConStep = 600;
                                    }
                                }
                                else
                                {
                                    iLodingConStep = 700;
                                }
                                break;

                            #endregion

                            #region Getting Barcode data
                            case 600:
                                //GlobalVariable.stp_Watch = new Stopwatch();
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (ObjectList.PalletScanner.Receive().Length > 2)
                                    {
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: Getting Barcode data", "");
                                        ObjectList.Pallet_Scanner_Log.Log("Receive : " + ObjectList.PalletScanner.Receive().Trim());
                                        GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.CGS_Pallet_SN] = ObjectList.PalletScanner.Receive().Trim();
                                        GlobalVariable.Loading_PDCA_Log[(int)SFC_PDCA.AE_Parameters.CGS_Pallet_SN] = ObjectList.PalletScanner.Receive().Trim();
                                        LoadingScannerReceiveString = ObjectList.PalletScanner.Receive();
                                        GlobalVariable.Loading_Product_Info.CG_Pallet_SN = ObjectList.PalletScanner.Receive().Trim();
                                        #region Next Case
                                        iLodingConStep = 610;
                                        break;
                                        #endregion
                                    }
                                    else if (SW_Loading_Timeout.ElapsedMilliseconds > GlobalVariable.Scanner_Timeout)
                                    {
                                        if (retrigger_count > 1)
                                        {
                                            retrigger_count = 0;
                                            #region Error Log
                                            //GlobalVariable.AlarmTrigger(ECode.BarCode_Data_Fail, true, 0);
                                            await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 600: Getting Loading conv Barcode data timeout", "");
                                            #endregion
                                            //DialogResult result = MessageBox.Show("Do you want to retrigger Pallet Barcode?", "Retry", MessageBoxButtons.YesNo);
                                            //if (result == DialogResult.Yes)
                                            //{
                                            //    iLodingConStep = 400;
                                            //}
                                            //else
                                            //{
                                            //    iLodingConStep = 950;
                                            //}
                                            iLodingConStep = 950;
                                        }
                                        else
                                        {
                                            retrigger_count++;
                                            iLodingConStep = 400;
                                        }
                                    }
                                }
                                else
                                {
                                    #region Next Case
                                    await Task.Delay(300);
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 600: Getting Barcode data", "");
                                    iLodingConStep = 610;
                                    break;
                                    #endregion
                                }
                                break;
                            #endregion

                            #region SFC query send
                            case 610:
                                if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production && !GlobalVariable.SFC_PDCA_Bypass)
                                {
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 610: Pallet SN SFC Send Data", "");
                                    ObjectList.SFC.ClearRcvdDta();
                                    if (ObjectList.SFC.Send(""))
                                    {
                                        ObjectList.Loading_SFC_Log.Log("Send : ");
                                        iLodingConStep = 620;
                                    }
                                }
                                else
                                {
                                    iLodingConStep = 700;
                                }
                                break;
                            #endregion

                            #region SFC query receive
                            case 620:
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 620: Pallet SN SFC Receive Data", "");
                                if (ObjectList.SFC.Receive().Contains("ok@{"))
                                {
                                    ObjectList.Loading_SFC_Log.Log("Receive : " + ObjectList.SFC.Receive().Trim());
                                    iLodingConStep = 700;
                                }
                                break;
                            #endregion

                            #region Check working conveyor is in idle
                            case 700:
                                if (!Working_Conveyor.Working_Conv_Seq_Start && !Working_Conveyor.Working_Conv_Seq_Toss)
                                {
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 700: working conveyor Sequence ready to start", "");
                                    #endregion
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Extend())
                                    {
                                        #region Error Log
                                        await Logger.WriteLogasTask(Logger.LogType.Error, ModuleName, StationName, "Step 700: Working conveyor stopper cylinder extend timeout", "");
                                        #endregion
                                        //GlobalVariable.AlarmTrigger(ECode.Work_Conv_Stp_Cyl_Up_Timeout_Error, true, 0);
                                        break;
                                    }
                                    //if (Loading_Conv_Seq_Toss)
                                    //{
                                    //    Working_Conveyor.Working_Conv_Seq_Toss = true;
                                    //}
                                    //else
                                    //{
                                    Working_Conveyor.Working_Conv_Seq_Start = true;
                                    //}
                                    iLodingConStep = 800;
                                }
                                break;
                            #endregion

                            #region move pallet from loading conveyor to working conveyor
                            case 800:
                                #region Running Log
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 800: move pallet from loading conveyor to working conveyor", "");
                                #endregion
                                //ObjectList.WorkingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].DeAcc);
                                //ObjectList.loadingConveyor.Jog(1, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.RollingConveyor].DeAcc);
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].MoveForward();
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].MoveForward();
                                iLodingConStep = 900;
                                break;
                            #endregion

                            #region Loading Conveyor Stopper Cylinder retract
                            case 900:
                                #region Running Log
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 900: Retract loading conveyor stopper cylinder", "");
                                #endregion
                                //#region InterLock
                                //if (GlobalVariable.DI[(int)EInput.Load_Conv_Stp_Cyl_Up])
                                //#endregion 
                                //{
                                    #region Action
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Retract())
                                    {
                                    break;
                                        //GlobalVariable.AlarmTrigger(DIDO.ECode.LoadingConvStopperCyl_Dn_Timeout_Error, true, 0);
                                    }
                                #endregion
                                //}
                                #region Next Case
                                SW_Loading_Timeout.Restart();
                                iLodingConStep = 1000;
                                #endregion
                                break;
                            #endregion

                            #region Toss the pallet to entry position if barcode or SFC failure
                            case 950:
                                #region Running Log
                                await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 950: Toss the pallet to entry position if barcode or SFC failure", "");
                                #endregion
                                StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].MoveReverse();
                                SW_Loading_Timeout.Restart();
                                #region Next Case
                                iLodingConStep = 1100;
                                #endregion
                                break;
                            #endregion

                            #region Stop loading conveyor based on loading conveyor pallet inplace sensor
                            case 1000:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (!GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Inp_Sen] && !GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Ent_Pres_Sen])
                                    {
                                        #region Running Log
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000: Stop loading conveyor based on loading conveyor inplace sensor", "");
                                        #endregion
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                        Loading_Conv_Seq_Toss = false;
                                        Loading_Conv_Seq_Start = false;
                                        #region Move Data from Loading Conveyor to Working Conveyor
                                        Array.Copy(GlobalVariable.Loading_Production_Log, GlobalVariable.Working_Production_Log, GlobalVariable.Loading_Production_Log.Length); 
                                        Array.Copy(GlobalVariable.Loading_PDCA_Log, GlobalVariable.Working_PDCA_Log, GlobalVariable.Loading_PDCA_Log.Length);
                                        GlobalVariable.Working_Product_Info = GlobalVariable.Loading_Product_Info.Clone();
                                        GlobalVariable.Loading_Product_Info.Clear();
                                        #endregion

                                        iLodingConStep = 100;
                                    }
                                    else if(GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Ent_Pres_Sen] && GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Inp_Sen] && GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Inp_Sen])
                                    {
                                        #region Running Log
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000: Stop loading conveyor based on loading conveyor inplace sensor", "");
                                        #endregion
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                        Loading_Conv_Seq_Toss = false;
                                        Loading_Conv_Seq_Start = false;
                                        #region Move Data from Loading Conveyor to Working Conveyor
                                        Array.Copy(GlobalVariable.Loading_Production_Log, GlobalVariable.Working_Production_Log, GlobalVariable.Loading_Production_Log.Length);
                                        Array.Copy(GlobalVariable.Loading_PDCA_Log, GlobalVariable.Working_PDCA_Log, GlobalVariable.Loading_PDCA_Log.Length);
                                        GlobalVariable.Working_Product_Info = GlobalVariable.Loading_Product_Info.Clone();
                                        GlobalVariable.Loading_Product_Info.Clear();
                                        #endregion
                                        iLodingConStep = 100;
                                    }
                                    else if (SW_Loading_Timeout.ElapsedMilliseconds > 5000)
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, "Loading Conveyor");
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                        if (Loading_Conv_Seq_Toss)
                                        {
                                            iLodingConStep = 950;
                                        }
                                        else
                                        {
                                            iLodingConStep = 800;
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(1500);
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000: Stop loading conveyor based on loading conveyor inplace sensor", "");
                                    #endregion
                                    //ObjectList.loadingConveyor.Stop();
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                    Loading_Conv_Seq_Toss = false;
                                    Loading_Conv_Seq_Start = false;
                                    iLodingConStep = 100;
                                }
                                break;
                            #endregion
                                
                            #region Stop loading conveyor based on loading conveyor pallet inplace sensor
                            case 1100:
                                if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                                {
                                    if (!GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Inp_Sen] && !GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Ent_Pres_Sen])
                                    {
                                        #region Running Log
                                        await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000: Stop loading conveyor based on loading conveyor inplace sensor", "");
                                        #endregion
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                        iLodingConStep = 100;
                                    }
                                    else if (SW_Loading_Timeout.ElapsedMilliseconds > 5000)
                                    {
                                        CommonAlarmHandler.HandleError((int)ECode.MoveTimeout_Error, "Loading Conveyor");
                                        StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                        if (Loading_Conv_Seq_Toss)
                                        {
                                            iLodingConStep = 950;
                                        }
                                        else
                                        {
                                            iLodingConStep = 800;
                                        }
                                    }
                                }
                                else
                                {
                                    await Task.Delay(1500);
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1000: Stop loading conveyor based on loading conveyor inplace sensor", "");
                                    #endregion
                                    //ObjectList.loadingConveyor.Stop();
                                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                                    Loading_Conv_Seq_Toss = false;
                                    Loading_Conv_Seq_Start = false;
                                    iLodingConStep = 100;
                                }
                                break;
                                #endregion


                        }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion
        public static void Production_Log_Initial()
        {
            for(int i = (int)GlobalVariable.Production_Log.CGS_MODEL_NO_RETEST;i< (int)GlobalVariable.Production_Log.Trig_smartpress;i++)
            {
                GlobalVariable.Loading_Production_Log[i] = "0";
            }
            for (int i = (int)GlobalVariable.Production_Log.CGS_MODEL_ID; i < (int)GlobalVariable.Production_Log.CGS_MODEL_RESPONSE_CODE; i++)
            {
                GlobalVariable.Loading_Production_Log[i] = "";
            }
            for (int i = (int)GlobalVariable.Production_Log.MODEL_SOB_ID; i < (int)GlobalVariable.Production_Log.MODEL_SOB_RESPONSE_CODE; i++)
            {
                GlobalVariable.Loading_Production_Log[i] = "";
            }
            for (int i = (int)GlobalVariable.Production_Log.One_761Max_X; i < (int)GlobalVariable.Production_Log.One_761Max_Tz; i++)
            {
                GlobalVariable.Loading_Production_Log[i] = "0";
            }
            for (int i = (int)GlobalVariable.Production_Log.RAC_D2; i < (int)GlobalVariable.Production_Log.RAC_D5; i++)
            {
                GlobalVariable.Loading_Production_Log[i] = "0";
            }
            for (int i = (int)GlobalVariable.Production_Log.RAC_D6; i < (int)GlobalVariable.Production_Log.RAC_D10; i++)
            {
                GlobalVariable.Loading_Production_Log[i] = "";
            }
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.RBT_Version] = "CLSP0_CLY5.2";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.SI_Error_Code] = "0";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.OP] = "1";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.DELTA_X] = "0";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.DELTA_Y] = "0";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.DELTA_Z] = "0";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Pre_Install_C2C_X_Offset] = "";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Pre_Install_E2E_Y_Offset] = "";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Pre_Install_RY_V] = "";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Pre_Install_RZ_U] = "";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Repress] = "0";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Trig_smartpress] = "0";
            if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production)
            {
                GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Priority] ="0";
            }
            else if(GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.CPK)
            {
                GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Priority] = "-2";
            }
            else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.GRR)
            {
                GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Priority] = "1";
            }
        }
        public static void Production_PDCA_Log_Initial()
        {
            for (int i = (int)GlobalVariable.Production_Log.CGS_MODEL_NO_RETEST; i < (int)GlobalVariable.Production_Log.Trig_smartpress; i++)
            {
                GlobalVariable.Loading_Production_Log[i] = "0";
            }
            for (int i = (int)GlobalVariable.Production_Log.CGS_MODEL_ID; i < (int)GlobalVariable.Production_Log.CGS_MODEL_RESPONSE_CODE; i++)
            {
                GlobalVariable.Loading_Production_Log[i] = "";
            }
            for (int i = (int)GlobalVariable.Production_Log.MODEL_SOB_ID; i < (int)GlobalVariable.Production_Log.MODEL_SOB_RESPONSE_CODE; i++)
            {
                GlobalVariable.Loading_Production_Log[i] = "";
            }
            for (int i = (int)GlobalVariable.Production_Log.One_761Max_X; i < (int)GlobalVariable.Production_Log.One_761Max_Tz; i++)
            {
                GlobalVariable.Loading_Production_Log[i] = "0";
            }
            for (int i = (int)GlobalVariable.Production_Log.RAC_D2; i < (int)GlobalVariable.Production_Log.RAC_D5; i++)
            {
                GlobalVariable.Loading_Production_Log[i] = "0";
            }
            for (int i = (int)GlobalVariable.Production_Log.RAC_D6; i < (int)GlobalVariable.Production_Log.RAC_D10; i++)
            {
                GlobalVariable.Loading_Production_Log[i] = "";
            }
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.RBT_Version] = "CLSP0_CLY5.2";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.SI_Error_Code] = "0";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.OP] = "1";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.DELTA_X] = "0";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.DELTA_Y] = "0";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.DELTA_Z] = "0";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Pre_Install_C2C_X_Offset] = "";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Pre_Install_E2E_Y_Offset] = "";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Pre_Install_RY_V] = "";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Pre_Install_RZ_U] = "";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Repress] = "0";
            GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Trig_smartpress] = "0";
            if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production)
            {
                GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Priority] = "0";
            }
            else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.CPK)
            {
                GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Priority] = "-2";
            }
            else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.GRR)
            {
                GlobalVariable.Loading_Production_Log[(int)GlobalVariable.Production_Log.Priority] = "1";
            }
        }

        #region Loading Conv Autoseq old
        //public static async Task LoadingConvSeq(CancellationToken ct)
        //{
        //    try
        //    {
        //        StationName = "LoadingConveyor";
        //        //await _semaphoreLoading.WaitAsync();
        //        while (!ct.IsCancellationRequested)
        //        {
        //            if (GlobalVariable.b_gPause)
        //            {
        //                return;
        //            }
        //            switch (iLodingConStep)
        //            {
        //                #region Initially Loading conveyor stopper cylinder lift up condition
        //                case 100:
        //                    #region Running Log
        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Initially Loading conveyor stopper cylinder lift up condition", "");
        //                    #endregion
        //                    #region Initial Variable Clear functions
        //                    LoadingScannerReceiveString = "";
        //                    #endregion
        //                    #region InterLock
        //                    if (GlobalVariable.DI[(int)EInput.Load_Conv_Stp_Cyl_Up])
        //                    #endregion
        //                    {
        //                        #region Action
        //                        if(!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend())
        //                        {
        //                            GlobalVariable.AlarmTrigger(DIDO.ECode.LoadingConvStopperCyl_Up_Timeout_Error, true,0);
        //                        }
        //                        //}
        //                        #endregion
        //                        #region Next Case
        //                        iLodingConStep = 200;
        //                        break;
        //                        #endregion
        //                    }
        //                    else
        //                    {
        //                        iLodingConStep = 200;
        //                        break;
        //                    }
        //                #endregion

        //                #region Loading conveyor Entry Presense Condition Check
        //                case 200:
        //                    #region Running Log
        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Loading conveyor Entry Presense Condition Check", "");
        //                    #endregion
        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        #region Next Case
        //                        iLodingConStep = 300;
        //                        #endregion
        //                    }
        //                    else
        //                    {
        //                        #region Interlock
        //                        if (GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Ent_Pres_Sen])
        //                        #endregion
        //                        {
        //                            #region Next Case
        //                            iLodingConStep = 300;
        //                            #endregion
        //                        }
        //                    }
        //                    break;
        //                #endregion

        //                #region Loading Conveyor begins to rotate
        //                case 300:
        //                    #region Running Log
        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Loading Conveyor begins to rotate", "");
        //                    #endregion
        //                    #region Interlock
        //                    if (GlobalVariable.DI[(int)EInput.Load_Conv_Stp_Cyl_Up])
        //                    #endregion
        //                    {
        //                        #region Action
        //                        //GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Load_Conv_Motor_FW_Cmd);
        //                        ObjectList.loadingConveyor.Jog(0, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].AutoSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].DeAcc);
        //                        #endregion
        //                        //condition to be checked jogging cylinder
        //                        if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
        //                        {
        //                            #region Timedelay
        //                            await Task.Delay(iLoadConRotateSec);
        //                            #endregion
        //                        }
        //                    }
        //                    else
        //                    {
        //                        #region Next Case
        //                        iLodingConStep = 100;
        //                        break;
        //                        #endregion
        //                    }
        //                    #region Next Case
        //                    iLodingConStep = 400;
        //                    #endregion
        //                    break;
        //                #endregion

        //                #region Loading conveyor Pallet presence sensor detects the pallet and Stop the Conveyor
        //                case 400:
        //                    #region Running Log
        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Loading conveyor Pallet presence sensor detects the pallet and Stop the Conveyor", "");
        //                    #endregion
        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun || GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Inp_Sen])
        //                    {
        //                        ObjectList.loadingConveyor.Stop();
        //                        iLodingConStep = 500;
        //                    }
        //                    break;
        //                #endregion

        //                #region Barcode Scan the Pallet
        //                case 500:
        //                    #region Running Log
        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Barcode Scan the Pallet", "");
        //                    #endregion
        //                    string Grp_cmd = "READ";
        //                    ObjectList.LoadingScanner.Send(Grp_cmd);

        //                    iLodingConStep = 600;
        //                    break;
        //                #endregion

        //                #region Getting Barcode data
        //                case 600:
        //                    #region Running Log
        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Getting Barcode data", "");
        //                    #endregion
        //                    //GlobalVariable.stp_Watch = new Stopwatch();
        //                    if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
        //                    {
        //                        if (ObjectList.LoadingScanner.Receive().Length > 0)
        //                        {
        //                            LoadingScannerReceiveString = ObjectList.LoadingScanner.Receive();
        //                            #region Next Case
        //                            iLodingConStep = 700;
        //                            break;
        //                            #endregion
        //                        }
        //                        else
        //                        {
        //                            iLodingConStep = 600;
        //                            break;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        #region Next Case
        //                        iLodingConStep = 700;
        //                        break;
        //                        #endregion
        //                    }
        //                #endregion

        //                #region Based on barcode scanner verify process
        //                case 700:
        //                    #region Running Log
        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Based on barcode scanner verify processs", "");
        //                    #endregion
        //                    if (LoadingScannerReceiveString != "")
        //                    {
        //                        // Insert validation logic here
        //                        bool isValid = true; // Placeholder

        //                        if (isValid)
        //                            iLodingConStep = 800;
        //                        else
        //                        {
        //                            GlobalVariable.bLoadingConvReject = true;
        //                            iLodingConStep = 800;
        //                        }
        //                    }
        //                    break;
        //                #endregion

        //                #region Check with Next Pallet In Pressence Check and Move to Next Conveyer
        //                case 800:
        //                    #region Running Log
        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Check with Next Pallet In Pressence Check and Move to Next Conveyer", "");
        //                    #endregion
        //                    //if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun ||
        //                    //     (!GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Ent_Pres_Sen] &&
        //                    //      !GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Inp_Sen] &&
        //                    //      !GlobalVariable.DI[(int)EInput.Work_Conv_Pall_Lift_Cyl_Up]))
        //                    //{
        //                    // Step 1: Ensure Working Conveyor Stopper Cylinder is UP
        //                    if (!GlobalVariable.DI[(int)EInput.Work_Conv_Stp_Cyl_Up])
        //                    { 
        //                        if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Working_Conveyor_Stopper_Cylinder].Cylinder_Extend())
        //                        {
        //                            GlobalVariable.AlarmTrigger(ECode.Work_Conv_Stp_Cyl_Up_Timeout_Error, true, 1);
        //                            break;
        //                        }
        //                    }
        //                    #region Next Case
        //                    iLodingConStep = 900;
        //                    break;
        //                #endregion
        //                #endregion

        //                case 900:
        //                    // Step 2: Start Working Conveyor
        //                    ObjectList.WorkingConveyor.Jog(0,
        //                        GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].AutoSpeed,
        //                        GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].Acc,
        //                        GlobalVariable.g_lstAxisConfig[(int)EAxis.WorkingConveyor].DeAcc);
        //                    iLodingConStep = 1000;
        //                    break;

        //                case 1000:
        //                    // Step 3: Retract Loading Stopper Cylinder
        //                    if(!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Retract())
        //                    {
        //                        GlobalVariable.AlarmTrigger(ECode.LoadingConvStopperCyl_Dn_Timeout_Error, true, 1);
        //                        break;
        //                    }
        //                    ObjectList.loadingConveyor.Jog(0,
        //                        GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].AutoSpeed,
        //                        GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].Acc,
        //                        GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].DeAcc);
        //                    iLodingConStep = 1300;
        //                    break;
        //                // Step 4: Start Loading Conveyor
        //                //case 110:
        //                //    ObjectList.loadingConveyor.Jog(0,
        //                //            GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].AutoSpeed,
        //                //            GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].Acc,
        //                //            GlobalVariable.g_lstAxisConfig[(int)EAxis.loadingConveyor].DeAcc
        //                //        );

        //                //    iLodingConStep = 120;
        //                //    break;


        //                //#endregion
        //                #region Wait for Pallet to Exit Loading Conveyor
        //                case 1300:
        //                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 9: Wait for Pallet to Exit", "");

        //                    if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun ||
        //                        (!GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Ent_Pres_Sen] &&
        //                         !GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Inp_Sen]))
        //                    {
        //                        // Stop Loading Conveyor
        //                        ObjectList.loadingConveyor.Stop();

        //                        // Raise Loading Conveyor Stopper Cylinder
        //                        if(!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.Loading_Conveyor_Stopper_Cylinder].Cylinder_Extend())
        //                        {
        //                            GlobalVariable.AlarmTrigger(ECode.LoadingConvStopperCyl_Up_Timeout_Error, true, 1);
        //                            break;
        //                        }
        //                        iLodingConStep = 100;
        //                    }
        //                    break;
        //                    #endregion

        //            }
        //        }

        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    finally
        //    {
        //        //_semaphoreLoading.Release();
        //    }
        //}

        #endregion
    }
}