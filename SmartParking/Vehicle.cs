namespace SmartParking
{
    public class Vehicle
    {
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public int HoursParked { get; set; }
        public string AssignedSlot { get; set; }

        public Vehicle(string plateNumber, string vehicleType, int hoursParked, string assignedSlot)
        {
            PlateNumber = plateNumber;
            VehicleType = vehicleType;
            HoursParked = hoursParked;
            AssignedSlot = assignedSlot;
        }

        private decimal GetHourlyRate() => VehicleType switch
        {
            "Car"  => 50m,
            "Van"  => 70m,
            _  => 30m
        };

        public decimal ComputeStandardFee() => HoursParked * GetHourlyRate();

        public decimal ComputeOvertimeFee()
        {
            if (HoursParked <= 8) return 0m;
            return (HoursParked - 8) * GetHourlyRate() * 0.5m;
        }

        public decimal ComputeServiceCharge() => 20m;

        public decimal ComputeTotal() =>
            ComputeStandardFee() + ComputeOvertimeFee() + ComputeServiceCharge();

        public decimal ApplyDiscount(decimal total, string discountType) => discountType switch
        {
            "Senior Citizen" => total * 0.80m,
            "Employee"       => total * 0.90m,
            _  => total
        };
    }
}
