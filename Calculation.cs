using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Virtual_Override_Abstract
{
    public class Calculation
    {
        public double Calculator(int a, int b, string op)
        {
        if (op == "+") return a + b;
        if (op == "-") return a - b;
        if (op == "*") return a* b;
        if (op == "/") return a / b;
        return 0; 
        }
    }
}
