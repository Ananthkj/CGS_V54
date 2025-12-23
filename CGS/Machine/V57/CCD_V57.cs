using ExceptionLib;
using Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static CGS.Calibration.RoboVisionCalib_Seq;
using static Master.GlobalVariable;

namespace CGS.Machine.V57
{
    public class CCD_V57 : Master.CommonClass.CCD_Master
    {
        public static string[] Robot_Calib_Data = new string[30];

        public override bool CG_Inspect_Trigger()
        {
            if (!GlobalVariable.CCD_Bypass)
            {
                if (ObjectList.CCD1.Send("CGInspect,Straight"))
                {
                    ObjectList.CCD_Log.Log("Send : " + "CGInspect,Straight");
                    return true;
                }
                else
                {
                    CommonAlarmHandler.HandleError((int)DIO.DIDO.ECode.Communication_Error, "Cognex_Server1");
                }
                return false;
            }
            else
            {
                return true;
            }
        }

        public override bool ICE_Camera_Trigger(string SN,string color)
        {
            if (!GlobalVariable.CCD_Bypass)
            {
                if (ObjectList.CCD1.Send("ICECamera,"+SN+","+"ICEBattery1"+",ICEImageFileName"))
                {
                    ObjectList.CCD_Log.Log("Send : " + "ICECamera," + SN + "," + color + ",ICEImageFileName");
                    return true;
                }
                else
                {
                    CommonAlarmHandler.HandleError((int)DIO.DIDO.ECode.Communication_Error, "Cognex_Server1");
                }
                return false;
            }
            else
            {
                return true;
            }
        }

        public override bool HSG_Pose1_Trigger(string SN, string color)
        {
            if (!GlobalVariable.CCD_Bypass)
            {
                if (ObjectList.CCD1.Send("HSGPose," + SN + "," + color + ",1"))
                {
                    ObjectList.CCD_Log.Log("Send : " + "HSGPose," + SN + "," + color + ",1");
                    return true;
                }
                else
                {
                    CommonAlarmHandler.HandleError((int)DIO.DIDO.ECode.Communication_Error, "Cognex_Server1");
                }
                return false;
            }
            else
            {
                return true;
            }
        }

        public override bool HSG_Pose2_Trigger(string SN, string color)
        {
            if (!GlobalVariable.CCD_Bypass)
            {
                if (ObjectList.CCD1.Send("HSGPose,"+SN+","+color+",2"))
                {
                    ObjectList.CCD_Log.Log("Send : " + "HSGPose," + SN + "," + color + ",2");
                    return true;
                }
                else
                {
                    CommonAlarmHandler.HandleError((int)DIO.DIDO.ECode.Communication_Error, "Cognex_Server1");
                }
                return false;
            }
            else
            {
                return true;
            }
        }

        public override bool CG_Pose1_Trigger(string SN, string color,string robotdata)
        {
            if (!GlobalVariable.CCD_Bypass)
            {
                //if(GlobalVariable.g_bMachineMode!=GlobalVariable.OperationMode.Production)
                //{
                //    color = "CG_Black";
                //}
                string command = "CGPose," + SN + "," + color + ",1," + GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_X1] + "," +
                                                                        GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "," +
                                                                        GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "," +
                                                                        GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_W1] + "," +
                                                                        GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_V1] + "," +
                                                                        //GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_U1] + ",2,0,0,6.026,0,0,0,0,0,6.026,0,0,0,0,0,0,0,0,0";
				                                                        GlobalVariable.Robot_SEQ3_Data[(int)GlobalVariable.Data_Points.Point_U1] + ",2,0,0,3.357,0,0,0,0,0,3.357,0,0,0";
				if (ObjectList.CCD1.Send(command))
                {
                    ObjectList.CCD_Log.Log("Send : "+ command);
                    return true;
                }
                else
                {
                    CommonAlarmHandler.HandleError((int)DIO.DIDO.ECode.Communication_Error, "Cognex_Server1");
                }
                return false;
            }
            else
            {
                return true;
            }
        }

        public override bool CG_Pose2_Trigger(string SN, string color,string[] Robot_Data,string robotdata= ",3,0,0,3.357,0,0,0,0,0,3.357,-1,0,0,0,0,0,0,0,0")
        {
            if (!GlobalVariable.CCD_Bypass)
            {
                color = "CG_Black2";
                string command = "CGPose," + SN + "," + color + ",2," + Robot_Data[(int)GlobalVariable.Data_Points.Point_X1] + "," +
                                                                        Robot_Data[(int)GlobalVariable.Data_Points.Point_Y1] + "," +
                                                                        Robot_Data[(int)GlobalVariable.Data_Points.Point_Z1] + "," +
                                                                        Robot_Data[(int)GlobalVariable.Data_Points.Point_W1] + "," +
                                                                        Robot_Data[(int)GlobalVariable.Data_Points.Point_V1] + "," +
                                                                        Robot_Data[(int)GlobalVariable.Data_Points.Point_U1] + robotdata;
                if (ObjectList.CCD1.Send(command))
                {
                    ObjectList.CCD_Log.Log("Send : "+command);
                    robotdata = string.Empty;
                    return true;
                }
                else
                {
                    CommonAlarmHandler.HandleError((int)DIO.DIDO.ECode.Communication_Error, "Cognex_Server1");
                }
                robotdata = string.Empty;
                return false;
            }
            else
            {
                return true;
            }
        }

        public override bool Group_Cmd_Trigger(string SN, Group_CCD_Trigger Grp_Cmd)
        {
            string Grp_Command = string.Empty;
            switch (Grp_Cmd)
            {
                case Group_CCD_Trigger.OK:
                    Grp_Command = "GROUP," + SN + ",OK,Remark";
                    break;

                case Group_CCD_Trigger.NG:
                    Grp_Command = "GROUP," + SN + ",NG,Remark";
                    break;

                case Group_CCD_Trigger.CG_Inspect_Toss:
                    Grp_Command = "GROUP," + SN + ",Toss_CGInspectData";
                    break;

                case Group_CCD_Trigger.ICE_Toss:
                    Grp_Command = "GROUP," + SN + ",Toss_ICE";
                    break;

                case Group_CCD_Trigger.HSG_Pose1_Toss:
                    Grp_Command = "GROUP," + SN + ",Toss_HSGPose_1";
                    break;

                case Group_CCD_Trigger.HSG_Pose2_Toss:
                    Grp_Command = "GROUP," + SN + ",Toss_HSGPose_2";
                    break;

                case Group_CCD_Trigger.CG_Pose1_Toss:
                    Grp_Command = "GROUP," + SN + ",Toss_CGPose1";
                    break;

                case Group_CCD_Trigger.CG_Pose2_Toss:
                    Grp_Command = "GROUP," + SN + ",Toss_CGPose2";
                    break;

                case Group_CCD_Trigger.Force_Toss:
                    Grp_Command = "GROUP," + SN + ",Toss_40N";
                    break;

                case Group_CCD_Trigger.UOP_Toss:
                    Grp_Command = "GROUP," + SN + ",Toss_BALI_UOP_REEOR";
                    break;

                case Group_CCD_Trigger.Vacuum_Toss:
                    Grp_Command = "GROUP," + SN + ",Toss_Robot_Suction";
                    break;

                case Group_CCD_Trigger.PDCA_Toss:
                    Grp_Command = "GROUP," + SN + ",Toss_PDCA";
                    break;
            }
            if (ObjectList.CCD1.Send(Grp_Command))
            {
                ObjectList.CCD_Log.Log("Send : " + Grp_Command);
                return true;
            }
            else
            {
                CommonAlarmHandler.HandleError((int)DIO.DIDO.ECode.Communication_Error, "Cognex_Server1");
            }
            return false;
        }

        public override void Calib_Robot_Data_Receive(string Robot_Respone)
        {
            string[] received_data = Robot_Respone.Split(',');
            Robot_Calib_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            Robot_Calib_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            Robot_Calib_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            Robot_Calib_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[7];
            Robot_Calib_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            Robot_Calib_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[9];
        }

        public static string[] CCD_Calib_Data = new string[30];

        public override void Calib_CCD_Data_Receive(string CCD_Respone)
        {
            string[] received_data = CCD_Respone.Split(',');
            CCD_Calib_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            CCD_Calib_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            CCD_Calib_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            CCD_Calib_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[7];
            CCD_Calib_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            CCD_Calib_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[9];
        }

        public override void CG_Inspect_Receive(string CCD_Respone)
        {
            string[] received_data = CCD_Respone.Split(',');
            GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[7];
            GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[9];
            GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_X2] = received_data[10];
            GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Y2] = received_data[11];
            GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_Z2] = received_data[12];
            GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_W2] = received_data[13];
            GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_V2] = received_data[14];
            GlobalVariable.CG_Inspect_Data[(int)GlobalVariable.Data_Points.Point_U2] = received_data[15];
        }

        public override void ICE_Receive(string CCD_Respone)
        {
            string[] received_data = CCD_Respone.Split(',');
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.North_ICE_Sharpness] = received_data[4];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.South_ICE_Sharpness] = received_data[5];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Top_Brightness_Area] = received_data[6];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.MLB_Brightness_Area] = received_data[7];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Bottom_Brightness_Area] = received_data[8];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.FCAM_Racetrack_Angle_Delta] = received_data[9];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.FCAM_Racetrack_Y_Delta] = received_data[10];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Sphinx_Racetrack_Y_Delta] = received_data[11];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Angle] = received_data[9];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Distance1] = received_data[10];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Distance2] = received_data[11];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Distance3] = received_data[12];
            //GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.RAC_D1] = received_data[13];

            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.North_ICE_Sharpness] = received_data[4];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.South_ICE_Sharpness] = received_data[5];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Top_Brightness_Area] = received_data[6];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.MLB_Brightness_Area] = received_data[7];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Bottom_Brightness_Area] = received_data[8];
            //GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.FCAM_Racetrack_Angle_Delta] = received_data[9];
            //GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.FCAM_Racetrack_Y_Delta] = received_data[10];
            //GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Sphinx_Racetrack_Y_Delta] = received_data[11];
        }

        public override void HSG_Pose1_Receive(string CCD_Respone)
        {
            string[] received_data = CCD_Respone.Split(',');
            GlobalVariable.HSG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[4];
            GlobalVariable.HSG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[5];
            GlobalVariable.HSG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[6];
            GlobalVariable.HSG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[7];
            GlobalVariable.HSG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[8];
            GlobalVariable.HSG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[9];
        }

        public override void HSG_Pose2_Receive(string CCD_Respone)
        {
            string[] received_data = CCD_Respone.Split(',');
            GlobalVariable.HSG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[3];
            GlobalVariable.HSG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[4];
            GlobalVariable.HSG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[5];
            GlobalVariable.HSG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[6];
            GlobalVariable.HSG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[7];
            GlobalVariable.HSG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[8];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Cam_1_2_HSG_Angle] = received_data[9];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Cam_4_5_HSG_Angle] = received_data[10];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Cam_3_HSG_Angle] = received_data[11];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Cam_6_HSG_Angle] = received_data[12];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.HSG_Angle] = received_data[13];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.T1_HSG_X1] = received_data[14];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.T1_HSG_Y1] = received_data[15];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.T2_HSG_X2] = received_data[16];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.T2_HSG_Y2] = received_data[17];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.T4_HSG_X3] = received_data[18];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.T4_HSG_Y3] = received_data[19];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.T5_HSG_X4] = received_data[20];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.T5_HSG_Y4] = received_data[21];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.HSG_LL] = received_data[22];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.HSG_RL] = received_data[23];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.HSG_TW] = received_data[24];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.HSG_BW] = received_data[25];

            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Cam_1_2_HSG_Angle] = received_data[9];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Cam_3_4_HSG_Angle] = received_data[10];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.HSG_Angle] = received_data[13];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.T1_HSG_X1] = received_data[14];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.T1_HSG_Y1] = received_data[15];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.T2_HSG_X2] = received_data[16];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.T2_HSG_Y2] = received_data[17];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.T4_HSG_X3] = received_data[18];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.T4_HSG_Y3] = received_data[19];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.T5_HSG_X4] = received_data[20];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.T5_HSG_Y4] = received_data[21];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.HSG_LL] = received_data[22];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.HSG_RL] = received_data[23];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.HSG_TW] = received_data[24];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.HSG_BW] = received_data[25];
        }

        public override void CG_Pose1_Receive(string CCD_Respone)
        {
            string[] received_data = CCD_Respone.Split(',');
            GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[3];
            GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[4];
            GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[5];
            GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[6];
            GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[7];
            GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[8];
            GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_X2] = received_data[9];
            GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Y2] = received_data[10];
            GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_Z2] = received_data[11];
            GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_W2] = received_data[12];
            GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_V2] = received_data[13];
            GlobalVariable.CG_Pose1_Data[(int)GlobalVariable.Data_Points.Point_U2] = received_data[14];

            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.CG_LL] = received_data[21];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.CG_RL] = received_data[22];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.CG_TW] = received_data[23];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.CG_BW] = received_data[24];

            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.CG_LL] = received_data[21];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.CG_RL] = received_data[22];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.CG_TW] = received_data[23];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.CG_BW] = received_data[24];
        }

        public override void GRR_HSG_Pose2_Receive(string CCD_Respone)
        {
            string[] received_data = CCD_Respone.Split(',');
            GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.HSG_LL] = received_data[22];
            GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.HSG_RL] = received_data[23];
            GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.HSG_TW] = received_data[24];
            GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.HSG_BW] = received_data[25];
        }

        public override void GRR_CG_Pose1_Receive(string CCD_Respone)
        {
            string[] received_data = CCD_Respone.Split(',');
            GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.CG_LL] = received_data[21];
            GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.CG_RL] = received_data[22];
            GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.CG_TW] = received_data[23];
            GlobalVariable.GRR_Data[(int)GlobalVariable.GRR_Data_Point.CG_BW] = received_data[24];
        }

        public override void CG_Pose2_Receive(string CCD_Respone)
        {
            string[] received_data = CCD_Respone.Split(',');
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X1] = received_data[3];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y1] = received_data[4];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z1] = received_data[5];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W1] = received_data[6];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V1] = received_data[7];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U1] = received_data[8];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X2] = received_data[9];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y2] = received_data[10];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z2] = received_data[11];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W2] = received_data[12];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V2] = received_data[13];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U2] = received_data[14];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_X3] = received_data[15];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Y3] = received_data[16];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_Z3] = received_data[17];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_W3] = received_data[18];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_V3] = received_data[19];
            GlobalVariable.CG_Pose2_Data[(int)GlobalVariable.Data_Points.Point_U3] = received_data[20];

            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Pre_Install_C2C_X_Offset] = (Convert.ToDouble(received_data[3])- Convert.ToDouble(GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_X1])).ToString("F3");
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Pre_Install_E2E_Y_Offset] = (Convert.ToDouble(received_data[4]) - Convert.ToDouble(GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_Y1])).ToString("F3");
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Pre_Install_RZ_U] = (Convert.ToDouble(received_data[8]) - Convert.ToDouble(GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_U1])).ToString("F3");
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Pre_Install_RY_V] = (Convert.ToDouble(received_data[7]) - Convert.ToDouble(GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_V1])).ToString("F3");
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Vision_Final_X] = received_data[14];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Vision_Final_Y] = received_data[15];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Vision_Final_Z] = received_data[16];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Vision_Final_Z_South] = received_data[13];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Vision_Final_Z_North] = received_data[12];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Vision_Pre_Install_X] = received_data[30];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Vision_Pre_Install_Y] = received_data[31];
            GlobalVariable.Working_Production_Log[(int)GlobalVariable.Production_Log.Vision_Pre_Install_Z] = received_data[32];

            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Pre_Install_C2C_X_Offset] = (Convert.ToDouble(received_data[3]) - Convert.ToDouble(GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_X1])).ToString("F3");
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Pre_Install_E2E_Y_Offset] = (Convert.ToDouble(received_data[4]) - Convert.ToDouble(GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_Y1])).ToString("F3");
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Pre_Install_RZ_U] = (Convert.ToDouble(received_data[8]) - Convert.ToDouble(GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_U1])).ToString("F3");
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Pre_Install_RY_V] = (Convert.ToDouble(received_data[7]) - Convert.ToDouble(GlobalVariable.Robot_SEQ4_Data[(int)GlobalVariable.Data_Points.Point_V1])).ToString("F3");
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Vision_Final_X] = received_data[14];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Vision_Final_Y] = received_data[15];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Vision_Final_Z] = received_data[16];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Vision_Pre_Install_X] = received_data[30];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Vision_Pre_Install_Y] = received_data[31];
            GlobalVariable.Working_PDCA_Log[(int)SFC_PDCA.AE_Parameters.Vision_Pre_Install_Z] = received_data[32];
        }

    }
}
