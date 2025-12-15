namespace Market.Visitors;

public class MarketVisitor : IMarketVisitor
{
    private readonly decimal _inflationRate;
    private readonly decimal _globalMarginAdjustment;

    public MarketVisitor(decimal inflationRate, decimal globalMarginAdjustment)
    {
        _inflationRate = inflationRate;
        _globalMarginAdjustment = globalMarginAdjustment;
    }

    public void VisitSeller(Seller seller)
    {
        foreach (var product in seller.Products)
        {
            product.UpdatePrice(_inflationRate, seller.Margin + _globalMarginAdjustment);
        }
    }

    public void VisitBuyer(Buyer buyer)
    {
        buyer.AdjustBudgetForInflation(_inflationRate);
    }
}