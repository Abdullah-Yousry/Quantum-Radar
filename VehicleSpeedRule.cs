using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantum_Radar
{
    public class VehicleSpeedRule : IRule
    {
        private readonly CarType _carType;
        private readonly int _maxSpeed;
        private readonly decimal _amount;
        public string RuleName {  get; }
        public VehicleSpeedRule(CarType carType, int maxSpeed, decimal amount)
        {
            _carType = carType;
            _maxSpeed = maxSpeed;
            _amount = amount;
            RuleName = $"{_carType.ToString()} Speed Limit";
        }
        public Violation Evaluate(Vehicle vehicle)
        {
            if (vehicle != null && vehicle.Type == _carType && vehicle.Speed > _maxSpeed)
            {
                return new Violation
                {
                    Description = $"Speed of {vehicle.Speed} exceeded max allowed {_maxSpeed}",
                    FineAmount = _amount,
                };
            }
            return null;
        }
    }
}
