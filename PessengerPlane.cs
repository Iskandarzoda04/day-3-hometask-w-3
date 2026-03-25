namespace task;



public class PassengerPlane : Airplane
{
    public int Passengers { get; set; }

    public PassengerPlane(string name, int speed, int  maxparvoz , int passengers)
        : base(name, speed, maxparvoz)
    {
        Passengers = passengers;
    }

    public  void GetInfo()
    {
        Console.WriteLine($"Passenger Plane: {Name}, Speed: {Speed}, Passengers: {Passengers}");
    }
}
