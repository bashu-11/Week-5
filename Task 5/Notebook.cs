public class Notebook : Gadget
{
    public Notebook(string brand, double price) : base(brand, price) { }

    public void BatteryMode()
    {
        Console.WriteLine("Notebook battery mode activated.");
    }

    public override void Details()
    {
        Console.WriteLine($"Notebook - Brand: {Brand}, Cost: {Cost}");
    }
}