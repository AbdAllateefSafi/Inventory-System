// using System;

// namespace SmartInventorySystem
// {
//     class Program5
//     {
//         static void Main()
//         {
//             Product[] products = new Product[5];
//             products[0] = new Product("truck", 750.00m);
//             products[1] = new Product("car", 15.50m);
//             products[2] = new Product("motorcycle", 25.75m);
//             products[3] = new Product("airplane", 199.99m);
//             products[4] = new Product("bicycle", 5.00m);
//             DisplayPrice(products);
//             decimal Total = CalTotal(products);
//             decimal Avg = CalAvg(Total, products.Length);

//             Console.WriteLine();
//             Console.WriteLine("Total: " + Total);
//             Console.WriteLine("Avrage: " + Avg);
//         }

//         static void DisplayPrice(Product[] products)
//         {
//             for (int i = 0; i < products.Length; i++)
//             {
//                 Console.WriteLine(products[i].Name + "=>" + products[i].Price);
//             }
//         }

//         static decimal CalTotal(Product[] products)
//         {
//             decimal total = 0;
//             for (int i = 0; i < products.Length; i++)
//             {
//                 total = total + products[i].Price;
//             }
//             return total;
//         }

//         static decimal CalAvg(decimal total, int count)
//         {
//             decimal Avg = total / count;
//             return Avg;
//         }
//     }
// }