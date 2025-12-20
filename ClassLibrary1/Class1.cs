#region HEADER
/**************************************************************************************************
 * File Name     : Cylinder.cs
 * Description   : This class handles the operation of pneumatic cylinders using digital IO from 
 *                 supported motion control cards (e.g., Advantech). It provides extend/retract 
 *                 functionality, state sensing, and manual async operation with safety checks.
 * 
 * Author        : Saran Raj M
 * Created On    : 06-Jun-2025
 * Last Modified : 07-Jun-2025
 * 
 * Change Log:
 * -----------------------------------------------------------------------------------------------
 * Date         Author        Description
 * ----------   ------------  ---------------------------------------------------------------------
 * 06-Jun-2025  Saran Raj M   Initial creation of Cylinder class for Advantech.  
 *                            Note: WriteOps port is Set to 1 for testing purpose.
 *                            
 * 12-Jul-2025  Saran Raj M   WriteOps port is Set to 1 for testing purpose. removed.
 *                            Added input State boolean properties (isExtended, isRetracted)
 *                            Handled Stop method for 5/3 valve
 *                            
 **************************************************************************************************/
#endregion


using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using ExceptionLib;
using Program;

namespace CylinderHelperLib
{
    /// <summary>
    /// Represents a pneumatic cylinder with digital I/O control and sensor feedback.
    /// Provides methods to extend and retract the cylinder safely using PCIE hardware.
    /// </summary>
    public class Cylinder
    {

        // Initialize Advantech PCIE card
        Advantech_PCIE PCIE = new Advantech_PCIE(0);

        #region Public Properties

        public int valve_type { get; set; }
        /// <summary>
        /// Name of the cylinder for identification.
        /// </summary>
        public string cylinder_name { get; set; }

        /// <summary>
        /// Input number for the extend sensor.
        /// </summary>
        public int sense_Extend { get; set; }

        /// <summary>
        /// Input number for the retract sensor.
        /// </summary>
        public int sense_Retract { get; set; }

        /// <summary>
        /// Output number to activate the extend valve.
        /// </summary>
        public int valve_Extend { get; set; }

        /// <summary>
        /// Output number to activate the retract valve.
        /// </summary>
        public int valve_Retract { get; set; }

        /// <summary>
        /// Digital input address string for UI display - extend sensor.
        /// </summary>
        private string sense_Extend_input_address { get; set; }

        /// <summary>
        /// Digital input address string for UI display - retract sensor.
        /// </summary>
        private string sense_Retract_input_address { get; set; }

        /// <summary>
        /// Digital output address string for UI display - extend valve.
        /// </summary>
        private string valve_Extend_output_address { get; set; }

        /// <summary>
        /// Digital output address string for UI display - retract valve.
        /// </summary>
        private string valve_Retract_output_address { get; set; }

        /// <summary>
        /// Determines if the cylinder is allowed to extend.
        /// </summary>
        public bool safe_to_extend { get; set; }

        /// <summary>
        /// Determines if the cylinder is allowed to retract.
        /// </summary>
        public bool safe_to_retract { get; set; }

        #endregion
        /// <summary>
        /// Timeout duration (in seconds) for cylinder movement.
        /// </summary>
        private int timeout_sec { get; set; }

        /// <summary>
        /// Time (in seconds) a sensor state must be stable to be considered valid.
        /// </summary>
        private int stableCount_time { get; set; }

        /// <summary>
        /// Maximum valve open time to consider valve failure (in milliseconds).
        /// </summary>
        public int valve_failure_time { get; set; }

        #region PRIVATE FIELDS
        // Stopwatch timers for extend/retract timeout tracking
        private Stopwatch extend_timeout = new Stopwatch();
        private Stopwatch retract_timeout = new Stopwatch();

        // Sensor stability counters
        private int extend_stableCount = 0;
        private int retract_stableCount = 0;
        #endregion


        #region CONSTRUCTOR
        /// <summary>
        /// Constructor to initialize the <see cref="Cylinder"/> class with I/O addresses, feedback inputs, and parameters.
        /// </summary>
        /// <param name="valve_type">The Cylinder Valve type 1 or 2. for single valve use only valve extend. no need to mention valve retract.</param>
        /// <param name="cylinder_name">The name or label of the cylinder for identification.</param>
        /// <param name="sense_Extend">The input number for the 'extend' sensor.</param>
        /// <param name="sense_Extend_input_address">The I/O address string for the 'extend' sensor.</param>
        /// <param name="sense_Retract">The input number for the 'retract' sensor.</param>
        /// <param name="sense_Retract_input_address">The I/O address string for the 'retract' sensor.</param>
        /// <param name="valve_Extend">The output number to activate the 'extend' valve.</param>
        /// <param name="valve_Extend_output_address">The I/O address string for the 'extend' valve.</param>
        /// <param name="valve_Retract">The output number to activate the 'retract' valve.</param>
        /// <param name="valve_Retract_output_address">The I/O address string for the 'retract' valve.</param>
        /// <param name="timeout_sec">The time in seconds to wait before timeout during cylinder movement. Default is 3.</param>
        /// <param name="stableCount_time">what if sensor flickers - sensor should be sensed for a cerrtain time stableCount_time*10 sec to get return true Default is 3.</param>
        /// <param name="valve_failure_time">The maximum time in milliseconds to detect valve failure. Default is 100.</param>

        public Cylinder(int valve_type, string cylinder_name,
                        int sense_Extend, string sense_Extend_input_address,
                        int sense_Retract, string sense_Retract_input_address,
                        int valve_Extend, string valve_Extend_output_address,
                        int valve_Retract = 0, string valve_Retract_output_address = "",
                       int timeout_sec = 3, int stableCount_time = 3, int valve_failure_time = 100)

        {
            this.valve_type = valve_type;
            this.cylinder_name = cylinder_name;
            this.sense_Extend = sense_Extend;
            this.sense_Extend_input_address = sense_Extend_input_address;
            this.sense_Retract = sense_Retract;
            this.sense_Retract_input_address = sense_Retract_input_address;
            this.valve_Extend = valve_Extend;
            this.valve_Extend_output_address = valve_Extend_output_address;
            this.valve_Retract = valve_Retract;
            this.valve_Retract_output_address = valve_Retract_output_address;
            this.timeout_sec = timeout_sec;
            this.stableCount_time = stableCount_time;
            this.valve_failure_time = valve_failure_time;
            this.safe_to_extend = true;
            this.safe_to_retract = true;
        }
        #endregion

        #region CORE OPERATIONS
        /// <summary>
        /// Extends the cylinder by actuating the extend valve and closing the retract valve.
        /// Validates feedback sensors and logs issues.
        /// </summary>
        /// <returns>True if successful, otherwise false.</returns>
        public bool Cylinder_Extend()
        {
            try
            {
                if (!safe_to_extend)
                {
                    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", "", "Safe to extend is failure.", cylinder_name);
                    return false;
                }
                if (valve_type == 1) // Single-valve: only extend is used
                {
                    //bool successRetract = WriteOPS(false, valve_Retract); // Close retract valve
                    bool successExtend = WriteOPS(true, valve_Extend); // Open extend valve
                    //if (!successRetract)
                    //    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", "", "Failed to close retract valve.", cylinder_name);

                    if (!successExtend)
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", "", "Failed to open extend valve.", cylinder_name);
                }
                else if (valve_type == 2)  // Dual-valve: control both extend and retract
                {
                    bool successRetract = WriteOPS(false, valve_Retract); // Close retract valve
                    bool successExtend = WriteOPS(true, valve_Extend); // Open extend valve
                    if (!successRetract)
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", "", "Failed to close retract valve.", cylinder_name);

                    if (!successExtend)
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", "", "Failed to open extend valve.", cylinder_name);
                }

                // Allow valve action to take effect
                Thread.Sleep(valve_failure_time);

                // Check initial sensor state
                bool[] inputStates1 = PCIE.DI_RefreshValue();
                bool extendvalue1 = false;
                bool retractvalue1 = false;

                if (sense_Extend >= 0 && sense_Extend < inputStates1.Length)
                    extendvalue1 = inputStates1[sense_Extend];

                if (sense_Retract >= 0 && sense_Retract < inputStates1.Length)
                    retractvalue1 = inputStates1[sense_Retract];

                // 
                if (!extendvalue1 && retractvalue1)
                {
                    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", "", "Failed to close retract valve.", cylinder_name);
                    return false;
                }

                extend_timeout.Restart();
                extend_stableCount = 0;

                while (extend_timeout.Elapsed.TotalSeconds < timeout_sec)
                {
                    Thread.Sleep(10);

                    // Refresh sensor input states
                    bool[] inputStates = PCIE.DI_RefreshValue();
                    bool extendvalue = false;
                    bool retractvalue = false;
                    if (sense_Extend >= 0 && sense_Extend < inputStates.Length)
                        extendvalue = inputStates[sense_Extend];

                    if (sense_Retract >= 0 && sense_Retract < inputStates.Length)
                        retractvalue = inputStates[sense_Retract];

                    if (extendvalue && !retractvalue)
                    {
                        extend_stableCount++;
                        if (extend_stableCount > stableCount_time)
                            return true;
                    }
                    else
                    {
                        extend_stableCount = 0;
                    }
                    if (extendvalue && retractvalue)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", "", "Both extend and retract sensors sensed", cylinder_name);
                        return false;
                    }

                }
                extend_timeout.Stop();
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", "", "Extend cylinder timeout", cylinder_name);
                return false;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", "", ex.Message, ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Retracts the cylinder by actuating the retract valve and closing the extend valve.
        /// Validates operation and logs failure conditions.
        /// </summary>
        /// <returns>True if successful, otherwise false.</returns>
        public bool Cylinder_Retract()
        {
            try
            {
                if (!safe_to_retract)
                {
                    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", "", "Safe to retract is failure.", cylinder_name);
                    return false;
                }
                if (valve_type == 1) // Single-valve: only extend is used
                {
                    bool successExtend = WriteOPS(false, valve_Extend); // Open extend valve
                    //bool successRetract = WriteOPS(true, valve_Retract); // Close retract valve

                    //if (!successRetract)
                    //  Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", "", "Failed to close retract valve.", cylinder_name);

                    if (!successExtend)
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", "", "Failed to open extend valve.", cylinder_name);
                }
                else if (valve_type == 2)  // Dual-valve: control both extend and retract
                {
                    bool successExtend = WriteOPS(false, valve_Extend); // Open extend valve
                    bool successRetract = WriteOPS(true, valve_Retract); // Close retract valve

                    if (!successRetract)
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", "", "Failed to close retract valve.", cylinder_name);

                    if (!successExtend)
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", "", "Failed to open extend valve.", cylinder_name);
                }

                // Allow valve action to take effect
                Thread.Sleep(valve_failure_time);

                // Check initial sensor state
                bool[] inputStates1 = PCIE.DI_RefreshValue();
                bool extendvalue1 = false;
                bool retractvalue1 = false;

                if (sense_Extend >= 0 && sense_Extend < inputStates1.Length)
                    extendvalue1 = inputStates1[sense_Extend];

                if (sense_Retract >= 0 && sense_Retract < inputStates1.Length)
                    retractvalue1 = inputStates1[sense_Retract];

                // 
                if (extendvalue1 && !retractvalue1)
                {
                    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", $"{cylinder_name}", "Failed to close retract valve.", cylinder_name);
                    return false;
                }

                retract_timeout.Restart();
                retract_stableCount = 0;

                while (retract_timeout.Elapsed.TotalSeconds < timeout_sec)
                {
                    Thread.Sleep(10);

                    // Refresh sensor input states
                    bool[] inputStates = PCIE.DI_RefreshValue();
                    bool extendvalue = false;
                    bool retractvalue = false;
                    if (sense_Extend >= 0 && sense_Extend < inputStates.Length)
                        extendvalue = inputStates[sense_Extend];

                    if (sense_Retract >= 0 && sense_Retract < inputStates.Length)
                        retractvalue = inputStates[sense_Retract];

                    if (!extendvalue && retractvalue)
                    {
                        retract_stableCount++;
                        if (retract_stableCount > stableCount_time)
                            return true;
                    }
                    else
                    {
                        retract_stableCount = 0;
                    }
                    if (extendvalue && retractvalue)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", "", "Both extend and retract sensors sensed", cylinder_name);
                        return false;
                    }

                }
                retract_timeout.Stop();
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", "", "Retract cylinder timeout", cylinder_name);
                return false;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", "", ex.Message, ex.ToString());
                return false;
            }
        }
        /// <summary>
        ///  Stop the cylinder by closing the both extend and retract valve.
        /// </summary>
        /// <returns>True if successful, otherwise false.</returns>
        public bool Cylinder_Stop()
        {
            if (valve_type == 3)
            {
                bool successExtend = WriteOPS(false, valve_Extend);
                bool successRetract = WriteOPS(false, valve_Retract);

                if (!successExtend || !successRetract)
                {
                    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Stop", "", "Failed to stop both valves.", cylinder_name);
                    return false;
                }
                return true;
            }
            else
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Stop", "", "Stop operation only valid for 5/3 valve.", cylinder_name);
                return false;
            }
        }


        /// <summary>
        /// Gets a value indicating whether the cylinder is in the extended state.
        /// </summary>
        public bool IsExtended
        {
            get
            {
                bool isExtendedState = false;
                try
                {
                    bool[] inputStates1 = PCIE.DI_RefreshValue();

                    if (sense_Extend >= 0 && sense_Extend < inputStates1.Length)
                    {
                        isExtendedState = inputStates1[sense_Extend];
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteLog(Logger.LogType.Error, "IsExtended", "", ex.Message, ex.ToString());
                }
                return isExtendedState;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the cylinder is in the retracted state.
        /// </summary>
        public bool IsRetracted
        {
            get
            {
                bool isRetractedState = false;
                try
                {
                    bool[] inputStates1 = PCIE.DI_RefreshValue();

                    if (sense_Retract >= 0 && sense_Retract < inputStates1.Length)
                    {
                        isRetractedState = inputStates1[sense_Retract];
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteLog(Logger.LogType.Error, "IsRetracted", "", ex.Message, ex.ToString());
                }
                return isRetractedState;
            }
        }

        /// <summary>
        /// Asynchronously extends the cylinder. Recommended for UI thread to avoid freezing.
        /// </summary>
        /// <returns>Task returning success state.</returns>
        public async Task<bool> Cylinder_Extend_Manual_Mode()
        {
            try
            {
                return await Task.Run(() => Cylinder_Extend());
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend_Manual_Mode", "", ex.Message, "");
                return false;
            }
        }

        /// <summary>
        /// Asynchronously retracts the cylinder. Recommended for UI thread to avoid freezing.
        /// </summary>
        /// <returns>Task returning success state.</returns>
        public async Task<bool> Cylinder_Retract_Manual_Mode()
        {
            try
            {
                return await Task.Run(() => Cylinder_Retract());
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract_Manual_Mode", "", ex.Message, "");
                return false;
            }
        }

        /// <summary>
        /// Writes a digital output value to the specified operation number. Note: port number is hardcoded to 1 for testing purpose.
        /// </summary>
        /// <param name="value">True to set ON (2), False to set OFF (1).</param>
        /// <param name="OpNum">The output channel index.</param>
        /// <returns>True if the write was successful, otherwise false.</returns>
        private bool WriteOPS(bool value, int OpNum)
        {
            try
            {
                int val = value ? 2 : 1; // 2 = ON, 1 = OFF
                int port = ((int)Advantech_PCIE.DOChanNum / 8) - 16;
                ushort channel = (ushort)(port * 8 + OpNum);
                bool process = PCIE.Write_DO(val, channel);

                // Async logging
                Task.Run(() => Logger.WriteLog(Logger.LogType.Running, "WriteOPS", $"Channel: {channel}, OpNum: {OpNum}", "Success", $"Write_DO method {(value ? "true" : "false")} value success"));

                return process;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "WriteOPS", $"OpNum: {OpNum}", ex.Message, "");
                return false;
            }
        }

        #endregion
    }
}
