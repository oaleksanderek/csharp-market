using Market.Visitors;

namespace Market;

public class Seller : IObserver<decimal>
{
    private readonly List<Product> _products;
    private decimal _inflationRate;

    public string Name { get; }
    public decimal Margin { get; private set; }
    public IEnumerable<Product> Products => _products;

    public Seller(string name, decimal margin)
    {
        Name = name;
        Margin = margin;
        _products = new List<Product>();
    }

    public void AddProduct(Product product) => _products.Add(product);
    
    public void AdjustPrices()
    {
        foreach (var product in _products)
        {
            product.Price *= (1 + _inflationRate);
            product.Price *= (1 + Margin);      
        }
    }

    public void AcceptVisitor(IMarketVisitor visitor) => visitor.VisitSeller(this);

    public void OnNext(decimal inflationRate)
    {
        _inflationRate = inflationRate;
        AdjustPrices();
    }

    public void OnError(Exception error) { }
    public void OnCompleted() { }
}