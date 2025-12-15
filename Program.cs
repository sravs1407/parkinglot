using System;
using System.Collections.Generic;

namespace ParkingLot
{
    class Program
    {
        static List<Employee> employees = new List<Employee>();

        static void Main(string[] args)
        {

            var app = new ParkingLotConsoleApp();
             app.Run();
        }
    }



}