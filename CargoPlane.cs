namespace task;


public class CargoPlane : Airplane
{
    public int CargoWeight { get; set; }

    public CargoPlane(string name,int  maxparvoz , int speed, int cargoWeight)
        : base(name, speed, maxparvoz)
    {
        CargoWeight = cargoWeight;
    }

    public  void GetInfo()
    {
        Console.WriteLine($"Cargo Plane: {Name}, Speed: {Speed}, Cargo: {CargoWeight} kg");
    }
}