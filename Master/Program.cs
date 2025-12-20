using Advantech;
using ExceptionLib;
using HelperClassLib;
using Master;
using Master.CommonClass;
using Master.IO_Read;
using Program;
using System;
using System.Threading;
using System.Windows.Forms;
using UI_Forms;


namespace Master
{
    internal static class Program
    {
        public static object Advantech_PCIE { get; internal set; }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool isNewInstance;
            using (Mutex mutex = new Mutex(true, "MyUniqueAppMutexName1", out isNewInstance))
            {
                ErrorManage errorManage = new ErrorManage();   
                if (isNewInstance)
                {                    
                    Application.EnableVisualStyles();

                    // LOADING INITIAL CONFIGS
                    GlobalVariable.Update_Settings();
                    GlobalVariable.LoadMachineDetails(); //*****file from :\Data\Config.txt

                    GlobalVariable.DIDO.LoadConfig();
                    GlobalVariable.DIDO.Card_Init();
                    GlobalVariable.DIDO.AxisLoad();
                    StepperObjects.LoadSteppersFromXml();
                    ObjectList.AddSteppers();
                    GlobalVariable.LoadAlarmCode();
                    Robot_Reset_Sequence.Robot_Sequence_Running = true;
                    Robot_Vacuum_Sequence.Start_Robot_Vacuum();
                    Push_Button_Sequence.Start_Push_Button_Seq();
                    Safety.Start_Safety();
                    IO_Monitor.Start_DIO();
                    Alarm.Start_Alarm();
                    TowerLamp.Start_TowerLamp();
                    GlobalVariable.Color_Code_List = XML.XML_Data_to_Varaiables_Row(GlobalVariable.Vision_Setting_Path);

                    SqlUtility.Initialize(GlobalVariable.SQL_ConnStr);

                    //**devchange: OBJECTLIST
                    IO_Stepper.IO_Stepper_Config.LoadConvSteppersFromXml();

                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new Login());
                }
                else
                {
                    MessageBox.Show("Application is already running.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }        
    }
}
