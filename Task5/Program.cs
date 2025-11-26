using Task5;

class Program
{
    static void Main(string[] args)
    {
        ElectronicsStore store = new ElectronicsStore();

        // Create devices
        Laptop laptop = new Laptop("Dell", 85000);
        Smartphone phone = new Smartphone("Samsung", 55000);

        // Add devices to store
        store.AddDevice(laptop);
        store.AddDevice(phone);

        // Show all device details
        store.ShowAllDeviceDetails();

        Console.ReadLine();
    }
}
