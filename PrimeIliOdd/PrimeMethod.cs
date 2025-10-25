using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeIliOdd
{
    public class PrimeMethod
    {
        public bool IsPrime(int number)
        {
            if (number < 0) number = -number;
            for (int i = 2; i < number; i++)
            {
                if (number % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        public bool IsOdd(int number)
        {
            return number % 2 != 0;
        }
    }
}
