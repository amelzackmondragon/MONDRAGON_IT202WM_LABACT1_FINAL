using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartParking
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, Vehicle> occupiedSlots = new();
        private string selectedSlot = string.Empty;

        public Form1()
        {
            InitializeComponent();
            InitializeDropdowns();
            CreateParkingGrid();
        }
        private void InitializeDropdowns()
        {
            cmbVehicleType.Items.AddRange(new string[] {"Car","Motorcycle","Van"});
            cmbVehicleType.SelectedIndex = 1;
            cmbDiscount.Items.AddRange(new string[] {"None","Senior Citizen","Employee"});
            cmbDiscount.SelectedIndex = 0;
        }
        private void CreateParkingGrid()
        {
            string[] rows = { "A", "B", "C", "D", "E", "F", "G" };
            int btnW = 55;
            int btnH = 30;
            int startX = 25;
            int startY = 30;
            int spacingX = 75;
            int spacingY = 50;
            for (int r = 0; r < rows.Length; r++)
            {
                for (int c = 1; c <= 5; c++)
                {
                    string slot = rows[r] + c;
                    Button btn = new() {
                        Name = "btnSlot" + slot,
                        Text = slot,
                        Tag = slot,
                        Size = new Size(btnW, btnH),
                        Location = new Point(startX + (c - 1) * spacingX, startY + r * spacingY),
                        BackColor = Color.Lime,
                        ForeColor = Color.Black,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Arial", 8.5f, FontStyle.Bold),
                        Cursor = Cursors.Hand };
                    btn.FlatAppearance.BorderColor = Color.DarkGreen;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.Click += SlotButton_Click;
                    grpParkingStatus.Controls.Add(btn);
                }
            }
        }

        private void SlotButton_Click(object? sender, EventArgs e)
        {
            Button btn = (Button)sender!;
            selectedSlot = btn.Tag!.ToString()!;
            txtAssignedSlot.Text = selectedSlot;
            if (occupiedSlots.TryGetValue(selectedSlot, out Vehicle? v))
            {
                txtPlateNumber.Text = v.PlateNumber;
                cmbVehicleType.SelectedItem = v.VehicleType;
                txtHoursParked.Text = v.HoursParked.ToString();
                UpdateTransactionDisplay(v);
            }
        }
        private void btnRegisterVehicle_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlateNumber.Text) ||
                string.IsNullOrWhiteSpace(txtHoursParked.Text) ||
                string.IsNullOrWhiteSpace(selectedSlot))
            {
                MessageBox.Show("Fill all fields and select slot",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtHoursParked.Text, out int hours) || hours <= 0)
            {
                MessageBox.Show("Enter valid number of hours",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (occupiedSlots.ContainsKey(selectedSlot))
            {
                MessageBox.Show("Slot already occupied",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Vehicle vehicle = new(
                txtPlateNumber.Text.Trim().ToUpper(),
                cmbVehicleType.SelectedItem!.ToString()!,
                hours,
                selectedSlot
            );
            occupiedSlots[selectedSlot] = vehicle;
            SetSlotOccupied(selectedSlot, vehicle.PlateNumber);
            UpdateTransactionDisplay(vehicle);
            MessageBox.Show($"Vehicle {vehicle.PlateNumber} registered sa slot {selectedSlot}.",
                "Registered", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdateStatus_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedSlot) || !occupiedSlots.ContainsKey(selectedSlot))
            {
                MessageBox.Show("Select occupied slot to clear",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            occupiedSlots.Remove(selectedSlot);
            SetSlotAvailable(selectedSlot);
            ClearForm();
            MessageBox.Show("Slot cleared", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnProcessPayment_Click(object? sender, EventArgs e)
        {
            if (!TryGetActiveVehicle(out Vehicle? v)) return;

            string discount = cmbDiscount.SelectedItem!.ToString()!;
            decimal total = v!.ComputeTotal();
            decimal amountDue = v.ApplyDiscount(total, discount);

            if (!decimal.TryParse(txtPayAmount.Text, out decimal pay) || pay < amountDue)
            {
                MessageBox.Show($"please look at the total you need atleast P{amountDue:0.##} more",
                    "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal change = pay - amountDue;
            lblChange.Text = change.ToString("0.##");
            MessageBox.Show($"Payment successful\nChange: P{change:0.##}",
                "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGenerateReceipt_Click(object? sender, EventArgs e)
        {
            if (!TryGetActiveVehicle(out Vehicle? v)) return;

            string discount = cmbDiscount.SelectedItem!.ToString()!;
            decimal total = v!.ComputeTotal();
            decimal amountDue = v.ApplyDiscount(total, discount);
            decimal discountAmt = total - amountDue;

            StringBuilder sb = new();
            sb.AppendLine("==== PARKING RECEIPT ====");
            sb.AppendLine($"Date  : {DateTime.Now:MM/dd/yyyy HH:mm}");
            sb.AppendLine($"Plate : {v.PlateNumber}");
            sb.AppendLine($"Type  : {v.VehicleType}");
            sb.AppendLine($"Slot  : {v.AssignedSlot}");
            sb.AppendLine($"Hours : {v.HoursParked} hrs");
            sb.AppendLine("-------------------------");
            sb.AppendLine($"Std Fee    P{v.ComputeStandardFee(),8:0.##}");
            sb.AppendLine($"Overtime   P{v.ComputeOvertimeFee(),8:0.##}");
            sb.AppendLine($"Service    P{v.ComputeServiceCharge(),8:0.##}");
            sb.AppendLine($"Gross      P{total,8:0.##}");
            sb.AppendLine($"Discount   P{discountAmt,8:0.##}");
            sb.AppendLine($"TOTAL DUE  P{amountDue,8:0.##}");
            sb.AppendLine("=========================");
            txtReceipt.Text = sb.ToString();
        }
        private void btnClearForm_Click(object? sender, EventArgs e) => ClearForm();

        private void UpdateTransactionDisplay(Vehicle v)
        {
            lblTxPlate.Text = v.PlateNumber;
            lblTxVehicleInfo.Text = v.VehicleType;
            lblTxDuration.Text = v.HoursParked + " hrs";
            lblTxSlot.Text = v.AssignedSlot;
            lblTxOvertime.Text = "P" + v.ComputeOvertimeFee().ToString("0.##");
            lblFeeStandard.Text = "P" + v.ComputeStandardFee().ToString("0.##");
            lblFeeService.Text = "P" + v.ComputeServiceCharge().ToString("0.##");
            lblFeeTotal.Text = "P" + v.ComputeTotal().ToString("0.##");
        }

        private void ClearTransactionDisplay()
        {
            lblTxPlate.Text = string.Empty;
            lblTxVehicleInfo.Text = string.Empty;
            lblTxDuration.Text = string.Empty;
            lblTxSlot.Text = string.Empty;
            lblTxOvertime.Text = string.Empty;
            lblFeeStandard.Text = string.Empty;
            lblFeeService.Text = string.Empty;
            lblFeeTotal.Text = string.Empty;
        }

        private void ClearForm()
        {
            txtPlateNumber.Text = string.Empty;
            txtHoursParked.Text = string.Empty;
            txtAssignedSlot.Text = string.Empty;
            txtPayAmount.Text = string.Empty;
            txtReceipt.Text = string.Empty;
            cmbVehicleType.SelectedIndex = 0;
            cmbDiscount.SelectedIndex = 0;
            lblChange.Text = "0";
            selectedSlot = string.Empty;
            ClearTransactionDisplay();
        }

        private void SetSlotOccupied(string slot, string plateNumber)
        {
            Button? btn = FindSlotButton(slot);
            if (btn == null) return;
            btn.BackColor = Color.Red;
            btn.ForeColor = Color.White;
            btn.Text = plateNumber.Length > 5 ? plateNumber[..5] : plateNumber;
            btn.FlatAppearance.BorderColor = Color.DarkRed;
        }

        private void SetSlotAvailable(string slot)
        {
            Button? btn = FindSlotButton(slot);
            if (btn == null) return;
            btn.BackColor = Color.Lime;
            btn.ForeColor = Color.Black;
            btn.Text = btn.Tag!.ToString()!;
            btn.FlatAppearance.BorderColor = Color.DarkGreen;
        }

        private Button? FindSlotButton(string slot)
        {
            foreach (Control c in grpParkingStatus.Controls)
                if (c is Button b && b.Tag?.ToString() == slot)
                    return b;
            return null;
        }

        private bool TryGetActiveVehicle(out Vehicle? vehicle)
        {
            vehicle = null;
            if (string.IsNullOrWhiteSpace(selectedSlot) ||
                !occupiedSlots.TryGetValue(selectedSlot, out vehicle))
            {
                MessageBox.Show("No vehicle slot",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }
        private void txtReceipt_TextChanged(object? sender, EventArgs e)
        {

        }
    }
}
