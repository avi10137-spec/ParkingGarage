using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarage.Vehicle
{
    class CarRegular : Vehicle,IPreOrder,ILogger
    {
        private bool _ispreOrder { get; set; }
        public CarRegular(int id,double startParking, int price = 15) : base(id, startParking,price)
        {
          
        }
        public void PreOrder()
        {
            _ispreOrder = true;
        }
        public void AddLog(string massage)
        {
            Console.WriteLine($"the {massage} create in succesfuli");
        }
    }
}
