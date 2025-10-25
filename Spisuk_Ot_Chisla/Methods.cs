using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spisuk_Ot_Chisla
{
    public static class Methods
    {
        public static int Sum(List<int> numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
                sum += num;
            return sum;
        }

        public static int Product(List<int> numbers)
        {
            int product = 1;
            foreach (int num in numbers)
            {
                product *= num;
            }
            return product;
        }
        public static List<int> Primes(List<int> numbers)
        {
            List<int> primes = new List<int>();
            foreach (int num in numbers)
            {
                if (IsPrime(num))
                    primes.Add(num);
            }
            return primes;
        }
        public static bool IsPrime(int number)
        {
            if (number < 0) number = -number;
            for (int delitel = 2; delitel < number; delitel++)
            {
                if (number % delitel == 0)
                {
                    return false;
                }
            }
            return true;          
        }
    }
}

