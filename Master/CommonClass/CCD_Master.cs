using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static CGS.Calibration.RoboVisionCalib_Seq;
using static Master.GlobalVariable;

namespace Master.CommonClass
{
    public abstract class CCD_Master
    {
        public static string[] Robot_Calib_Data = new string[30];

        public abstract bool CG_Inspect_Trigger();

        public abstract bool ICE_Camera_Trigger(string SN, string color);

        public abstract bool HSG_Pose1_Trigger(string SN, string color);

        public abstract bool HSG_Pose2_Trigger(string SN, string color);

        public abstract bool CG_Pose1_Trigger(string SN, string color, string robotdata);

        public abstract bool CG_Pose2_Trigger(string SN, string color, string[] Robot_Data, string robotdata = ",2,0,0,6.026,0,0,0,0,0,6.026,-1,0,0,0,0,0,0,0,0");

        public abstract bool Group_Cmd_Trigger(string SN, Group_CCD_Trigger Grp_Cmd);

        public abstract void Calib_Robot_Data_Receive(string Robot_Respone);

        public static string[] CCD_Calib_Data = new string[30];

        public abstract void Calib_CCD_Data_Receive(string CCD_Respone);

        public abstract void CG_Inspect_Receive(string CCD_Respone);

        public abstract void ICE_Receive(string CCD_Respone);

        public abstract void HSG_Pose1_Receive(string CCD_Respone);

        public abstract void HSG_Pose2_Receive(string CCD_Respone);

        public abstract void CG_Pose1_Receive(string CCD_Respone);

        public abstract void GRR_HSG_Pose2_Receive(string CCD_Respone);

        public abstract void GRR_CG_Pose1_Receive(string CCD_Respone);

        public abstract void CG_Pose2_Receive(string CCD_Respone);
    }
}
