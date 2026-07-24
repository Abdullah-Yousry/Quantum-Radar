using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantum_Radar
{
    public enum CarType
    {
        Private,
        Truck,
        Bus
    }
    public class Vehicle
    {
        public string PlateNumber { get; private set; }
        public DateTime Date { get; private set; }
        public int Speed { get; private set; }
        public CarType Type { get; private set; }
        public bool IsSeatbeltFastened { get; private set; }
        public Vehicle(string plateNumber, DateTime date, int speed, CarType type, bool isSeatbeltFastened)
        {
            PlateNumber = plateNumber;
            Date = date;
            Speed = speed;
            Type = type;
            IsSeatbeltFastened = isSeatbeltFastened;
        }

    }
}
