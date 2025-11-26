using Task_2;

class Program
{
    static void Main(string[] args)
    {
        Car car = new Car();
        car.Brand = "Toyota";
        car.Speed = 120;
        car.Seats = 5;

        Motorcycle bike = new Motorcycle();
        bike.Brand = "Yamaha";
        bike.Speed = 150;
        bike.Type = "Sports";

        // Calling base class methods
        car.Start();
        car.DisplayInfo();
        car.Stop();

        bike.Start();
        bike.DisplayInfo();
        bike.Stop();

        Console.ReadLine();
    }
}
