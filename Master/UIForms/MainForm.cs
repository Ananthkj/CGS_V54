using Advantech;
using CGS;
using DIO;
using ExceptionLib;
using IO_Stepper;
using Master;
using Master;
using Master.AutoSequences;
using Master.CommonClass;
using Master.IO_Read;
using Master.UI;
using Program;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using UIForms;
using static DIO.DIDO;
using static Master.GlobalVariable;

namespace UI.UI_Forms
{


    public partial class MainForm : Form
    {

        public event EventHandler LoginSuccess;
        private Button currentActiveButton = null;
        private Button currentActiveButton_Seq = null;

        public MainForm()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            float xRatio = (float)Screen.PrimaryScreen.Bounds.Width / GlobalVariable.OrginalFormWidth;
            float yRatio = (float)Screen.PrimaryScreen.Bounds.Height / GlobalVariable.OrginalFormHeight;
            GlobalVariable.ResizeAllControls(this, xRatio, yRatio);
            label1.Text = GlobalVariable.g_MachineName;


            try
            {
                CommonAlarmHandler.OnErrorRaised += GlobalVariable.HandleGlobalError;

                //GlobalVariable.AlarmTrigger((ECode)ECode.Load_Conv_Stopper_Cyl_Up_TimeOut_Error, true, 1);
            }
            catch (Exception)
            {
            }
            try
            {
                btn_home_Click(btn_home, EventArgs.Empty);
            }
            catch (Exception)
            {
            }
            try
            {
                Master.AutoSequences.GlobalAutoSequenceExecutor.OnbuttonStatusChanged += () => HandleButtonControl();
            }
            catch (Exception)
            {

                //throw;
            }
        }
        #region Enabling buttons
        public void Disablebuttons()
        {
            btn_home.Enabled = false;
            btn_alarm.Enabled = false;
            btn_manual.Enabled = false;
            btn_statistics.Enabled = false;
            btn_settings.Enabled = false;
            btn_database.Enabled = false;
        }

        #endregion

        #region enablebuttons
        public void enablebuttons()
        {
            btn_home.Enabled = true;
            btn_alarm.Enabled = true;
            btn_manual.Enabled = true;
            btn_statistics.Enabled = true;
            btn_settings.Enabled = true;
            btn_database.Enabled = true;


        }
        #endregion
        public void OpenChildForm(Form childForm)
        {

            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }

            childForm.MdiParent = this;
            childForm.Location = new Point(1, 100);
            childForm.Show();
        }

        private void HighlightButton(Button clickedButton)
        {
            // Reset previous
            if (currentActiveButton != null)
            {
                currentActiveButton.FlatAppearance.BorderColor = SystemColors.Control;

            }

            clickedButton.FlatStyle = FlatStyle.Flat;
            clickedButton.FlatAppearance.BorderColor = Color.Red;
            clickedButton.FlatAppearance.BorderSize = 2;
            currentActiveButton = clickedButton;
        }
        private void HighlightButton_Action(Button clickedButton)
        {
            // Reset previous
            if (currentActiveButton_Seq != null)
            {
                currentActiveButton_Seq.FlatAppearance.BorderColor = SystemColors.Control;

            }

            clickedButton.FlatStyle = FlatStyle.Flat;
            clickedButton.FlatAppearance.BorderColor = Color.Blue;
            clickedButton.FlatAppearance.BorderSize = 2;
            currentActiveButton_Seq = clickedButton;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            // close application 
            try
            {
                if (bhomeseq_running || GlobalVariable.Machine_State == MachineStatus.Running || bautoseq_running)
                {
                    MessageBox.Show("Stop running sequence before exiting!!!");
                    return;
                }
                exit_started = true;
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close the Application?", "Confirmation Box", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    GlobalVariable.Machine_State = MachineStatus.CloseApplication;
                    GlobalVariable.ComObj.ServoOFF_All_Axis();
                    //**devchange: uncomment and replace with actual Machine IOs
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Twr_Lmp_Red);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Twr_Lmp_Grn);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Twr_Lmp_YE);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Twr_Lmp_Buzz);
                    //GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.MC_Lmp_On_Sigl);
                    Robot_Vacuum_Sequence.Stop_Robot_Vacuum();
                    Push_Button_Sequence.Stop_Push_Button_Seq();
                    Safety.Stop_Safety();
                    IO_Monitor.Stop_DIO();
                    Alarm.Stop_Alarm();
                    TowerLamp.Stop_TowerLamp();
                    Application.Exit();
                }
                else
                {
                    exit_started = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Application Didn't Close Properly : " + ex);
            }
        }

        private void btn_minimise_Click(object sender, EventArgs e)
        {
            // minimise application 
            try
            {
                this.WindowState = FormWindowState.Minimized;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to minimise application : " + ex);
            }
        }

        private void btn_home_Click(object sender, EventArgs e)
        {
            HighlightButton(sender as Button);
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
            //btn_home.BackgroundImage = MasterProject.Properties.Resources.HomeIcon_selection;
            //btn_home.BackColor = Color.AliceBlue;
            panelContents.Visible = false;
            Form form_home = new HomeScreen();
            form_home.MdiParent = this;
            form_home.StartPosition = FormStartPosition.Manual;
            form_home.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
            form_home.Show();

            ////panelContents.Controls.Clear();
            //Form form_home = new HomeScreen();
            //form_home.TopLevel = false;
            //form_home.FormBorderStyle = FormBorderStyle.None;
            ////panelContents.Controls.Add(form_home);
            //form_home.Show();
        }

        private void btn_alarm_Click(object sender, EventArgs e)
        {
            HighlightButton(sender as Button);
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
            panelContents.Visible = false;
            Form form_alarm = new AlarmScreen();
            form_alarm.MdiParent = this;
            form_alarm.StartPosition = FormStartPosition.Manual;
            form_alarm.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
            form_alarm.Show();
        }

        private void btn_manual_Click(object sender, EventArgs e)
        {
            if (GlobalVariable.bhomeseq_running)
            {
                MessageBox.Show("Stop Homing Sequence!!!");
                return;
            }
            else if (GlobalVariable.Machine_State == MachineStatus.Running || GlobalVariable.bautoseq_running)
            {
                MessageBox.Show("Stop Auto Sequence!!!");
                return;
            }
            HighlightButton(sender as Button);
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
            panelContents.Visible = false;
            Form form_manual = new ManualScreen();
            form_manual.MdiParent = this;
            form_manual.StartPosition = FormStartPosition.Manual;
            form_manual.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
            form_manual.Show();
        }

        private void btn_settings_Click(object sender, EventArgs e)
        {
            if (GlobalVariable.bhomeseq_running)
            {
                MessageBox.Show("Stop Homing Sequence!!!");
                return;
            }
            else if (GlobalVariable.Machine_State == MachineStatus.Running || GlobalVariable.bautoseq_running)
            {
                MessageBox.Show("Stop Auto Sequence!!!");
                return;
            }
            HighlightButton(sender as Button);
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
            panelContents.Visible = false;
            Form form_settings = new Settings();
            form_settings.MdiParent = this;
            form_settings.StartPosition = FormStartPosition.Manual;
            form_settings.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
            form_settings.Show();
        }

        private void btn_database_Click(object sender, EventArgs e)
        {
            if (GlobalVariable.bhomeseq_running)
            {
                MessageBox.Show("Stop Homing Sequence!!!");
                return;
            }
            else if (GlobalVariable.Machine_State == MachineStatus.Running || GlobalVariable.bautoseq_running)
            {
                MessageBox.Show("Stop Auto Sequence!!!");
                return;
            }
            HighlightButton(sender as Button);
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
            panelContents.Visible = false;
            Form recipe = new RecipieForm();
            recipe.MdiParent = this;
            recipe.StartPosition = FormStartPosition.Manual;
            recipe.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
            recipe.Show();
        }
        /// <summary>
        /// Button Image Sellection
        /// </summary>
        /// <param name="btnname">Button Name need to given</param>
        /// <param name="Mode">0-Normal , 1- Selection</param>

        private void SetIcon(string btnname, int Mode)
        {
            if (Mode == 0)
            {
                if (btnname == "")
                {

                }
            }
            else
            {

            }
        }
        public Advantech_PCIE ServoAxis;
        public static bool Start_Pressed = false;
        public static bool Stop_Pressed = false;
        public static bool Restart_Pressed = false;
        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime dateTime = DateTime.Now;
            TimerLabel.Text = dateTime.ToString();
            //if (ExceptionLib.Logger.RunningLog_lst.Count > 13)
            //{
            //    ExceptionLib.Logger.RunningLog_lst.Clear();
            //    ExceptionLib.Logger.RunningLog_lst.Add("TEST : " + TimerLabel.Text);
            //}
            //else
            //{
            //    ExceptionLib.Logger.RunningLog_lst.Add("TEST : " + TimerLabel.Text);
            //}

            if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running && !GlobalVariable.Roller_Calibration_Started)
            {
                btn_start_auto_seq.Enabled = false;
                btn_pause_auto_seq.Enabled = true;
                btn_stop_auto_seq.Enabled = true;
                if (ActiveMdiChild.Text == "Settings" || ActiveMdiChild.Text == "RecipieForm" || ActiveMdiChild.Text == "ManualScreen1")
                {
                    HighlightButton(btn_home);
                    if (ActiveMdiChild != null)
                    {
                        ActiveMdiChild.Close();
                    }
                    //btn_home.BackgroundImage = MasterProject.Properties.Resources.HomeIcon_selection;
                    //btn_home.BackColor = Color.AliceBlue;
                    panelContents.Visible = false;
                    Form form_home = new HomeScreen();
                    form_home.MdiParent = this;
                    form_home.StartPosition = FormStartPosition.Manual;
                    form_home.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
                    form_home.Show();

                }
                HighlightButton_Action(btn_start_auto_seq);
            }
            else if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Ideal)
            {
                btn_start_auto_seq.Enabled = true;
                btn_pause_auto_seq.Enabled = false;
                btn_stop_auto_seq.Enabled = true;
                HighlightButton_Action(btn_pause_auto_seq);
            }
            else if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Stop)
            {
                btn_start_auto_seq.Enabled = true;
                btn_pause_auto_seq.Enabled = false;
                btn_stop_auto_seq.Enabled = false;
                HighlightButton_Action(btn_stop_auto_seq);
            }
            if (!GlobalVariable.DI[(int)EInput.Door_switch_sfty_Fb])
            {
                GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.MC_Lmp_On_Sigl);
            }
            else
            {
                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.MC_Lmp_On_Sigl);
            }
            Position_Data.Text = position();
        }

        public string position()
        {
            string position = string.Empty;
            if (GlobalVariable.g_CardInitSucc)
            {
                for (int i = 0; i < ((int)ObjectList.MotorObj.Count/* - StepperObjects.StepperMotorObj.Count*/); i++)
                {
                    ServoAxis = ObjectList.MotorObj[i];
                    position = position+ Enum.GetValues(typeof(EAxis)).GetValue(i).ToString() + ": "+ServoAxis.GetCurrentPosition().ToString("F2")+ "         ";
                }
            }
            else
            {
                for (int i = 0; i < ((int)ObjectList.MotorObj.Count/* - StepperObjects.StepperMotorObj.Count*/); i++)
                {
                    ServoAxis = ObjectList.MotorObj[i];
                    position = position + Enum.GetValues(typeof(EAxis)).GetValue(i).ToString() + ": " + "0.00         ";

                }
            }
            return position;
        }

        public async void btn_pause_auto_seq_Click(object sender, EventArgs e)
        {
            try
            {
                HighlightButton_Action(sender as Button);
                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Str_Pb_Ind);
                GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Rst_Pb_Ind);
                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                #region Running Log
                await Logger.WriteLogasTask(Logger.LogType.Running, "MainForm", "Pause Click", "Auto Sequence Paused", "");
                #endregion
                if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running)
                {
                    GlobalVariable.b_gPause = true;
                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Pause_CMD);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Continue_CMD);
                    ObjectList.Rolling_gantry_X.PauseAxis();
                    ObjectList.Rolling_gantry_Y.PauseAxis();
                    ObjectList.Rolling_gantry_Z.PauseAxis();
                    if (GlobalVariable.g_bMachineMode == OperationMode.Dynamic)
                    {
                        if (CGS.Calibration.CCD_Dynamic.SW_Timeout.IsRunning)
                        {
                            CGS.Calibration.CCD_Dynamic.SW_Timeout.Stop();
                        }
                    }
                    if (GlobalVariable.g_bMachineMode == OperationMode.Static)
                    {
                        if (CGS.Calibration.CCD_Static.SW_Timeout.IsRunning)
                        {
                            CGS.Calibration.CCD_Static.SW_Timeout.Stop();
                        }
                    }
                    if (GlobalVariable.g_bMachineMode == OperationMode.Production
                        || GlobalVariable.g_bMachineMode == OperationMode.CPK
                        || GlobalVariable.g_bMachineMode == OperationMode.DryRun
                        || GlobalVariable.g_bMachineMode == OperationMode.Dummy)
                    {
                        if (CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.IsRunning)
                        {
                            CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.Stop();
                        }
                        if (CGS.Functions.Working_Conveyor.SW_Working_Timeout.IsRunning)
                        {
                            CGS.Functions.Working_Conveyor.SW_Working_Timeout.Stop();
                        }
                        if (CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.IsRunning)
                        {
                            CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.Stop();
                        }
                        if (CGS.Robot.Robo_CG_Installation.SW_CGTimeout.IsRunning)
                        {
                            CGS.Robot.Robo_CG_Installation.SW_CGTimeout.Stop();
                        }
                    }
                }
                if (!GlobalVariable.g_bAlarm)
                    GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Ideal;
                //Master.AutoSequences.GlobalAutoSequenceExecutor.Pause();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private async void btn_start_auto_seq_Click(object sender, EventArgs e)
        {
            try
            {
                HighlightButton_Action(sender as Button);
                if (!GlobalVariable.bhomeseq_running)
                {
                    if (GlobalVariable.b_gHoming && !Robot_Reset_Sequence.Robot_Sequence_Running && !GlobalVariable.bautoseq_running && GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error && !GlobalVariable.Roller_Calibration_Started)
                    {
                        if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production)
                        {
                            message = "Do you want to start Production sequence?";
                        }
                        else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Dummy)
                        {
                            message = "Do you want to start FAT+ sequence?";
                        }
                        else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
                        {
                            message = "Do you want to start Dryrun sequence?";
                        }
                        else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Static)
                        {
                            message = "Do you want to start Static sequence?";
                        }
                        else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Dynamic)
                        {
                            message = "Do you want to start Dynamic sequence?";
                        }
                        else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.CPK)
                        {
                            message = "Do you want to start CPK sequence?";
                        }
                        else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.GRR)
                        {
                            message = "Do you want to start GRR sequence?";
                        }
                        DialogResult result = MessageBox.Show(message, "", MessageBoxButtons.YesNo);
                        if (result == DialogResult.Yes)
                        {
                            if (GlobalVariable.Homing_Check())
                            {
                                if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production 
                                    || GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun 
                                    || GlobalVariable.g_bMachineMode == OperationMode.CPK 
                                    || GlobalVariable.g_bMachineMode == OperationMode.Dummy)
                                {
                                    if (!GlobalVariable.Robot_Bypass)
                                    {
                                        if (!Master.Robot.Robot_Mode_Selection(Master.Robot.RobotMode.Automode))
                                        {
                                            MessageBox.Show("Robot Mode Selection Failure");
                                            return;
                                        }
                                    }
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "MainForm", "Start Click", "Auto Sequence Started", "");
                                    #endregion
                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Str_Pb_Ind);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rst_Pb_Ind);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                                    CGS.Functions.Loading_Conveyor.Start_LoadingConvSeq();
                                    CGS.Functions.Working_Conveyor.Start_WorkingConvSeq();
                                    CGS.Robot.Robo_CG_Installation.Start_Robot_CG_Install_Seq();
                                    CGS.Functions.Rolling_Conveyor.Start_RollingConvSeq();
                                    GlobalVariable.bautoseq_running = true;
                                    GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Running;
                                }
                                else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.GRR)
                                {
                                    if (!GlobalVariable.Robot_Bypass)
                                    {
                                        if (!Master.Robot.Robot_Mode_Selection(Master.Robot.RobotMode.GRR))
                                        {
                                            MessageBox.Show("Robot Mode Selection Failure");
                                            return;
                                        }
                                    }
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "MainForm", "Start Click", "Auto Sequence Started", "");
                                    #endregion
                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Str_Pb_Ind);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rst_Pb_Ind);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                                    CGS.Functions.Loading_Conveyor.Start_LoadingConvSeq();
                                    CGS.Functions.Working_Conveyor.Start_WorkingConvSeq();
                                    CGS.Robot.GRR_Robo_CG_Installation.Start_Robot_CG_Install_GRR_Seq();
                                    CGS.Functions.Rolling_Conveyor.Start_RollingConvSeq();
                                    GlobalVariable.bautoseq_running = true;
                                    GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Running;
                                }
                                else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Static)
                                {
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Push_Button_Sequence", "Push_Button_Monitor", "Auto Sequence Started", "");
                                    #endregion
                                    if (!GlobalVariable.Robot_Bypass)
                                    {
                                        if (!ObjectList.Robot.IsConnected)
                                        {
                                            MessageBox.Show("Robot Connection Failure");
                                            return;
                                        }
                                    }
                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Str_Pb_Ind);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rst_Pb_Ind);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                                    CGS.Calibration.CCD_Static.Start_CCDStaticSeq();
                                    GlobalVariable.bautoseq_running = true;
                                    GlobalVariable.Machine_State = MachineStatus.Running;
                                }
                                else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Dynamic)
                                {
                                    #region Running Log
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Push_Button_Sequence", "Push_Button_Monitor", "Auto Sequence Started", "");
                                    #endregion
                                    if (!GlobalVariable.Robot_Bypass)
                                    {
                                        if (!ObjectList.Robot.IsConnected)
                                        {
                                            MessageBox.Show("Robot Connection Failure");
                                            return;
                                        }
                                    }
                                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Str_Pb_Ind);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rst_Pb_Ind);
                                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                                    CGS.Calibration.CCD_Dynamic.Start_CCDDynamicSeq();
                                    GlobalVariable.bautoseq_running = true;
                                    GlobalVariable.Machine_State = MachineStatus.Running;
                                }
                            }
                            else
                            {
                                GlobalVariable.b_gHoming = false;
                                MessageBox.Show("Homing not Done");
                            }
                        }
                    }
                    else
                    {
                        if (GlobalVariable.bautoseq_running && GlobalVariable.b_gHoming && GlobalVariable.Machine_State != GlobalVariable.MachineStatus.Error)
                        {
                            DialogResult result = MessageBox.Show("Do You Want to Resume the Machine?", "", MessageBoxButtons.YesNo);
                            if (result == DialogResult.Yes)
                            {
                                #region Running Log
                                await Logger.WriteLogasTask(Logger.LogType.Running, "Push_Button_Sequence", "Push_Button_Monitor", "Auto Sequence Resumed", "");
                                #endregion
                                GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Str_Pb_Ind);
                                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rst_Pb_Ind);
                                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Stp_Pb_Ind);
                                GlobalVariable.b_gPause = false;
                                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Pause_CMD);
                                GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Continue_CMD);
                                Thread.Sleep(100);
                                GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Robot_Continue_CMD);
                                ObjectList.Rolling_gantry_X.ResumeAxis();
                                ObjectList.Rolling_gantry_Y.ResumeAxis();
                                ObjectList.Rolling_gantry_Z.ResumeAxis();
                                if (GlobalVariable.g_bMachineMode == OperationMode.Dynamic)
                                {
                                    CGS.Calibration.CCD_Dynamic.SW_Timeout.Start();
                                }
                                else if (GlobalVariable.g_bMachineMode == OperationMode.Static)
                                {
                                    CGS.Calibration.CCD_Static.SW_Timeout.Start();
                                }
                                else if (GlobalVariable.g_bMachineMode == OperationMode.Production 
                                    || GlobalVariable.g_bMachineMode == OperationMode.DryRun 
                                    || GlobalVariable.g_bMachineMode == OperationMode.CPK 
                                    || GlobalVariable.g_bMachineMode == OperationMode.Dummy)
                                {
                                    CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.Start();
                                    CGS.Functions.Working_Conveyor.SW_Working_Timeout.Start();
                                    CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.Start();
                                    CGS.Robot.Robo_CG_Installation.SW_CGTimeout.Start();
                                }
                                else if (GlobalVariable.g_bMachineMode == OperationMode.GRR)
                                {
                                    CGS.Functions.Loading_Conveyor.SW_Loading_Timeout.Start();
                                    CGS.Functions.Working_Conveyor.SW_Working_Timeout.Start();
                                    CGS.Functions.Rolling_Conveyor.SW_Exit_Timeout.Start();
                                    CGS.Robot.GRR_Robo_CG_Installation.SW_CGTimeout.Start();
                                }
                                GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Running;
                            }
                        }
                        else if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Error)
                        {
                            MessageBox.Show("Machine is in Error");
                        }
                        else if (!GlobalVariable.b_gHoming)
                        {
                            MessageBox.Show("Homing not Done");
                        }
                        else if (Robot_Reset_Sequence.Robot_Sequence_Running)
                        {
                            MessageBox.Show("Robot reset program is running!!!!");
                        }
                        else if (GlobalVariable.Roller_Calibration_Started)
                        {
                            GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Running;
                            MessageBox.Show("Roller calibration Resumed!!");
                        }
                    }
                    //CGS.Functions.Loading_Conveyor.Start_LoadingConvSeq();
                    //CGS.Functions.Working_Conveyor.Start_WorkingConvSeq();
                    //CGS.Functions.Rolling_Conveyor.Start_RollingConvSeq();
                    //btn_start_auto_seq.Enabled = false;
                    //btn_pause_auto_seq.Enabled = true;
                    //HandleButtonControl();
                    //StartAutoSequence();
                }
                else
                {
                    MessageBox.Show("Homing Sequence is Running!!!");
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        public static async Task StartAutoSequence()
        {
            try
            {
                if (!GlobalVariable.b_gHomingDone)
                {
                    //System.Windows.Forms.MessageBox.Show(" Make sure homing is done properly ", " Unable to start Auto sequence ! ", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }
                if (GlobalVariable.b_gPause)
                {
                    GlobalVariable.b_gResume = true;
                    GlobalVariable.b_gPause = false;
                    Master.AutoSequences.GlobalAutoSequenceExecutor.Resume();
                }
                GlobalVariable.bactive_machine = false;
                GlobalVariable.bautoseq_running = true;
                await Master.AutoSequences.AutoSequence.RunSequence();


                if (!GlobalVariable.b_gHomingDone)
                {
                    Application.OpenForms[0].Invoke((MethodInvoker)delegate
                    {
                        System.Windows.Forms.MessageBox.Show(" Make sure homing is done properly ", " Unable to start Auto sequence ! ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    });
                    return;
                }
                DialogResult result = DialogResult.No;

                Application.OpenForms[0].Invoke((MethodInvoker)delegate
                {
                    // System.Windows.Forms.MessageBox.Show(" Make sure homing is done properly ", " Unable to start Auto sequence ! ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    result = MessageBox.Show("Do you want to start the auto sequence process.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                });
                // MessageBox.Show("Do you want to start the auto sequence process.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.No)
                {
                    return;
                }
                if (GlobalVariable.current_MCStatus == GlobalVariable.MachineStatus.Pause)
                {
                    //GlobalVariable.current_MCStatus = GlobalVariable.MachineStatus.Running;
                    //GlobalVariable.b_gPause = false;
                    Master.AutoSequences.GlobalAutoSequenceExecutor.Resume();
                    return;
                }
                GlobalVariable.bmachine_ReadytoStart = false;
                GlobalVariable.bautoseq_running = true;
                //await BGS1.Functions.ConveyorSequence.TimerMethod1();

                //if (GlobalAutoSequenceExecutor._cts == null)
                //{
                //    GlobalAutoSequenceExecutor._cts = new CancellationTokenSource();
                //}

                /// Master.AutoSequences.GlobalAutoSequenceExecutor.Start();
                //HandleButtonControl();


                //  await Task.Run(() => CGS.AutoSequences.AutoSequence.StartAutoSequnce(GlobalAutoSequenceExecutor._cts.Token));
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "MainForm", "StartAutoSequence", "Exception Error", ex.ToString());
                //throw;
            }
        }
        public static string message = "";
        private async void btn_stop_auto_seq_Click(object sender, EventArgs e)
        {
            try
            {
                if (GlobalVariable.bhomeseq_running)
                {
                    message = "Do you want to stop Homing sequence?";
                }
                else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production)
                {
                    message = "Do you want to stop Production sequence?";
                }
                else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Dummy)
                {
                    message = "Do you want to stop FAT+ sequence?";
                }
                else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
                {
                    message = "Do you want to stop Dryrun sequence?";
                }
                else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Static)
                {
                    message = "Do you want to stop Static sequence?";
                }
                else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Dynamic)
                {
                    message = "Do you want to stop Dynamic sequence?";
                }
                else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.CPK)
                {
                    message = "Do you want to stop CPK sequence?";
                }
                else if (GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.GRR)
                {
                    message = "Do you want to stop GRR sequence?";
                }
                else
                {
                    message = "Do you want to stop Calibration sequence?";
                }
                if (!GlobalVariable.bhomeseq_running && !GlobalVariable.bautoseq_running)
                {
                    return;
                }
                DialogResult result = MessageBox.Show(message, "", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    HighlightButton_Action(sender as Button);
                    #region Running Log
                    await Logger.WriteLogasTask(Logger.LogType.Running, "MainForm", "Stop Click", "Auto Sequence Stopped", "");
                    #endregion
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Str_Pb_Ind);
                    GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Rst_Pb_Ind);
                    GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Stp_Pb_Ind);
                    CGS.Calibration.Roller_Calibration.Stop_RollingCalibSeq();
                    CGS.Homing.Homing_Sequence.Stop_HomingConvSeq();
                    CGS.Calibration.RoboVisionCalib_Seq.Stop_RoboVisionCalibSeq();
                    if (GlobalVariable.Machine_State == GlobalVariable.MachineStatus.Running || GlobalVariable.bautoseq_running)
                    {
                        CGS.Functions.Loading_Conveyor.Stop_LoadingConvSeq();
                        CGS.Functions.Working_Conveyor.Stop_WorkingConvSeq();
                        CGS.Robot.Robo_CG_Installation.Stop_Robot_CG_Install_Seq();
                        CGS.Robot.GRR_Robo_CG_Installation.Stop_Robot_CG_Install_GRR_Seq();
                        CGS.Functions.Rolling_Conveyor.Stop_RollingConvSeq();
                        CGS.Calibration.CCD_Dynamic.Stop_CCDDynamicSeq();
                        CGS.Calibration.CCD_Static.Stop_CCDStaticSeq();
                        Robot_Reset_Sequence.Start_Robot_Reset();
                    }
                    GlobalVariable.bautoseq_running = false;
                    GlobalVariable.bhomeseq_running = false;
                    GlobalVariable.b_gHoming = false;
                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                    StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                    //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.LoadingConveyor].Stop();
                    //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.WorkingConveyor].Stop();
                    //StepperObjects.StepperMotorObj[StepperObjects.StepperEnum.RollingConveyor].Stop();
                    GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Stop;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btn_statistics_Click(object sender, EventArgs e)
        {
            try
            {
                HighlightButton(sender as Button);
                if (ActiveMdiChild != null)
                {
                    ActiveMdiChild.Close();
                }
                panelContents.Visible = false;
                Form form_Report = new Report();
                form_Report.MdiParent = this;
                form_Report.StartPosition = FormStartPosition.Manual;
                form_Report.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
                form_Report.Show();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btn_open_file_Click(object sender, EventArgs e)
        {
            try
            {
                if (GlobalVariable.RunningLogPath != string.Empty)
                {
                    System.Diagnostics.Process.Start("explorer.exe", GlobalVariable.RunningLogPath);
                }
                else
                {
                    MessageBox.Show("Running Log File Path Is Empty", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private async void btn_reset_alarm_Click(object sender, EventArgs e)
        {
            #region Running Log
            await Logger.WriteLogasTask(Logger.LogType.Running, "MainForm", "ResetClick", "Reset Alarms Triggered", "");
            #endregion
            GlobalVariable.ResetAllAlarms();
            HighlightButton_Action(sender as Button);
        }



        private void btn_user_login_Click(object sender, EventArgs e)
        {

            //HighlightButton(sender as Button);
            //if (ActiveMdiChild != null)
            //{
            //    ActiveMdiChild.Close();
            //}
            //panelContents.Visible = false;
            //Form form_settings = new Force_Graph();
            //form_settings.MdiParent = this;
            //form_settings.StartPosition = FormStartPosition.Manual;
            //form_settings.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
            //form_settings.Show();
        }

        public void HandleButtonControl()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(EnableButtons));
                return;
            }
            else
            {
                EnableButtons();
            }

        }

        private void EnableButtons()
        {
            try
            {

                if (GlobalVariable.current_MCStatus == GlobalVariable.MachineStatus.Pause)
                {
                    //btn_start_auto_seq.Enabled = true;
                    //btn_pause_auto_seq.Enabled = false;
                    //btn_stop_auto_seq.Enabled = true;
                }
                else if (GlobalVariable.current_MCStatus == GlobalVariable.MachineStatus.Stop)
                {
                    //btn_start_auto_seq.Enabled = true;
                    //btn_pause_auto_seq.Enabled = false;
                    //btn_stop_auto_seq.Enabled = false;
                }
                else
                {
                    //btn_start_auto_seq.Enabled = false;
                    //btn_pause_auto_seq.Enabled = true;
                    //btn_stop_auto_seq.Enabled = true;
                }
                //this.Refresh();
                //Application.DoEvents();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "MainForm", "HandleButtonControl", "Exception Error", ex.ToString());
            }
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }
        private bool exit_started = false;
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {

            // close application 
            try
            {
                if (!exit_started)
                {
                    exit_started = true;
                    if (bhomeseq_running || GlobalVariable.Machine_State == MachineStatus.Running || bautoseq_running)
                    {
                        MessageBox.Show("Stop running sequence before exiting!!!");
                        return;
                    }
                    DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close the Application?", "Confirmation Box", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dialogResult == DialogResult.Yes)
                    {
                        GlobalVariable.Machine_State = MachineStatus.CloseApplication;
                        GlobalVariable.ComObj.ServoOFF_All_Axis();
                        //**devchange: uncomment and replace with actual Machine IOs
                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Twr_Lmp_Red);
                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Twr_Lmp_Grn);
                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Twr_Lmp_YE);
                        GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.Twr_Lmp_Buzz);
                        //GlobalVariable.DIDO.WriteOPS(false, (int)EOutput.MC_Lmp_On_Sigl);
                        Robot_Vacuum_Sequence.Stop_Robot_Vacuum();
                        Push_Button_Sequence.Stop_Push_Button_Seq();
                        Safety.Stop_Safety();
                        IO_Monitor.Stop_DIO();
                        Alarm.Stop_Alarm();
                        TowerLamp.Stop_TowerLamp();
                        Application.Exit();
                    }
                    else
                    {
                        exit_started = false;
                        e.Cancel = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Application Didn't Close Properly : " + ex);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }


}
