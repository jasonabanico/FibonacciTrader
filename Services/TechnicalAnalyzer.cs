using FibonacciTrader.Models;
using System.Diagnostics;
using TANet.Core;

namespace FibonacciTrader.Services
{
    public class TechnicalAnalyzer
    {
        private readonly List<ExchangeRateItem> _items;

        public TechnicalAnalyzer(List<ExchangeRateItem> items)
        {
            _items = items;
        }

        public void Analyze()
        {
            Sma(200);
            Rsi(280);
            Macd(26*20, 12*20, 9 * 20);
        }

        public void Sma(int period)
        {
            var prices = new List<decimal>();
            _items.ForEach(i => prices.Add(i.RateClose));
            var results = Indicators.Sma(prices.ToArray(), period).Ma;
            var key = $"Sma{period}";
            UpdateIndicators(key, results, _items);
        }

        public void Rsi(int period)
        {
            var prices = new List<decimal>();
            _items.ForEach(i => prices.Add(i.RateClose));
            var results = Indicators.Rsi(prices.ToArray(), period).Rsi;
            var key = $"Rsi{period}";
            UpdateIndicators(key, results, _items);
        }

        public void Macd(int fastPeriod, int slowPeriod, int signalPeriod)
        {
            var prices = new List<decimal>();
            _items.ForEach(i => prices.Add(i.RateClose));
            var macd = Indicators.Macd(prices.ToArray(), fastPeriod, slowPeriod, signalPeriod).Macd;
            var macdKey = $"Macd{fastPeriod}-{slowPeriod}-{signalPeriod}-Macd";
            UpdateIndicators(macdKey, macd.ToArray(), _items);
            var signal = Indicators.Macd(prices.ToArray(), fastPeriod, slowPeriod, signalPeriod).Signal;
            var signalKey = $"Macd{fastPeriod}-{slowPeriod}-{signalPeriod}-Signal";
            UpdateIndicators(signalKey, signal.ToArray(), _items);
        }

        public static void UpdateIndicators(string key, decimal[] results, List<ExchangeRateItem> items)
        {
            var starting = items.Count - results.Length;
            for (int i = 0; i < results.Count(); i++)
            {
                var index = starting + i;
                var indicators = items[index].Indicators;
                if (indicators == null) indicators = new Dictionary<string, decimal>();

                if (!indicators.ContainsKey(key)) indicators.Add(key, results[i]);
                else indicators[key] = results[i];

                items[index].Indicators = indicators;
            }
        }
    }
}
