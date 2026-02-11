namespace ConsoleApp1;

abstract public class Product
{
    public string name;
    public decimal basePriceDecimal;
    public int Stock;

    void ReduceStock(int amount)
    {
        Stock -= amount;
    }

    bool IsInStock(int requestedAmount)
    {
        return Stock >= requestedAmount;
    }

    public virtual decimal GetFinalPrice()
    {
        return basePriceDecimal;
    }

    public abstract void ShowDetails();
}