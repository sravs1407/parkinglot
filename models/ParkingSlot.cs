namespace ParkingLot
{
    public class ParkingSlot
    {
        public int SlotNumber{get;}
        public VehicleType SlotType{get;}
        public bool IsOccupied{get;private set;}
        public ParkingSlot(int slotNumber,VehicleType slotType)
        {
            this.SlotNumber =slotNumber;
            this.SlotType = slotType;
            this.IsOccupied = false;
        }
        public void Occupy()=> IsOccupied = true;
        public void Free()=>IsOccupied=false;
    }
}