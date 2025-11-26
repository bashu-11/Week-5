public class TwoWheeler : Transport
{
    public bool HasCarrier { get; set; }

    public TwoWheeler(string maker, double speed, bool carrier)
        : base(maker, speed)
    {
        HasCarrier = carrier;
    }

    public override void Info()
    {
        base.Info();
        Console.WriteLine("Carrier: " + HasCarrier);
    }
}