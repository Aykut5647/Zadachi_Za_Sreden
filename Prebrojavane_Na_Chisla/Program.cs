namespace Prebrojavane_Na_Chisla
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задача 8ма
            int totalCount = 0;       
            int negativeCount = 0;    

            while (true)
            {
                Console.Write("Въведете число (0 за край): ");
                int number = int.Parse(Console.ReadLine());

                if (number == 0) break; 

                totalCount++;

                if (number < 0)
                {
                    negativeCount++;
                }
            }

            Console.WriteLine($"\nОбщо въведени числа: {totalCount}");
            Console.WriteLine($"Отрицателни числа: {negativeCount}");
        }
    }
}
