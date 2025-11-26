Wallet w = new Wallet("Sam", 300);

w.PutMoney(50);
w.TakeMoney(100);

Console.WriteLine("Owner: " + w.OwnerName);
Console.WriteLine("Amount: " + w.Amount);