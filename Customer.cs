namespace ConsoleApp1;

abstract class Customer : IDiscountable
{
    public string name;
    public decimal Points;
    public abstract int CustomerType { get; }
    
    public decimal DiscountPercent { get; set; }

    public void GetPotentialDiscount(decimal totalPrice)
    {
        Console.WriteLine($"Customer {name}: Getting discount percent of {totalPrice/(DiscountPercent/100)}"); //checks for the discount youll get for this
    }
    
    public decimal ApplyDiscount(decimal price)
    {
        return price * (DiscountPercent/100); //actually apply discount
    }
}