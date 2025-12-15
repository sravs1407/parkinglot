
namespace ParkingLot
{
    public class ParkingLotConsoleApp
    {
        public void Run(){
        Console.WriteLine(Constants.AppTitle);
        Console.WriteLine(Constants.InitMessage);
        Console.Write(Constants.TwoWheelerPrompt);

        int twoWheelerSlots = int.Parse(Console.ReadLine());

        Console.Write(Constants.FourWheelerPrompt);
        int fourWheelerslots = int.Parse(Console.ReadLine());

        Console.Write(Constants.HeavyVehiclePrompt);
        int heavySlots = int.Parse(Console.ReadLine());

        var parkingLot = new ParkingLot(twoWheelerSlots, fourWheelerslots, heavySlots);
        while (true)
            {
                Console.WriteLine(Constants.MenuHeader);
            Console.WriteLine(Constants.OptionPark);
            Console.WriteLine(Constants.OptionUnpark);
            Console.WriteLine(Constants.OptionView);
            Console.WriteLine(Constants.OptionExit);

            Console.Write(Constants.EnterChoice);
            int choice = int.Parse(Console.ReadLine());
                        switch (choice)
            {
                case 1:
                    Console.Write(Constants.VehicleNumberPrompt);
                    int number = int.Parse(Console.ReadLine());

                    Console.WriteLine(Constants.VehicleTypePrompt);
                    VehicleType type = (VehicleType)int.Parse(Console.ReadLine());

                    var vehicle = new Vehicle(number, type);
                    var ticket = parkingLot.ParkVehicle(vehicle);

                    if (ticket != null)
                        Console.WriteLine(
                            $"{Constants.TicketIssued} | Slot: {ticket.SlotNumber} | InTime: {ticket.InTime}"
                        );
                    break;

                case 2:
                    Console.Write(Constants.VehicleNumberPrompt);
                    parkingLot.UnparkVehicle(int.Parse(Console.ReadLine()));
                    break;
                  case 3:
                    parkingLot.ShowOccupancy();
                    break;

                case 4:
                    return;
                
            }
            

        }
    }
    }
}