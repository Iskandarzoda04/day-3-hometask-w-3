namespace task;



public class SmartPhone : Computer
{
    public int NumberofSelfies { get; private set; }

    public SmartPhone(int ram, int storage, int keybord, int numberofSelfies)
        : base(ram, storage, keybord)
    {
        NumberofSelfies = numberofSelfies;
    }

    public void TakeSelfie()
    {
        NumberofSelfies++;
        Console.WriteLine($"Selfie taken!. Total selfies: {NumberofSelfies}");
    }
}