public class AutoCar : Transport
{
    public int Seats { get; set; }

    public AutoCar(string maker, double speed, int seats)
        : base(maker, speed)
    {
        Seats = seats;
    }

    public override void Info()
    {
        base.Info();
        Console.WriteLine($"Seats: {Seats}");
    }
}