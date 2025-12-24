using DIO;
using DynamicVacuums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using VacuumHelperLib;

namespace Master.CommonClass
{
    public class Robot_Vacuum_Sequence
    {

        public static CancellationTokenSource _cts;
        public static int iRobotVacuumStep = 100;
        public static void Start_Robot_Vacuum()
        {
            _cts = new CancellationTokenSource();
            iRobotVacuumStep = 100;
            Task.Run(() => Robot_Vacuum(_cts.Token));
        }

        public static void Stop_Robot_Vacuum()
        {
            if (_cts != null)
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = null;
            }
        }
        public static bool Vacuum_ON_confirmation = false;
        public static bool Clamping_ON_confirmation = false;
        public static bool Vacuum_FB_confirmation = false;
        public static bool Clamping_FB_confirmation = false;
        public static async Task Robot_Vacuum(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(50);
                    if (GlobalVariable.g_CardInitSucc)
                    {
                        switch (iRobotVacuumStep)
                        {
                            case 100:
                                if (GlobalVariable.DI[(int)DIDO.EInput.RBT_universal_input_5] )
                                {
                                    Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side1].Vacuum_On_without_Sense();
                                    Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side2].Vacuum_On_without_Sense();
                                    Vacuum_ON_confirmation = true;
                                }
                                else if (!GlobalVariable.DI[(int)DIDO.EInput.RBT_universal_input_5] && Vacuum_ON_confirmation)
                                {
                                    Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side1].Blow_On();
                                    Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side2].Blow_On();
                                    await Task.Delay(100);
                                    Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side1].Both_Vacuum_and_Blow_Off();
                                    Vacuum_config.Vacuums_List[(int)Vacuum_config.Vacuums.Robot_Side2].Both_Vacuum_and_Blow_Off();
                                    Vacuum_ON_confirmation = false;
                                }
                                iRobotVacuumStep = 200;
                                break;


                            case 200:
                                if (GlobalVariable.DI[(int)DIDO.EInput.Robot_vaccum_detection_1] && GlobalVariable.DI[(int)DIDO.EInput.Robot_vaccum_detection_2])
                                {
                                    GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.RBT_universal_output_5);
                                    Vacuum_FB_confirmation = true;
                                }
                                else if (!GlobalVariable.DI[(int)DIDO.EInput.Robot_vaccum_detection_1] || !GlobalVariable.DI[(int)DIDO.EInput.Robot_vaccum_detection_2])
                                {
                                    GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.RBT_universal_output_5);
                                    Vacuum_FB_confirmation = false;
                                }
                                iRobotVacuumStep = 300;
                                break;

                            case 300:
                                if (GlobalVariable.DI[(int)DIDO.EInput.RBT_universal_input_6] && !Clamping_ON_confirmation)
                                {
                                    GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.Working_Conveyor_CG_Open_Cylinder_Backward);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.Working_Conveyor_CG_Open_Cylinder_Forward);
                                    GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.Working_Conveyor_CG_Bottom_Cylinder_Forward);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.Working_Conveyor_CG_Bottom_Cylinder_Backward);
                                    Clamping_ON_confirmation = true;
                                }
                                else if (!GlobalVariable.DI[(int)DIDO.EInput.RBT_universal_input_6] && Clamping_ON_confirmation)
                                {
                                    Clamping_ON_confirmation = false;
                                }
                                iRobotVacuumStep = 400;
                                break;


                            case 400:
                                if (GlobalVariable.DI[(int)DIDO.EInput.Work_Conv_CG_Bottom_Cyl_FW] && !GlobalVariable.DI[(int)DIDO.EInput.Work_Conv_CG_Bottom_Cyl_BW] && GlobalVariable.DI[(int)DIDO.EInput.Work_Conv_CG_Open_Cyl_BW] && !GlobalVariable.DI[(int)DIDO.EInput.Work_Conv_CG_Open_Cyl_FW])
                                {
                                    GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EOutput.RBT_universal_output_6);
                                    Clamping_FB_confirmation = true;
                                }
                                else if (!GlobalVariable.DI[(int)DIDO.EInput.Work_Conv_CG_Bottom_Cyl_FW] && GlobalVariable.DI[(int)DIDO.EInput.Work_Conv_CG_Bottom_Cyl_BW])
                                {
                                    GlobalVariable.DIDO.WriteOPS(false, (int)DIDO.EOutput.RBT_universal_output_6);
                                    Clamping_FB_confirmation = false;
                                }
                                iRobotVacuumStep = 100;
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            { }
        }

    }
}
