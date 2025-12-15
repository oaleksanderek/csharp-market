namespace Market;

public class CentralBank : IObservable<decimal>
{
    private readonly List<IObserver<decimal>> _observers = new();
    public decimal InflationRate { get; private set; } = 0.04m;

    public void SetInflationRate(decimal rate)
    {
        InflationRate = rate;
        NotifyObservers();
    }

    public IDisposable Subscribe(IObserver<decimal> observer)
    {
        if (!_observers.Contains(observer)) _observers.Add(observer);
        return new Unsubscriber<decimal>(_observers, observer);
    }

    private void NotifyObservers()
    {
        foreach (var observer in _observers)
        {
            observer.OnNext(InflationRate);
        }
    }
}