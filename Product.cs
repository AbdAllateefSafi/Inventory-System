// using System;

// namespace SmartInventorySystem
// {
//     class Product
//     {
//         private string name;
//         private decimal price;

//         public Product(string name, decimal price)
//         {
//             Name = name;
//             Price = price;
//         }

//         public string Name
//         {
//             get { return name; }
//             set { name = value; }
//         }

//         public decimal Price
//         {
//             get { return price; }
//             set
//             {
//                 if (value < 0)
//                 {
//                     price = 0;
//                 }
//                 else
//                 {
//                     price = value;
//                 }
//             }
//         }
//     }
// }