namespace ParkingLot
{
    public class ParkingLot
    {
        private readonly List<ParkingSlot> parkingSlots= new();
        private readonly Dictionary<int,ParkingTicket> activeTickets = new();

        public ParkingLot(int twoWheeler, int fourWheeler,int heavy)
        {
            int slot = 1;
            for (int i = 0; i < twoWheeler; i++)
            {
                parkingSlots.Add(new ParkingSlot(slot++,VehicleType.TwoWheeler));
            }
             for (int i = 0; i < fourWheeler; i++)
            {
                parkingSlots.Add(new ParkingSlot(slot++,VehicleType.FourWheeler));
            }
             for (int i = 0; i < heavy; i++)
            {
                parkingSlots.Add(new ParkingSlot(slot++,VehicleType.Heavy));
            }
            
        }
        public ParkingTicket? ParkVehicle(Vehicle vehicle)
        {
            var slot = parkingSlots.FirstOrDefault(s=> s.SlotType == vehicle.Type && s.IsOccupied == false);
            if(slot == null)
            {
                Console.WriteLine("No availble slots for this vehicle type");
                return null;
            }
            slot.Occupy();
            var ticket = new ParkingTicket(vehicle.VehicleNumber,slot.SlotNumber);
            activeTickets[vehicle.VehicleNumber] = ticket;
            return ticket;

        }
        public void UnparkVehicle(int vehicleNumber)
        {
            if (activeTickets.ContainsKey(vehicleNumber))
            {
                Console.WriteLine("Vehicle not found.");
                return;
            }
            var ticket = activeTickets[vehicleNumber];
            ticket.CloseTicket();
            var slot = parkingSlots.First(s=>s.SlotNumber == ticket.SlotNumber);
            slot.Free();
            Console.WriteLine($"Vehicle {vehicleNumber} un-parked.");
        }
        public void ShowOccupancy()
        {
            Console.WriteLine("\nParking Lot Status:");
            foreach (var group in parkingSlots.GroupBy(s => s.SlotType))
            {
                int occupied = group.Count(s => s.IsOccupied);
                Console.WriteLine($"{group.Key}: {occupied}/{group.Count()} occupied");
            }
        }
    }
}