public class Instructor
{
    public string Name { get; set; }

    public virtual void Teach()
    {
        Console.WriteLine("Teaching in general.");
    }

    public void SalaryInfo()
    {
        Console.WriteLine("Salary info (cannot override).");
    }
}