namespace ParkingLot
{
    public static class Constants
    {
        public const string AppTitle = "===== Parking Lot Simulation =====";

        public const string InitMessage = "Initialize Parking Lot";

        public const string TwoWheelerPrompt = "2-Wheeler slots: ";
        public const string FourWheelerPrompt = "4-Wheeler slots: ";
        public const string HeavyVehiclePrompt = "Heavy Vehicle slots: ";

        public const string MenuHeader = "\nChoose an option:";
        public const string OptionPark = "1. Park Vehicle";
        public const string OptionUnpark = "2. Unpark Vehicle";
        public const string OptionView = "3. View Occupancy";
        public const string OptionExit = "4. Exit";

        public const string EnterChoice = "Enter your choice: ";

        public const string VehicleNumberPrompt = "Vehicle Number: ";
        public const string VehicleTypePrompt =
            "Vehicle Type (0 = Two Wheeler, 1 = Four Wheeler, 2 = Heavy): ";

        public const string TicketIssued = "Ticket Issued";
        public const string NoSlotAvailable = "No available slot for this vehicle type.";
        public const string VehicleNotFound = "Vehicle not found.";
    }
}
