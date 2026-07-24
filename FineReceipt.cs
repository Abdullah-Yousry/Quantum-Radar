using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantum_Radar
{
    public class FineReceipt
    {
        public string PlateNumber { get; }
        public decimal TotalAmount { get; private set; }
        private List<Violation> Violations { get; set; } = new List<Violation>();
        public FineReceipt(string PlateNumber)
        {
            this.PlateNumber = PlateNumber;
        }
        public void AddViolation(Violation violation)
        {
            if(Violations != null)
            {
                Violations.Add(violation);
                TotalAmount += violation.FineAmount;
            }
        }
        public void PrintReceipt()
        {
            Console.WriteLine($"Traffic fine for car {PlateNumber}");
            Console.WriteLine($"Total amount: {TotalAmount} EGP");
            Console.WriteLine("Violations:");
            foreach (var v in Violations)
            {
                Console.WriteLine($"- {v.Description} : {v.FineAmount} EGP");
            }
        }
    }
}
