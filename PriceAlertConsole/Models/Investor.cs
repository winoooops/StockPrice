using PriceAlertConsole.Services;

namespace PriceAlertConsole.Models;

public class Investor
{

  public string Name { get; }

  public Investor(string name)
  {
    Name = name;
  }

  public void OnPriceChanged(string ticker, decimal price)
  {
    Console.WriteLine($"Sending email to {Name}: [${ticker}] price changed: {price}"); 
  }
}
