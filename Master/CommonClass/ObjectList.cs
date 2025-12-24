using DIO;
using HelperClassLib;
using Master;
using Master.CommonClass;
using Program;
using System;
using System.Collections.Generic;


public static class ObjectList
{
    public static bool globalblock = false;


    #region AXIS OBJECT LIST
    /// <summary>
    /// way Create a object for Advantech PCI card connected Access.
    /// if Devices is connected in Series Axix will start from zero to List of Connected Devices.
    /// Stepper Drive Connected in Series card will consider as a Posistion of the Derive as a Axis.
    /// It start from "0".
    /// </summary>

    public static Advantech_PCIE.Motor_Properties ServoEcodes = new Advantech_PCIE.Motor_Properties
    {
        Positive_limit_error = (int)DIDO.ECode.PosLimit_Error,
        Negative_limit_error = (int)DIDO.ECode.NegLimit_Error,
        Driver_error = (int)DIDO.ECode.DriveError_Error,
        TimeOut_error = (int)DIDO.ECode.MoveTimeout_Error,
        Disable_error = (int)DIDO.ECode.Disable_Error,
        Homing_Timeout_error = (int)DIDO.ECode.Homing_TimeOut_Error,
    };
    //For Servo
    public static Advantech_PCIE Rolling_gantry_X = new Advantech_PCIE((int)DIO.DIDO.EAxis.Rolling_gantry_X, "Rolling_gantry_X", GlobalVariable.g_lstAxisConfig[(int)DIO.DIDO.EAxis.Rolling_gantry_X].pulse_mm, ServoEcodes);
    public static Advantech_PCIE Rolling_gantry_Y = new Advantech_PCIE((int)DIO.DIDO.EAxis.Rolling_gantry_Y, "Rolling_gantry_Y", GlobalVariable.g_lstAxisConfig[(int)DIO.DIDO.EAxis.Rolling_gantry_Y].pulse_mm, ServoEcodes);
    public static Advantech_PCIE Rolling_gantry_Z = new Advantech_PCIE((int)DIO.DIDO.EAxis.Rolling_gantry_Z, "Rolling_gantry_Z", GlobalVariable.g_lstAxisConfig[(int)DIO.DIDO.EAxis.Rolling_gantry_Z].pulse_mm, ServoEcodes);
    //For Stepper  (if connected in Axis)
    //public static Advantech_PCIE LoadingConveyor = new Advantech_PCIE((int)DIDO.EAxis.LoadingConveyor, DIDO.EAxis.LoadingConveyor.ToString(), GlobalVariable.g_lstAxisConfig[(int)DIDO.EAxis.LoadingConveyor].pulse_mm);
    //public static Advantech_PCIE WorkingConveyor = new Advantech_PCIE((int)DIDO.EAxis.WorkingConveyor, DIDO.EAxis.WorkingConveyor.ToString(), GlobalVariable.g_lstAxisConfig[(int)DIDO.EAxis.WorkingConveyor].pulse_mm);
    //public static Advantech_PCIE UnloadingConveyor = new Advantech_PCIE((int)DIDO.EAxis.UnLoadingConveyor, DIDO.EAxis.UnLoadingConveyor.ToString(), GlobalVariable.g_lstAxisConfig[(int)DIDO.EAxis.UnLoadingConveyor].pulse_mm);

    //**devchange: MUST ADD THE DICTIONARIY AFTER CREATING AN OBJECT (for needed only)
    // for Mapping to Manual screen axis list need to map bellow with all motion axis like bellow
    public static Dictionary<int, Advantech_PCIE> MotorObj = new Dictionary<int, Advantech_PCIE>
        {
            { (int)DIDO.EAxis.Rolling_gantry_X, Rolling_gantry_X },
            { (int) DIDO.EAxis.Rolling_gantry_Y , Rolling_gantry_Y},
            { (int) DIDO.EAxis.Rolling_gantry_Z , Rolling_gantry_Z },
            //{ (int) DIDO.EAxis.LoadingConveyor , LoadingConveyor },
            //{ (int) DIDO.EAxis.WorkingConveyor ,WorkingConveyor  },
            //{ (int) DIDO.EAxis.UnLoadingConveyor , UnloadingConveyor },

        }; 
    public static void AddSteppers()
    {
        foreach (var item in StepperObjects.StepperMotorObj)
        {
            if (item.Value.AxisEnabled)
            {
                Advantech_PCIE stepper = (Advantech_PCIE)item.Value.StepperInstance;
                MotorObj.Add(item.Value.AxisID, stepper);
            }
        }
    }



    #endregion


    #region TCPIP OBJECT LIST
    /// <summary>
    /// Way to create a TCPIP Object.       
    /// </summary>
    public static SocketClient CCD1 = new SocketClient("CognexServer1");
    public static SocketClient CCD2 = new SocketClient("CognexServer2");
    public static SocketClient Camera1 = new SocketClient("Camera1");
    public static SocketClient Camera2 = new SocketClient("Camera2");
    public static SocketClient Camera3 = new SocketClient("Camera3");
    public static SocketClient Camera4 = new SocketClient("Camera4");
    public static SocketClient Camera5 = new SocketClient("Camera5");
    public static SocketClient Camera6 = new SocketClient("Camera6");
    public static SocketClient Camera7 = new SocketClient("Camera7");
    //public static SocketClient CCD3 = new SocketClient("CCD3");
    //public static SocketClient CCD4 = new SocketClient("CCD4");
    //public static SocketClient CCD5 = new SocketClient("CCD5");
    //public static SocketClient CCD6 = new SocketClient("CCD6");
    //public static SocketClient CCD7 = new SocketClient("CCD7");

    public static SocketClient SFC = new SocketClient("SFC");

    public static SocketClient PalletScanner = new SocketClient("PalletScanner");
    public static SocketClient CGScanner = new SocketClient("CGScanner");

    public static SocketClient Robot = new SocketClient("Robot");
    public static SocketClient RobotError = new SocketClient("RobotError");
    public static SocketClient RobotStatus = new SocketClient("RobotStatus");

    //public static Serial_Communication OPT = new Serial_Communication("COM5");
    //public static Serial_Communication OPT2 = new Serial_Communication("OPT2");

    //**devchange: MUST ADD THE DICTIONARIY AFTER CREATING AN OBJECT (for needed only)
    #endregion

    #region INIT OBJECT DICTIONARIES
    public static Dictionary<int, SocketClient> CCDObj = new Dictionary<int, SocketClient>()
    {
         { 0, CCD1 },
         { 1, CCD2 },
        // { 2, CCD3 },
        // { 3, CCD4 },
        //{ 4, CCD5 },
        //{ 5, CCD6 },
        //{ 6, CCD7 },


    };
    public static Dictionary<int, SocketClient> ScnrObj = new Dictionary<int, SocketClient>()
    {
         { 0, PalletScanner },
         { 1, CGScanner },
    };
    public static Dictionary<int, SocketClient> RoboObj = new Dictionary<int, SocketClient>()
    {
        { 0, Robot },
        { 1, RobotError },
        { 2, RobotStatus },
    };
    public static Dictionary<int, Serial_Communication> COMObj = new Dictionary<int, Serial_Communication>
        {
            //{ 0, OPT},
            //{ 1, OPT2},
        };
    #endregion

    #region LOGGER OBJECT LIST
    //public static CSV_Logger Running_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\Running_Log\", "Method,Step_No,Operation,Action", "csv");
    //public static CSV_Logger Alarm_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\Alarm_Log\", "Error_Code,Alarm_Info", "csv");
    public static CSV_Logger Static_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\Static_Log\", "X,Y,Z,RX,RY,RZ", "csv");
    public static CSV_Logger Dynamic_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\Dynamic_Log\", "X,Y,Z,RX,RY,RZ", "csv");
    public static CSV_Logger GRR_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\GRR_Log\", "CG_LL,CG_RL,CG_TW,CG_BW,HSG_LL,HSG_RL,HSG_TW,HSG_BW", "csv");

    public static CSV_Logger Pallet_Scanner_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\Scanner_Log\Pallet_Scanner_Log\", "Data", "txt");
    public static CSV_Logger CG_Scanner_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\Scanner_Log\CG_Scanner_Log\", "Data", "txt");
    public static CSV_Logger CCD_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\CCD_Log\", "Data", "txt");

    public static CSV_Logger Loading_SFC_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\SFC_PDCA_Log\SFC\", "Data", "txt");
    public static CSV_Logger Working_SFC_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\SFC_PDCA_Log\SFC\", "Data", "txt");
    public static CSV_Logger Roller_SFC_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\SFC_PDCA_Log\SFC\", "Data", "txt");


    public static CSV_Logger Production_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\Production_Log\", string.Join(",", Enum.GetNames(typeof(GlobalVariable.Production_Log))), "csv", GlobalVariable.AE_Limit_Production_LSL, GlobalVariable.AE_Limit_Production_USL, GlobalVariable.AE_Limit_Production_Norm, GlobalVariable.AE_Limit_Production_Tor_Min, GlobalVariable.AE_Limit_Production_Tor_Max);
    public static CSV_Logger CPK_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\CPK_Log\", string.Join(",", Enum.GetNames(typeof(SFC_PDCA.AE_Parameters_CPK))), "csv");
    public static CSV_Logger Tossing_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\Tossing_Log\", "Pallet_SN,MLB_SN,Wip_SN,reject reason", "csv");
    public static CSV_Logger PDCA_Log = new CSV_Logger(GlobalVariable.Log_Path + @"\PDCA_Log\", "Data", "csv");

    //public static Dictionary<String, CSV_Logger> Log_FilePath = new Dictionary<String, CSV_Logger>
    //{
    //    {  @"\Static\", Static_Log},
    //    {  @"\Dynamic\", Dynamic_Log},
    //    {  @"\GRR\", GRR_Log},
    //    {  @"\Pallet_Scanner_Log\", Pallet_Scanner_Log},
    //    {  @"\CG_Scanner_Log\", CG_Scanner_Log},
    //    { @"\CCD\", CCD_Log},
    //    {  @"\Loading_SFC_PDCA_Log\SFC\", Loading_SFC_Log},
    //    {  @"\Working_SFC_PDCA_Log\SFC\", Working_SFC_Log},
    //    {  @"\Rolling_SFC_PDCA_Log\SFC\", Roller_SFC_Log},
    //    {   @"\Production_Log\", Production_Log},
    //    {  @"\Tossing_Log\", Tossing_Log},
    //    {  @"\PDCA_Log\", PDCA_Log},
    //};
    public static void ConnectAllObj()
    {
        // Connect all CCD objects
        foreach (var kvp in CCDObj)
        {
            try
            {
                kvp.Value.ConnectAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to connect CCD {kvp.Key}: {ex.Message}");
            }
        }

        // Connect all Scanner objects
        foreach (var kvp in ScnrObj)
        {
            try
            {
                kvp.Value.ConnectAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to connect Scanner {kvp.Key}: {ex.Message}");
            }
        }

        // Connect all Robo objects
        foreach (var kvp in RoboObj)
        {
            try
            {
                kvp.Value.ConnectAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to connect Robo {kvp.Key}: {ex.Message}");
            }
        }


        foreach (var kvp in COMObj)
        {
            try
            {
                kvp.Value.Connect_OPT();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to connect COMPORT {kvp.Key}: {ex.Message}");
            }
        }




    }

    #endregion


    /// <summary>
    /// Way to create a SQLConnection.       
    /// </summary>
    //public static SqlHelper SQL_Helper = new SqlHelper(GlobalVariable.SQL_SqlConnectionString);

}
