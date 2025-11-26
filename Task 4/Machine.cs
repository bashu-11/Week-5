public abstract class Machine
{
    public abstract void PowerOn();
    public abstract void PowerOff();

    public void Info()
    {
        Console.WriteLine("This is a machine.");
    }
}