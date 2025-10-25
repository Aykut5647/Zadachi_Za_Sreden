namespace Koli
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car("Opel", "Astra", "CA1234AB", 1998);
            Car car2 = new Car("Toyota", "Corolla", "CB5678CD", 2005);

            Race race = new Race();
            race.AddParticipant(car1);
            race.AddParticipant(car2);

            race.StartRace();

            Console.WriteLine($"Брой участници в състезанието: {race.ParticipantCount()}");
        }
    }
}
