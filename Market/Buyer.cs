using Market.Visitors;

namespace Market;

public class Buyer : IObserver<decimal>
{
    public string Name { get; }
    public decimal Budget { get; private set; }
    public Dictionary<string, decimal> Needs { get; }

    private decimal _inflationRate;

    public Buyer(string name, decimal budget, Dictionary<string, decimal> needs)
    {
        Name = name;
        Budget = budget;
        Needs = needs;
    }

    public void AcceptVisitor(IMarketVisitor visitor) => visitor.VisitBuyer(this);

    public void AdjustBudgetForInflation(decimal inflationRate)
    {
        Budget /= (1 + inflationRate);
    }
    
    public bool TryPurchase(Product product)
    {
        if (!Needs.ContainsKey(product.Name) || Needs[product.Name] <= 0)
            return false;

        if (Budget >= product.Price)
        {
            Budget -= product.Price;
            Needs[product.Name]--;
            return true;
        }

        return false;
    }

    public void OnNext(decimal inflationRate)
    {
        _inflationRate = inflationRate;
    }

    public void OnError(Exception error) { }
    public void OnCompleted() { }
}