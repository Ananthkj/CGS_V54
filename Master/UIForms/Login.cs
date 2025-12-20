using Master;
using Master.CommonClass;
using Master.IO_Read;
using Program;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI.UI_Forms;
using static DIO.DIDO;

namespace UI_Forms
{
    public partial class Login : Form
    {
        private class PlaceholderItem
        {
            public override string ToString() => "-- SELECT MODE --";
        }
        private readonly PlaceholderItem placeholder = new PlaceholderItem();
        private String txtUsername;
        private object txtPassword;
        public bool isDeveloperMode = true;
        public Login()
        {
            InitializeComponent();
            this.CenterToScreen();
            cmbmodes.SelectedIndex = -1;
            cmbmodes.Focus();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void cmbmodes_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            if (cb == null) return;
            Color bgColor = cb.BackColor;
            using (Brush bgBrush = new SolidBrush(bgColor))
            {
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            }
            string text;
            if (e.Index >= 0)
                text = cb.Items[e.Index].ToString();
            else
                text = "-- SELECT MODE --";
            TextRenderer.DrawText(
                e.Graphics,
                text,
                cb.Font,
                e.Bounds,
                cb.ForeColor,
                bgColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            //ComboBox cb = sender as ComboBox;
            //e.DrawBackground();

            //string text = string.Empty;
            //Brush brush = SystemBrushes.WindowText; // Default system text color

            //if (e.Index >= 0)
            //{
            //    text = cb.Items[e.Index].ToString();
            //    brush = new SolidBrush(cb.ForeColor); // Keep default color
            //}
            //else if (cb.SelectedIndex == -1 && !cb.DroppedDown)
            //{
            //    text = "-- SELECT MODE --";
            //    brush = Brushes.White; // Placeholder in white
            //}

            //StringFormat sf = new StringFormat
            //{
            //    Alignment = StringAlignment.Center,
            //    LineAlignment = StringAlignment.Center
            //};

            //e.Graphics.DrawString(text, cb.Font, brush, e.Bounds, sf);
            //e.DrawFocusRectangle();
        }


        private void btnlogin_Click_1(object sender, EventArgs e)
        {

            
            string modeSelect = cmbmodes.Text;
            string user= txtusername.Text;
            string password = txtpass.Text;
            if (modeSelect == string.Empty)

            {
                MessageBox.Show("Please Select Mode", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbmodes.Focus();
                return;
            }
            else if (modeSelect == "ADMIN" || modeSelect == "PRODUCTION" || modeSelect == "ENGINEERING")
            {



             if (user == string.Empty)
                {
                    MessageBox.Show("Please Enter User Name", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtusername.Focus();
                    return;
                }
                else if (password == string.Empty)
                {
                    MessageBox.Show("Please Enter Password", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtpass.Focus();
                    return;
                }

                Dictionary<String, (string username, string password)> Logindata = new Dictionary<string, (string, string)>
            {
                {"PRODUCTION",("prouser"," propass")},
                {"ENGINEERING",("enguser","engpass")},
                {"ADMIN",("admin","admin") }

            };
                if (Logindata.ContainsKey(modeSelect))
                {
                    var (valid_Username, valid_Password) = Logindata[modeSelect];
                    if (user == valid_Username && password == valid_Password)
                    {
                        //MessageBox.Show("login successfull");
                        GlobalVariable.g_CardInitSucc = false;
                        var CH = GlobalVariable.ComObj.Init_BoardFunc();
                        if ((!CH.isSuccess) && (CH.MethodCode == 1))
                        {
                            MessageBox.Show("Driver Version Mismatch.....!");
                            //Declare your Global Variable true or false based on your Requirment
                        }
                        else if ((!CH.isSuccess) && (CH.MethodCode == 2))
                        {
                            MessageBox.Show("FAiled to Read Available Device .....!");
                        }
                        else if ((!CH.isSuccess) && (CH.MethodCode == 3))
                        {
                            MessageBox.Show("Error!Failed To Open Control Board.....!");
                        }
                        else
                        {
                            MessageBox.Show("Control Board Connected Successfully......!");
                            GlobalVariable.g_CardInitSucc = true;
                        }
                        GlobalVariable.SetSoftwareLimit(ObjectList.Rolling_gantry_X, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].NegLimit,
                                                        GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_X].PosLimit);
                        GlobalVariable.SetSoftwareLimit(ObjectList.Rolling_gantry_Y, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].NegLimit,
                                                        GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Y].PosLimit);
                        GlobalVariable.SetSoftwareLimit(ObjectList.Rolling_gantry_Z, GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].NegLimit,
                                                        GlobalVariable.g_lstAxisConfig[(int)EAxis.Rolling_gantry_Z].PosLimit);
                        GlobalVariable.AxisHomingStatus = new bool[(int)EAxis.TotalAxis];
                        for (int i = 0; i < GlobalVariable.AxisHomingStatus.Length; i++)
                        {
                            GlobalVariable.AxisHomingStatus[i] = false;
                        }

                        
                        GlobalVariable.g_DIChanNum = Advantech_PCIE.DIChanNum;
                        GlobalVariable.g_DOChanNum = Advantech_PCIE.DOChanNum;
                        GlobalVariable.LoadReceipe();
                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Main_Air_Valve_On_Sigl);
                        //**devchange: uncomment after connected to machine
                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Side1_Vacuum_Off);
                        GlobalVariable.DIDO.WriteOPS(true, (int)EOutput.Robot_Side2_Vacuum_Off);
                        Task.Run(() => SystemMonitor.System_Monitor_BG_thread());
                        Thread.Sleep(2000);
                        Robot_Reset_Sequence.Start_Robot_Reset();
                        //Robot.Reset_Robot_IO();
                        //Thread.Sleep(200);
                        ObjectList.ConnectAllObj();
                        //GlobalVariable.Machine_State = GlobalVariable.MachineStatus.Stop;
                        this.Visible = false; 
                        Task.Run(() => MachineHealthTracker.GetInstance().MonitorHealthStatus());
                        MainForm form = new MainForm();
                        form.ShowDialog();
                        //form.enablebuttons();
                        this.Close();
                        
                    }
                    else
                    {
                        MessageBox.Show("Invalid Login credentials", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        if (!cmbmodes.Items.Contains(placeholder))
                            cmbmodes.Items.Insert(0, placeholder);
                        cmbmodes.SelectedItem = placeholder;
                        txtusername.Clear();
                        txtpass.Clear();
                        cmbmodes.Focus();

                    }
                }

            }
            else
            {
                MessageBox.Show("select the mode", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btncancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbmodes_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Convert.ToInt32(e.KeyChar) == 13)
            {
                SendKeys.Send("{Tab}");
            }
            cmbmodes.Text = "-- SELECT MODE --";
        }

        private void txtusername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Convert.ToInt32(e.KeyChar) == 13)
            {
                SendKeys.Send("{Tab}");
            }
        }

        private void txtpass_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Convert.ToInt32(e.KeyChar) == 13)
            {
                SendKeys.Send("{Tab}");
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            cmbmodes.SelectedIndex = 2;
            txtusername.Text = "admin";
            txtpass.Text = "admin";
        }

        private void cmbmodes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtpass_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
