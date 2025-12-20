using DIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static DIO.DIDO;

namespace Master.CommonClass
{
    public class TowerLamp
    {
        public static CancellationTokenSource _cts_TowerLamp;
        public static int iTowerLampStep = 100;
        public static void Start_TowerLamp()
        {
            _cts_TowerLamp = new CancellationTokenSource();
            iTowerLampStep = 100;
            Task.Run(() => TowerLamp_Monitor(_cts_TowerLamp.Token));
        }

        public static void Stop_TowerLamp()
        {
            if (_cts_TowerLamp != null)
            {
                _cts_TowerLamp?.Cancel();
                _cts_TowerLamp?.Dispose();
                _cts_TowerLamp = null;
            }
        }
        public static bool safety_error = false;
        public static bool emergency_pressed = false;
        public static async Task TowerLamp_Monitor(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    if (GlobalVariable.g_CardInitSucc)
                    {
                        await Task.Delay(100);
                        switch (GlobalVariable.Machine_State)
                        {
                            case GlobalVariable.MachineStatus.Error:  // Red with Buzzer

                                if (GlobalVariable.Buzzer_Bypass)
                                    SystemMonitor.CommonTowerLamp(true, false, false, false);
                                else
                                    SystemMonitor.CommonTowerLamp(true, false, false, true);
                                //await Task.Delay(1000);
                                //GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Twr_Lmp_Buzz);
                                break;

                            case GlobalVariable.MachineStatus.Stop: // Red
                                SystemMonitor.CommonTowerLamp(true, false, false, false);
                                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.RH_OK_light_Ind);
                                GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.RH_NG_light_Ind);
                                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.LH_OK_light_Ind);
                                GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.LH_NG_light_Ind);
                                break;

                            case GlobalVariable.MachineStatus.Running: // Green
                                SystemMonitor.CommonTowerLamp(false, true, false, false);
                                if (GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Inp_Sen] && GlobalVariable.DI[(int)EInput.Load_Conv_Pall_Ent_Pres_Sen])
                                {
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.RH_OK_light_Ind);
                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.RH_NG_light_Ind);
                                }
                                else
                                {
                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.RH_OK_light_Ind);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.RH_NG_light_Ind);
                                }
                                if (!GlobalVariable.DI[(int)EInput.Rolling_Conv_Exit_Sen])
                                {
                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.LH_OK_light_Ind);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.LH_NG_light_Ind);
                                }
                                else
                                {
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.LH_OK_light_Ind);
                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.LH_NG_light_Ind);
                                }
                                break;

                            case GlobalVariable.MachineStatus.Ideal: // Yellow
                                SystemMonitor.CommonTowerLamp(false, false, true, false);
                                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.RH_OK_light_Ind);
                                GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.RH_NG_light_Ind);
                                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.LH_OK_light_Ind);
                                GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.LH_NG_light_Ind);
                                break;

                            case GlobalVariable.MachineStatus.Pause: // Yellow Blinking
                                SystemMonitor.CommonTowerLamp(false, false, true, false);
                                await Task.Delay(1000);
                                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Twr_Lmp_YE);
                                break;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Stop_TowerLamp();
                await Task.Delay(100);
                Start_TowerLamp();
            }
        }
    }
}
