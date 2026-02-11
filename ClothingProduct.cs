namespace ConsoleApp1;

public class ClothingProduct : Product, IPurchasable, IDiscountable
{
    
    public string Name { get; set; }
    public decimal DiscountPercent { get; set; }
    
    public override void ShowDetails()
    {
        Console.WriteLine(Name);
        Console.WriteLine(basePriceDecimal);
        Console.WriteLine(Stock);
    }

    public decimal ApplyDiscount(decimal price)
    {
        return price * (DiscountPercent/100);
    }
    
    public override decimal GetFinalPrice()
    {
        return basePriceDecimal;
    }
}