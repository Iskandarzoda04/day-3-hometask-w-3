namespace task;

public class Laptop : Computer
{
    public double Weight { get; set; } 

    public Laptop(int ram, int storage, int keybord, double weight)
        : base(ram, storage, keybord)
    {
        Weight = weight;
    }

    public void CheckWeight()
    {
        if (Weight <= 2)
            Console.WriteLine($"{Weight}kg Laptop sabuk hast.");
        else
            Console.WriteLine($"{Weight}kg Laptop vaznin hast.");
    }
}