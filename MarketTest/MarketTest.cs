using Market;
using Market.Visitors;

namespace MarketTest;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void TestIfNunitIsWorking()
    {
        Assert.Pass();
    }
    
    [Test]
    public void VisitorAdjustsSellerPrices()
    {
        // Arrange
        var seller = new Seller("Test Seller", 0.2m);
        var product = new Product("Bread", 10);
        seller.AddProduct(product);

        var visitor = new MarketVisitor(0.05m, 0.1m);

        // Act
        seller.AcceptVisitor(visitor);

        // Assert
        Assert.That(product.Price, Is.EqualTo(13.65m));
    }
    
    [Test]
    public void VisitorAdjustsBuyerBudgetForInflation()
    {
        // Arrange
        var buyer = new Buyer("Test Buyer", 100, new Dictionary<string, decimal> { { "Milk", 2 } });
        var visitor = new MarketVisitor(0.05m, 0);

        // Act
        buyer.AcceptVisitor(visitor);

        // Assert
        Assert.That(Math.Round(buyer.Budget, 2), Is.EqualTo(95.24m));
    }
    
    [Test]
    public void VisitorAdjustsBothBuyersAndSellers()
    {
        // Arrange
        var seller = new Seller("Test Seller", 0.2m);
        var product = new Product("Apple", 10);
        seller.AddProduct(product);

        var buyer = new Buyer("Test Buyer", 50, new Dictionary<string, decimal> { { "Apple", 1 } });

        var visitor = new MarketVisitor(0.1m, 0.05m);

        // Act
        seller.AcceptVisitor(visitor);
        buyer.AcceptVisitor(visitor);

        // Assert
        Assert.That(product.Price, Is.EqualTo(13.75m));
        Assert.That(Math.Round(buyer.Budget, 2), Is.EqualTo(45.45m));
    }
    
    [Test]
    public void Buyer_FailsToPurchaseIfBudgetIsInsufficient()
    {
        // Arrange
        var buyer = new Buyer("Test Buyer", 5, new Dictionary<string, decimal> { { "Bread", 1 } });
        var product = new Product("Bread", 10);

        // Act
        var result = buyer.TryPurchase(product);

        // Assert
        Assert.IsFalse(result);
        Assert.That(buyer.Budget, Is.EqualTo(5m));
        Assert.That(buyer.Needs["Bread"], Is.EqualTo(1));
    }
    
    [Test]
    public void CentralBank_InflationRateIsUpdatedAndNotified()
    {
        // Arrange
        var bank = new CentralBank();
        var seller = new Seller("Test Seller", 0.2m);
        var buyer = new Buyer("Test Buyer", 100, new Dictionary<string, decimal> { { "Milk", 1 } });

        bank.Subscribe(seller);
        bank.Subscribe(buyer);

        // Act
        bank.SetInflationRate(0.1m); // 10% inflation

        // Assert
        Assert.That(bank.InflationRate, Is.EqualTo(0.1m));
    }
    
    [Test]
    public void CentralBank_ObserversReactToInflationRateChange()
    {
        // Arrange
        var bank = new CentralBank();
        var seller = new Seller("Test Seller", 0.2m);
        var product = new Product("Bread", 10);
        seller.AddProduct(product);

        var buyer = new Buyer("Test Buyer", 100, new Dictionary<string, decimal> { { "Milk", 1 } });

        bank.Subscribe(seller);
        bank.Subscribe(buyer);

        // Act
        bank.SetInflationRate(0.05m);

        // Assert
        Assert.That(product.Price, Is.EqualTo(12.6m));
    }
}