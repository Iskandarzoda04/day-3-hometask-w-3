namespace task;

public class CargoCar : Car
{
    public int Borkashi { get; set; }

    public CargoCar(string name, int speed, int wheels, int borkashi)
        : base(name, speed, wheels)
    {
        Borkashi = borkashi;
    }

    public  void GetInfo()
    {
        Console.WriteLine($"Cargo Car: {Name}, Speed: {Speed}, canweight: {Borkashi} kg");
    }
}