using Master.Properties;
using Master;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Master
{
    public class SFC_PDCA
    {

        public enum AE_Parameters
        {
            Start = -1,
            MLB_SN,
            Display_SN,
            Recipe,
            FE_algorithm_version,
            FE_result,
            FE_start_time,
            FE_stationid,
            FE_stop_time,
            FE_sw_version,
            FE_symptom_code,
            ICE_POS_Rx_Angle,
            CGS_Pallet_SN,
            Machine_Pass_fail,
            Final_X,
            Final_Y,
            Final_Z_north,
            Final_Z_south,
            Final_RX_W,
            Final_RY_V,
            Final_RZ_U,
            Pre_Install_C2C_X_Offset,
            Pre_Install_E2E_Y_Offset,
            Pre_Install_RZ_U,
            Pre_Install_RY_V,
            Second_Close_Loop_Count,
            Peak_Snap_Force,
            Repress,
            Min_Roll_Force_X,
            Average_Roll_Force_X,
            Max_Roll_Force_X,
            Roll_Distance_X,
            Roll_Time_X,
            Min_Roll_Force_Y,
            Average_Roll_Force_Y,
            Max_Roll_Force_Y,
            Roll_Distance_Y,
            Roll_Time_Y,
            SI_Error_Code,
            Snap_Pass_Fail,
            Vision_Pass_Fail,
            Unit_Color,
            North_ICE_Sharpness,
            South_ICE_Sharpness,
            Top_Brightness_Area,
            MLB_Brightness_Area,
            Bottom_Brightness_Area,
            HSG_Angle,
            T1_HSG_X1,
            T1_HSG_Y1,
            T2_HSG_X2,
            T2_HSG_Y2,
            T4_HSG_X3,
            T4_HSG_Y3,
            T5_HSG_X4,
            T5_HSG_Y4,
            CG_LL,
            CG_RL,
            CG_TW,
            CG_BW,
            HSG_LL,
            HSG_RL,
            HSG_TW,
            HSG_BW,
            ICE_POS_Rz_Angle,
            ICE_POS_Ry_Angle,
            VibrationX,
            VibrationY,
            VibrationAng,
            Delta_X_1st_to_2nd_vision_coordinates,
            Delta_Y_1st_to_2nd_vision_coordinates,
            Delta_Z_1st_to_2nd_vision_coordinates,
            Delta_Rx_1st_to_2nd_vision_coordinates,
            Delta_Ry_1st_to_2nd_vision_coordinates,
            Delta_Rz_1st_to_2nd_vision_coordinates,
            CL_HSG_X_VisionCoordinates,
            CL_HSG_Y_VisionCoordinates,
            CL_HSG_Z_VisionCoordinates,
            CL_HSG_RX_VisionCoordinates,
            CL_HSG_RY_VisionCoordinates,
            CL_HSG_RZ_VisionCoordinates,
            CL1_CG_X_VisionCoordinates,
            CL1_CG_Y_VisionCoordinates,
            CL1_CG_Z_VisionCoordinates,
            CL1_CG_RX_VisionCoordinates,
            CL1_CG_RY_VisionCoordinates,
            CL1_CG_RZ_VisionCoordinates,
            CL1_CG_X_RobotCoordinates,
            CL1_CG_Y_RobotCoordinates,
            CL1_CG_Z_RobotCoordinates,
            CL1_CG_RX_RobotCoordinates,
            CL1_CG_RY_RobotCoordinates,
            CL1_CG_RZ_RobotCoordinates,
            CL1_HSG_X_CG_X_Vision_Coordinates,
            CL1_HSG_Y_CG_Y_Vision_Coordinates,
            CL1_HSG_Z_CG_Z_Vision_Coordinates,
            CL1_HSG_RX_CG_RX_Vision_Coordinates,
            CL1_HSG_RY_CG_RY_Vision_Coordinates,
            CL1_HSG_RZ_CG_RZ_Vision_Coordinates,
            CL1_TargetPosition_X_VisionCoordinates,
            CL1_TargetPosition_Y_VisionCoordinates,
            CL1_TargetPosition_Z_VisionCoordinates,
            CL1_TargetPosition_RX_VisionCoordinates,
            CL1_TargetPosition_RY_VisionCoordinates,
            CL1_TargetPosition_RZ_VisionCoordinates,
            CL1_Fx_T0,
            CL1_Fy_T0,
            CL1_Fz_T0,
            CL1_Tx_T0,
            CL1_Ty_T0,
            CL1_Tz_T0,
            CL1_Fx_Tpeak,
            CL1_Fy_Tpeak,
            CL1_Fz_Tpeak,
            CL1_Tx_Tpeak,
            CL1_Ty_Tpeak,
            CL1_Tz_Tpeak,
            CL1_Fx_Tend,
            CL1_Fy_Tend,
            CL1_Fz_Tend,
            CL1_Tx_Tend,
            CL1_Ty_Tend,
            CL1_Tz_Tend,
            CL1_Adaptive_Closed_Loop_Multiplier_X,
            CL1_Adaptive_Closed_Loop_Multiplier_Y,
            CL2_CG_X_VisionCoordinates,
            CL2_CG_Y_VisionCoordinates,
            CL2_CG_Z_VisionCoordinates,
            CL2_CG_RX_VisionCoordinates,
            CL2_CG_RY_VisionCoordinates,
            CL2_CG_RZ_VisionCoordinates,
            CL2_CG_X_RobotCoordinates,
            CL2_CG_Y_RobotCoordinates,
            CL2_CG_Z_RobotCoordinates,
            CL2_CG_RX_RobotCoordinates,
            CL2_CG_RY_RobotCoordinates,
            CL2_CG_RZ_RobotCoordinates,
            CL2_HSG_X_CG_X_Vision_Coordinates,
            CL2_HSG_Y_CG_Y_Vision_Coordinates,
            CL2_HSG_Z_CG_Z_Vision_Coordinates,
            CL2_HSG_RX_CG_RX_Vision_Coordinates,
            CL2_HSG_RY_CG_RY_Vision_Coordinates,
            CL2_HSG_RZ_CG_RZ_Vision_Coordinates,
            CL2_TargetPosition_X_VisionCoordinates,
            CL2_TargetPosition_Y_VisionCoordinates,
            CL2_TargetPosition_Z_VisionCoordinates,
            CL2_TargetPosition_RX_VisionCoordinates,
            CL2_TargetPosition_RY_VisionCoordinates,
            CL2_TargetPosition_RZ_VisionCoordinates,
            CL2_Fx_T0,
            CL2_Fy_T0,
            CL2_Fz_T0,
            CL2_Tx_T0,
            CL2_Ty_T0,
            CL2_Tz_T0,
            CL2_Fx_Tpeak,
            CL2_Fy_Tpeak,
            CL2_Fz_Tpeak,
            CL2_Tx_Tpeak,
            CL2_Ty_Tpeak,
            CL2_Tz_Tpeak,
            CL2_Fx_Tend,
            CL2_Fy_Tend,
            CL2_Fz_Tend,
            CL2_Tx_Tend,
            CL2_Ty_Tend,
            CL2_Tz_Tend,
            CL2_Adaptive_Closed_Loop_Multiplier_X,
            CL2_Adaptive_Closed_Loop_Multiplier_Y,
            CL3_CG_X_VisionCoordinates,
            CL3_CG_Y_VisionCoordinates,
            CL3_CG_Z_VisionCoordinates,
            CL3_CG_RX_VisionCoordinates,
            CL3_CG_RY_VisionCoordinates,
            CL3_CG_RZ_VisionCoordinates,
            CL3_CG_X_RobotCoordinates,
            CL3_CG_Y_RobotCoordinates,
            CL3_CG_Z_RobotCoordinates,
            CL3_CG_RX_RobotCoordinates,
            CL3_CG_RY_RobotCoordinates,
            CL3_CG_RZ_RobotCoordinates,
            CL3_HSG_X_CG_X_Vision_Coordinates,
            CL3_HSG_Y_CG_Y_Vision_Coordinates,
            CL3_HSG_Z_CG_Z_Vision_Coordinates,
            CL3_HSG_RX_CG_RX_Vision_Coordinates,
            CL3_HSG_RY_CG_RY_Vision_Coordinates,
            CL3_HSG_RZ_CG_RZ_Vision_Coordinates,
            CL3_TargetPosition_X_VisionCoordinates,
            CL3_TargetPosition_Y_VisionCoordinates,
            CL3_TargetPosition_Z_VisionCoordinates,
            CL3_TargetPosition_RX_VisionCoordinates,
            CL3_TargetPosition_RY_VisionCoordinates,
            CL3_TargetPosition_RZ_VisionCoordinates,
            CL3_Fx_T0,
            CL3_Fy_T0,
            CL3_Fz_T0,
            CL3_Tx_T0,
            CL3_Ty_T0,
            CL3_Tz_T0,
            CL3_Fx_Tpeak,
            CL3_Fy_Tpeak,
            CL3_Fz_Tpeak,
            CL3_Tx_Tpeak,
            CL3_Ty_Tpeak,
            CL3_Tz_Tpeak,
            CL3_Fx_Tend,
            CL3_Fy_Tend,
            CL3_Fz_Tend,
            CL3_Tx_Tend,
            CL3_Ty_Tend,
            CL3_Tz_Tend,
            CL3_Adaptive_Closed_Loop_Multiplier_X,
            CL3_Adaptive_Closed_Loop_Multiplier_Y,
            CL4_CG_X_VisionCoordinates,
            CL4_CG_Y_VisionCoordinates,
            CL4_CG_Z_VisionCoordinates,
            CL4_CG_RX_VisionCoordinates,
            CL4_CG_RY_VisionCoordinates,
            CL4_CG_RZ_VisionCoordinates,
            CL4_CG_X_RobotCoordinates,
            CL4_CG_Y_RobotCoordinates,
            CL4_CG_Z_RobotCoordinates,
            CL4_CG_RX_RobotCoordinates,
            CL4_CG_RY_RobotCoordinates,
            CL4_CG_RZ_RobotCoordinates,
            CL4_HSG_X_CG_X_Vision_Coordinates,
            CL4_HSG_Y_CG_Y_Vision_Coordinates,
            CL4_HSG_Z_CG_Z_Vision_Coordinates,
            CL4_HSG_RX_CG_RX_Vision_Coordinates,
            CL4_HSG_RY_CG_RY_Vision_Coordinates,
            CL4_HSG_RZ_CG_RZ_Vision_Coordinates,
            CL4_TargetPosition_X_VisionCoordinates,
            CL4_TargetPosition_Y_VisionCoordinates,
            CL4_TargetPosition_Z_VisionCoordinates,
            CL4_TargetPosition_RX_VisionCoordinates,
            CL4_TargetPosition_RY_VisionCoordinates,
            CL4_TargetPosition_RZ_VisionCoordinates,
            CL4_Fx_T0,
            CL4_Fy_T0,
            CL4_Fz_T0,
            CL4_Tx_T0,
            CL4_Ty_T0,
            CL4_Tz_T0,
            CL4_Fx_Tpeak,
            CL4_Fy_Tpeak,
            CL4_Fz_Tpeak,
            CL4_Tx_Tpeak,
            CL4_Ty_Tpeak,
            CL4_Tz_Tpeak,
            CL4_Fx_Tend,
            CL4_Fy_Tend,
            CL4_Fz_Tend,
            CL4_Tx_Tend,
            CL4_Ty_Tend,
            CL4_Tz_Tend,
            CL4_Adaptive_Closed_Loop_Multiplier_X,
            CL4_Adaptive_Closed_Loop_Multiplier_Y,
            CL5_CG_X_VisionCoordinates,
            CL5_CG_Y_VisionCoordinates,
            CL5_CG_Z_VisionCoordinates,
            CL5_CG_RX_VisionCoordinates,
            CL5_CG_RY_VisionCoordinates,
            CL5_CG_RZ_VisionCoordinates,
            CL5_CG_X_RobotCoordinates,
            CL5_CG_Y_RobotCoordinates,
            CL5_CG_Z_RobotCoordinates,
            CL5_CG_RX_RobotCoordinates,
            CL5_CG_RY_RobotCoordinates,
            CL5_CG_RZ_RobotCoordinates,
            CL5_HSG_X_CG_X_Vision_Coordinates,
            CL5_HSG_Y_CG_Y_Vision_Coordinates,
            CL5_HSG_Z_CG_Z_Vision_Coordinates,
            CL5_HSG_RX_CG_RX_Vision_Coordinates,
            CL5_HSG_RY_CG_RY_Vision_Coordinates,
            CL5_HSG_RZ_CG_RZ_Vision_Coordinates,
            CL5_TargetPosition_X_VisionCoordinates,
            CL5_TargetPosition_Y_VisionCoordinates,
            CL5_TargetPosition_Z_VisionCoordinates,
            CL5_TargetPosition_RX_VisionCoordinates,
            CL5_TargetPosition_RY_VisionCoordinates,
            CL5_TargetPosition_RZ_VisionCoordinates,
            CL5_Fx_T0,
            CL5_Fy_T0,
            CL5_Fz_T0,
            CL5_Tx_T0,
            CL5_Ty_T0,
            CL5_Tz_T0,
            CL5_Fx_Tpeak,
            CL5_Fy_Tpeak,
            CL5_Fz_Tpeak,
            CL5_Tx_Tpeak,
            CL5_Ty_Tpeak,
            CL5_Tz_Tpeak,
            CL5_Fx_Tend,
            CL5_Fy_Tend,
            CL5_Fz_Tend,
            CL5_Tx_Tend,
            CL5_Ty_Tend,
            CL5_Tz_Tend,
            CL5_Adaptive_Closed_Loop_Multiplier_X,
            CL5_Adaptive_Closed_Loop_Multiplier_Y,
            X_Offset_T0,
            Y_Offset_T0,
            RX_Offset_T0,
            RY_Offset_T0,
            X_Offset_T0_Unit,
            Y_Offset_T0_Unit,
            Z_Offset_T0_Unit,
            RX_Offset_T0_Unit,
            RY_Offset_T0_Unit,
            RZ_Offset_T0_Unit,
            Offset_Fx_T0,
            Offset_Fy_T0,
            Offset_Fz_T0,
            Offset_Tx_T0,
            Offset_Ty_T0,
            Offset_Tz_T0,
            Offset_Fx_Tend,
            Offset_Fy_Tend,
            Offset_Fz_Tend,
            Offset_Tx_Tend,
            Offset_Ty_Tend,
            Offset_Tz_Tend,
            Offset_Fx_Tpeak,
            Offset_Fy_Tpeak,
            Offset_Fz_Tpeak,
            Offset_Tx_Tpeak,
            Offset_Ty_Tpeak,
            Offset_Tz_Tpeak,
            Offset_CG_X_T0_VisionCoordinates,
            Offset_CG_Y_T0_VisionCoordinates,
            Offset_CG_Z_T0_VisionCoordinates,
            Offset_CG_RX_T0_VisionCoordinates,
            Offset_CG_RY_T0_VisionCoordinates,
            Offset_CG_RZ_T0_VisionCoordinates,
            Offset_CG_X_Tend_VisionCoordinates,
            Offset_CG_Y_Tend_VisionCoordinates,
            Offset_CG_Z_Tend_VisionCoordinates,
            Offset_CG_RX_Tend_VisionCoordinates,
            Offset_CG_RY_Tend_VisionCoordinates,
            Offset_CG_RZ_Tend_VisionCoordinates,
            Closed_Loop_X_Multiplier_Unit,
            Closed_Loop_Y_Multiplier_Unit,
            CL_Final_CG_X_VisionCoordinates,
            CL_Final_CG_Y_VisionCoordinates,
            CL_Final_CG_Z_VisionCoordinates,
            CL_Final_CG_RX_VisionCoordinates,
            CL_Final_CG_RY_VisionCoordinates,
            CL_Final_CG_RZ_VisionCoordinates,
            CL_Final_CG_X_RobotCoordinates,
            CL_Final_CG_Y_RobotCoordinates,
            CL_Final_CG_Z_RobotCoordinates,
            CL_Final_CG_RX_RobotCoordinates,
            CL_Final_CG_RY_RobotCoordinates,
            CL_Final_CG_RZ_RobotCoordinates,
            CL_Final_HSG_X_CG_X_Vision_Coordinates,
            CL_Final_HSG_Y_CG_Y_Vision_Coordinates,
            CL_Final_HSG_Z_CG_Z_Vision_Coordinates,
            CL_Final_HSG_RX_CG_RX_Vision_Coordinates,
            CL_Final_HSG_RY_CG_RY_Vision_Coordinates,
            CL_Final_HSG_RZ_CG_RZ_Vision_Coordinates,
            CL_Final_Fx_T0,
            CL_Final_Fy_T0,
            CL_Final_Fz_T0,
            CL_Final_Tx_T0,
            CL_Final_Ty_T0,
            CL_Final_Tz_T0,
            CL_Final_Fx_Tpeak,
            CL_Final_Fy_Tpeak,
            CL_Final_Fz_Tpeak,
            CL_Final_Tx_Tpeak,
            CL_Final_Ty_Tpeak,
            CL_Final_Tz_Tpeak,
            CL_Final_Fx_Tend,
            CL_Final_Fy_Tend,
            CL_Final_Fz_Tend,
            CL_Final_Tx_Tend,
            CL_Final_Ty_Tend,
            CL_Final_Tz_Tend,
            PredictedGap_P02_FCL,
            PredictedGap_P07_FCL,
            PredictedGap_P13_FCL,
            PredictedGap_P18_FCL,
            PredictedGap_P20_FCL,
            PredictedGap_P25_FCL,
            PredictedGap_P31_FCL,
            PredictedGap_P36_FCL,
            PredictedGap_P02_40N,
            PredictedGap_P07_40N,
            PredictedGap_P13_40N,
            PredictedGap_P18_40N,
            PredictedGap_P20_40N,
            PredictedGap_P25_40N,
            PredictedGap_P31_40N,
            PredictedGap_P36_40N,
            Cycle_Time_From_DC,
            Used_ACL_T0_Offset,
            Used_ACL_Overshoot,
            Used_ACL_T0_Offset_Overshoot,
            CountTotal,
            CGS_EXTRA_SCREW_MODEL_DECISION,
            Toss_Count,
            CGInspectTossCount,
            PickupTossCount,
            RotateOpenTossCount,
            ICECameraTossCount,
            HSGPose1TossCount,
            HSGPose2TossCount,
            CGPose1TossCount,
            Cycle_Time,
            CGPose2TossCount,
            Peak_Voltage,
            Peak_Current,
            Active_energy_current_unit,
            Active_Energy_cummulative,
            blob_size,
            Operator_ID,
            Mode,
            TestSeriesID,
            Priority,
            DELTA_X,
            DELTA_Y,
            DELTA_Z,
            FE_ng_location,
            FCAM_Racetrack_Angle_Delta,
            Pearl_Angle,
            FCAM_Racetrack_Y_Delta,
            Pearl_HSG_Distance,
            Sphinx_Racetrack_Y_Delta,
            FE_value_1,
            FE_value_2,
            FE_value_3,
            FE_value_4,
            FE_value_5,
            Vision_Final_X,
            Vision_Final_Y,
            Vision_Final_Z,
            Vision_Pre_Install_X,
            Vision_Pre_Install_Y,
            Vision_Pre_Install_Z,
            First_Close_Loop_Count,
            Max_Fx_Above_2_1,
            Max_Fy_Above_2_1,
            Max_Fz_Above_2_1,
            Max_Tx_Above_2_1,
            Max_Ty_Above_2_1,
            Max_Tz_Above_2_1,
            Cam_1_2_HSG_Angle,
            Cam_3_4_HSG_Angle,
            North_ICE_Brightness,
            Successful_Validation,
            South_ICE_Brightness,
            ICE_POS_X,
            TBangle,
            ICE_POS_Y,
            LRangle,
            ICE_POS_Z,
            End
        }
        public enum AE_Parameters_CPK
        {
            MLB_SN,
            Display_SN,
            Start_time,
            End_Time,
            CycleTime,
            Vendor_SW_Version,
            WipSN,
            CGS_Pallet_SN,
            MachineSN,
            Machine_Pass_fail,
            Final_X,
            Final_Y,
            Final_Z_north,
            Final_Z_south,
            Final_RX_W,
            Final_RY_V,
            Final_RZ_U,
            DELTA_X,
            DELTA_Y,
            DELTA_Z,
            Vision_Final_X,
            Vision_Final_Y,
            Vision_Final_Z,
            Pre_Install_C2C_X_Offset,
            Pre_Install_E2E_Y_Offset,
            Pre_Install_RZ_U,
            Pre_Install_RY_V,
            Vision_Pre_Install_X,
            Vision_Pre_Install_Y,
            Vision_Pre_Install_Z,
            Close_Loop_Count,
            Peak_Snap_Force,
            Repress,
            Min_Roll_Force_X,
            Average_Roll_Force_X,
            Max_Roll_Force_X,
            Roll_Distance_X,
            Roll_Time_X,
            Min_Roll_Force_Y,
            Average_Roll_Force_Y,
            Max_Roll_Force_Y,
            Roll_Distance_Y,
            Roll_Time_Y,
            SI_Error_Code,
            Snap_Pass_Fail,
            Vision_Pass_Fail,
            Unit_Color,
            North_ICE_Sharpness,
            South_ICE_Sharpness,
            Top_Brightness_Area,
            MLB_Brightness_Area,
            Bottom_Brightness_Area,
            Cam_1_2_HSG_Angle,
            Cam_4_5_HSG_Angle,
            Cam_3_HSG_Angle,
            Cam_6_HSG_Angle,
            HSG_Angle,
            T1_HSG_X1,
            T1_HSG_Y1,
            T2_HSG_X2,
            T2_HSG_Y2,
            T4_HSG_X3,
            T4_HSG_Y3,
            T5_HSG_X4,
            T5_HSG_Y4,
            CG_LL,
            CG_RL,
            CG_TW,
            CG_BW,
            HSG_LL,
            HSG_RL,
            HSG_TW,
            HSG_BW,
            CGS_MODEL_NO_RETEST,
            CGS_MODEL_DECISION,
            CGS_MODEL_ID,
            CGS_MODEL_VERSION,
            CGS_MODEL_ISSUE_FLAGS,
            CGS_MODEL_ROI_FLAGS,
            CGS_MODEL_RESPONSE_TIME,
            CGS_MODEL_RESPONSE_CODE,
            CGS_AOI_VERSION,
            CGS_AOI_RESPONSE_TIME,
            CGS_AOI_SCORE_REGION_1,
            CGS_AOI_CATEGORY_REGION_1,
            CGS_AOI_CATEGORY_REGION_1_Proud,
            CGS_AOI_ALT_SCORE_REGION_1,
            CGS_AOI_ALT_CATEGORY_REGION_1,
            VibrationX,
            VibrationY,
            VibrationAng,
            MinGrey0,
            MaxGrey0,
            MeanGrey0,
            StdDevGrey0,
            Sharpness0,
            IQX0,
            IQXY0,
            IQAng0,
            MinGrey1,
            MaxGrey1,
            MeanGrey1,
            StdDevGrey1,
            Sharpness1,
            IQX1,
            IQXY1,
            IQAng1,
            MinGrey2,
            MaxGrey2,
            MeanGrey2,
            StdDevGrey2,
            Sharpness2,
            IQX2,
            IQXY2,
            IQAng2,
            MinGrey3,
            MaxGrey3,
            MeanGrey3,
            StdDevGrey3,
            Sharpness3,
            IQX3,
            IQXY3,
            IQAng3,
            MinGrey4,
            MaxGrey4,
            MeanGrey4,
            StdDevGrey4,
            Sharpness4,
            IQX4,
            IQXY4,
            IQAng4,
            MinGrey5,
            MaxGrey5,
            MeanGrey5,
            StdDevGrey5,
            Sharpness5,
            IQX5,
            IQXY5,
            IQAng5,
            CountTotal,
            Toss_Count,
            CGInspectTossCount,
            PickupTossCount,
            RotateOpenTossCount,
            BarcodeScanTossCount,
            ICECameraTossCount,
            HSGPose1TossCount,
            HSGPose2TossCount,
            CGPose1TossCount,
            CGPose2TossCount,
            Peak_Voltage,
            Peak_Current,
            Active_energy_current_unit,
            Active_Energy_cumulative,
            OP,
            Mode,
            Test_Series_ID,
            Priority,
            FZ_MAX_FORCE,
            Trig_smartpress,
        }

        public static string[] Live_PDCA_Values_Loading = new string[(int)AE_Parameters.End];
        public static string[] Live_PDCA_Values_Working = new string[(int)AE_Parameters.End];
        public static string[] Live_PDCA_Values_Rolling = new string[(int)AE_Parameters.End];


        public static string[][] PDCA_Data_Prodution = new string[(int)AE_Parameters.End][];
        public static string[][] PDCA_Data_CPK = new string[(int)AE_Parameters.End][];
        public static string[][] PDCA_DATA_GRR = new string[(int)AE_Parameters.End][];
        public static int S_No = 0;
        public static int Paremeter_Name = 1;
        public static int Min_Limit = 2;
        public static int Max_Limit = 3;
        public static int Unit = 4;



        public static bool Update_Parameters_to_Variables()
        {
            try
            {
                PDCA_Data_Prodution = XML.PDCA_DATA_TO_VARAIBLES(GlobalVariable.AE_Limits_Path_Production);
                PDCA_Data_CPK = XML.PDCA_DATA_TO_VARAIBLES(GlobalVariable.AE_Limits_Path_CPK);
                PDCA_DATA_GRR = XML.PDCA_DATA_TO_VARAIBLES(GlobalVariable.AE_Limits_Path_GRR);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool Update_Blob_Images()
        {
            try
            {
                string file_path_blob = @"\\169.254.1.10\Public\blobs";
                string filename = string.Empty;
                int lastindex = 0;
                if (File.Exists(GlobalVariable.CCD_Image_Save_path[0]))
                {
                    lastindex = GlobalVariable.CCD_Image_Save_path[0].LastIndexOf("\\");
                    filename = GlobalVariable.CCD_Image_Save_path[0].Substring(lastindex);
                    File.Copy(GlobalVariable.CCD_Image_Save_path[0], file_path_blob + filename);
                }
                if (File.Exists(GlobalVariable.CCD_Image_Save_path[1]))
                {
                    lastindex = GlobalVariable.CCD_Image_Save_path[1].LastIndexOf("\\");
                    filename = GlobalVariable.CCD_Image_Save_path[1].Substring(lastindex);
                    File.Copy(GlobalVariable.CCD_Image_Save_path[1], file_path_blob + filename);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public static bool Machine_Datalog()
        {
            try
            {
                Process[] processes = Process.GetProcessesByName("excel");
                foreach (Process process in processes)
                {
                    if (process.MainWindowTitle.Contains(DateTime.Now.ToString("dd_MM_yyyy_HH") + ".csv"))
                    {
                        process.Kill();
                    }
                }
                string directorypath = "";
                if (GlobalVariable.SFC_PDCA_Bypass)
                {
                    directorypath = @"D:\TEAL_Log_Data\Production_Data\Offline\";
                }
                else
                {
                    directorypath = @"D:\TEAL_Log_Data\Production_Data\Online\";
                }

                string a = "";
                string b = "";
                if (!Directory.Exists(directorypath))
                {
                    Directory.CreateDirectory(directorypath);
                }


                if (!File.Exists(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + ".csv"))
                {
                    using (StreamWriter writer = File.CreateText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + ".csv"))
                    {
                        for (int i = 0; i < PDCA_Data_Prodution[Paremeter_Name].Length; i++)
                        {
                            if (i < 145)
                            {
                                a = a + PDCA_Data_Prodution[i] + ",";
                            }
                        }
                        writer.WriteLine("Date_Time,HSG_Barcode,WIP_SN,Battery_Barcode," + a);
                    }
                    using (StreamWriter writer = File.AppendText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + ".csv"))
                    {
                        for (int i = 0; i < PDCA_Data_Prodution[Paremeter_Name].Length; i++)
                        {
                            if (i < 145)
                            {
                                b = b + Live_PDCA_Values_Rolling[i] + ",";
                            }
                        }
                        writer.WriteLine(DateTime.Now.ToString("dd-MM-yyyy_hh:mm:ss") + "," + GlobalVariable.HSG_SN_Rolling + "," + GlobalVariable.WIP_SN_Rolling + "," + GlobalVariable.Battery_SN_Rolling + "," + b);
                    }
                    return true;

                }
                else
                {
                    using (StreamWriter writer = File.AppendText(directorypath + DateTime.Now.ToString("dd_MM_yyyy_HH") + ".csv"))
                    {
                        for (int i = 0; i < PDCA_Data_Prodution[Paremeter_Name].Length; i++)
                        {
                            if (i < 145)
                            {
                                b = b + Live_PDCA_Values_Rolling[i] + ",";
                            }
                        }
                        writer.WriteLine(DateTime.Now.ToString("dd-MM-yyyy_hh:mm:ss") + "," + GlobalVariable.HSG_SN_Rolling + "," + GlobalVariable.WIP_SN_Rolling + "," + GlobalVariable.Battery_SN_Rolling + "," + b);

                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

        }


    }
}

