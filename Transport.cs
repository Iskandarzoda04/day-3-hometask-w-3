namespace task;
public class Transport
{
    public string Name { get; set; }
    public int Speed { get; set; }

    public Transport(string name, int speed)
    {
        Name = name;
        Speed = speed;
    }

    public  void GetInfo()
    {
        Console.WriteLine($"Transport: {Name}, Speed: {Speed} km/h");
    }
}