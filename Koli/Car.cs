using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koli
{
    public class Car
    {
        private string brand;
        private string model;
        private string registrationNumber;
        private int year;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public string RegistrationNumber
        {
            get { return registrationNumber; }
            set { registrationNumber = value; }
        }

        public int Year
        {
            get { return year; }
            set { year = value; }
        }


        public Car(string brand, string model, string registrationNumber, int year)
        {
            this.brand = brand;
            this.model = model;
            this.registrationNumber = registrationNumber;
            this.year = year;
        }


        public void Move()
        {
            Console.WriteLine($"{brand} {model}: Brym – brum -brum");
        }

        public void IsEco()
        {
            // Предлагам: след 2000 година се счита за "ECO"
            if (year > 2000)
                Console.WriteLine("ECO");
            else
                Console.WriteLine("I'm NOT Eco CAR");
        }
        public bool IsEcoBool()
        {
            return year > 2000;
        }

        public void Present()
        {
            Console.WriteLine($"{brand} {model}, Рег. номер: {registrationNumber}, Година: {year}");
        }
    }


    public class Race
    {
        private List<Car> participants = new List<Car>();

        public void AddParticipant(Car car)
        {
            participants.Add(car);
        }

        public void StartRace()
        {
            Console.WriteLine("Състезанието започва!");
            foreach (var car in participants)
            {
                car.Present();
                car.Move();
                car.IsEco();
                Console.WriteLine();
            }
        }

        public int ParticipantCount()
        {
            return participants.Count;
        }

    }
}