namespace Sedma_Zadacha
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //7ма задача
            int[] numbers = new int[20];
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write("Въведете числа: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }
            int count = 0;
            int sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == 0)
                {
                    count++;
                }
                else
                {
                    sum = sum + numbers[i];
                }
            }
            Console.WriteLine($"Сумата на ненулевите числа е {sum}");
            Console.WriteLine($"Броя на нулите са {count}");
        }
    }
}
