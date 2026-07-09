using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarage.Vehicle
{
     class Motorcycle : Vehicle,ILogger
    {
        public Motorcycle(int id,double startParking,int price = 8) :base (id,startParking, price)
        {

        }
        public void AddLog(string masssege)
        {
            Console.WriteLine($"the {masssege} create in succesfuli");
        }
    }
  
}
