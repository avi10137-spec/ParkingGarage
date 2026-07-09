using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarage.ParkingPlace
{
    class ParkingPlace
    {
        private int _Id { get; set; }
        private bool _Isfree { get; set; }


        public ParkingPlace(int id, bool isfree = true)
        {
            _Id = id;
            _Isfree = isfree;
        }
        public void Deactive()
        {
            _Isfree = false;
        }
        public void Active()
        {
            _Isfree = true;
        }
    }
}