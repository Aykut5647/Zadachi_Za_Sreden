namespace Aritmetichna_progresija
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //6та задача
            Console.Write("Въведете първи член (a1): ");
            double a1 = double.Parse(Console.ReadLine());

            Console.Write("Въведете разлика (d): ");
            double d = double.Parse(Console.ReadLine());

            Console.Write("Въведете броя на елементите (N): ");
            int N = int.Parse(Console.ReadLine());


            double[] sequence = new double[N];
            double sum = 0;

            for (int i = 0; i < N; i++)
            {
                sequence[i] = a1 + i * d;
                sum += sequence[i];
            }


            Console.WriteLine("Редицата е:");
            for (int i = 0; i < N; i++)
            {
                Console.Write(sequence[i]);
                if (i < N - 1) Console.Write(", ");
            }
            Console.WriteLine();


            Console.WriteLine($"Sn = {sum}");


            double middle;
            if (N % 2 == 1)
            {
                middle = sequence[N / 2];
            }
            else
            {
                middle = (sequence[N / 2 - 1] + sequence[N / 2]) / 2;
            }

            Console.WriteLine($"Среден член: {middle}");
        }
    }
}
