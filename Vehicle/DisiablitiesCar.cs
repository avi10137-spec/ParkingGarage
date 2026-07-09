using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarage.Vehicle
{
     class DisiablitiesCar : Vehicle,IPreOrder,ILogger
    {   
        private bool _isPreOrder { get; set; }
        public DisiablitiesCar(int id,double startParking, int price = 5) : base(id,startParking, price)
        {

        }
        public void PreOrder ()
        {
            _isPreOrder = true;
        }
        public void AddLog(string massage)
        {
            Console.WriteLine($"the {massage}  create in succesfuli");
        }
    }
  
}
