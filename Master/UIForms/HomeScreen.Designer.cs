using System.Drawing;
using System.Windows.Forms;
using System.Web.UI.DataVisualization.Charting;

namespace UI.UI_Forms
{
    partial class HomeScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txt_Result = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.conectionStatusGrid = new System.Windows.Forms.DataGridView();
            this.label32 = new System.Windows.Forms.Label();
            this.pnlMachineStatus = new System.Windows.Forms.Panel();
            this.label18 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtMachineMode = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtUph = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtCycletime = new System.Windows.Forms.TextBox();
            this.txtyYeldcnt = new System.Windows.Forms.TextBox();
            this.txtOverallcnt = new System.Windows.Forms.TextBox();
            this.txtFailcnt = new System.Windows.Forms.TextBox();
            this.txtPasscnt = new System.Windows.Forms.TextBox();
            this.Homing = new System.Windows.Forms.Button();
            this.pnlMachineHealth = new System.Windows.Forms.Panel();
            this.button3 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.lblShift = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button12 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.lblTotaltime = new System.Windows.Forms.Label();
            this.lblIdletime = new System.Windows.Forms.Label();
            this.lblDowntime = new System.Windows.Forms.Label();
            this.lblRunTime = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.tabLog = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lstRunningLog = new System.Windows.Forms.ListBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvAlarmlive = new System.Windows.Forms.DataGridView();
            this.ProductionTab = new System.Windows.Forms.TabPage();
            this.DGV_Production = new System.Windows.Forms.DataGridView();
            this.StepTab = new System.Windows.Forms.TabPage();
            this.label30 = new System.Windows.Forms.Label();
            this.txt_HomingStep = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.txt_RollingStep = new System.Windows.Forms.TextBox();
            this.txt_WorkingStep = new System.Windows.Forms.TextBox();
            this.txt_LoadingStep = new System.Windows.Forms.TextBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.GRR = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label31 = new System.Windows.Forms.Label();
            this.GRR_Grid = new System.Windows.Forms.DataGridView();
            this.btnUpdateGRR = new System.Windows.Forms.Button();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.tabControl1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.conectionStatusGrid)).BeginInit();
            this.pnlMachineStatus.SuspendLayout();
            this.pnlMachineHealth.SuspendLayout();
            this.tabLog.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlarmlive)).BeginInit();
            this.ProductionTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Production)).BeginInit();
            this.StepTab.SuspendLayout();
            this.GRR.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GRR_Grid)).BeginInit();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.GRR);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1022, 626);
            this.tabControl1.TabIndex = 139;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.panel1);
            this.tabPage3.Controls.Add(this.pnlMachineStatus);
            this.tabPage3.Controls.Add(this.Homing);
            this.tabPage3.Controls.Add(this.pnlMachineHealth);
            this.tabPage3.Controls.Add(this.tabLog);
            this.tabPage3.Location = new System.Drawing.Point(4, 27);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage3.Size = new System.Drawing.Size(1014, 595);
            this.tabPage3.TabIndex = 0;
            this.tabPage3.Text = "HOME SCREEN";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.txt_Result);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.conectionStatusGrid);
            this.panel1.Controls.Add(this.label32);
            this.panel1.Location = new System.Drawing.Point(597, 12);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(409, 264);
            this.panel1.TabIndex = 98;
            // 
            // txt_Result
            // 
            this.txt_Result.Enabled = false;
            this.txt_Result.Location = new System.Drawing.Point(93, 228);
            this.txt_Result.Name = "txt_Result";
            this.txt_Result.Size = new System.Drawing.Size(111, 27);
            this.txt_Result.TabIndex = 110;
            this.txt_Result.Text = "NA";
            this.txt_Result.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(118, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(245, 23);
            this.label1.TabIndex = 100;
            this.label1.Text = "CONNECTION STATUS";
            // 
            // conectionStatusGrid
            // 
            this.conectionStatusGrid.AllowUserToAddRows = false;
            this.conectionStatusGrid.BackgroundColor = System.Drawing.SystemColors.Control;
            this.conectionStatusGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.conectionStatusGrid.Location = new System.Drawing.Point(8, 37);
            this.conectionStatusGrid.Name = "conectionStatusGrid";
            this.conectionStatusGrid.ReadOnly = true;
            this.conectionStatusGrid.RowHeadersWidth = 51;
            this.conectionStatusGrid.Size = new System.Drawing.Size(387, 181);
            this.conectionStatusGrid.TabIndex = 98;
            this.conectionStatusGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.conectionStatusGrid_CellContentClick);
            // 
            // label32
            // 
            this.label32.BackColor = System.Drawing.Color.Transparent;
            this.label32.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.Location = new System.Drawing.Point(5, 230);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(82, 20);
            this.label32.TabIndex = 109;
            this.label32.Text = "STATUS :";
            this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlMachineStatus
            // 
            this.pnlMachineStatus.BackColor = System.Drawing.Color.White;
            this.pnlMachineStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMachineStatus.Controls.Add(this.label18);
            this.pnlMachineStatus.Controls.Add(this.label16);
            this.pnlMachineStatus.Controls.Add(this.label22);
            this.pnlMachineStatus.Controls.Add(this.label15);
            this.pnlMachineStatus.Controls.Add(this.label13);
            this.pnlMachineStatus.Controls.Add(this.label12);
            this.pnlMachineStatus.Controls.Add(this.label11);
            this.pnlMachineStatus.Controls.Add(this.label10);
            this.pnlMachineStatus.Controls.Add(this.label9);
            this.pnlMachineStatus.Controls.Add(this.label5);
            this.pnlMachineStatus.Controls.Add(this.txtMachineMode);
            this.pnlMachineStatus.Controls.Add(this.label6);
            this.pnlMachineStatus.Controls.Add(this.label4);
            this.pnlMachineStatus.Controls.Add(this.label7);
            this.pnlMachineStatus.Controls.Add(this.txtUph);
            this.pnlMachineStatus.Controls.Add(this.label19);
            this.pnlMachineStatus.Controls.Add(this.label8);
            this.pnlMachineStatus.Controls.Add(this.txtCycletime);
            this.pnlMachineStatus.Controls.Add(this.txtyYeldcnt);
            this.pnlMachineStatus.Controls.Add(this.txtOverallcnt);
            this.pnlMachineStatus.Controls.Add(this.txtFailcnt);
            this.pnlMachineStatus.Controls.Add(this.txtPasscnt);
            this.pnlMachineStatus.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.pnlMachineStatus.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMachineStatus.Location = new System.Drawing.Point(295, 12);
            this.pnlMachineStatus.Name = "pnlMachineStatus";
            this.pnlMachineStatus.Size = new System.Drawing.Size(297, 264);
            this.pnlMachineStatus.TabIndex = 96;
            // 
            // label18
            // 
            this.label18.BackColor = System.Drawing.Color.Transparent;
            this.label18.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(130, 230);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(14, 20);
            this.label18.TabIndex = 115;
            this.label18.Text = ":";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label16
            // 
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(130, 197);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(14, 20);
            this.label16.TabIndex = 114;
            this.label16.Text = ":";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label22
            // 
            this.label22.BackColor = System.Drawing.Color.Transparent;
            this.label22.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(130, 43);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(14, 20);
            this.label22.TabIndex = 113;
            this.label22.Text = ":";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label15
            // 
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(130, 164);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(14, 20);
            this.label15.TabIndex = 113;
            this.label15.Text = ":";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(130, 133);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(14, 20);
            this.label13.TabIndex = 112;
            this.label13.Text = ":";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(130, 105);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(14, 20);
            this.label12.TabIndex = 111;
            this.label12.Text = ":";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(130, 74);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(14, 20);
            this.label11.TabIndex = 110;
            this.label11.Text = ":";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(16, 227);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(111, 20);
            this.label10.TabIndex = 109;
            this.label10.Text = "UPH";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(16, 195);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(111, 20);
            this.label9.TabIndex = 108;
            this.label9.Text = "Cycle Time";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(16, 163);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 20);
            this.label5.TabIndex = 97;
            this.label5.Text = "Overall Count";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtMachineMode
            // 
            this.txtMachineMode.BackColor = System.Drawing.Color.White;
            this.txtMachineMode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMachineMode.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtMachineMode.Enabled = false;
            this.txtMachineMode.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMachineMode.Location = new System.Drawing.Point(166, 46);
            this.txtMachineMode.Name = "txtMachineMode";
            this.txtMachineMode.ReadOnly = true;
            this.txtMachineMode.Size = new System.Drawing.Size(123, 17);
            this.txtMachineMode.TabIndex = 107;
            this.txtMachineMode.Text = "Dry Run";
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(16, 136);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(111, 16);
            this.label6.TabIndex = 96;
            this.label6.Text = "Yield";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(83, 6);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(203, 23);
            this.label4.TabIndex = 99;
            this.label4.Text = "MACHINE STATUS";
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(16, 106);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(122, 18);
            this.label7.TabIndex = 95;
            this.label7.Text = "Fail Count";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtUph
            // 
            this.txtUph.BackColor = System.Drawing.Color.White;
            this.txtUph.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUph.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtUph.Enabled = false;
            this.txtUph.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUph.Location = new System.Drawing.Point(166, 232);
            this.txtUph.Name = "txtUph";
            this.txtUph.ReadOnly = true;
            this.txtUph.Size = new System.Drawing.Size(123, 17);
            this.txtUph.TabIndex = 98;
            this.txtUph.Text = "0";
            // 
            // label19
            // 
            this.label19.BackColor = System.Drawing.Color.Transparent;
            this.label19.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(16, 43);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(108, 20);
            this.label19.TabIndex = 94;
            this.label19.Text = "Machine Mode";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(16, 75);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(92, 20);
            this.label8.TabIndex = 94;
            this.label8.Text = "Pass Count";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCycletime
            // 
            this.txtCycletime.BackColor = System.Drawing.Color.White;
            this.txtCycletime.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCycletime.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtCycletime.Enabled = false;
            this.txtCycletime.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCycletime.Location = new System.Drawing.Point(166, 201);
            this.txtCycletime.Name = "txtCycletime";
            this.txtCycletime.ReadOnly = true;
            this.txtCycletime.Size = new System.Drawing.Size(123, 17);
            this.txtCycletime.TabIndex = 98;
            this.txtCycletime.Text = "0";
            // 
            // txtyYeldcnt
            // 
            this.txtyYeldcnt.BackColor = System.Drawing.Color.White;
            this.txtyYeldcnt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtyYeldcnt.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtyYeldcnt.Enabled = false;
            this.txtyYeldcnt.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtyYeldcnt.Location = new System.Drawing.Point(166, 139);
            this.txtyYeldcnt.Name = "txtyYeldcnt";
            this.txtyYeldcnt.ReadOnly = true;
            this.txtyYeldcnt.Size = new System.Drawing.Size(123, 17);
            this.txtyYeldcnt.TabIndex = 96;
            this.txtyYeldcnt.Text = "0";
            // 
            // txtOverallcnt
            // 
            this.txtOverallcnt.BackColor = System.Drawing.Color.White;
            this.txtOverallcnt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtOverallcnt.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtOverallcnt.Enabled = false;
            this.txtOverallcnt.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOverallcnt.Location = new System.Drawing.Point(166, 170);
            this.txtOverallcnt.Name = "txtOverallcnt";
            this.txtOverallcnt.ReadOnly = true;
            this.txtOverallcnt.Size = new System.Drawing.Size(123, 17);
            this.txtOverallcnt.TabIndex = 95;
            this.txtOverallcnt.Text = "0";
            // 
            // txtFailcnt
            // 
            this.txtFailcnt.BackColor = System.Drawing.Color.White;
            this.txtFailcnt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFailcnt.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtFailcnt.Enabled = false;
            this.txtFailcnt.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFailcnt.Location = new System.Drawing.Point(166, 108);
            this.txtFailcnt.Name = "txtFailcnt";
            this.txtFailcnt.ReadOnly = true;
            this.txtFailcnt.Size = new System.Drawing.Size(123, 17);
            this.txtFailcnt.TabIndex = 94;
            this.txtFailcnt.Text = "0";
            // 
            // txtPasscnt
            // 
            this.txtPasscnt.BackColor = System.Drawing.Color.White;
            this.txtPasscnt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPasscnt.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtPasscnt.Enabled = false;
            this.txtPasscnt.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPasscnt.Location = new System.Drawing.Point(166, 77);
            this.txtPasscnt.Name = "txtPasscnt";
            this.txtPasscnt.ReadOnly = true;
            this.txtPasscnt.Size = new System.Drawing.Size(123, 17);
            this.txtPasscnt.TabIndex = 36;
            this.txtPasscnt.Text = "0";
            // 
            // Homing
            // 
            this.Homing.BackColor = System.Drawing.Color.Yellow;
            this.Homing.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Homing.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Homing.Location = new System.Drawing.Point(410, 524);
            this.Homing.Name = "Homing";
            this.Homing.Size = new System.Drawing.Size(265, 32);
            this.Homing.TabIndex = 94;
            this.Homing.Text = "System Reset / Homing";
            this.Homing.UseVisualStyleBackColor = false;
            this.Homing.Click += new System.EventHandler(this.Homing_Click);
            // 
            // pnlMachineHealth
            // 
            this.pnlMachineHealth.BackColor = System.Drawing.Color.White;
            this.pnlMachineHealth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMachineHealth.Controls.Add(this.button3);
            this.pnlMachineHealth.Controls.Add(this.label2);
            this.pnlMachineHealth.Controls.Add(this.linkLabel2);
            this.pnlMachineHealth.Controls.Add(this.lblShift);
            this.pnlMachineHealth.Controls.Add(this.label3);
            this.pnlMachineHealth.Controls.Add(this.button12);
            this.pnlMachineHealth.Controls.Add(this.button13);
            this.pnlMachineHealth.Controls.Add(this.button14);
            this.pnlMachineHealth.Controls.Add(this.label14);
            this.pnlMachineHealth.Controls.Add(this.label17);
            this.pnlMachineHealth.Controls.Add(this.label20);
            this.pnlMachineHealth.Controls.Add(this.label21);
            this.pnlMachineHealth.Controls.Add(this.lblTotaltime);
            this.pnlMachineHealth.Controls.Add(this.lblIdletime);
            this.pnlMachineHealth.Controls.Add(this.lblDowntime);
            this.pnlMachineHealth.Controls.Add(this.lblRunTime);
            this.pnlMachineHealth.Controls.Add(this.label26);
            this.pnlMachineHealth.Controls.Add(this.label27);
            this.pnlMachineHealth.Controls.Add(this.label28);
            this.pnlMachineHealth.Controls.Add(this.label29);
            this.pnlMachineHealth.Location = new System.Drawing.Point(7, 13);
            this.pnlMachineHealth.Name = "pnlMachineHealth";
            this.pnlMachineHealth.Size = new System.Drawing.Size(282, 263);
            this.pnlMachineHealth.TabIndex = 95;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Blue;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(12, 232);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(21, 23);
            this.button3.TabIndex = 89;
            this.button3.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(32, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(204, 23);
            this.label2.TabIndex = 93;
            this.label2.Text = "MACHINE HEALTH";
            // 
            // linkLabel2
            // 
            this.linkLabel2.Location = new System.Drawing.Point(0, 0);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(99, 23);
            this.linkLabel2.TabIndex = 0;
            // 
            // lblShift
            // 
            this.lblShift.AutoSize = true;
            this.lblShift.BackColor = System.Drawing.Color.Transparent;
            this.lblShift.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShift.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblShift.Location = new System.Drawing.Point(105, 51);
            this.lblShift.Name = "lblShift";
            this.lblShift.Size = new System.Drawing.Size(19, 17);
            this.lblShift.TabIndex = 90;
            this.lblShift.Text = "A";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Location = new System.Drawing.Point(10, 51);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 16);
            this.label3.TabIndex = 89;
            this.label3.Text = "Current Shift";
            // 
            // button12
            // 
            this.button12.BackColor = System.Drawing.Color.Yellow;
            this.button12.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.button12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button12.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button12.Location = new System.Drawing.Point(12, 185);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(21, 23);
            this.button12.TabIndex = 88;
            this.button12.UseVisualStyleBackColor = false;
            // 
            // button13
            // 
            this.button13.BackColor = System.Drawing.Color.Red;
            this.button13.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.button13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button13.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button13.Location = new System.Drawing.Point(12, 136);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(21, 23);
            this.button13.TabIndex = 86;
            this.button13.UseVisualStyleBackColor = false;
            // 
            // button14
            // 
            this.button14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button14.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button14.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button14.Location = new System.Drawing.Point(12, 88);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(21, 23);
            this.button14.TabIndex = 85;
            this.button14.UseVisualStyleBackColor = false;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(203, 236);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(26, 17);
            this.label14.TabIndex = 42;
            this.label14.Text = "Hr";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(203, 188);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(26, 17);
            this.label17.TabIndex = 41;
            this.label17.Text = "Hr";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.BackColor = System.Drawing.Color.Transparent;
            this.label20.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(203, 140);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(26, 17);
            this.label20.TabIndex = 39;
            this.label20.Text = "Hr";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.BackColor = System.Drawing.Color.Transparent;
            this.label21.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(203, 91);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(26, 17);
            this.label21.TabIndex = 38;
            this.label21.Text = "Hr";
            // 
            // lblTotaltime
            // 
            this.lblTotaltime.BackColor = System.Drawing.Color.Transparent;
            this.lblTotaltime.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotaltime.Location = new System.Drawing.Point(158, 235);
            this.lblTotaltime.Name = "lblTotaltime";
            this.lblTotaltime.Size = new System.Drawing.Size(40, 18);
            this.lblTotaltime.TabIndex = 37;
            this.lblTotaltime.Text = "0";
            // 
            // lblIdletime
            // 
            this.lblIdletime.BackColor = System.Drawing.Color.Transparent;
            this.lblIdletime.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdletime.Location = new System.Drawing.Point(158, 188);
            this.lblIdletime.Name = "lblIdletime";
            this.lblIdletime.Size = new System.Drawing.Size(40, 18);
            this.lblIdletime.TabIndex = 36;
            this.lblIdletime.Text = "0";
            // 
            // lblDowntime
            // 
            this.lblDowntime.BackColor = System.Drawing.Color.Transparent;
            this.lblDowntime.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDowntime.Location = new System.Drawing.Point(158, 139);
            this.lblDowntime.Name = "lblDowntime";
            this.lblDowntime.Size = new System.Drawing.Size(40, 18);
            this.lblDowntime.TabIndex = 34;
            this.lblDowntime.Text = "0";
            // 
            // lblRunTime
            // 
            this.lblRunTime.BackColor = System.Drawing.Color.Transparent;
            this.lblRunTime.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRunTime.Location = new System.Drawing.Point(158, 90);
            this.lblRunTime.Name = "lblRunTime";
            this.lblRunTime.Size = new System.Drawing.Size(40, 18);
            this.lblRunTime.TabIndex = 33;
            this.lblRunTime.Text = "0";
            // 
            // label26
            // 
            this.label26.BackColor = System.Drawing.Color.Transparent;
            this.label26.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(38, 234);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(111, 20);
            this.label26.TabIndex = 32;
            this.label26.Text = "Total Time   :";
            this.label26.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label27
            // 
            this.label27.BackColor = System.Drawing.Color.Transparent;
            this.label27.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.Location = new System.Drawing.Point(38, 188);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(104, 16);
            this.label27.TabIndex = 31;
            this.label27.Text = "Idle Time    :";
            this.label27.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label28
            // 
            this.label28.BackColor = System.Drawing.Color.Transparent;
            this.label28.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(38, 139);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(105, 18);
            this.label28.TabIndex = 29;
            this.label28.Text = "Down Time  :";
            this.label28.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label29
            // 
            this.label29.BackColor = System.Drawing.Color.Transparent;
            this.label29.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.Location = new System.Drawing.Point(38, 89);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(103, 20);
            this.label29.TabIndex = 28;
            this.label29.Text = "Run Time    :";
            this.label29.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabLog
            // 
            this.tabLog.Controls.Add(this.tabPage1);
            this.tabLog.Controls.Add(this.tabPage2);
            this.tabLog.Controls.Add(this.ProductionTab);
            this.tabLog.Controls.Add(this.StepTab);
            this.tabLog.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabLog.Location = new System.Drawing.Point(7, 281);
            this.tabLog.Name = "tabLog";
            this.tabLog.SelectedIndex = 0;
            this.tabLog.Size = new System.Drawing.Size(999, 240);
            this.tabLog.TabIndex = 46;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lstRunningLog);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(991, 211);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Running Log";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lstRunningLog
            // 
            this.lstRunningLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstRunningLog.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstRunningLog.FormattingEnabled = true;
            this.lstRunningLog.ItemHeight = 14;
            this.lstRunningLog.Location = new System.Drawing.Point(3, 3);
            this.lstRunningLog.Name = "lstRunningLog";
            this.lstRunningLog.Size = new System.Drawing.Size(985, 205);
            this.lstRunningLog.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvAlarmlive);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(991, 211);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Alarm";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvAlarmlive
            // 
            this.dgvAlarmlive.AllowUserToAddRows = false;
            this.dgvAlarmlive.BackgroundColor = System.Drawing.Color.Red;
            this.dgvAlarmlive.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAlarmlive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAlarmlive.Location = new System.Drawing.Point(3, 3);
            this.dgvAlarmlive.Name = "dgvAlarmlive";
            this.dgvAlarmlive.ReadOnly = true;
            this.dgvAlarmlive.RowHeadersWidth = 51;
            this.dgvAlarmlive.Size = new System.Drawing.Size(985, 205);
            this.dgvAlarmlive.TabIndex = 51;
            // 
            // ProductionTab
            // 
            this.ProductionTab.Controls.Add(this.DGV_Production);
            this.ProductionTab.Location = new System.Drawing.Point(4, 25);
            this.ProductionTab.Name = "ProductionTab";
            this.ProductionTab.Padding = new System.Windows.Forms.Padding(3);
            this.ProductionTab.Size = new System.Drawing.Size(991, 211);
            this.ProductionTab.TabIndex = 3;
            this.ProductionTab.Text = "Production Data";
            this.ProductionTab.UseVisualStyleBackColor = true;
            // 
            // DGV_Production
            // 
            this.DGV_Production.AllowUserToAddRows = false;
            this.DGV_Production.AllowUserToDeleteRows = false;
            this.DGV_Production.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.DGV_Production.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.DGV_Production.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_Production.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGV_Production.DefaultCellStyle = dataGridViewCellStyle11;
            this.DGV_Production.EnableHeadersVisualStyles = false;
            this.DGV_Production.Location = new System.Drawing.Point(3, 5);
            this.DGV_Production.MultiSelect = false;
            this.DGV_Production.Name = "DGV_Production";
            this.DGV_Production.RowHeadersVisible = false;
            this.DGV_Production.RowHeadersWidth = 51;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DGV_Production.RowsDefaultCellStyle = dataGridViewCellStyle12;
            this.DGV_Production.Size = new System.Drawing.Size(979, 203);
            this.DGV_Production.TabIndex = 96;
            // 
            // StepTab
            // 
            this.StepTab.Controls.Add(this.label30);
            this.StepTab.Controls.Add(this.txt_HomingStep);
            this.StepTab.Controls.Add(this.label25);
            this.StepTab.Controls.Add(this.label24);
            this.StepTab.Controls.Add(this.label23);
            this.StepTab.Controls.Add(this.txt_RollingStep);
            this.StepTab.Controls.Add(this.txt_WorkingStep);
            this.StepTab.Controls.Add(this.txt_LoadingStep);
            this.StepTab.Location = new System.Drawing.Point(4, 25);
            this.StepTab.Name = "StepTab";
            this.StepTab.Padding = new System.Windows.Forms.Padding(3);
            this.StepTab.Size = new System.Drawing.Size(991, 211);
            this.StepTab.TabIndex = 2;
            this.StepTab.Text = "Step Sequence";
            this.StepTab.UseVisualStyleBackColor = true;
            // 
            // label30
            // 
            this.label30.BackColor = System.Drawing.Color.Transparent;
            this.label30.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.Location = new System.Drawing.Point(12, 21);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(78, 20);
            this.label30.TabIndex = 101;
            this.label30.Text = "Homing";
            this.label30.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label30.Click += new System.EventHandler(this.label30_Click);
            // 
            // txt_HomingStep
            // 
            this.txt_HomingStep.BackColor = System.Drawing.Color.White;
            this.txt_HomingStep.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_HomingStep.Cursor = System.Windows.Forms.Cursors.Default;
            this.txt_HomingStep.Enabled = false;
            this.txt_HomingStep.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_HomingStep.Location = new System.Drawing.Point(182, 24);
            this.txt_HomingStep.Name = "txt_HomingStep";
            this.txt_HomingStep.ReadOnly = true;
            this.txt_HomingStep.Size = new System.Drawing.Size(123, 17);
            this.txt_HomingStep.TabIndex = 100;
            this.txt_HomingStep.Text = "0";
            // 
            // label25
            // 
            this.label25.BackColor = System.Drawing.Color.Transparent;
            this.label25.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(12, 136);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(152, 20);
            this.label25.TabIndex = 99;
            this.label25.Text = "Rolling Conveyor";
            this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label24
            // 
            this.label24.BackColor = System.Drawing.Color.Transparent;
            this.label24.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(12, 95);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(164, 20);
            this.label24.TabIndex = 99;
            this.label24.Text = "Working Conveyor";
            this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label23
            // 
            this.label23.BackColor = System.Drawing.Color.Transparent;
            this.label23.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(12, 57);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(152, 20);
            this.label23.TabIndex = 99;
            this.label23.Text = "Loading Conveyor";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_RollingStep
            // 
            this.txt_RollingStep.BackColor = System.Drawing.Color.White;
            this.txt_RollingStep.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_RollingStep.Cursor = System.Windows.Forms.Cursors.Default;
            this.txt_RollingStep.Enabled = false;
            this.txt_RollingStep.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_RollingStep.Location = new System.Drawing.Point(182, 139);
            this.txt_RollingStep.Name = "txt_RollingStep";
            this.txt_RollingStep.ReadOnly = true;
            this.txt_RollingStep.Size = new System.Drawing.Size(123, 17);
            this.txt_RollingStep.TabIndex = 98;
            this.txt_RollingStep.Text = "0";
            // 
            // txt_WorkingStep
            // 
            this.txt_WorkingStep.BackColor = System.Drawing.Color.White;
            this.txt_WorkingStep.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_WorkingStep.Cursor = System.Windows.Forms.Cursors.Default;
            this.txt_WorkingStep.Enabled = false;
            this.txt_WorkingStep.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_WorkingStep.Location = new System.Drawing.Point(182, 98);
            this.txt_WorkingStep.Name = "txt_WorkingStep";
            this.txt_WorkingStep.ReadOnly = true;
            this.txt_WorkingStep.Size = new System.Drawing.Size(123, 17);
            this.txt_WorkingStep.TabIndex = 98;
            this.txt_WorkingStep.Text = "0";
            // 
            // txt_LoadingStep
            // 
            this.txt_LoadingStep.BackColor = System.Drawing.Color.White;
            this.txt_LoadingStep.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_LoadingStep.Cursor = System.Windows.Forms.Cursors.Default;
            this.txt_LoadingStep.Enabled = false;
            this.txt_LoadingStep.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_LoadingStep.Location = new System.Drawing.Point(182, 60);
            this.txt_LoadingStep.Name = "txt_LoadingStep";
            this.txt_LoadingStep.ReadOnly = true;
            this.txt_LoadingStep.Size = new System.Drawing.Size(122, 17);
            this.txt_LoadingStep.TabIndex = 98;
            this.txt_LoadingStep.Text = "0";
            // 
            // tabPage4
            // 
            this.tabPage4.Location = new System.Drawing.Point(4, 27);
            this.tabPage4.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage4.Size = new System.Drawing.Size(1014, 595);
            this.tabPage4.TabIndex = 1;
            this.tabPage4.Text = "MACHINE DETAILS";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // GRR
            // 
            this.GRR.Controls.Add(this.panel2);
            this.GRR.Location = new System.Drawing.Point(4, 27);
            this.GRR.Margin = new System.Windows.Forms.Padding(2);
            this.GRR.Name = "GRR";
            this.GRR.Padding = new System.Windows.Forms.Padding(2);
            this.GRR.Size = new System.Drawing.Size(1014, 595);
            this.GRR.TabIndex = 2;
            this.GRR.Text = "GRR";
            this.GRR.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label31);
            this.panel2.Controls.Add(this.GRR_Grid);
            this.panel2.Controls.Add(this.btnUpdateGRR);
            this.panel2.Controls.Add(this.linkLabel1);
            this.panel2.Location = new System.Drawing.Point(5, 5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1033, 579);
            this.panel2.TabIndex = 96;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Font = new System.Drawing.Font("Verdana", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label31.Location = new System.Drawing.Point(420, 11);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(121, 23);
            this.label31.TabIndex = 97;
            this.label31.Text = "GRR DATA";
            // 
            // GRR_Grid
            // 
            this.GRR_Grid.AllowUserToAddRows = false;
            this.GRR_Grid.AllowUserToDeleteRows = false;
            this.GRR_Grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.GRR_Grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.GRR_Grid.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GRR_Grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.GRR_Grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GRR_Grid.DefaultCellStyle = dataGridViewCellStyle8;
            this.GRR_Grid.EnableHeadersVisualStyles = false;
            this.GRR_Grid.Location = new System.Drawing.Point(3, 44);
            this.GRR_Grid.MultiSelect = false;
            this.GRR_Grid.Name = "GRR_Grid";
            this.GRR_Grid.RowHeadersVisible = false;
            this.GRR_Grid.RowHeadersWidth = 51;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GRR_Grid.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.GRR_Grid.Size = new System.Drawing.Size(1025, 485);
            this.GRR_Grid.TabIndex = 95;
            // 
            // btnUpdateGRR
            // 
            this.btnUpdateGRR.AutoSize = true;
            this.btnUpdateGRR.BackColor = System.Drawing.Color.White;
            this.btnUpdateGRR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnUpdateGRR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateGRR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateGRR.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnUpdateGRR.ForeColor = System.Drawing.Color.White;
            this.btnUpdateGRR.Location = new System.Drawing.Point(414, 535);
            this.btnUpdateGRR.Name = "btnUpdateGRR";
            this.btnUpdateGRR.Size = new System.Drawing.Size(137, 37);
            this.btnUpdateGRR.TabIndex = 96;
            this.btnUpdateGRR.UseVisualStyleBackColor = false;
            this.btnUpdateGRR.Click += new System.EventHandler(this.btnUpdateGRR_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.Location = new System.Drawing.Point(0, 0);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(99, 23);
            this.linkLabel1.TabIndex = 0;
            // 
            // HomeScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1022, 626);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "HomeScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "HomeScreen";
            this.Load += new System.EventHandler(this.HomeScreen_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.conectionStatusGrid)).EndInit();
            this.pnlMachineStatus.ResumeLayout(false);
            this.pnlMachineStatus.PerformLayout();
            this.pnlMachineHealth.ResumeLayout(false);
            this.pnlMachineHealth.PerformLayout();
            this.tabLog.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlarmlive)).EndInit();
            this.ProductionTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Production)).EndInit();
            this.StepTab.ResumeLayout(false);
            this.StepTab.PerformLayout();
            this.GRR.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GRR_Grid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Timer timer1;
        private TabControl tabControl1;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Button Homing;
        private TabControl tabLog;
        private TabPage tabPage1;
        private ListBox lstRunningLog;
        private TabPage tabPage2;
        private DataGridView dgvAlarmlive;
        private Panel pnlMachineHealth;
        private Button button3;
        private Label label2;
        private LinkLabel linkLabel2;
        private Label lblShift;
        private Label label3;
        private Button button12;
        private Button button13;
        private Button button14;
        private Label label14;
        private Label label17;
        private Label label20;
        private Label label21;
        private Label lblTotaltime;
        private Label lblIdletime;
        private Label lblDowntime;
        private Label lblRunTime;
        private Label label26;
        private Label label27;
        private Label label28;
        private Label label29;
        private TextBox txtMachineMode;
        private Label label4;
        private TextBox txtUph;
        private TextBox txtCycletime;
        private TextBox txtyYeldcnt;
        private TextBox txtOverallcnt;
        private TextBox txtFailcnt;
        private TextBox txtPasscnt;
        private Panel panel1;
        private DataGridView conectionStatusGrid;
        private Label label1;
        private Panel pnlMachineStatus;
        private Label label10;
        private Label label9;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label18;
        private Label label16;
        private Label label15;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label22;
        private Label label19;
        private TabPage StepTab;
        private Label label24;
        private Label label23;
        private TextBox txt_WorkingStep;
        private TextBox txt_LoadingStep;
        private Label label30;
        private TextBox txt_HomingStep;
        private Label label25;
        private TextBox txt_RollingStep;
        private TabPage GRR;
        private Panel panel2;
        private LinkLabel linkLabel1;
        private DataGridView GRR_Grid;
        private Button btnUpdateGRR;
        private Label label31;
        private TabPage ProductionTab;
        private DataGridView DGV_Production;
        private Label label32;
        private TextBox txt_Result;
    }
}