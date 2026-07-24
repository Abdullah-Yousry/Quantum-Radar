
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantum_Radar
{
    public interface IRule
    {
        public string RuleName { get; }
        Violation Evaluate (Vehicle vehicle);
    }
}
