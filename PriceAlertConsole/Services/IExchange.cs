namespace PriceAlertConsole.Services;

public interface IExchange
{
  public void UpdatePrice(string ticker, decimal price);
}