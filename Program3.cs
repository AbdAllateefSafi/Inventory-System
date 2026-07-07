using System;

namespace InventorySystem
{
    class Program3
    {
        public static void showListPrice(decimal[] Prices)
        {
            Console.WriteLine("..... Prices .....");
            foreach (decimal price in Prices)
            {
              Console.WriteLine($"{price:C2}");
            }
        }

        public static decimal CalTotal(decimal[] Prices)
        {
            decimal total = 0;
            foreach (decimal price in Prices)
            {
                total += price;
            }
            return total;
        }

        public static decimal CalAverage(decimal total, int count)
        {
            if (count == 0)
            {
                return 0; 
            }
            return total / count;
        }

        public static int countPricesAboveOfPriceCurrent(decimal[] prices, decimal priceCurrent)
        {
            int count = 0;
            foreach (decimal price in prices)
            {
                if (price > priceCurrent)
                {
                    count++;
                }
            }
            return count;
        }


        static void Main(string[] args)
        {
            decimal[] Prices = { 10m, 20m, 50m, 88m, 89m, 57m, 65m };

            showListPrice(Prices);

            decimal total = CalTotal(Prices);
            decimal average = CalAverage(total, Prices.Length);
            int countAbove50 = countPricesAboveOfPriceCurrent(Prices, 50m);

            Console.WriteLine($"total: {total:C2}");
            Console.WriteLine($"avg: {average:F2}");
            Console.WriteLine($"Count of prices above 50: {countAbove50}");
        }
    }
}