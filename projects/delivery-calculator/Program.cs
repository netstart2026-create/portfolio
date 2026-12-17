using System;

class Program
{
    static void Main(string[] args)
    {
        int price = 2399;
        int delivery = 150;
        bool pickup = args.Length > 0 && args[0] == "--pickup";

        if (pickup)
        {
            delivery = 0;
        }

        Console.WriteLine($"К оплате: {price + delivery} грн");
    }
}
