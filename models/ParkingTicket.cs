namespace ParkingLot
{
    public class ParkingTicket
    {
        public int VehicleNumber{get;}
        public int SlotNumber{get;}
        public DateTime InTime{get;}
        public DateTime? OutTime{get;private set;}
        public ParkingTicket(int vehicleNumber,int slotNumber)
        {
            this.VehicleNumber = vehicleNumber;
            this.SlotNumber = slotNumber;
            this.InTime = DateTime.Now;
        }
        public void CloseTicket()=> this.OutTime = DateTime.Now;
    }
}