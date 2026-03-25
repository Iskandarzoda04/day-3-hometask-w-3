namespace task;





public class Airplane : Transport
{
    public int Maxparvoz { get; set; }

    public Airplane(string name, int speed, int max)
        : base(name, speed)
    {
        Maxparvoz = max;
    }

    public  void GetInfo()
    {
        Console.WriteLine($"Airplane: {Name}, Speed: {Speed}, balandi: {Maxparvoz} m");
    }
}
