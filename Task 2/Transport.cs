public class Transport
{
    public string Maker { get; set; }
    public double MaxSpeed { get; set; }

    public Transport(string maker, double speed)
    {
        Maker = maker;
        MaxSpeed = speed;
    }

    public void Activate() => Console.WriteLine("Transport activated.");
    public void Stop() => Console.WriteLine("Transport stopped.");

    public virtual void Info()
    {
        Console.WriteLine($"Maker: {Maker}, Speed: {MaxSpeed}");
    }
}