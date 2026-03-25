namespace task;

public class Computer
{
    public int Ram { get; set; }
    public int Storage { get; set; }
    public int Keybord { get; set; }

    public Computer(int ram, int storage, int keybord)
    {
        Ram = ram;
        Storage = storage;
        Keybord = keybord;
    }

    public void AddRam(int ram)
    {
        Ram += ram;
    }

    public void AddStorage(int storage)
    {
        Storage += storage;
    }
}





