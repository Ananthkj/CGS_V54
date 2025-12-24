using Advantech;
using DIO;
using ExceptionLib;
using HelperClassLib;
using Master;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using static DIO.DIDO;

namespace CGS.Machine.V57
{
    public class Robot_V57 : Master.Robot_Master
    {

        public override bool Robot_Sequence_Selection(RobotSequence Mode,string SN="MLB_SN", int Timeout = 10000, bool popup = false)
        {
            if (GlobalVariable.DI[(int)EInput.Robot_Running_FB])
            {
                if(GlobalVariable.Robot_Bypass)
                {
                    return true;
                }
                ObjectList.Robot.ClearRcvdDta();
                ObjectList.RobotError.ClearRcvdDta();
                switch (Mode)
                {
                    case RobotSequence.SEQ1:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Ready_To_Install = "";
                            Robot_Data = GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" +GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U2];
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data=Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("SEQ_1,1,0,OK,"+ Robot_Data + ",999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQ2:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("SEQ_2,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQ3:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        if (ObjectList.Robot.Send("SEQ_3,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQ4:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" +GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_U2];
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("SEQ_4,1,0,OK,999," + Robot_Data + ",999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQ5:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" +GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U2] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z3] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U3]+ Robot_Ready_To_Install;
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("SEQ_5,1,0,OK,999,999," + Robot_Data + ",999.99|999.99,999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQ6:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U2] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z3] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U3] + Robot_Ready_To_Install;
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("SEQ_6,1,0,OK,999,999,999," + Robot_Data + ",999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQ7:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("SEQ_7,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.SEQTOSS:
                        if (ObjectList.Robot.Send("SEQ_TOSS,1,0,NG,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.DY1_0:
                        Robot_Data =    GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                        GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                        GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                        GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U2];

                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("DY1_0,1,0,OK,"+Robot_Data+",999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.DY1_1:
                        if (ObjectList.Robot.Send("DY1_1,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.DY1_2:
                        if (ObjectList.Robot.Send("DY1_2,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.DY1_3:
                        if (ObjectList.Robot.Send("DY1_3,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.ST1_0:
                        Robot_Data =    GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U2];

                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        //ObjectList.Robot.Send("ST1_0,1,0,OK,999,999,999," + Robot_Data + ",999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END")
                        if (ObjectList.Robot.Send("ST1_0,1,0,OK,"+Robot_Data+",999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.ST1_1:
                        if (ObjectList.Robot.Send("ST1_1,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.ST1_2:
                        if (ObjectList.Robot.Send("ST1_2,1,0,OK,999.999,999.999,999.999,999.999,999.999,999.999,99,99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.GRR1:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" + GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U2];
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("GRR_1,1,0,OK," + Robot_Data + ",999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.GRR2:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("GRR_2,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.GRR3:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("GRR_3,1,0,OK,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + "," + Robot_Data + "," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.GRR4:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" + GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_U2];
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("GRR_4,1,0,OK,999," + Robot_Data + ",999.99|999.99,999.99|999.99,999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;

                    case RobotSequence.GRR5:
                        if (GlobalVariable.g_bMachineMode != GlobalVariable.OperationMode.DryRun)
                        {
                            Robot_Data = GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V1] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U1] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z2] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V2] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U2] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z3] + "_" +
                                         GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V3] + "_" + GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U3] + "_1_0_0_0_0_0_0";
                            //SN = "123";
                        }
                        else
                        {
                            Robot_Data = "0_0_0_0_0_0";
                            SN = "123";
                        }
                        Robot_Data = Robot_Data.TrimEnd('\r', '\n');
                        if (ObjectList.Robot.Send("GRR_5,1,0,OK,999,999," + Robot_Data + ",999.99|999.99,999.99|999.99,999.99|999.99," + SN + ",99," + DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss") + ",IN,END"))
                        {
                            return true;
                        }
                        break;


                }
            }
            else
            {
                if(!ObjectList.Robot.CheckConnectionPing())
                {
                    GlobalVariable.AlarmTrigger(ECode.Robot_Communication_Error, true, 0);
                }
                GlobalVariable.AlarmTrigger(ECode.Robot_Alarm_Error, true, 0);
            }
            return false;
        }

        public override void Robot_SEQ3_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("SQ3,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
        }

        public override void Robot_Static_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("ST1_2,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
        }

        public override void Robot_GRR_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("GRR3,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
        }

        public override void Robot_Dynamic_Receive(string Robot_Response)
        {
            if (Robot_Response.Contains("DY1_2,0,1"))
            {
                int index = Robot_Response.IndexOf("DY1_2,0,1");
                string robot_receive = Robot_Response.Substring(index);
                string[] received_data = robot_receive.Split(',');
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
            }
            else
            {
                int index = Robot_Response.IndexOf("DY1_3,0,1");
                string robot_receive = Robot_Response.Substring(index);
                string[] received_data = robot_receive.Split(',');
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
                GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
            }
        }

        public override void Robot_SEQ4_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("SQ4,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
        }

        public override void Robot_SEQ5_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("SQ5,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ5_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];

            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.ICE_POS_X] = received_data[11];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.ICE_POS_Y] = received_data[12];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.ICE_POS_Z] = received_data[13];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.ICE_POS_Rx_Angle] = received_data[14];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.ICE_POS_Ry_Angle] = received_data[15];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.ICE_POS_Rz_Angle] = received_data[16];

            //GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.ICE_POS_X] = received_data[11];
            //GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.ICE_POS_Y] = received_data[12];
            //GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.ICE_POS_Z] = received_data[13];
            //GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.ICE_POS_Rx_Angle] = received_data[14];
            //GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.ICE_POS_Ry_Angle] = received_data[15];
            //GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.ICE_POS_Rz_Angle] = received_data[16];
        }

        public override void Robot_SEQ6_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("SQ6,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_Z_north] = received_data[5];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_Z_south] = received_data[6];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_X] = received_data[11];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_Y] = received_data[12];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_RX_W] = received_data[16];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_RY_V] = received_data[15];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Final_RZ_U] = received_data[14];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Peak_Snap_Force] = received_data[7];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.openFmag] = received_data[20];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.openTmag] = received_data[21];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.closeFmag] = received_data[22];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.closeTmag] = received_data[23];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Max_X] = received_data[25];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Max_Y] = received_data[26];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Max_Z] = received_data[27];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Max_Tx] = received_data[28];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Max_Ty] = received_data[29];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Max_Tz] = received_data[30];

            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_Z_north] = received_data[5];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_Z_south] = received_data[6];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_X] = received_data[11];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_Y] = received_data[12];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_RX_W] = received_data[16];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_RY_V] = received_data[15];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Final_RZ_U] = received_data[14];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Peak_Snap_Force] = received_data[7];
        }

        public override void Robot_GRR4_Receive(string Robot_Response)
        {
            int index = Robot_Response.IndexOf("GRR4,0,1");
            string robot_receive = Robot_Response.Substring(index);
            string[] received_data = robot_receive.Split(',');
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
        }

        public override bool Closed_Loop_Check(string[] Robot_Response, string[] CCD_Response)
        {
            double X = Convert.ToDouble(Robot_Response[(int)GlobalVariable.Data_Points.Point_X1]) - Convert.ToDouble(CCD_Response[(int)GlobalVariable.Data_Points.Point_X1]);
            double Y = Convert.ToDouble(Robot_Response[(int)GlobalVariable.Data_Points.Point_Y1]) - Convert.ToDouble(CCD_Response[(int)GlobalVariable.Data_Points.Point_Y1]);
            double U = Convert.ToDouble(Robot_Response[(int)GlobalVariable.Data_Points.Point_U1]) - Convert.ToDouble(CCD_Response[(int)GlobalVariable.Data_Points.Point_U1]);
            double V = Convert.ToDouble(Robot_Response[(int)GlobalVariable.Data_Points.Point_V1]) - Convert.ToDouble(CCD_Response[(int)GlobalVariable.Data_Points.Point_V1]);
            double W = Convert.ToDouble(Robot_Response[(int)GlobalVariable.Data_Points.Point_W1]) - Convert.ToDouble(CCD_Response[(int)GlobalVariable.Data_Points.Point_W1]);
            if (GlobalVariable.Closed_Loop_Lower_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_X] < X && GlobalVariable.Closed_Loop_Upper_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_X] > X &&
                GlobalVariable.Closed_Loop_Lower_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_Y] < Y && GlobalVariable.Closed_Loop_Upper_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_Y] > Y &&
                GlobalVariable.Closed_Loop_Lower_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_U] < U && GlobalVariable.Closed_Loop_Upper_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_U] > U &&
                GlobalVariable.Closed_Loop_Lower_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_V] < V && GlobalVariable.Closed_Loop_Upper_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_V] > V &&
                GlobalVariable.Closed_Loop_Lower_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_W] < W && GlobalVariable.Closed_Loop_Upper_Limit[(int)GlobalVariable.Closed_Loop_Data.Point_W] > W )// 0 - Lower Limit, 1- Upper Limit
            {
                return true;
            }
            return false;
        }

    }
}