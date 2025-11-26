using System;
using System.Collections.Generic;
using Task5;

public class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine("Device added to store.");
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
        Console.WriteLine("Device removed from store.");
    }

    public void ShowAllDeviceDetails()
    {
        foreach (var device in devices)
        {
            device.ShowInfo();      // Polymorphism

            // Downcasting for child-specific methods
            if (device is Laptop lap)
            {
                lap.TurnOnBattery();
            }
            else if (device is Smartphone sp)
            {
                sp.EnableCamera();
            }
        }
    }
}
