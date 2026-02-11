namespace ConsoleApp1;

public interface IDiscountable
{
    decimal DiscountPercent { get; set; }
    decimal ApplyDiscount(decimal price);
}

public interface IPurchasable
{
    string Name { get; set; }
    decimal GetFinalPrice();
}