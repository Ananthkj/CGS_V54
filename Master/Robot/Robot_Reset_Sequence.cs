using DIO;
using ExceptionLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static DIO.DIDO;
using static Program.Advantech_PCIE;

namespace Master.CommonClass
{
    public class Robot_Reset_Sequence
    {

        public static CancellationTokenSource _cts;
        public static int iRobotResetStep = 100;
        public static bool Robot_Sequence_Running = false;
        public static Stopwatch sw = new Stopwatch();
        public static void Start_Robot_Reset()
        {
            Robot_Sequence_Running = true;
            _cts = new CancellationTokenSource();
            iRobotResetStep = 100;
            Task.Run(() => Robot_Reset(_cts.Token));
        }

        public static void Stop_Robot_Reset()
        {
            Robot_Sequence_Running = false;
            if (_cts != null)
            {
                _cts.Cancel();
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = null;
            }
        }
        public static int Current_Robot_port = 0;
        public static async Task Robot_Reset(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    if(GlobalVariable.Robot_Bypass)
                    {
                        Stop_Robot_Reset();
                        break;
                    }
                    switch (iRobotResetStep)
                    {
                        case 100:
                            Current_Robot_port = 0;
                            GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.Robot_Reset_CMD);
                            GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.Robot_Stop_CMD);
                            sw.Restart();
                            iRobotResetStep = 200;
                            break;

                        case 200:
                            if (!GlobalVariable.DI[(int)DIDO.EInput.Robot_Running_FB] && GlobalVariable.DI[(int)DIDO.EInput.Robot_Ready_FB] && !GlobalVariable.DI[(int)DIDO.EInput.Robot_Estop_On_FB])
                            {
                                iRobotResetStep = 300;
                            }
                            else
                            {
                                if (GlobalVariable.DI[(int)DIDO.EInput.Robot_Estop_On_FB] && GlobalVariable.DI[(int)DIDO.EInput.Robot_Ready_FB])
                                {
                                    GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.Robot_Stop_CMD);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.Robot_Reset_CMD);
                                    await Task.Delay(100);
                                    GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.Robot_Reset_CMD);
                                    await Task.Delay(100);
                                    if(sw.ElapsedMilliseconds>30000)
                                    {
                                        GlobalVariable.AlarmTrigger(DIDO.ECode.Robot_Alarm_Error, true, 0);
                                        Stop_Robot_Reset();
                                    }
                                    iRobotResetStep = 200;
                                }
                            }
                            break;

                        case 300:
                            GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.Robot_Reset_CMD);
                            GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.Robot_Stop_CMD);
                            await Task.Delay(50);
                            iRobotResetStep = 400;
                            break;

                        case 400:
                            Robot.Reset_Robot_IO();
                            iRobotResetStep = 500;
                            break;

                        case 500:
                            // Connect all Robo objects
                            if (GlobalVariable.DI[(int)DIDO.EInput.Robot_Running_FB])
                            {
                                if (ObjectList.RoboObj.Count != Current_Robot_port)
                                {
                                    ObjectList.RoboObj[Current_Robot_port].ConnectAsync();
                                    await Task.Delay(500);
                                    Current_Robot_port++;
                                    break;
                                }
                                sw.Restart();
                                iRobotResetStep = 600;
                            }
                            else
                            {
                                GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.Robot_Start_CMD);
                                await Task.Delay(200);
                                GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.Robot_Start_CMD);
                            }
                            break;

                        case 600:
                            Current_Robot_port = 0;
                            if (ObjectList.Robot.CheckConnectStatus() &&
                                ObjectList.RobotError.CheckConnectStatus() &&
                                ObjectList.RobotStatus.CheckConnectStatus())
                            {
                                Stop_Robot_Reset();
                            }
                            else if(sw.ElapsedMilliseconds>10000)
                            {
                                GlobalVariable.AlarmTrigger(ECode.Robot_Communication_Error, true, 0);
                                Stop_Robot_Reset();
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Stop_Robot_Reset();
                await Task.Delay(50);
                Start_Robot_Reset();
            }
        }
    }
}
