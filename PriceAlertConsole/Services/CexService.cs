namespace PriceAlertConsole.Services;

public sealed class PriceChangeEventArgs(string ticker, decimal price) : EventArgs
{
  public string Ticker { get; } = ticker;

  public decimal Price { get; } = price;

  public DateTimeOffset Timestamp { get; } = DateTimeOffset.UtcNow;
}


public delegate void InvestorSubscribeHandler(string ticker, decimal price);

public class CexService : IExchange
{
  public event EventHandler<PriceChangeEventArgs>? ThirdPartyAlert;
  
  public event InvestorSubscribeHandler? InvestorSubscription;

  private readonly Dictionary<string, decimal> _stockPrices = new();
  

  public void UpdatePrice(string ticker, decimal price)
  {
    if (_stockPrices.TryGetValue(ticker, out var oldPrice))
    {
      if (!oldPrice.Equals(price))
      {
        ThirdPartyAlert?.Invoke(this, new PriceChangeEventArgs(ticker, price));
        InvestorSubscription?.Invoke(ticker, price);
        _stockPrices[ticker] = price;
      } 
    }
    else
    {
      _stockPrices.Add(ticker, price);
    }
  }

  public decimal GetPrice(string ticker)
  {
    _stockPrices.TryGetValue(ticker, out var price);

    return price;
  }
}