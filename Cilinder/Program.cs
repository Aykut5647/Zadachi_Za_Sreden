namespace Cilinder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //2ра задача
            Console.Write("Въведете радиуса r: ");
            double r = double.Parse(Console.ReadLine());

            Console.Write("Въведете височината h: ");
            double h = double.Parse(Console.ReadLine());

            double pi = 3.14159;

            double V =  pi * r * r * h;
            double S = 2 * pi * r * h;

            Console.WriteLine($"Обем (V) = {V:F2}");
            Console.WriteLine($"Пълна повърхнина (S) = {S:F2}");
        }
    }
}
