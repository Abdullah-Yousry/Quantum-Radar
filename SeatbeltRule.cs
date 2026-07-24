using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantum_Radar
{
    public class SeatbeltRule : IRule
    {
        public decimal Amount { get; private set; }
        public SeatbeltRule(decimal amount)
        {
            Amount = amount;
        }
        public string RuleName => "Seatbelt Unfastened";

        public Violation Evaluate(Vehicle vehicle)
        {
            if(vehicle != null && !vehicle.IsSeatbeltFastened)
            {
                return new Violation
                {
                    Description = "Seatbelt not fastned",
                    FineAmount = Amount
                };
            }
            return null;
        }
    }
}
