using Task_3;

class Program
{
    static void Main(string[] args)
    {
        Printer p = new Printer();

        p.Print("Hello World");
        p.Print(50);
        p.Print("Repeat", 3);

        Console.ReadLine();
    }
}
