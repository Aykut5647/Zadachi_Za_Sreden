namespace Edinadeseta_Zadacha
{
    internal class Program
    {
        static int FindMinIndex(double[] arr, int count)
        {
            int minIndex = 0;
            for (int i = 1; i < count; i++)
            {
                if (arr[i] < arr[minIndex])
                {
                    minIndex = i;
                }
            }
            return minIndex;
        }
        static void Main(string[] args)
        {
            // 11та задача
            double[] numbers = new double[20];
            int count = 0;

            Console.WriteLine("Въвеждайте максимум 20 числа (0 за край):");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write($"Число {i + 1}: ");
                if (double.TryParse(Console.ReadLine(), out double input))
                {
                    if (input == 0)
                        break;

                    numbers[i] = input;
                    count++;
                }
                else
                {
                    Console.WriteLine("Невалидно число, опитайте пак.");
                    i--; // да се повтори този индекс
                }
            }

            int emptyElements = numbers.Length - count;
            Console.WriteLine($"\nБрой празни елементи: {emptyElements}");

            if (count > 0)
            {
                int minIndex = FindMinIndex(numbers, count);
                Console.WriteLine($"Най-малкото число е {numbers[minIndex]} и се намира на индекс {minIndex}");
            }
            else
            {
                Console.WriteLine("Не са въведени числа.");
            }
        }
    
    }
}
