public class Wallet
{
    private string owner;
    private double amount;

    public string OwnerName
    {
        get { return owner; }
    }

    public double Amount
    {
        get { return amount; }
        private set
        {
            if (value >= 0)
                amount = value;
            else
                Console.WriteLine("Amount cannot be negative.");
        }
    }

    public Wallet(string ownerName, double startingAmount)
    {
        owner = ownerName;
        Amount = startingAmount;
    }

    public void PutMoney(double money)
    {
        if (money > 0)
        {
            Amount += money;
            Console.WriteLine($"{money} added.");
        }
        else
        {
            Console.WriteLine("Amount must be positive.");
        }
    }

    public void TakeMoney(double money)
    {
        if (money <= 0)
        {
            Console.WriteLine("Amount must be positive.");
            return;
        }

        if (money > Amount)
        {
            Console.WriteLine("Not enough balance.");
            return;
        }

        Amount -= money;
        Console.WriteLine($"{money} withdrawn.");
    }
}