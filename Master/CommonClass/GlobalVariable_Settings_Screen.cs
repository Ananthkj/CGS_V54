using ExceptionLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI;

namespace Master
{
    public partial class GlobalVariable
    {
        public static string[] Analog_Input_Names;
        public static string[] Analog_Input_Units = { "kg", "kg", "kg" };


        public static string AE_Limits_Path_Production = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "AE_LIMITS_PRODUCTION.xml");
        public static string AE_Limits_Path_CPK = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "AE_LIMITS_CPK.xml");
        public static string AE_Limits_Path_GRR = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "AE_LIMITS_GRR.xml");
        public static string Vision_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "Vision_Settings.xml");
        public static string TCP_IP_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "TCPIP_Settings.xml");
        public static string Serial_Comm_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "", "OPT.xml");
        public static string Axis_Parameter_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "Axis_Parameters.xml");


        public static string AE_Limits_Path_Production_Edit = Path.Combine(Environment.CurrentDirectory, "Data", "SFC_PDCA", "AE_LIMITS_PRODUCTION.csv");
        public static string AE_Limits_Path_Production_PDCA_Edit = Path.Combine(Environment.CurrentDirectory, "Data", "SFC_PDCA", "AE_LIMITS_PRODUCTION_PDCA.csv");
        public static string AE_Limits_Path_CPK_Edit = Path.Combine(Environment.CurrentDirectory, "Data", "SFC_PDCA", "AE_LIMITS_CPK.csv");
        public static string AE_Limits_Path_GRR_Edit = Path.Combine(Environment.CurrentDirectory, "Data", "SFC_PDCA", "AE_LIMITS_GRR.csv");
        public static string AE_Limit_Production_LSL = "";
        public static string AE_Limit_Production_USL = "";
        public static string AE_Limit_Production_Norm = "";
        public static string AE_Limit_Production_Tor_Max = "";
        public static string AE_Limit_Production_Tor_Min = "";
        public static string[] Production_PDCA_Parameter = new string[(int)SFC_PDCA.AE_Parameters.End];
        public static string[] Production_PDCA_Min = new string[(int)SFC_PDCA.AE_Parameters.End];
        public static string[] Production_PDCA_Max = new string[(int)SFC_PDCA.AE_Parameters.End];
        public static string[] Production_PDCA_Unit = new string[(int)SFC_PDCA.AE_Parameters.End];


        public static string[] CCD_Image_Save_path = new string[3];
        public static string WIP_SN_Loading = "";
        public static string WIP_SN_Working = "";
        public static string WIP_SN_Rolling = "";

        public static string HSG_SN_Loading = "";
        public static string HSG_SN_Working = "";
        public static string HSG_SN_Rolling = "";

        public static string Battery_SN_Working = "";
        public static string Battery_SN_Rolling = "";

        public static void Update_Settings()
        {
            //TCPIP.XML_To_Variables();
            Settings.Axis_Parameter_settings = XML.XML_Data_to_Varaiables_Column_String(GlobalVariable.Axis_Parameter_Setting_Path);
            Settings.Vision_settings = XML.XML_Data_to_Varaiables_Row(GlobalVariable.Vision_Setting_Path);
            SFC_PDCA.PDCA_Data_Prodution = XML.PDCA_DATA_TO_VARAIBLES(GlobalVariable.AE_Limits_Path_Production);
            SFC_PDCA.PDCA_DATA_GRR = XML.PDCA_DATA_TO_VARAIBLES(GlobalVariable.AE_Limits_Path_GRR);
            SFC_PDCA.PDCA_Data_CPK = XML.PDCA_DATA_TO_VARAIBLES(GlobalVariable.AE_Limits_Path_CPK);
            DataTable dataTable = new DataTable();
            dataTable = HelperClassLib.GetDataFromHelper.GetDataFromCSV(AE_Limits_Path_Production_Edit);
            Load_Production_Data(dataTable, "PRODUCTION");
            dataTable = HelperClassLib.GetDataFromHelper.GetDataFromCSV(AE_Limits_Path_Production_PDCA_Edit);
            Load_Production_Data(dataTable, "PRODUCTION_PDCA");
            GlobalVariable.CPK_SN = File.ReadAllLines("Data\\CPK_SN.txt");
            GlobalVariable.GRR_SN = File.ReadAllLines("Data\\GRR_SN.txt");
        }
        private static void Load_Production_Data(DataTable dt, string Gantry)
        {
            try
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (Gantry.ToUpper() == "PRODUCTION")
                    {
                        AE_Limit_Production_LSL = AE_Limit_Production_LSL + dt.Rows[i][4].ToString()+",";
                        AE_Limit_Production_USL = AE_Limit_Production_USL + dt.Rows[i][2].ToString() + ",";
                        AE_Limit_Production_Norm = AE_Limit_Production_Norm + dt.Rows[i][3].ToString() + ",";
                        AE_Limit_Production_Tor_Max = AE_Limit_Production_Tor_Max + dt.Rows[i][5].ToString() + ",";
                        AE_Limit_Production_Tor_Min = AE_Limit_Production_Tor_Min + dt.Rows[i][6].ToString() + ",";
                    }
                    else if(Gantry.ToUpper() == "PRODUCTION_PDCA")
                    {
                        Production_PDCA_Parameter[i] = dt.Rows[i][1].ToString();
                        Production_PDCA_Max[i] = dt.Rows[i][2].ToString();
                        Production_PDCA_Min[i] = dt.Rows[i][3].ToString();
                        Production_PDCA_Unit[i] = dt.Rows[i][4].ToString();

                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "GlobalVariable", "", ex.Message, ex.ToString());
            }
        }
    }
}
