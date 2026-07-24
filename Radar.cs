using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantum_Radar
{
    public class Radar
    {
        private readonly List<IRule> _rules;
        private readonly Dictionary<string,int> _ruleBreakCount = new Dictionary<string, int>();
        public IReadOnlyDictionary<string, int> RuleBreakCount => _ruleBreakCount;
        private readonly List<FineReceipt> FineReceiptHistory = new List<FineReceipt>();
        public Radar(List<IRule> rules)
        {
            _rules = rules;
        }
        public void VehiclePassed(Vehicle vehicle) 
        {
            if (vehicle != null)
            {
                
                FineReceipt fineReceipt = new FineReceipt(vehicle.PlateNumber);
                foreach (var rule in _rules)
                {
                    Violation violation = rule.Evaluate(vehicle);
                    if(violation != null)
                    {
                        if (!_ruleBreakCount.ContainsKey(rule.RuleName))
                        {
                            _ruleBreakCount[rule.RuleName] = 0;
                        }
                        _ruleBreakCount[rule.RuleName]++;
                        fineReceipt.AddViolation(violation);
                    }
                }
                if(fineReceipt.TotalAmount > 0)
                {
                    FineReceiptHistory.Add(fineReceipt);
                    fineReceipt.PrintReceipt();
                }
            }
        }
        public List<(string PlateNumber, decimal TotalAmount)> GetAllFines()
        {
            return FineReceiptHistory.GroupBy(receipt => receipt.PlateNumber, (key, group) => 
            (
                PlateNumber : key,
                TotalAmount : group.Sum(g => g.TotalAmount)
            )).ToList();
        }

        public void PrintAllFines()
        {
            foreach(var fine in GetAllFines())
            {
                Console.WriteLine($"{fine.PlateNumber} : {fine.TotalAmount}");
            }
        }
        public void PrintCountOfEachviolated()
        {
            foreach(var q in RuleBreakCount)
            {
                Console.WriteLine($"{q.Key} : {q.Value}");
            }
        }
    }
}
