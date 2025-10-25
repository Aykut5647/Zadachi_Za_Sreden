namespace Отпецхатжане_На_Дума_Огледално
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задача 12та
            Console.Write("Въведете дума: ");
            string word = Console.ReadLine();

            string reversedWord = new string(word.Reverse().ToArray());

            Console.WriteLine($"Огледално: {reversedWord}");
        }
    }
}
