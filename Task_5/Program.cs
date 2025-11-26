using Task_5;

class Program
{
    static void Main(string[] args)
    {
        Car car = new Car();
        Bike bike = new Bike();

        car.Display();
        car.StartEngine();
        car.StopEngine();

        bike.Display();
        bike.StartEngine();
        bike.StopEngine();

        Console.ReadLine();
    }
}
