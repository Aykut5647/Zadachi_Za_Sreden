using System.IO;

namespace PrimeIliOdd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задача 5
            PrimeMethod utils = new PrimeMethod();

            List<int> primes = new List<int>();
            List<int> evens = new List<int>();

            Console.WriteLine("Въведете числа, разделени с интервал:");
            string input = Console.ReadLine();
            string[] numbersStr = input.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var numStr in numbersStr)
            {
                if (int.TryParse(numStr, out int num))
                {
                    // Проверка за просто
                    if (utils.IsPrime(num))
                    {
                        Console.WriteLine($"Числото {num} е просто");
                        primes.Add(num);
                    }
                    else
                    {
                        Console.WriteLine($"Числото {num} НЕ е просто");
                    }

                   
                    if (utils.IsOdd(num))
                    {
                        Console.WriteLine($"Числото {num} е четно");
                        evens.Add(num);
                    }
                    else
                    {
                        Console.WriteLine($"Числото {num} НЕ е четно");
                    }

                    Console.WriteLine(); 
                }
                else
                {
                    Console.WriteLine($"'{numStr}' не е валидно число!");
                }
            }

            
            Console.WriteLine("Списък на простите числа:");
            Console.WriteLine(string.Join(", ", primes));

            Console.WriteLine("Списък на четните числа:");
            Console.WriteLine(string.Join(", ", evens));
        }
    }
}
