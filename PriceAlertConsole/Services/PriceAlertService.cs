namespace PriceAlertConsole.Services;

public class PriceAlertService()
{
  private readonly Dictionary<string, decimal> _watchList = new();

  public void OnPriceChanged(object? sender, PriceChangeEventArgs e)
  {
    if (_watchList.TryGetValue(e.Ticker, out var previousPrice) && !previousPrice.Equals(e.Price))
    {
      Console.WriteLine($"[{e.Ticker}]: Price changed from {previousPrice} to {e.Price} at {e.Timestamp.UtcDateTime}.");
    }
  }

  public void AddToWatchList(string ticker, decimal price)
  {
    _watchList.TryAdd(ticker, price);
  }
}
