namespace Market.Visitors;

public interface IMarketVisitor
{
    void VisitSeller(Seller seller);
    void VisitBuyer(Buyer buyer);
}