namespace Spisuk_Ot_Chisla
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задача 9та
            Console.Write("Въведи число a: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Въведи число b: ");
            int b = int.Parse(Console.ReadLine());

            List<int> numbers = new List<int>();

            if (a <= b)
            {
                for (int i = a; i <= b; i++)
                    numbers.Add(i);
            }
            else
            {
                for (int i = a; i >= b; i--)
                    numbers.Add(i);
            }

            Console.WriteLine("Сумата на числата: " + Methods.Sum(numbers));
            Console.WriteLine("Произведението на числата: " + Methods.Product(numbers));

            Console.WriteLine("Прости числа в диапазона:");
            foreach (int num in Methods.Primes(numbers))
            {
                Console.Write(num + " ");
            }
        }
    }
}
