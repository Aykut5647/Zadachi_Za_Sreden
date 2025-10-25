using System;

namespace OtpechatvaneIPodrejdane
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //4тa задача
            Console.Write("Въведете трицифрено число: ");
            int number= int.Parse(Console.ReadLine());
            if (number < 100 || number > 999)
            {
                Console.WriteLine("Числото не е трицифрено.");
                return;
            }

            if (number >= 100 || number <= 999)
            {
                int a = number / 100;
                int b = (number / 10) % 10;
                int c = number % 10;
                Console.WriteLine($"{a}<{b}<{c}");
            }
        }
    }
}
