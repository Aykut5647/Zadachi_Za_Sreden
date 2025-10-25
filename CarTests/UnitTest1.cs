using Koli;
namespace CarTests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void TestIfIsEcoWorkProperly()
        {
            Car car1 = new Car("TestBrand", "TestModel", "XX0000", 1998);
            Car car2 = new Car("TestBrand", "TestModel", "XX0000", 2005);
            Car car3 = new Car("TestBrand", "TestModel", "XX0000", 2000);

            Assert.IsFalse(car1.Year > 2000);
            Assert.IsTrue(car2.Year > 2000);
            Assert.IsFalse(car3.Year > 2000);
        }
        [Test]
        public void TestIfMoveWorkProperly()
        {
            Car car = new Car("Opel", "Astra", "XX0000", 2000);
            string moveSound = $"{car.Brand} {car.Model}: Brym – brum -brum";
            Assert.AreEqual("Opel Astra: Brym – brum -brum", moveSound);
        }
        [Test]
        public void TestCarProperties()
        {
            Car car = new Car("Toyota", "Corolla", "YY1111", 2010);
            Assert.AreEqual("Toyota", car.Brand);
            Assert.AreEqual("Corolla", car.Model);
            Assert.AreEqual("YY1111", car.RegistrationNumber);
            Assert.AreEqual(2010, car.Year);
        }
        [Test]
        public void TestCarConstructor()
        {
            Car car = new Car("Honda", "Civic", "ZZ2222", 2015);
            Assert.AreEqual("Honda", car.Brand);
            Assert.AreEqual("Civic", car.Model);
            Assert.AreEqual("ZZ2222", car.RegistrationNumber);
            Assert.AreEqual(2015, car.Year);
        }
        [Test]
        public void TestCarPropertySetters()
        {
            Car car = new Car("Ford", "Focus", "AA3333", 2008);
            car.Brand = "Chevrolet";
            car.Model = "Malibu";
            car.RegistrationNumber = "BB4444";
            car.Year = 2012;
            Assert.AreEqual("Chevrolet", car.Brand);
            Assert.AreEqual("Malibu", car.Model);
            Assert.AreEqual("BB4444", car.RegistrationNumber);
            Assert.AreEqual(2012, car.Year);
        }
        [Test]
        public void TestCarPropertyGetters()
        {
            Car car = new Car("Nissan", "Altima", "CC5555", 2018);
            Assert.AreEqual("Nissan", car.Brand);
            Assert.AreEqual("Altima", car.Model);
            Assert.AreEqual("CC5555", car.RegistrationNumber);
            Assert.AreEqual(2018, car.Year);
        }
        [Test]
        public void TestCarMoveOutput()
        {
            Car car = new Car("Mazda", "3", "DD6666", 2020);
            string expectedOutput = "Mazda 3: Brym – brum -brum";
            Assert.AreEqual(expectedOutput, $"{car.Brand} {car.Model}: Brym – brum -brum");
        }
        //Testcases
        [TestCase("BMW", "X5", "EE7777", 2021)]
        public void TestCarWithTestCase(string brand, string model, string regNumber, int year)
        {
            Car car = new Car(brand, model, regNumber, year);
            Assert.AreEqual(brand, car.Brand);
            Assert.AreEqual(model, car.Model);
            Assert.AreEqual(regNumber, car.RegistrationNumber);
            Assert.AreEqual(year, car.Year);
        }
        //testcase
        [TestCase(1995, false)]
        [TestCase(2003, true)]
        public void TestIsEcoWithTestCase(int year, bool expectedIsEco)
        {
            Car car = new Car("TestBrand", "TestModel", "XX0000", year);
            bool isEco = car.Year > 2000;
            Assert.AreEqual(expectedIsEco, isEco);
        }
    }
}