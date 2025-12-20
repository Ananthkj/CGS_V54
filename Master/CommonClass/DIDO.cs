using CardDLL;
using ExceptionLib;
using HCCard;
using Master;
using Master.CommonClass;
using Program;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace DIO
{
    //Class created for whole Digital Input and Output module
    public class DIDO
    {
        public static List<IInput> g_lstInput = new List<IInput>();
        public static List<IOutput> g_lstOutput = new List<IOutput>();

        public static List<HCAxis> g_lstAXIS = new List<HCAxis>();
        public static List<IAxis> g_lstIAxis = new List<IAxis>();


        /// <summary>
        /// Structure for the Input/Output Parameter
        /// </summary>
        public struct IOParam
        {
            public short iCardNo;
            public short iExCardNo;
            public short iBitNo;
            public string sBitName;
            public string sComment;
        }

        /// <summary>
        /// Structure for the Axis Parameter
        /// </summary>
        public struct AxisParam
        {
            public string sCardType;
            public short iCardNo;
            public short iAxisNo;
            public string sAxisName;
            public double PPR;
            public double pitch;
            public double pulse_mm;
            public double Acc;
            public double DeAcc;
            public double AutoSpeed;
            public double ManualSpeed;
            public double HomingSpeed;
            public double NegLimit;
            public double PosLimit;
        }

        /// <summary>
        /// Enum Variable for Axis parameters
        /// </summary>
        public enum EAxis
        {
            Start = -1,
            Rolling_gantry_X,
            Rolling_gantry_Y,
            Rolling_gantry_Z,
            LoadingConveyor,
            WorkingConveyor,
            RollingConveyor,
            TotalAxis
        }

        #region Machine Specific Input's & Output's

        /// <summary>
        /// Enum Variable for the machine Input's
        /// </summary>
        public enum EInput
        {
            Start = -1,
            Door_switch_sfty_Fb,
            Str_Pb,
            Stp_PB,
            Rst_Pb,
            E_Stop_Button_Sfty_Fb,
            Spare_X0_05,
            Spare_X0_06,
            Main_Air_Press_Fb,
            Spare_X0_08,
            Load_Conv_Pall_Ent_Pres_Sen,
            Load_Conv_Pall_Inp_Sen,
            Load_Conv_Stp_Cyl_Up,
            Load_Conv_Stp_Cyl_Down,
            Load_Conv_Motor_Alm_Sigl,
            FFU_Fan_Err_Fb,
            Spare_X0_15,
            Work_Conv_Pall_Ent_Pres_Sen,
            Work_Conv_Pall_Inp_Sen,
            Work_Conv_Stp_Cyl_Up,
            Work_Conv_Stp_Cyl_Down,
            Work_Conv_Clamp_Cyl_Up,
            Work_Conv_Clamp_Cyl_Down,
            Work_Conv_Pall_Lift_Cyl_Up,
            Work_Conv_Pall_Lift_Cyl_Down,
            Work_Conv_CG_Open_Cyl_FW,
            Work_Conv_CG_Open_Cyl_BW,
            Work_Conv_Motor_Alm_Sigl,
            Work_Conv_CG_Bottom_Cyl_FW,
            Work_Conv_CG_Bottom_Cyl_BW,
            Spare_X1_13,
            Spare_X1_14,
            Spare_X1_15,
            Rolling_Conv_Pall_Ent_Pres_Sen,
            Rolling_Conv_Pall_Inp_Sen,
            Rolling_Conv_Exit_Sen,
            Rolling_Conv_Stp_Cyl_Up,
            Rolling_Conv_Stp_Cyl_Down,
            Rolling_Conv_Clamping_cyl_Up,
            Rolling_Conv_Clamping_cyl_Down,
            Rolling_Conv_Press_maintain_lift_cyl_Up,
            Rolling_Conv_Press_maintain_lift_cyl_Down,
            Rolling_Conv_Press_maintain_rotary_cyl_Home,
            Rolling_Conv_Press_maintain_rotary_cyl_Work,
            Rolling_Conv_Motor_Alm_Sigl,
            Spare_X2_12,
            Spare_X2_13,
            Spare_X2_14,
            Spare_X2_15,
            Robot_vaccum_detection_1,
            Robot_vaccum_detection_2,
            Robot_Ready_FB,
            Robot_Running_FB,
            Robot_Pause_CMD,
            Robot_Error_FB,
            Robot_Estop_On_FB,
            Robot_Safety_FB,
            RBT_universal_input_3,
            RBT_universal_input_4,
            RBT_universal_input_5,
            RBT_universal_input_6,
            RBT_universal_input_7,
            RBT_universal_input_8,
            Spare_X3_14,
            Spare_X3_15,
            End
        }

        /// <summary>
        /// Enum Variable for the machine Output's
        /// </summary>
        public enum EOutput
        {
            Start = -1,
            Load_Conv_Motor_FW_Cmd,
            Load_Conv_Motor_REV_Cmd,
            Load_Conv_Motor_Alm_Rst,
            Work_Conv_Motor_FW_Cmd,
            Work_Conv_Motor_REV_Cmd,
            Work_Conv_Motor_Alm_Rst,
            Rolling_Conv_Motor_FW_Cmd,
            Rolling_Conv_Motor_REV_Cmd,
            Rolling_Conv_Motor_Alm_Rst,
            Str_Pb_Ind,
            Stp_Pb_Ind,
            Rst_Pb_Ind,
            LH_OK_light_Ind,
            LH_NG_light_Ind,
            RH_OK_light_Ind,
            RH_NG_light_Ind,
            Twr_Lmp_Grn,
            Twr_Lmp_YE,
            Twr_Lmp_Red,
            Twr_Lmp_Buzz,
            MC_Lmp_On_Sigl,
            Sfty_Byp_On_Sigl,
            Main_Air_Valve_On_Sigl,
            FFU_On_Cmd,
            Robot_Start_CMD,
            Robot_Selection_Program1,
            Robot_Selection_Program2,
            Robot_Selection_Program4,
            Robot_Stop_CMD,
            Robot_Pause_CMD,
            Robot_Continue_CMD,
            Robot_Reset_CMD,
            RBT_universal_output_5,
            RBT_universal_output_6,
            RBT_universal_output_7,
            RBT_universal_output_8,
            Robot_vaccum_detection_1,
            Robot_vaccum_detection_2,
            Spare_Y2_06,
            Spare_Y2_07,
            Spare_Y2_08,
            Spare_Y2_09,
            Spare_Y2_10,
            Spare_Y2_11,
            Spare_Y2_12,
            Spare_Y2_13,
            Spare_Y2_14,
            Spare_Y2_15,
            Working_Conveyor_Pallet_Lifting_Cylinder_Up,
            Working_Conveyor_Pallet_Lifting_Cylinder_Down,
            Rolling_Conveyor_Pressure_Maintaining_Lifting_Cylinder_Up,
            Rolling_Conveyor_Pressure_Maintaining_Lifting_Cylinder_Down,
            Rolling_Conveyor_Pressure_Maintaining_Rotatory_Cylinder_Working,
            Rolling_Conveyor_Pressure_Maintaining_Rotatory_Cylinder_Home,
            Working_Conveyor_Clamping_Cylinder_Up,
            Working_Conveyor_Clamping_Cylinder_Down,
            Rolling_Conveyor_Pressure_Maintaining_Cylinder_Positioning_Up,
            Rolling_Conveyor_Pressure_Maintaining_Cylinder_Positioning_Down,
            Loading_Conveyor_Stopper_Cylinder_Up,
            Loading_Conveyor_Stopper_Cylinder_Down,
            Working_Conveyor_Stopper_Cylinder_Up,
            Working_Conveyor_Stopper_Cylinder_Down,
            Rolling_Conveyor_Stopper_Cylinder_Up,
            Rolling_Conveyor_Stopper_Cylinder_Down,
            Working_Conveyor_CG_Open_Cylinder_Forward,
            Working_Conveyor_CG_Open_Cylinder_Backward,
            Working_Conveyor_CG_Bottom_Cylinder_Forward,
            Working_Conveyor_CG_Bottom_Cylinder_Backward,
            Spare_Y100_20,
            Spare_Y100_21,
            Spare_Y100_22,
            Spare_Y100_23,
            Spare_Y100_24,
            Spare_Y100_25,
            Spare_Y100_26,
            Spare_Y100_27,
            Spare_Y100_28,
            Spare_Y100_29,
            Spare_Y100_30,
            Spare_Y100_31,
            Robot_Side1_Blow_On,
            Robot_Side1_Vacuum_Off,
            Robot_Side2_Blow_On,
            Robot_Side2_Vacuum_Off,
            Spare_Y101_04,
            Spare_Y101_05,
            Spare_Y101_06,
            Spare_Y101_07,
            End
        }

        public enum Analog_Input
        {
            Start = -1,
            AI0_Roller_Load_Cell,
            //AI0_1_Roller_Module_Load_Cell_1,
            //AI0_2_Roller_Module_Load_Cell_2,
            End
        }


        public enum RobotInputs
        {
            Robot_vaccum_detection_1 = 48,
            Robot_vaccum_detection_2,
            Robot_Ready_FB,
            Robot_Running_FB,
            Robot_Pause_CMD,
            Robot_Error_FB,
            Robot_Estop_On_FB,
            Robot_Safety_FB,
            RBT_universal_input_3,
            RBT_universal_input_4,
            RBT_universal_input_5,
            RBT_universal_input_6,
            RBT_universal_input_7,
            RBT_universal_input_8,
        }

        public enum RobotOutputs
        {
            Robot_Start_CMD = 24,
            Robot_Selection_Program1,
            Robot_Selection_Program2,
            Robot_Selection_Program4,
            Robot_Stop_CMD,
            Robot_Pause_CMD,
            Robot_Continue_CMD,
            Robot_Reset_CMD,
            RBT_universal_output_5,
            RBT_universal_output_6,
            RBT_universal_output_7,
            RBT_universal_output_8,
            Robot_vaccum_detection_1,
            Robot_vaccum_detection_2,
        }

        #endregion

        #region Generic ECodes
        /// <summary>
        /// Enum Variable for the machine ErrorCode
        /// </summary>
        public enum ECode
        {
            Start = -1,
            Cyl_Extend_Fail,
            Cyl_Retract_Fail,
            Cyl_Extend_Timeout,
            Cyl_Retract_Timeout,
            Cyl_UnSafe_Extend,
            Cyl_UnSafe_Retract,
            Cyl_Both_Sensor,
            Cyl_Interlock_Fail,
            PosLimit_Error,
            NegLimit_Error,
            Disable_Error,
            MoveTimeout_Error,
            DriveError_Error,
            Emg_Pressed_Error,
            SafetyDoor_open_Error,
            MainAir_FB_Error,
            Homing_TimeOut_Error,
            ProgramException_Error,
            Motion_Time_out_Error,
            Motion_Card_not_open,
            Robot_Alarm_Error,
            Robot_Receive_TimeOut_Error,
            Vac_VacuumOnOffFail,
            Vac_BlowOnOffFail,
            Vac_TimeoutEcode,
            IO_Stepper_ForwardFail,
            IO_Stepper_ReverseFail,
            IO_Stepper_StopFail,
            IO_Stepper_AlarmResetFail,
            BarCode_Data_Fail,
            Robot_Error_Command,
            FFU_Error,
            Unsafe_Move,
            Communication_Error,
            SFC_Timeout_Error,
            Camera1_Communication_Error,
            Camera2_Communication_Error,
            Camera3_Communication_Error,
            Camera4_Communication_Error,
            Camera5_Communication_Error,
            Camera6_Communication_Error,
            Camera7_Communication_Error,
            Robot_Force_Alarm, 
            Loadcell_Maximum_Limit_Reached,
            Loadcell_Minimum_Limit_Reached, 
            Robot_Communication_Error,
            Robot_Force_Alarm_90N,
            TotalAlarm,
        }
        #endregion

        /// <summary>
        /// Load the IO and Axis Configuration from File to the List.
        /// Load the IO parameter from Config.csv file and check the list with the Enum's declared
        /// </summary>
        /// <returns>Returns bool</returns>                
        public bool LoadConfig()
        {
            try
            {
                AxisLoad();
                List<string[]> ls = new List<string[]>();
                using (StreamReader sr = new StreamReader(Environment.CurrentDirectory + @"\Data\Config.csv", System.Text.Encoding.UTF8))
                {
                    string line = string.Empty;
                    while (!sr.EndOfStream)
                    {
                        line = sr.ReadLine();
                        if (line != null && line.Length > 0)
                        {
                            ls.Add(line.Split(','));
                        }
                    }
                }
                List<IOParam> inputTempList = new List<IOParam>();
                List<IOParam> outputTempList = new List<IOParam>();
                List<IOParam> analoginputTempList = new List<IOParam>();


                GlobalVariable.lstInputConfig.Clear();
                GlobalVariable.lstOutputConfig.Clear();
                GlobalVariable.lstAnalogIntputConfig.Clear();

                for (int i = 1; i < ls.Count; i++)
                {
                    if (ls[i].Length >= 6)
                    {
                        if (ls[i][1].ToUpper().ToString() == "INPUT")
                        {
                            IOParam input = new IOParam();
                            input.iCardNo = Convert.ToInt16(ls[i][2]);
                            input.iExCardNo = Convert.ToInt16(ls[i][3]);
                            input.iBitNo = Convert.ToInt16(ls[i][4]);
                            input.sBitName = ls[i][5];
                            if (ls[i].Length >= 7)
                                input.sComment = ls[i][6];

                            inputTempList.Add(input);
                        }

                        if (ls[i][1].ToUpper().ToString() == "OUTPUT")
                        {
                            IOParam output = new IOParam();
                            output.iCardNo = Convert.ToInt16(ls[i][2]);
                            output.iExCardNo = Convert.ToInt16(ls[i][3]);
                            output.iBitNo = Convert.ToInt16(ls[i][4]);
                            output.sBitName = ls[i][5];
                            if (ls[i].Length >= 7)
                                output.sComment = ls[i][6];

                            outputTempList.Add(output);
                        }

                        if (ls[i][1].ToUpper().ToString() == "ANALOG_INPUT")
                        {
                            IOParam ANALOG_INPUT = new IOParam();
                            ANALOG_INPUT.iCardNo = Convert.ToInt16(ls[i][2]);
                            ANALOG_INPUT.iExCardNo = Convert.ToInt16(ls[i][3]);
                            ANALOG_INPUT.iBitNo = Convert.ToInt16(ls[i][4]);
                            ANALOG_INPUT.sBitName = ls[i][5];
                            if (ls[i].Length >= 7)
                                ANALOG_INPUT.sComment = ls[i][6];

                            analoginputTempList.Add(ANALOG_INPUT);
                        }
                    }
                }

                #region Reorder by project enumeration definition total_IO and total Axis
                bool bFind = false;
                string sLackMsg = "";
                sLackMsg = "";
                GlobalVariable.lstInputConfig.Clear();
                for (int i = 0; i < ((int)EInput.End); i++)
                {
                    bFind = false;
                    for (int j = 0; j < inputTempList.Count; j++)
                    {
                        string testi = (EInput.Start + i + 1).ToString();
                        if (inputTempList[j].sBitName == (EInput.Start + i + 1).ToString())
                        {
                            GlobalVariable.lstInputConfig.Add(inputTempList[j]);
                            bFind = true;
                            break;
                        }
                    }

                    if (!bFind)
                    {
                        sLackMsg += (EInput.Start + i + 1).ToString() + "\n";
                    }
                }

                if (GlobalVariable.lstInputConfig.Count < ((int)EInput.End))
                {
                    Logger.WriteLog(Logger.LogType.Error, "DIO", "", "Input Mismatch", "Total Number of Inputs doesn't match to Specified Inputs   \n" + sLackMsg);
                    MessageBox.Show("Total Number of Inputs doesn't match to Specified Inputs");
                    return false;
                }

                sLackMsg = "";
                GlobalVariable.lstOutputConfig.Clear();
                for (int i = 0; i < ((int)EOutput.End); i++)
                {
                    bFind = false;
                    for (int j = 0; j < outputTempList.Count; j++)
                    {
                        if (outputTempList[j].sBitName == (EOutput.Start + i + 1).ToString())
                        {
                            GlobalVariable.lstOutputConfig.Add(outputTempList[j]);
                            bFind = true;
                            break;
                        }
                        else
                        {
                            //MessageBox.Show(outputTempList[j].sBitName+" "+ (EOutput.Start + i + 1).ToString());
                        }
                    }
                    if (!bFind)
                    {
                        sLackMsg += (EOutput.Start + i + 1).ToString() + "\n";
                    }
                }
                if (GlobalVariable.lstOutputConfig.Count < ((int)EOutput.End))
                {
                    Logger.WriteLog(Logger.LogType.Error, "DIO", "", "Output Mismatch", "Total Number of EOutput doesn't match to Specified Outputs  \n" + sLackMsg);
                    MessageBox.Show("Total Number of EOutput doesn't match to Specified Outputs");
                    return false;
                }
                sLackMsg = "";
                GlobalVariable.lstAnalogIntputConfig.Clear();
                GlobalVariable.Analog_Input_Names = new string[(int)Analog_Input.End];
                for (int i = 0; i < ((int)Analog_Input.End); i++)
                {
                    bFind = false;
                    for (int j = 0; j < analoginputTempList.Count; j++)
                    {
                        if (analoginputTempList[j].sBitName == (Analog_Input.Start + i + 1).ToString())
                        {
                            GlobalVariable.lstAnalogIntputConfig.Add(analoginputTempList[j]);
                            GlobalVariable.Analog_Input_Names[j] = GlobalVariable.lstAnalogIntputConfig[j].sBitName;
                            bFind = true;
                            break;
                        }
                    }
                    if (!bFind)
                    {
                        sLackMsg += (Analog_Input.Start + i + 1).ToString() + "\n";
                    }
                }


                if (GlobalVariable.lstAnalogIntputConfig.Count < ((int)Analog_Input.End))
                {
                    Logger.WriteLog(Logger.LogType.Error, "AIO", "", "Analog_Input Mismatch", "Total Number of Analog_Input doesn't match to Specified Inputs  \n" + sLackMsg);
                    MessageBox.Show("Total Number of Analog_Input doesn't match to Specified Analog_Input");

                    return false;
                }
                #endregion


                ReplaceNamesInputIO(InputIOChange);
                ReplaceNamesOutputIO(OutputIOChange);
                GlobalVariable.DI = new bool[GlobalVariable.lstInputConfig.Count];
                GlobalVariable.DO = new bool[GlobalVariable.lstOutputConfig.Count];
                GlobalVariable.AI = new double[GlobalVariable.lstAnalogIntputConfig.Count];

                Logger.WriteLog(Logger.LogType.Info, "DIO", "", "Success", "Successfully Completed");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "DIO", "", ex.Message, ex.ToString());
                return false;
            }
            return true;
        }

        #region MACHINE VERSION IO DATA CHANGE
        Dictionary<string, Dictionary<string, string>> InputIOChange = new Dictionary<string, Dictionary<string, string>>()
        {
            {"V54_MP", new Dictionary<string,string>()
                {
                    {"Load_Conv_Motor_Alm_Sigl","Spare_X0_13"},
                    {"FFU_Fan_Err_Fb","Spare_X0_14"},
                    {"Work_Conv_Motor_Alm_Sigl","Spare_X1_10"},
                    {"Rolling_Conv_Motor_Alm_Sigl","Spare_X2_11"},
                }
            },
            {"V54_POC", new Dictionary<string,string>()
                {
                }
            },
            {"V57_POC", new Dictionary<string,string>()
                {
                }
            }
        };


        Dictionary<string, Dictionary<string, string>> OutputIOChange = new Dictionary<string, Dictionary<string, string>>()
        {
            {"V54_MP", new Dictionary<string,string>()
                {
                    {"Load_Conv_Motor_FW_Cmd","Spare_Y0_00"},
                    {"Load_Conv_Motor_REV_Cmd","Spare_Y0_01"},
                    {"Load_Conv_Motor_Alm_Rst","Spare_Y0_02"},
                    {"Work_Conv_Motor_FW_Cmd","Spare_Y0_03"},
                    {"Work_Conv_Motor_REV_Cmd","Spare_Y0_04"},
                    {"Work_Conv_Motor_Alm_Rst","Spare_Y0_05"},
                    {"Rolling_Conv_Motor_FW_Cmd","Spare_Y0_06"},
                    {"Rolling_Conv_Motor_REV_Cmd","Spare_Y0_07"},
                    {"Rolling_Conv_Motor_Alm_Rst","Spare_Y0_08"},
                    {"FFU_On_Cmd","Spare_Y1_07"},

                }
            },
            {"V54_POC", new Dictionary<string,string>()
                {
                }
            },
            {"V57_POC", new Dictionary<string,string>()
                {
                }
            }
        };

        private void ReplaceNamesInputIO(Dictionary<string, Dictionary<string, string>> InputIOChange)
        {
            string version = GlobalVariable.MachineVersion;
            if (!InputIOChange.TryGetValue(version, out var VersionMap))
                return;

            for (int i = 0; i < GlobalVariable.lstInputConfig.Count; i++)
            {
                var io = GlobalVariable.lstInputConfig[i];
                if (VersionMap.TryGetValue(io.sBitName, out var newName))
                {
                    io.sBitName = newName;
                    GlobalVariable.lstInputConfig[i] = io;
                }
            }

        }

        private void ReplaceNamesOutputIO(Dictionary<string, Dictionary<string, string>> OutputIOChange)
        {
            string version = GlobalVariable.MachineVersion;
            if (!OutputIOChange.TryGetValue(version, out var VersionMap))
                return;

            for (int i = 0; i < GlobalVariable.lstOutputConfig.Count; i++)
            {
                var io = GlobalVariable.lstOutputConfig[i];
                if (VersionMap.TryGetValue(io.sBitName, out var newName))
                {
                    io.sBitName = newName;
                    GlobalVariable.lstOutputConfig[i] = io;
                }
            }

        }
        #endregion

        /// <summary>
        /// Load the Axis parameter from MotorParam.csv file and check the list in Enum
        /// </summary>
        /// <returns>Returns bool</returns>
        public bool AxisLoad()
        {
            try
            {
                List<string[]> lsaxis = new List<string[]>();

                //using (StreamReader sr = new StreamReader(Environment.CurrentDirectory + @"\Data\Motor_Param.csv", System.Text.Encoding.UTF8))
                //{
                //    string line = string.Empty;
                //    while (!sr.EndOfStream)
                //    {
                //        line = sr.ReadLine();
                //        if (line != null && line.Length > 0)
                //        {
                //            lsaxis.Add(line.Split(','));
                //        }
                //    }
                //}

                lsaxis = XML.XML_Data_to_RowList(GlobalVariable.Axis_Parameter_Setting_Path);


                List<AxisParam> axisTempList = new List<AxisParam>();

                for (int i = 0; i < lsaxis.Count; i++)
                {
                    // if (lsaxis[i][11].ToUpper().ToString() == "AXIS")
                    {
                        AxisParam axisParam = new AxisParam();
                        axisParam.iCardNo = Convert.ToInt16(lsaxis[i][0]);
                        axisParam.iAxisNo = Convert.ToInt16(lsaxis[i][1]);
                        axisParam.sAxisName = lsaxis[i][2];
                        axisParam.pitch = Convert.ToDouble(lsaxis[i][3]);
                        axisParam.pulse_mm = Convert.ToDouble(lsaxis[i][4]);
                        axisParam.PPR = Convert.ToDouble(lsaxis[i][5]);
                        axisParam.Acc = Convert.ToDouble(lsaxis[i][6]);
                        axisParam.DeAcc = Convert.ToDouble(lsaxis[i][7]);
                        // axisParam.AutoSpeed = Convert.ToDouble(lsaxis[i][8]);
                        //axisParam.ManualSpeed = Convert.ToDouble(lsaxis[i][8]);
                        axisParam.HomingSpeed = Convert.ToDouble(lsaxis[i][8]);
                        axisParam.NegLimit = Convert.ToDouble(lsaxis[i][9]);
                        axisParam.PosLimit = Convert.ToDouble(lsaxis[i][10]);
                        axisTempList.Add(axisParam);
                    }
                }

                bool bFind = false;
                string sLackMsg = "";

                GlobalVariable.g_lstAxisConfig.Clear();
                for (int i = 0; i < ((int)EAxis.TotalAxis); i++)
                {
                    bFind = false;
                    for (int j = 0; j < axisTempList.Count; j++)
                    {
                        string test = (EAxis.Start + i + 1).ToString();
                        if (axisTempList[j].sAxisName == (EAxis.Start + i + 1).ToString())
                        {
                            GlobalVariable.g_lstAxisConfig.Add(axisTempList[j]);
                            bFind = true;
                            break;
                        }
                    }
                    if (bFind)
                    {
                        sLackMsg += (EAxis.Start + i + 1).ToString() + "\n";
                    }
                }
                if (GlobalVariable.g_lstAxisConfig.Count < ((int)EAxis.TotalAxis))
                {

                    Logger.WriteLog(Logger.LogType.AlarmError, "DIO", "", "Axis Mismatch", "Check Axis Connection no.of Axis mismatch \n" + sLackMsg);
                    MessageBox.Show("Axis Mismatch: Check Axis Connection no.of Axis mismatch");
                    return false;
                }
                Homing_Param_Set();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "DIO", "", ex.Message, ex.ToString());
                return false;
            }
            return true;
        }

        /// <summary>
        /// To perform the specified operation for all the components either On/Off or Open/Close
        /// </summary>
        /// <param name="value">True/False to perform the required operation</param>
        /// <param name="OpNum">Pass the required enum value</param>
        /// <returns>Returns bool</returns>
        public bool WriteOPS(bool value, int OpNum)
        {
            try
            {
                int val = 0;
                //int port1 = ((int)Advantech_PCIE.DOChanNum / 8) ;
                int port = ((int)Advantech_PCIE.DOChanNum / 8) - GlobalVariable.OutputPortCfg;
                bool process = false;

                if (value)
                {
                    val = 2;

                    process = GlobalVariable.ComObj.Write_DO(val, (ushort)(port * 8 + OpNum));

                    //Task.Run(() => Logger.WriteLog(Logger.LogType.Running, "DIO", "", "Success", "Write_DO method true value success"));
                    return process;
                }
                else
                {
                    val = 1;

                    process = GlobalVariable.ComObj.Write_DO(val, (ushort)(port * 8 + OpNum));
                    //Task.Run(() => Logger.WriteLog(Logger.LogType.Running, "DIO", "", "Success", "Write_DO method false value success, "+ port+","+ OpNum));
                    return process;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "DIO", "", ex.Message, ex.ToString());
                return false;
            }
        }


        public bool[] ReadDI()
        {
            return GlobalVariable.ComObj.DI_RefreshValue(GlobalVariable.DI.Length, GlobalVariable.InputPortCfg, GlobalVariable.DI);
        }


        #region Only use this block when using Innovance Motion Card

        /// <summary>
        ///GlobClass input list
        /// </summary>       
        /// <summary>
        /// For instantiated axes, use this list to use the axis in programming // If you use other cards, temporarily modify the types in the List.
        /// </summary>        
        /// <summary>
        /// Call this function Only when using Innovance Motion Card
        /// </summary>
        public void Card_Init()
        {
            try
            {
                g_lstIAxis.Clear();
                for (int i = 0; i < GlobalVariable.g_lstAxisConfig.Count; i++)
                {
                    HCAxis Axis = new HCAxis(GlobalVariable.g_lstAxisConfig[i].iCardNo, GlobalVariable.g_lstAxisConfig[i].iAxisNo, GlobalVariable.g_lstAxisConfig[i].sAxisName, g_lstIAxis);
                    g_lstAXIS.Add(Axis);
                }

                g_lstInput.Clear();
                for (int i = 0; i < GlobalVariable.lstInputConfig.Count; i++)
                {
                    HCInput Input = new HCInput(GlobalVariable.lstInputConfig[i].iCardNo, GlobalVariable.lstInputConfig[i].iBitNo, GlobalVariable.lstInputConfig[i].sComment + "_" + GlobalVariable.lstInputConfig[i].sBitName, g_lstInput);
                }

                g_lstOutput.Clear();
                for (int i = 0; i < GlobalVariable.lstOutputConfig.Count; i++)
                {
                    HCOutput Output = new HCOutput(GlobalVariable.lstOutputConfig[i].iCardNo, GlobalVariable.lstOutputConfig[i].iBitNo, GlobalVariable.lstOutputConfig[i].sComment + "_" + GlobalVariable.lstOutputConfig[i].sBitName, g_lstOutput);
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "DIO", "", ex.Message, ex.ToString());
                Logger.WriteLog(Logger.LogType.Info, "DIO", "", "Hint", "Control card initialization exception");
            }
        }
        #endregion

        //public static double[] AInput = new double[10];

        public static void Homing_Param_Set()
        {
            //ObjectList.Rolling_gantry_X.Set_Home_Param(50, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].HomingSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].DeAcc);
            //ObjectList.Rolling_gantry_Y.Set_Home_Param(50, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].HomingSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].DeAcc);
            //ObjectList.Rolling_gantry_Z.Set_Home_Param(50, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].HomingSpeed, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].Acc, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].DeAcc);
        }
        public static void ReadAIValue()
        {
            try
            {
                GlobalVariable.ComObj.RefreshAISetup(true);
                GlobalVariable.AI = GlobalVariable.ComObj.RefreshAIvalues();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "DIO", "", ex.Message, ex.ToString());
            }
        }
    }
}
