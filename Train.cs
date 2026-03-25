namespace task;

public class Train : Transport
{
    public int Wagons { get; set; }

    public Train(string name, int speed, int wagons)
        : base(name, speed)
    {
        Wagons = wagons;
    }

    public  void GetInfo()
    {
        Console.WriteLine($"Train: {Name}, Speed: {Speed}, Wagons: {Wagons}");
    }
}