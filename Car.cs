namespace task;

public class Car : Transport
{
    public int Wheels { get; set; }

    public Car(string name, int speed, int wheels)
        : base(name, speed)
    {
        Wheels = wheels;
    }

    public  void GetInfo()
    {
        Console.WriteLine($"Car: {Name}, Speed: {Speed}, Wheels: {Wheels}");
    }
}
