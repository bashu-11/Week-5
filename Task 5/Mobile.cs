public class Mobile : Gadget
{
    public Mobile(string brand, double price) : base(brand, price) { }

    public void CameraOn()
    {
        Console.WriteLine("Mobile camera on.");
    }

    public override void Details()
    {
        Console.WriteLine($"Mobile - Brand: {Brand}, Cost: {Cost}");
    }
}