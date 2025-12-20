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

namespace Master
{
    public abstract class Robot_Master
    {
        public enum RobotSequence
        {
            SEQ1,
            SEQ2,
            SEQ3,
            SEQ4,
            SEQ5,
            SEQ6,
            SEQ7,
            SEQTOSS,
            DY1_0,
            DY1_1,
            DY1_2,
            DY1_3,
            ST1_0,
            ST1_1,
            ST1_2,
            GRR1,
            GRR2,
            GRR3,
            GRR4,
            GRR5,
        }

        public static Stopwatch SW_Robot_Timeout = new Stopwatch();

        public static string Robot_Data = string.Empty;

        public static string Robot_Ready_To_Install = "";

        public abstract bool Robot_Sequence_Selection(RobotSequence Mode, string SN = "MLB_SN", int Timeout = 10000, bool popup = false);

        public abstract void Robot_SEQ3_Receive(string Robot_Response);

        public abstract void Robot_Static_Receive(string Robot_Response);

        public abstract void Robot_GRR_Receive(string Robot_Response);

        public abstract void Robot_Dynamic_Receive(string Robot_Response);

        public abstract void Robot_SEQ4_Receive(string Robot_Response);

        public abstract void Robot_SEQ5_Receive(string Robot_Response);

        public abstract void Robot_SEQ6_Receive(string Robot_Response);

        public abstract void Robot_GRR4_Receive(string Robot_Response);

        public abstract bool Closed_Loop_Check(string[] Robot_Response, string[] CCD_Response);

    }
}