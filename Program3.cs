// using System;
// using System.Numerics;
// // مفهوم BigInteger: نوع بيانات تم تقديمه بدءاً من NET Framework 4.0،
// //  يتيح تخزين أرقام صحيحة ضخمة جداً (تصل إلى 100,000 خانة أو أكثر)،
// //  والحد الوحيد له هو حجم ذاكرة الوصول العشوائي (RAM) المتوفرة في الجهاز
// // namespace InventorySystem
// // {
// //     class Program3
// //     {
// //         public static void showListPrice(decimal[] Prices)
// //         {
// //             Console.WriteLine("..... Prices .....");
// //             foreach (decimal price in Prices)
// //             {
// //               Console.WriteLine($"{price}");
// //             }
// //         }

// //         public static decimal CalTotal(decimal[] Prices)
// //         {
// //             decimal total = 0;
// //             foreach (decimal price in Prices)
// //             {
// //                 total += price;
// //             }
// //             return total;}
        
// //  public static decimal CalAverage(decimal total, int count)
// //  {
// //              if (count == 0)
// //              {
// //                  return 0; 
// //              }
// //              return total / count;
// //          }
// //          public static int countPricesAboveOfPriceCurrent(decimal[] prices, decimal priceCurrent)
// //          {
// //              int count = 0;
// //              foreach (decimal price in prices)
// //              {
// //                  if (price > priceCurrent)
// //                  {
// //                      count++;
// //                  }
// //              }
// //              return count;
// //          }
        
// //         static void Main(string[] args)
// //         {
// //             decimal[] Prices = {10m, 20m, 50m, 88m, 89m, 57m, 65m};

// //             showListPrice(Prices);

// //             decimal total = CalTotal(Prices);
// //             decimal average = CalAverage(total, Prices.Length);
// //             int countAbove50 = countPricesAboveOfPriceCurrent(Prices, 50m);
// //             Console.WriteLine($"total => {total}");
// //             Console.WriteLine($"avg => {average}");
// //             Console.WriteLine($"Count of prices above 50 => {countAbove50}");



// //             int num1=int.Parse(Console.ReadLine());
// //             int num2=int.Parse(Console.ReadLine());
// //              for(int i=num1; i<num2; i++)
            
// //                 if (i%5==0){Console.WriteLine(i);}

// // for (int suit = 1; suit <= 4; suit++)
// //         {
// //             string suitName = suit switch
// //             {
// //                 1 => "Clubs",
// //                 2 => "Diamonds",
// //                 3 => "Hearts",
// //                 4 => "Spades",
// //                 5 => ""
// //             };

// //             for (int card = 2; card <= 14; card++)
// //             {
// //                 string cardName = card switch
// //                 {
// //                     11 => "Jack",
// //                     12 => "Queen",
// //                     13 => "King",
// //                     14 => "Ace",
// //                  15 => card.ToString()
// //                 };

// //                 Console.WriteLine($"{cardName} of {suitName}");
// //             }
// //        
    






// // التمرين 6: قراءة رقمين وطباعة الأكبر بينهما (بدون استخدام أداة الشرط if).هذا تمرين مميز جداً ويحتوي على أربعة أساليب للحل ذكرها الكاتب:استخدام دالة جاهزة: Math.Max(a, b).استخدام القيمة المطلقة رياضياً: طبقاً للقاعدة الرياضية: $\text{Max} = \frac{a + b + |a - b|}{2}$.C#Console.WriteLine("Greater: {0}", (a + b + Math.Abs(a - b)) / 2);
// // باستخدام مؤثرات البت (Bitwise): إزاحة بت الإشارة (البت رقم 31) لمعرفة الإشارة وعمل قناع للبتات (Masking):C#int max = a - ((a - b) & ((a - b) >> 31));
// // باستخدام المؤثر الشرطي الثلاثي: (وهو مشروط خفي):C#int max = a > b ? a : b;
// // التمرين 7: قراءة 5 أرقام صحيحة وطباعة مجموعها، وإذا أُدخل رقم خاطئ يطلب البرنامج من المستخدم إعادة إدخاله.ملاحظة مهمة: مجموع 5 أرقام int قد يسبب طفحاً حاسوبياً (Overflow) خارج حدود النوع، لذا يجب تخزين المجموع في متغير من نوع long.طريقة التحقق: نستخدم حلقة while وبداخلها int.TryParse(). إذا فشل التحويل، لا ينتقل الرقم التالي ويطلب من المستخدم إعادة المحاولة.التمرين 8: قراءة 5 أرقام وطباعة الأكبر بينها.الحل: نستخدم حلقة تكرارية for تقرأ الرقم، وتقارنه في كل خطوة مع متغير يحتوي على القيمة العظمى الحالية المؤقتة max.التمرين 9: قراءة رقم $n$، ثم قراءة $n$ من الأرقام التالية وحساب مجموعها الكلي.الحل: نقرأ $n$ أولاً لتحديد عدد الدورات، ثم ننشئ حلقة for تدور $n$ من المرات، وفي كل دورة نقرأ رقماً ونضيفه لمتغير تجميعي sum += current.التمرين 10: قراءة رقم $n$ وطباعة الأرقام من 1 إلى $n$ كل رقم في سطر منفصل.الحل: حلقة for (int i = 1; i <= n; i++) وبداخلها Console.WriteLine(i);.التمرين 11: طباعة أول 100 رقم من سلسلة فيبوناتشي (Fibonacci sequence).سلسلة فيبوناتشي: تبدأ بـ 0 ثم 1، وكل رقم تالٍ هو مجموع الرقمين السابقين له ($0, 1, 1, 2, 3, 5, 8, \dots$).الحل: ننشئ متغيرين طياريْن لحفظ آخر رقمين تم حسابهم، وداخل حلقة تكرارية تدور 100 مرة، نقوم بحساب الرقم الثالث ومواكبة تحديث المتغيرين.التمرين 12: حساب مجموع السلسلة التالية بدقة $0.001$:$$\sum = 1 + \frac{1}{2} - \frac{1}{3} + \frac{1}{4} - \frac{1}{5} + \dots$$الحل: نستخدم حلقة while. في كل دورة نحسب المجموع الجديد ونقارنه بالمجموع في الدورة السابقة باستخدام القيمة المطلقة لفارق الطرح Math.Abs(current_sum - old_sum). بمجرد أن يصبح هذا الفارق أصغر من الدقة المطلوبة 0.001 تتوقف الحلقة ونطبع النتيجة؛ لأن الكسور تصغر وتتلاشى قيمتها تدريجياً.