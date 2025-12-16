// See https://aka.ms/new-console-template for more information

using PriceAlertConsole.Models;
using PriceAlertConsole.Services;

var binance = new CexService();
binance.UpdatePrice("Bitcoin", 85875);
binance.UpdatePrice("Ethereum", 2937.6m);
binance.UpdatePrice("Ondo", 0.406m);

var coinStats = new PriceAlertService();
coinStats.AddToWatchList("Bitcoin", binance.GetPrice("Bitcoin"));
coinStats.AddToWatchList("Ethereum", binance.GetPrice("Ethereum"));



// Subscribe to the ThirdPartyAlert
binance.ThirdPartyAlert += coinStats.OnPriceChanged;

// Investor subscribe
var will = new Investor("Will");
var joe = new Investor("Joe");
binance.InvestorSubscription += will.OnPriceChanged;
binance.InvestorSubscription += joe.OnPriceChanged;

Console.WriteLine("Price Alert established");

binance.UpdatePrice("Bitcoin", 85829);
binance.UpdatePrice("Ethereum", 2931.6m);
binance.UpdatePrice("Ondo", 0.408m);

