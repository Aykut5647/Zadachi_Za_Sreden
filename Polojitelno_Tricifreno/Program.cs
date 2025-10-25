namespace Polojitelno_Tricifreno
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //3та задача

            //Console.Write("Въведете положително трицифрено число:");
            //int number = int.Parse(Console.ReadLine());

            // int hundreds = number / 100;
            //  int tens = (number / 10) % 10;
            // int ones = number % 10;

            //  Console.WriteLine("Цифрата на стотиците е: " + hundreds);
            // Console.WriteLine("Цифрата на десетиците е: " + tens);
            // Console.WriteLine("Цифрата на единиците е: " + ones);

            Console.Write("Въведи число: ");
            string num = Console.ReadLine();

            for (int i = 0; i < num.Length; i++)
            {
                Console.WriteLine($"Цифра {i + 1}: {num[i]}");
            }
        }
    }
}
