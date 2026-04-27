using System;

namespace cshw4d1hw;

public class Car : IVehicle
{
    private int fuel;

    public Car(int fuel)
    {
        this.fuel = fuel;
    }

    public void Drive()
    {
        if (fuel > 0)
            Console.WriteLine("Driving");
        else
            Console.WriteLine("No fuel");
    }

    public bool Refuel(int amount)
    {
        fuel += amount;
        return true;
    }
}
