namespace ConsoleApp1;

public class FoodProduct : Product, IPurchasable
{
    public string Name { get; set; }
    
    public override void ShowDetails()
    {
        Console.WriteLine(Name);
        Console.WriteLine(basePriceDecimal);
        Console.WriteLine(Stock);
    }
}