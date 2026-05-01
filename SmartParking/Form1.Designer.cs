using System.Drawing;
using System.Windows.Forms;

namespace SmartParking
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpRegistration = new GroupBox();
            lblPlate = new Label();
            txtPlateNumber = new TextBox();
            lblVehicleType = new Label();
            cmbVehicleType = new ComboBox();
            lblHoursParked = new Label();
            txtHoursParked = new TextBox();
            lblAssignedSlot = new Label();
            txtAssignedSlot = new TextBox();
            grpActions = new GroupBox();
            btnRegisterVehicle = new Button();
            btnUpdateStatus = new Button();
            grpParkingStatus = new GroupBox();
            grpCurrentTx = new GroupBox();
            lblHeaderPlate = new Label();
            lblTxPlate = new Label();
            lblHeaderVehicleInfo = new Label();
            lblTxVehicleInfo = new Label();
            lblHeaderDuration = new Label();
            lblTxDuration = new Label();
            lblHeaderSlot = new Label();
            lblTxSlot = new Label();
            lblHeaderOvertime = new Label();
            lblTxOvertime = new Label();
            grpFeeCalc = new GroupBox();
            lblHeaderStandard = new Label();
            lblFeeStandard = new Label();
            lblHeaderService = new Label();
            lblFeeService = new Label();
            lblHeaderTotal = new Label();
            lblFeeTotal = new Label();
            grpPayments = new GroupBox();
            lblDiscountHeader = new Label();
            cmbDiscount = new ComboBox();
            lblPayAmountHeader = new Label();
            txtPayAmount = new TextBox();
            lblChangeHeader = new Label();
            lblChange = new Label();
            txtReceipt = new TextBox();
            btnProcessPayment = new Button();
            btnGenerateReceipt = new Button();
            btnClearForm = new Button();
            grpRegistration.SuspendLayout();
            grpActions.SuspendLayout();
            grpCurrentTx.SuspendLayout();
            grpFeeCalc.SuspendLayout();
            grpPayments.SuspendLayout();
            SuspendLayout();
            // 
            // grpRegistration
            // 
            grpRegistration.Controls.Add(lblPlate);
            grpRegistration.Controls.Add(txtPlateNumber);
            grpRegistration.Controls.Add(lblVehicleType);
            grpRegistration.Controls.Add(cmbVehicleType);
            grpRegistration.Controls.Add(lblHoursParked);
            grpRegistration.Controls.Add(txtHoursParked);
            grpRegistration.Controls.Add(lblAssignedSlot);
            grpRegistration.Controls.Add(txtAssignedSlot);
            grpRegistration.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            grpRegistration.Location = new Point(10, 10);
            grpRegistration.Name = "grpRegistration";
            grpRegistration.Size = new Size(183, 218);
            grpRegistration.TabIndex = 0;
            grpRegistration.TabStop = false;
            grpRegistration.Text = "Vehicle Registration";
            // 
            // lblPlate
            // 
            lblPlate.AutoSize = true;
            lblPlate.Location = new Point(8, 22);
            lblPlate.Name = "lblPlate";
            lblPlate.Size = new Size(92, 17);
            lblPlate.TabIndex = 0;
            lblPlate.Text = "Plate Number";
            // 
            // txtPlateNumber
            // 
            txtPlateNumber.CharacterCasing = CharacterCasing.Upper;
            txtPlateNumber.Location = new Point(8, 40);
            txtPlateNumber.Name = "txtPlateNumber";
            txtPlateNumber.Size = new Size(165, 25);
            txtPlateNumber.TabIndex = 1;
            // 
            // lblVehicleType
            // 
            lblVehicleType.AutoSize = true;
            lblVehicleType.Location = new Point(8, 70);
            lblVehicleType.Name = "lblVehicleType";
            lblVehicleType.Size = new Size(81, 17);
            lblVehicleType.TabIndex = 2;
            lblVehicleType.Text = "Vehicle Type";
            // 
            // cmbVehicleType
            // 
            cmbVehicleType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehicleType.Location = new Point(8, 88);
            cmbVehicleType.Name = "cmbVehicleType";
            cmbVehicleType.Size = new Size(165, 25);
            cmbVehicleType.TabIndex = 3;
            // 
            // lblHoursParked
            // 
            lblHoursParked.AutoSize = true;
            lblHoursParked.Location = new Point(8, 118);
            lblHoursParked.Name = "lblHoursParked";
            lblHoursParked.Size = new Size(91, 17);
            lblHoursParked.TabIndex = 4;
            lblHoursParked.Text = "Hours Parked";
            // 
            // txtHoursParked
            // 
            txtHoursParked.Location = new Point(8, 136);
            txtHoursParked.Name = "txtHoursParked";
            txtHoursParked.Size = new Size(165, 25);
            txtHoursParked.TabIndex = 5;
            // 
            // lblAssignedSlot
            // 
            lblAssignedSlot.AutoSize = true;
            lblAssignedSlot.Location = new Point(8, 166);
            lblAssignedSlot.Name = "lblAssignedSlot";
            lblAssignedSlot.Size = new Size(90, 17);
            lblAssignedSlot.TabIndex = 6;
            lblAssignedSlot.Text = "Assigned Slot";
            // 
            // txtAssignedSlot
            // 
            txtAssignedSlot.BackColor = SystemColors.Control;
            txtAssignedSlot.Location = new Point(8, 184);
            txtAssignedSlot.Name = "txtAssignedSlot";
            txtAssignedSlot.ReadOnly = true;
            txtAssignedSlot.Size = new Size(165, 25);
            txtAssignedSlot.TabIndex = 7;
            // 
            // grpActions
            // 
            grpActions.Controls.Add(btnRegisterVehicle);
            grpActions.Controls.Add(btnUpdateStatus);
            grpActions.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            grpActions.Location = new Point(10, 236);
            grpActions.Name = "grpActions";
            grpActions.Size = new Size(183, 100);
            grpActions.TabIndex = 1;
            grpActions.TabStop = false;
            grpActions.Text = "Actions";
            // 
            // btnRegisterVehicle
            // 
            btnRegisterVehicle.Location = new Point(8, 22);
            btnRegisterVehicle.Name = "btnRegisterVehicle";
            btnRegisterVehicle.Size = new Size(165, 30);
            btnRegisterVehicle.TabIndex = 0;
            btnRegisterVehicle.Text = "Register Vehicle";
            btnRegisterVehicle.UseVisualStyleBackColor = true;
            btnRegisterVehicle.Click += btnRegisterVehicle_Click;
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.Location = new Point(8, 58);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(165, 30);
            btnUpdateStatus.TabIndex = 1;
            btnUpdateStatus.Text = "Update Status";
            btnUpdateStatus.UseVisualStyleBackColor = true;
            btnUpdateStatus.Click += btnUpdateStatus_Click;
            // 
            // grpParkingStatus
            // 
            grpParkingStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            grpParkingStatus.Location = new Point(200, 10);
            grpParkingStatus.Name = "grpParkingStatus";
            grpParkingStatus.Size = new Size(401, 500);
            grpParkingStatus.TabIndex = 2;
            grpParkingStatus.TabStop = false;
            grpParkingStatus.Text = "Parking Status";
            // 
            // grpCurrentTx
            // 
            grpCurrentTx.Controls.Add(lblHeaderPlate);
            grpCurrentTx.Controls.Add(lblTxPlate);
            grpCurrentTx.Controls.Add(lblHeaderVehicleInfo);
            grpCurrentTx.Controls.Add(lblTxVehicleInfo);
            grpCurrentTx.Controls.Add(lblHeaderDuration);
            grpCurrentTx.Controls.Add(lblTxDuration);
            grpCurrentTx.Controls.Add(lblHeaderSlot);
            grpCurrentTx.Controls.Add(lblTxSlot);
            grpCurrentTx.Controls.Add(lblHeaderOvertime);
            grpCurrentTx.Controls.Add(lblTxOvertime);
            grpCurrentTx.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            grpCurrentTx.Location = new Point(607, 10);
            grpCurrentTx.Name = "grpCurrentTx";
            grpCurrentTx.Size = new Size(178, 158);
            grpCurrentTx.TabIndex = 3;
            grpCurrentTx.TabStop = false;
            grpCurrentTx.Text = "Current Transaction";
            // 
            // lblHeaderPlate
            // 
            lblHeaderPlate.AutoSize = true;
            lblHeaderPlate.Location = new Point(8, 24);
            lblHeaderPlate.Name = "lblHeaderPlate";
            lblHeaderPlate.Size = new Size(92, 17);
            lblHeaderPlate.TabIndex = 0;
            lblHeaderPlate.Text = "Plate Number";
            // 
            // lblTxPlate
            // 
            lblTxPlate.AutoSize = true;
            lblTxPlate.Location = new Point(108, 24);
            lblTxPlate.Name = "lblTxPlate";
            lblTxPlate.Size = new Size(0, 17);
            lblTxPlate.TabIndex = 1;
            // 
            // lblHeaderVehicleInfo
            // 
            lblHeaderVehicleInfo.AutoSize = true;
            lblHeaderVehicleInfo.Location = new Point(8, 46);
            lblHeaderVehicleInfo.Name = "lblHeaderVehicleInfo";
            lblHeaderVehicleInfo.Size = new Size(77, 17);
            lblHeaderVehicleInfo.TabIndex = 2;
            lblHeaderVehicleInfo.Text = "Vehicle Info";
            // 
            // lblTxVehicleInfo
            // 
            lblTxVehicleInfo.AutoSize = true;
            lblTxVehicleInfo.Location = new Point(108, 46);
            lblTxVehicleInfo.Name = "lblTxVehicleInfo";
            lblTxVehicleInfo.Size = new Size(0, 17);
            lblTxVehicleInfo.TabIndex = 3;
            // 
            // lblHeaderDuration
            // 
            lblHeaderDuration.AutoSize = true;
            lblHeaderDuration.Location = new Point(8, 68);
            lblHeaderDuration.Name = "lblHeaderDuration";
            lblHeaderDuration.Size = new Size(61, 17);
            lblHeaderDuration.TabIndex = 4;
            lblHeaderDuration.Text = "Duration";
            // 
            // lblTxDuration
            // 
            lblTxDuration.AutoSize = true;
            lblTxDuration.Location = new Point(108, 68);
            lblTxDuration.Name = "lblTxDuration";
            lblTxDuration.Size = new Size(0, 17);
            lblTxDuration.TabIndex = 5;
            // 
            // lblHeaderSlot
            // 
            lblHeaderSlot.AutoSize = true;
            lblHeaderSlot.Location = new Point(8, 90);
            lblHeaderSlot.Name = "lblHeaderSlot";
            lblHeaderSlot.Size = new Size(31, 17);
            lblHeaderSlot.TabIndex = 6;
            lblHeaderSlot.Text = "Slot";
            // 
            // lblTxSlot
            // 
            lblTxSlot.AutoSize = true;
            lblTxSlot.Location = new Point(108, 90);
            lblTxSlot.Name = "lblTxSlot";
            lblTxSlot.Size = new Size(0, 17);
            lblTxSlot.TabIndex = 7;
            // 
            // lblHeaderOvertime
            // 
            lblHeaderOvertime.AutoSize = true;
            lblHeaderOvertime.Location = new Point(8, 112);
            lblHeaderOvertime.Name = "lblHeaderOvertime";
            lblHeaderOvertime.Size = new Size(89, 17);
            lblHeaderOvertime.TabIndex = 8;
            lblHeaderOvertime.Text = "Overtime Fee";
            // 
            // lblTxOvertime
            // 
            lblTxOvertime.AutoSize = true;
            lblTxOvertime.Location = new Point(108, 112);
            lblTxOvertime.Name = "lblTxOvertime";
            lblTxOvertime.Size = new Size(0, 17);
            lblTxOvertime.TabIndex = 9;
            // 
            // grpFeeCalc
            // 
            grpFeeCalc.Controls.Add(lblHeaderStandard);
            grpFeeCalc.Controls.Add(lblFeeStandard);
            grpFeeCalc.Controls.Add(lblHeaderService);
            grpFeeCalc.Controls.Add(lblFeeService);
            grpFeeCalc.Controls.Add(lblHeaderTotal);
            grpFeeCalc.Controls.Add(lblFeeTotal);
            grpFeeCalc.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            grpFeeCalc.Location = new Point(607, 174);
            grpFeeCalc.Name = "grpFeeCalc";
            grpFeeCalc.Size = new Size(178, 112);
            grpFeeCalc.TabIndex = 4;
            grpFeeCalc.TabStop = false;
            grpFeeCalc.Text = "Fee Calculation";
            // 
            // lblHeaderStandard
            // 
            lblHeaderStandard.AutoSize = true;
            lblHeaderStandard.Location = new Point(8, 24);
            lblHeaderStandard.Name = "lblHeaderStandard";
            lblHeaderStandard.Size = new Size(88, 17);
            lblHeaderStandard.TabIndex = 0;
            lblHeaderStandard.Text = "Standard Fee";
            // 
            // lblFeeStandard
            // 
            lblFeeStandard.AutoSize = true;
            lblFeeStandard.Location = new Point(110, 24);
            lblFeeStandard.Name = "lblFeeStandard";
            lblFeeStandard.Size = new Size(0, 17);
            lblFeeStandard.TabIndex = 1;
            // 
            // lblHeaderService
            // 
            lblHeaderService.AutoSize = true;
            lblHeaderService.Location = new Point(8, 48);
            lblHeaderService.Name = "lblHeaderService";
            lblHeaderService.Size = new Size(98, 17);
            lblHeaderService.TabIndex = 2;
            lblHeaderService.Text = "Service Charge";
            // 
            // lblFeeService
            // 
            lblFeeService.AutoSize = true;
            lblFeeService.Location = new Point(110, 48);
            lblFeeService.Name = "lblFeeService";
            lblFeeService.Size = new Size(0, 17);
            lblFeeService.TabIndex = 3;
            // 
            // lblHeaderTotal
            // 
            lblHeaderTotal.AutoSize = true;
            lblHeaderTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblHeaderTotal.Location = new Point(8, 72);
            lblHeaderTotal.Name = "lblHeaderTotal";
            lblHeaderTotal.Size = new Size(34, 15);
            lblHeaderTotal.TabIndex = 4;
            lblHeaderTotal.Text = "Total";
            // 
            // lblFeeTotal
            // 
            lblFeeTotal.AutoSize = true;
            lblFeeTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblFeeTotal.Location = new Point(110, 72);
            lblFeeTotal.Name = "lblFeeTotal";
            lblFeeTotal.Size = new Size(0, 15);
            lblFeeTotal.TabIndex = 5;
            // 
            // grpPayments
            // 
            grpPayments.Controls.Add(lblDiscountHeader);
            grpPayments.Controls.Add(cmbDiscount);
            grpPayments.Controls.Add(lblPayAmountHeader);
            grpPayments.Controls.Add(txtPayAmount);
            grpPayments.Controls.Add(lblChangeHeader);
            grpPayments.Controls.Add(lblChange);
            grpPayments.Controls.Add(txtReceipt);
            grpPayments.Controls.Add(btnProcessPayment);
            grpPayments.Controls.Add(btnGenerateReceipt);
            grpPayments.Controls.Add(btnClearForm);
            grpPayments.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            grpPayments.Location = new Point(791, 10);
            grpPayments.Name = "grpPayments";
            grpPayments.Size = new Size(242, 500);
            grpPayments.TabIndex = 5;
            grpPayments.TabStop = false;
            grpPayments.Text = "Payments and Receipts";
            // 
            // lblDiscountHeader
            // 
            lblDiscountHeader.AutoSize = true;
            lblDiscountHeader.Location = new Point(8, 28);
            lblDiscountHeader.Name = "lblDiscountHeader";
            lblDiscountHeader.Size = new Size(61, 17);
            lblDiscountHeader.TabIndex = 0;
            lblDiscountHeader.Text = "Discount";
            // 
            // cmbDiscount
            // 
            cmbDiscount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiscount.Location = new Point(96, 25);
            cmbDiscount.Name = "cmbDiscount";
            cmbDiscount.Size = new Size(136, 25);
            cmbDiscount.TabIndex = 1;
            // 
            // lblPayAmountHeader
            // 
            lblPayAmountHeader.AutoSize = true;
            lblPayAmountHeader.Location = new Point(8, 57);
            lblPayAmountHeader.Name = "lblPayAmountHeader";
            lblPayAmountHeader.Size = new Size(84, 17);
            lblPayAmountHeader.TabIndex = 2;
            lblPayAmountHeader.Text = "Pay Amount";
            // 
            // txtPayAmount
            // 
            txtPayAmount.Location = new Point(96, 54);
            txtPayAmount.Name = "txtPayAmount";
            txtPayAmount.Size = new Size(136, 25);
            txtPayAmount.TabIndex = 3;
            // 
            // lblChangeHeader
            // 
            lblChangeHeader.AutoSize = true;
            lblChangeHeader.Location = new Point(8, 86);
            lblChangeHeader.Name = "lblChangeHeader";
            lblChangeHeader.Size = new Size(54, 17);
            lblChangeHeader.TabIndex = 4;
            lblChangeHeader.Text = "Change";
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Location = new Point(96, 86);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(15, 17);
            lblChange.TabIndex = 5;
            lblChange.Text = "0";
            // 
            // txtReceipt
            // 
            txtReceipt.BackColor = SystemColors.ButtonHighlight;
            txtReceipt.Font = new Font("Courier New", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtReceipt.Location = new Point(8, 110);
            txtReceipt.Multiline = true;
            txtReceipt.Name = "txtReceipt";
            txtReceipt.ReadOnly = true;
            txtReceipt.ScrollBars = ScrollBars.Vertical;
            txtReceipt.Size = new Size(224, 228);
            txtReceipt.TabIndex = 6;
            txtReceipt.TextChanged += txtReceipt_TextChanged;
            // 
            // btnProcessPayment
            // 
            btnProcessPayment.Location = new Point(8, 346);
            btnProcessPayment.Name = "btnProcessPayment";
            btnProcessPayment.Size = new Size(224, 32);
            btnProcessPayment.TabIndex = 0;
            btnProcessPayment.Text = "Process Payment";
            btnProcessPayment.UseVisualStyleBackColor = true;
            btnProcessPayment.Click += btnProcessPayment_Click;
            // 
            // btnGenerateReceipt
            // 
            btnGenerateReceipt.Location = new Point(8, 386);
            btnGenerateReceipt.Name = "btnGenerateReceipt";
            btnGenerateReceipt.Size = new Size(224, 32);
            btnGenerateReceipt.TabIndex = 1;
            btnGenerateReceipt.Text = "Generate Receipt";
            btnGenerateReceipt.UseVisualStyleBackColor = true;
            btnGenerateReceipt.Click += btnGenerateReceipt_Click;
            // 
            // btnClearForm
            // 
            btnClearForm.Location = new Point(8, 426);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(224, 32);
            btnClearForm.TabIndex = 2;
            btnClearForm.Text = "Clear Form";
            btnClearForm.UseVisualStyleBackColor = true;
            btnClearForm.Click += btnClearForm_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1045, 520);
            Controls.Add(grpRegistration);
            Controls.Add(grpActions);
            Controls.Add(grpParkingStatus);
            Controls.Add(grpCurrentTx);
            Controls.Add(grpFeeCalc);
            Controls.Add(grpPayments);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Smart Parking Management System";
            grpRegistration.ResumeLayout(false);
            grpRegistration.PerformLayout();
            grpActions.ResumeLayout(false);
            grpCurrentTx.ResumeLayout(false);
            grpCurrentTx.PerformLayout();
            grpFeeCalc.ResumeLayout(false);
            grpFeeCalc.PerformLayout();
            grpPayments.ResumeLayout(false);
            grpPayments.PerformLayout();
            ResumeLayout(false);
        }

        private GroupBox grpRegistration;
        private Label    lblPlate;
        private TextBox  txtPlateNumber;
        private Label    lblVehicleType;
        private ComboBox cmbVehicleType;
        private Label    lblHoursParked;
        private TextBox  txtHoursParked;
        private Label    lblAssignedSlot;
        private TextBox  txtAssignedSlot;
        private GroupBox grpActions;
        private Button   btnRegisterVehicle;
        private Button   btnUpdateStatus;
        private GroupBox grpParkingStatus;
        private GroupBox grpCurrentTx;
        private Label    lblHeaderPlate;
        private Label    lblTxPlate;
        private Label    lblHeaderVehicleInfo;
        private Label    lblTxVehicleInfo;
        private Label    lblHeaderDuration;
        private Label    lblTxDuration;
        private Label    lblHeaderSlot;
        private Label    lblTxSlot;
        private Label    lblHeaderOvertime;
        private Label    lblTxOvertime;
        private GroupBox grpFeeCalc;
        private Label    lblHeaderStandard;
        private Label    lblFeeStandard;
        private Label    lblHeaderService;
        private Label    lblFeeService;
        private Label    lblHeaderTotal;
        private Label    lblFeeTotal;
        private GroupBox grpPayments;
        private Label    lblDiscountHeader;
        private ComboBox cmbDiscount;
        private Label    lblPayAmountHeader;
        private TextBox  txtPayAmount;
        private Label    lblChangeHeader;
        private Label    lblChange;
        private TextBox  txtReceipt;
        private Button   btnProcessPayment;
        private Button   btnGenerateReceipt;
        private Button   btnClearForm;
    }
}
