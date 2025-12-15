namespace Market;

public class Product
{
    public string Name { get; }
    public decimal BaseCost { get; }
    public decimal Price { get; set; }

    public Product(string name, decimal baseCost)
    {
        Name = name;
        BaseCost = baseCost;
        Price = baseCost;
    }

    public void UpdatePrice(decimal inflationRate, decimal margin)
    {
        Price = BaseCost * (1 + inflationRate) * (1 + margin);
    }
}