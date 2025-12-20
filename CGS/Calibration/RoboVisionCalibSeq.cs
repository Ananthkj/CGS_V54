//using Advantech;
using DIO;
using DynamicCylinders;
using ExceptionLib;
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
using static Master.GlobalVariable;

namespace CGS.Calibration
{
    public class RoboVisionCalib_Seq
    {

        private static CancellationTokenSource _cts;
        public static int iRoboVisionCalibStep = 10;
        public static int RoboCommand_Step = 0;

        public static string StationName = "";
        public static string ModuleName = "";
        public static Stopwatch SW_Calib_Timeout = new Stopwatch();
        public static void Start_RoboVisionCalibSeq()
        {
            _cts = new CancellationTokenSource();
            iRoboVisionCalibStep = 0;
            Task.Run(() => RoboVisionCalibSeq(_cts.Token));
        }

        public static void Stop_RoboVisionCalibSeq()
        {
            _cts?.Cancel();
            if (_cts != null)
            {
                _cts.Cancel();
            }
        }

        public enum Data_Points
        {
            Point_X,
            Point_Y,
            Point_Z,
            Point_U,
            Point_V,
            Point_W,
        }

        public static string[] Robot_Calib_Data = new string[10];

        public static void Calib_Robot_Data_Receive(string Robot_Respone)
        {
            string[] received_data = Robot_Respone.Split(',');
            Robot_Calib_Data[(int)Data_Points.Point_X] = received_data[4];
            Robot_Calib_Data[(int)Data_Points.Point_Y] = received_data[5];
            Robot_Calib_Data[(int)Data_Points.Point_Z] = received_data[6];
            Robot_Calib_Data[(int)Data_Points.Point_U] = received_data[7];
            Robot_Calib_Data[(int)Data_Points.Point_V] = received_data[8];
            Robot_Calib_Data[(int)Data_Points.Point_W] = received_data[9];

        }

        public static string[] CCD_Calib_Data = new string[10];

        public static void Calib_CCD_Data_Receive(string CCD_Respone)
        {
            string[] received_data = CCD_Respone.Split(',');
            CCD_Calib_Data[(int)Data_Points.Point_X] = received_data[4];
            CCD_Calib_Data[(int)Data_Points.Point_Y] = received_data[5];
            CCD_Calib_Data[(int)Data_Points.Point_Z] = received_data[6];
            CCD_Calib_Data[(int)Data_Points.Point_U] = received_data[7];
            CCD_Calib_Data[(int)Data_Points.Point_V] = received_data[8];
            CCD_Calib_Data[(int)Data_Points.Point_W] = received_data[9];
        }

        #region Loading Conv Autoseq
        public static async Task RoboVisionCalibSeq(CancellationToken ct)
        {

            //sent 6 dummy data to robot in robo command
            //robo gives 6 feedback data
            //sent this 6 data to vision
            //proccess repeats until calibration is over

            try
            {
                StationName = "RoboVisionCalib";
                //await _semaphoreLoading.WaitAsync();
                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(100);
                    //if (!GlobalVariable.b_gPause)
                    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                    {
                        switch (iRoboVisionCalibStep)
                        {
                            #region Total Vision Calibration Start 
                            case 0:
                                ObjectList.CCD1.ClearRcvdDta();
                                await Task.Delay(50);
                                if (ObjectList.CCD1.Send("SA,3") || GlobalVariable.CCD_Bypass)
                                {
                                    ObjectList.CCD_Log.Log("Send : SA,3");
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1700: CCD Timeout error", "");
                                    #endregion
                                    iRoboVisionCalibStep = 100;
                                }
                                break;


                            case 100:

                                if (ObjectList.CCD1.Receive().Contains("SA,1") || GlobalVariable.CCD_Bypass)
                                {
                                    ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                    iRoboVisionCalibStep = 200;
                                }
                                else if (SW_Calib_Timeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1700: CCD Timeout error", "");
                                    #endregion
                                    Stop_RoboVisionCalibSeq();
                                    GlobalVariable.bautoseq_running = false;
                                    GlobalVariable.Machine_State = MachineStatus.Ideal;
                                    MessageBox.Show("CCD Calibration Stopped due to CCD Timeout");
                                }
                                break;
                            #endregion

                            #region Robot Initilised for Calibration start 
                            case 200:
                                ObjectList.Robot.ClearRcvdDta();
                                await Task.Delay(50);
                                if (ObjectList.Robot.Send("SA3,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                {
                                    iRoboVisionCalibStep = 300;
                                }
                                break;

                            case 300:
                                if (ObjectList.Robot.Receive().Contains("SA3,0,1"))
                                {
                                    RoboCommand_Step = 1;
                                    iRoboVisionCalibStep = 400;
                                }
                                else if (SW_Calib_Timeout.ElapsedMilliseconds > GlobalVariable.Robot_Timeout)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2200: Robot Seq3 Response timeout error", "");
                                    #endregion
                                    Stop_RoboVisionCalibSeq();
                                    GlobalVariable.bautoseq_running = false;
                                    GlobalVariable.Machine_State = MachineStatus.Ideal;
                                    MessageBox.Show("CCD Calibration Stopped due to Robot Timeout");
                                }
                                break;
                            #endregion

                            #region Robot Moves to STEP 1 of Calibration  
                            case 400:
                                //convert robocommand_step to string if error occurs
                                ObjectList.Robot.ClearRcvdDta();
                                await Task.Delay(50);
                                if (ObjectList.Robot.Send("A3." + RoboCommand_Step + ",1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                {
                                    iRoboVisionCalibStep = 500;
                                }

                                break;

                            case 500:
                                if (ObjectList.Robot.Receive().Contains("A3." + RoboCommand_Step + ",0,1"))
                                {
                                    Calib_Robot_Data_Receive(ObjectList.Robot.Receive());
                                    iRoboVisionCalibStep = 600;
                                }
                                else if (SW_Calib_Timeout.ElapsedMilliseconds > GlobalVariable.Robot_Timeout)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2200: Robot Seq3 Response timeout error", "");
                                    #endregion
                                    Stop_RoboVisionCalibSeq();
                                    GlobalVariable.bautoseq_running = false;
                                    GlobalVariable.Machine_State = MachineStatus.Ideal;
                                    MessageBox.Show("CCD Calibration Stopped due to Robot Timeout");
                                }

                                break;

                            #endregion


                            #region Vision Calibration
                            case 600:
                                // A,3,RBT_X,RBT_Y,RBT_Z,RBT_U,RBT_V,RBT_W
                                ObjectList.CCD1.ClearRcvdDta();
                                await Task.Delay(50);
                                if (ObjectList.CCD1.Send("A,3," + Robot_Calib_Data[(int)Data_Points.Point_X] + ","
                                                          + Robot_Calib_Data[(int)Data_Points.Point_Y] + ","
                                                          + Robot_Calib_Data[(int)Data_Points.Point_Z] + ","
                                                          + Robot_Calib_Data[(int)Data_Points.Point_U] + ","
                                                          + Robot_Calib_Data[(int)Data_Points.Point_V] + ","
                                                          + Robot_Calib_Data[(int)Data_Points.Point_W]) || GlobalVariable.CCD_Bypass)
                                {
                                    ObjectList.CCD_Log.Log("Send : "+"A,3," + Robot_Calib_Data[(int)Data_Points.Point_X] + ","
                                                          + Robot_Calib_Data[(int)Data_Points.Point_Y] + ","
                                                          + Robot_Calib_Data[(int)Data_Points.Point_Z] + ","
                                                          + Robot_Calib_Data[(int)Data_Points.Point_U] + ","
                                                          + Robot_Calib_Data[(int)Data_Points.Point_V] + ","
                                                          + Robot_Calib_Data[(int)Data_Points.Point_W]);
                                    iRoboVisionCalibStep = 700;
                                }

                                break;
                            case 700:

                                if (ObjectList.CCD1.Receive().Contains("A,1") || GlobalVariable.CCD_Bypass)
                                {
                                    ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                    //Calib_CCD_Data_Receive(ObjectList.CCD1.Receive());
                                    iRoboVisionCalibStep = 800;
                                }
                                else if (SW_Calib_Timeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1700: CCD Timeout error", "");
                                    #endregion
                                    Stop_RoboVisionCalibSeq();
                                    GlobalVariable.bautoseq_running = false;
                                    GlobalVariable.Machine_State = MachineStatus.Ideal;
                                    MessageBox.Show("CCD Calibration Stopped due to CCD Timeout");
                                }

                                break;
                            #endregion

                            case 800:
                                RoboCommand_Step++;
                                if (RoboCommand_Step <= 19)
                                {
                                    iRoboVisionCalibStep = 400;
                                }
                                else
                                {
                                    iRoboVisionCalibStep = 900;
                                }
                                break;

                            case 900:
                                ObjectList.Robot.ClearRcvdDta();
                                await Task.Delay(50);
                                if (ObjectList.Robot.Send("EC,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                                {
                                    iRoboVisionCalibStep = 1000;
                                }
                                break;

                            case 1000:

                                if (ObjectList.Robot.Receive().Contains("EC,0,1"))
                                {
                                    iRoboVisionCalibStep = 1200;
                                }
                                else if (SW_Calib_Timeout.ElapsedMilliseconds > GlobalVariable.Robot_Timeout)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 2200: Robot Seq3 Response timeout error", "");
                                    #endregion
                                    Stop_RoboVisionCalibSeq();
                                    GlobalVariable.bautoseq_running = false;
                                    GlobalVariable.Machine_State = MachineStatus.Ideal;
                                    MessageBox.Show("CCD Calibration Stopped due to Robot Timeout");
                                }
                                break;

                            case 1200:
                                ObjectList.CCD1.ClearRcvdDta();
                                await Task.Delay(50);
                                if (ObjectList.CCD1.Send("EA") || GlobalVariable.CCD_Bypass)
                                {
                                    ObjectList.CCD_Log.Log("Send : EA");
                                    iRoboVisionCalibStep = 1300;
                                }

                                break;
                            case 1300:
                                if (ObjectList.CCD1.Receive().Contains("EA,1") || GlobalVariable.CCD_Bypass)
                                {
                                    ObjectList.CCD_Log.Log("Receive : " + ObjectList.CCD1.Receive().Trim());
                                    //Calibration Finished
                                    MessageBox.Show("Vision calibration completed");
                                    Stop_RoboVisionCalibSeq();
                                    GlobalVariable.bautoseq_running = false;
                                    GlobalVariable.Machine_State = MachineStatus.Ideal;
                                }
                                else if (SW_Calib_Timeout.ElapsedMilliseconds > GlobalVariable.CCD_Timeout)
                                {
                                    #region Logger
                                    await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Step 1700: CCD Timeout error", "");
                                    #endregion
                                    Stop_RoboVisionCalibSeq();
                                    MessageBox.Show("CCD Calibration Stopped due to CCD Timeout");
                                }

                                break;

                            default:
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }




    }
}
#endregion