public abstract class Gadget
{
    private string brand;
    private double cost;

    public string Brand
    {
        get => brand;
        set => brand = value;
    }

    public double Cost
    {
        get => cost;
        set
        {
            if (value >= 0) cost = value;
        }
    }

    public Gadget(string b, double c)
    {
        Brand = b;
        Cost = c;
    }

    public abstract void Details();
}