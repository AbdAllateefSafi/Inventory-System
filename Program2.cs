using System;

namespace inventrySystem
{
    class Program2
    {
        static void Main(string[] args)
        {
                int count=0;

               decimal total = 0;
            decimal[] productPrice={15m,20m,25m,30m,40m,50m,60m};
                        Console.WriteLine("===== Prices =====");
foreach(decimal price in productPrice){
                Console.WriteLine($"{price}");
                if (price > 50)
                {
       Console.WriteLine($"{price} is form greater 50");
       count++;
                }
                total+=price;
            }
          double avg= (double)total/productPrice.Length;
            Console.WriteLine();
            Console.WriteLine($"Total: {total}");
            Console.WriteLine($"Average: {avg:F2}");
            Console.WriteLine($"Count of prices below 50: {count}");

        }
        
}}