namespace ParkingLot
{
    public class Vehicle
    {
        public int VehicleNumber {get;}
        public VehicleType Type{get;}
        public Vehicle(int vehicleNumber,VehicleType type)
        {
            this.VehicleNumber = vehicleNumber;
            this.Type = type;
        }
    }
}