namespace task;

public class PassengerCar : Car
{
    public int Seats { get; set; }

    public PassengerCar(string name, int speed, int wheels, int seats)
        : base(name, speed, wheels)
    {
        Seats = seats;
    }

    public  void GetInfo()
    {
        Console.WriteLine($"Passenger Car: {Name}, Speed: {Speed}, Seats: {Seats}");
    }
}








