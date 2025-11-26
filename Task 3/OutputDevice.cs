public class OutputDevice
{
    public void Show(string text)
    {
        Console.WriteLine("Text: " + text);
    }

    public void Show(int number)
    {
        Console.WriteLine("Number: " + number);
    }

    public void Show(string text, int times)
    {
        for (int i = 0; i < times; i++)
        {
            Console.WriteLine(text);
        }
    }
}