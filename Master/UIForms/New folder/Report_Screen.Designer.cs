
namespace Master.UI
{
    partial class Report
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblProductionHeader = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.Report_Grid = new System.Windows.Forms.DataGridView();
            this.dgvProdData = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cmbShiftPrdata = new System.Windows.Forms.ComboBox();
            this.lblShiftPrdata = new System.Windows.Forms.Label();
            this.txtBarcodePrdata = new System.Windows.Forms.TextBox();
            this.dtpToDatePrdata = new System.Windows.Forms.DateTimePicker();
            this.lblBarCodePrdata = new System.Windows.Forms.Label();
            this.btnResetPrdata = new System.Windows.Forms.Button();
            this.btnSavePrdata = new System.Windows.Forms.Button();
            this.dtpFromDatePrdata = new System.Windows.Forms.DateTimePicker();
            this.btnLoadPrdata = new System.Windows.Forms.Button();
            this.lblToDatePrdata = new System.Windows.Forms.Label();
            this.lblFromDatePrdata = new System.Windows.Forms.Label();
            this.tabProductionReport = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Report_Grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProdData)).BeginInit();
            this.panel2.SuspendLayout();
            this.tabProductionReport.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblProductionHeader
            // 
            this.lblProductionHeader.BackColor = System.Drawing.Color.White;
            this.lblProductionHeader.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Bold);
            this.lblProductionHeader.Location = new System.Drawing.Point(337, 8);
            this.lblProductionHeader.Name = "lblProductionHeader";
            this.lblProductionHeader.Size = new System.Drawing.Size(311, 38);
            this.lblProductionHeader.TabIndex = 45;
            this.lblProductionHeader.Text = "PRODUCTION REPORT";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.Report_Grid);
            this.tabPage1.Controls.Add(this.dgvProdData);
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Location = new System.Drawing.Point(4, 34);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1011, 514);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Production Data";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // Report_Grid
            // 
            this.Report_Grid.AllowUserToAddRows = false;
            this.Report_Grid.AllowUserToDeleteRows = false;
            this.Report_Grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.Report_Grid.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Report_Grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.Report_Grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.Report_Grid.DefaultCellStyle = dataGridViewCellStyle2;
            this.Report_Grid.EnableHeadersVisualStyles = false;
            this.Report_Grid.Location = new System.Drawing.Point(3, 50);
            this.Report_Grid.Margin = new System.Windows.Forms.Padding(4);
            this.Report_Grid.MultiSelect = false;
            this.Report_Grid.Name = "Report_Grid";
            this.Report_Grid.RowHeadersVisible = false;
            this.Report_Grid.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Report_Grid.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.Report_Grid.Size = new System.Drawing.Size(1005, 468);
            this.Report_Grid.TabIndex = 94;
            this.Report_Grid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Report_Grid_CellContentClick);
            // 
            // dgvProdData
            // 
            this.dgvProdData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProdData.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvProdData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProdData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProdData.Location = new System.Drawing.Point(3, 50);
            this.dgvProdData.Margin = new System.Windows.Forms.Padding(4);
            this.dgvProdData.Name = "dgvProdData";
            this.dgvProdData.RowHeadersWidth = 51;
            this.dgvProdData.Size = new System.Drawing.Size(1005, 461);
            this.dgvProdData.TabIndex = 6;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.cmbShiftPrdata);
            this.panel2.Controls.Add(this.lblShiftPrdata);
            this.panel2.Controls.Add(this.txtBarcodePrdata);
            this.panel2.Controls.Add(this.dtpToDatePrdata);
            this.panel2.Controls.Add(this.lblBarCodePrdata);
            this.panel2.Controls.Add(this.btnResetPrdata);
            this.panel2.Controls.Add(this.btnSavePrdata);
            this.panel2.Controls.Add(this.dtpFromDatePrdata);
            this.panel2.Controls.Add(this.btnLoadPrdata);
            this.panel2.Controls.Add(this.lblToDatePrdata);
            this.panel2.Controls.Add(this.lblFromDatePrdata);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.ForeColor = System.Drawing.Color.Black;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1005, 47);
            this.panel2.TabIndex = 1;
            // 
            // cmbShiftPrdata
            // 
            this.cmbShiftPrdata.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShiftPrdata.FormattingEnabled = true;
            this.cmbShiftPrdata.Items.AddRange(new object[] {
            "ALL",
            "A",
            "B",
            "C"});
            this.cmbShiftPrdata.Location = new System.Drawing.Point(468, 10);
            this.cmbShiftPrdata.Name = "cmbShiftPrdata";
            this.cmbShiftPrdata.Size = new System.Drawing.Size(92, 26);
            this.cmbShiftPrdata.TabIndex = 7;
            // 
            // lblShiftPrdata
            // 
            this.lblShiftPrdata.AutoSize = true;
            this.lblShiftPrdata.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShiftPrdata.Location = new System.Drawing.Point(427, 15);
            this.lblShiftPrdata.Name = "lblShiftPrdata";
            this.lblShiftPrdata.Size = new System.Drawing.Size(54, 20);
            this.lblShiftPrdata.TabIndex = 6;
            this.lblShiftPrdata.Text = "Shift";
            // 
            // txtBarcodePrdata
            // 
            this.txtBarcodePrdata.Location = new System.Drawing.Point(639, 12);
            this.txtBarcodePrdata.Name = "txtBarcodePrdata";
            this.txtBarcodePrdata.Size = new System.Drawing.Size(77, 27);
            this.txtBarcodePrdata.TabIndex = 2;
            this.txtBarcodePrdata.Visible = false;
            // 
            // dtpToDatePrdata
            // 
            this.dtpToDatePrdata.CustomFormat = "dd-MM-yyyy_HH";
            this.dtpToDatePrdata.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDatePrdata.Location = new System.Drawing.Point(291, 12);
            this.dtpToDatePrdata.MaxDate = new System.DateTime(2025, 5, 19, 9, 21, 46, 0);
            this.dtpToDatePrdata.Name = "dtpToDatePrdata";
            this.dtpToDatePrdata.Size = new System.Drawing.Size(134, 27);
            this.dtpToDatePrdata.TabIndex = 43;
            this.dtpToDatePrdata.Value = new System.DateTime(2025, 5, 9, 0, 0, 0, 0);
            // 
            // lblBarCodePrdata
            // 
            this.lblBarCodePrdata.AutoSize = true;
            this.lblBarCodePrdata.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBarCodePrdata.Location = new System.Drawing.Point(560, 15);
            this.lblBarCodePrdata.Name = "lblBarCodePrdata";
            this.lblBarCodePrdata.Size = new System.Drawing.Size(94, 20);
            this.lblBarCodePrdata.TabIndex = 48;
            this.lblBarCodePrdata.Text = "Bar Code";
            this.lblBarCodePrdata.Visible = false;
            // 
            // btnResetPrdata
            // 
            this.btnResetPrdata.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnResetPrdata.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetPrdata.ForeColor = System.Drawing.Color.White;
            this.btnResetPrdata.Location = new System.Drawing.Point(918, 7);
            this.btnResetPrdata.Name = "btnResetPrdata";
            this.btnResetPrdata.Size = new System.Drawing.Size(79, 30);
            this.btnResetPrdata.TabIndex = 47;
            this.btnResetPrdata.Text = "Reset";
            this.btnResetPrdata.UseVisualStyleBackColor = false;
            this.btnResetPrdata.Click += new System.EventHandler(this.btnResetPrdata_Click);
            // 
            // btnSavePrdata
            // 
            this.btnSavePrdata.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnSavePrdata.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSavePrdata.ForeColor = System.Drawing.Color.White;
            this.btnSavePrdata.Location = new System.Drawing.Point(833, 6);
            this.btnSavePrdata.Name = "btnSavePrdata";
            this.btnSavePrdata.Size = new System.Drawing.Size(79, 30);
            this.btnSavePrdata.TabIndex = 46;
            this.btnSavePrdata.Text = "Save";
            this.btnSavePrdata.UseVisualStyleBackColor = false;
            this.btnSavePrdata.Click += new System.EventHandler(this.btnSavePrdata_Click);
            // 
            // dtpFromDatePrdata
            // 
            this.dtpFromDatePrdata.CustomFormat = "dd-MM-yyyy_HH";
            this.dtpFromDatePrdata.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDatePrdata.Location = new System.Drawing.Point(91, 12);
            this.dtpFromDatePrdata.MaxDate = new System.DateTime(2025, 5, 19, 9, 21, 51, 0);
            this.dtpFromDatePrdata.Name = "dtpFromDatePrdata";
            this.dtpFromDatePrdata.Size = new System.Drawing.Size(135, 27);
            this.dtpFromDatePrdata.TabIndex = 3;
            this.dtpFromDatePrdata.Value = new System.DateTime(2025, 5, 9, 9, 44, 15, 0);
            this.dtpFromDatePrdata.ValueChanged += new System.EventHandler(this.dtpFromDatePrdata_ValueChanged);
            // 
            // btnLoadPrdata
            // 
            this.btnLoadPrdata.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnLoadPrdata.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadPrdata.ForeColor = System.Drawing.Color.White;
            this.btnLoadPrdata.Location = new System.Drawing.Point(748, 7);
            this.btnLoadPrdata.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnLoadPrdata.Name = "btnLoadPrdata";
            this.btnLoadPrdata.Size = new System.Drawing.Size(79, 30);
            this.btnLoadPrdata.TabIndex = 6;
            this.btnLoadPrdata.Text = "Load";
            this.btnLoadPrdata.UseVisualStyleBackColor = false;
            this.btnLoadPrdata.Click += new System.EventHandler(this.btnLoadPrdata_Click);
            // 
            // lblToDatePrdata
            // 
            this.lblToDatePrdata.AutoSize = true;
            this.lblToDatePrdata.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToDatePrdata.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblToDatePrdata.Location = new System.Drawing.Point(226, 14);
            this.lblToDatePrdata.Name = "lblToDatePrdata";
            this.lblToDatePrdata.Size = new System.Drawing.Size(83, 20);
            this.lblToDatePrdata.TabIndex = 1;
            this.lblToDatePrdata.Text = "To Date";
            this.lblToDatePrdata.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblFromDatePrdata
            // 
            this.lblFromDatePrdata.AutoSize = true;
            this.lblFromDatePrdata.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFromDatePrdata.Location = new System.Drawing.Point(2, 15);
            this.lblFromDatePrdata.Name = "lblFromDatePrdata";
            this.lblFromDatePrdata.Size = new System.Drawing.Size(108, 20);
            this.lblFromDatePrdata.TabIndex = 0;
            this.lblFromDatePrdata.Text = "From Date";
            // 
            // tabProductionReport
            // 
            this.tabProductionReport.Controls.Add(this.tabPage1);
            this.tabProductionReport.Controls.Add(this.tabPage2);
            this.tabProductionReport.Controls.Add(this.tabPage3);
            this.tabProductionReport.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold);
            this.tabProductionReport.Location = new System.Drawing.Point(5, 49);
            this.tabProductionReport.Name = "tabProductionReport";
            this.tabProductionReport.SelectedIndex = 0;
            this.tabProductionReport.Size = new System.Drawing.Size(1019, 552);
            this.tabProductionReport.TabIndex = 47;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 34);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(1011, 514);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Machine Health";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Location = new System.Drawing.Point(4, 34);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(1011, 514);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Machine Status";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1174, 658);
            this.Controls.Add(this.tabProductionReport);
            this.Controls.Add(this.lblProductionHeader);
            this.Font = new System.Drawing.Font("Tahoma", 7.8F);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Report";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Report";
            this.Load += new System.EventHandler(this.Report_Load);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Report_Grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProdData)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.tabProductionReport.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblProductionHeader;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ComboBox cmbShiftPrdata;
        private System.Windows.Forms.Label lblShiftPrdata;
        private System.Windows.Forms.TextBox txtBarcodePrdata;
        private System.Windows.Forms.DateTimePicker dtpToDatePrdata;
        private System.Windows.Forms.Label lblBarCodePrdata;
        private System.Windows.Forms.Button btnResetPrdata;
        private System.Windows.Forms.Button btnSavePrdata;
        private System.Windows.Forms.DateTimePicker dtpFromDatePrdata;
        private System.Windows.Forms.Button btnLoadPrdata;
        private System.Windows.Forms.Label lblToDatePrdata;
        private System.Windows.Forms.Label lblFromDatePrdata;
        private System.Windows.Forms.TabControl tabProductionReport;
        private System.Windows.Forms.DataGridView dgvProdData;
        private System.Windows.Forms.DataGridView Report_Grid;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbShiftMachinehlth;
        private System.Windows.Forms.Label lblShiftMachinehlt;
        private System.Windows.Forms.DateTimePicker dtpToDateMachinehlth;
        private System.Windows.Forms.Button btnRestMachinehlth;
        private System.Windows.Forms.Button btnSaveMachinehlth;
        private System.Windows.Forms.DateTimePicker dtpFromDateMachinehlth;
        private System.Windows.Forms.Button btnloadMachinehlth;
        private System.Windows.Forms.Label lblToDateMachineHealth;
        private System.Windows.Forms.Label lblFromDateMachHealth;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ComboBox cmbshiftMachStatus;
        private System.Windows.Forms.Label lblshiftMachstatus;
        private System.Windows.Forms.DateTimePicker dtpToDateMachinestatus;
        private System.Windows.Forms.Button btnRestMachineStatus;
        private System.Windows.Forms.Button btnSaveMachineStatus;
        private System.Windows.Forms.DateTimePicker dtpFromDateMachinestatus;
        private System.Windows.Forms.Button btnloadMachineStatus;
        private System.Windows.Forms.Label lblToDateMachstatus;
        private System.Windows.Forms.Label lblFromDateMachstatus;
        private System.Windows.Forms.DataGridView dgvMachineHealth;
        private System.Windows.Forms.DataGridView dgvMachineStatus;

    }
}