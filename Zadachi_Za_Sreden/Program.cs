namespace Zadachi_Za_Sreden
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1wa задача
            Console.WriteLine("Въведете страната а:");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Въведете страна b: ");
            double b = double.Parse(Console.ReadLine());
            Console.Write("Въведете страна c: ");
            double c = double.Parse(Console.ReadLine());

            if (a + b > c && a + c > b && b + c > a)
            {
                double P = a + b + c;
                double p = P / 2;
                double S = Math.Sqrt(p * (p - a) * (p - b) * (p - c));

                Console.WriteLine($"Периметър P = {P:F2}");
                Console.WriteLine($"Лице S = {S:F2}");
            }
            else
            {
                Console.WriteLine("Триъгълник с тези страни не съществува!");
            }
        }
    }
}