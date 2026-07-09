using System;


namespace ParkingGarage.Vehicle
{
    interface IPreOrder { public void PreOrder(); }
    interface ILogger { public void AddLog(string massage); }
     class Vehicle
    {
        private  int _Id { get; set; }
        private int _Price { get; set; }
        private double _startParking { get; set; }
        private double _endParking { get; set; }
        private int _netoPay { get; set; }
        public Vehicle (int id ,double startParking, int price)
        {
            _Id = id;
            _Price = price;
            _startParking = startParking;
           
        }
        
        public void EndParking(double houre)
        {
            _endParking = houre;
        }
        public void NetoPay(double _startParking,double _endParking,int _price)
        {   
            if (_endParking < _startParking)
            {
                throw new ArgumentException("invalid data");
            }
            double TimeNeto = _endParking - _startParking;
            if ((int)TimeNeto == TimeNeto)
            {
                _netoPay = (int)TimeNeto * _price;
            }
            _netoPay = ((int)TimeNeto + 1) * _price;

        }
    }
}
