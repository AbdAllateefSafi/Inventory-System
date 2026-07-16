// using System;
// using System.Text;
// using System.Threading.Tasks.Dataflow;
// using System.Transactions;

// namespace inventrySystem
// {
//   class person
//   {
//     string name;
//         public person(string name) { this.name = name; }
//   }
//     class Program2
//     {
//         static void Main(string[] args)
//         {
// //                 int count=0;

// //                decimal total = 0;
// //             decimal[] productPrice={15m,20m,25m,30m,40m,50m,60m};
// //                         Console.WriteLine("===== Prices =====");
// // foreach(decimal price in productPrice){
// //                 Console.WriteLine($"{price}");
// //                 if (price > 50)
// //                 {
// //        Console.WriteLine($"{price} is form greater 50");
// //        count++;
// //                 }
// //                 total+=price;
// //             }
// //           double avg= (double)total/productPrice.Length;
// //             Console.WriteLine();
// //             Console.WriteLine($"Total: {total}");
// //             Console.WriteLine($"Average: {avg:F2}");
// //             Console.WriteLine($"Count of prices below 50: {count}");
// //         ////////////////////////////////////////////

// // Console.Write("enter full name: ");
// // string fullName = Console.ReadLine()!;

// // string[] nameParts = fullName.Split(' ');
// // string lastName = nameParts[nameParts.Length - 1];

// // Console.WriteLine($"full name: {fullName}");
// // Console.WriteLine($"last name: {lastName}");

// // Console.Write("enter first name: ");
// // string firstName1 = Console.ReadLine()!;

// // Console.Write("enter last name: ");
// // string lastName1 = Console.ReadLine()!;

// // Console.WriteLine($"full name: {firstName1} {lastName1}");

// // Console.WriteLine("enter your age: ");
// // string age=Console.ReadLine()!;
// // Console.WriteLine($"age {age}");
// // //////////////////////////////////////////////////////////////////

// //  Console.WriteLine(1.1f/1.1f);
// //   Console.WriteLine(0.1f/1.1f);
// //    Console.WriteLine(-0.1f/1.1f); 
// //  Console.WriteLine(0.0f/0.0f); //NaN
// //  Console.WriteLine(-1.0f/0.0f); // -infinet
// //     Console.WriteLine(1.0/0.0); //  infinte
// // Console.WriteLine(Double.NaN);
// // Console.WriteLine(Double.PositiveInfinity); // infinte postivie int 

// // // proparties of nallable 
// // // الفاىدة من هي النلبل هي انو لما احجز متغير في الذاكرة قيمته فاضية عشان 
// // // انا بدي احدد قيمته بعدين لانو انا مش عارف حاليا قيمته وما قررت 
// //  int? i=4;
// //  Console.WriteLine(i.HasValue); // true 
// //   Console.WriteLine(i.Value); // 4
// //  i=null;
// //  Console.WriteLine(i.HasValue);// false
// //   // Console.WriteLine(i.Value); // exception 
// //   Console.WriteLine((char)97);
// //     Console.WriteLine((int)'a');
    
// // char c1='\''; // >>> result is  '
// // char c2='\\';  // >>> result is  \
// // char c3='\u003A';  // >>> result is  :
// // char c4='\n';   // >>> result is new line
// // char c5='\t'; // >>> result is add tab
// // String c6="\"Hello, Jude\" c1";
// //  String s1="abd";
// //   String s2="nazmi";
// //  String s3="safi";
// //  String alls=s1+""+s2+""+s3;
// // Console.WriteLine(alls);
// int a = 5 + 3 - 2;
// Console.WriteLine(a); //6

//  int rr=4;
// Console.WriteLine(rr++); // 4
// Console.WriteLine(rr);//5

//  int r=4;
// Console.WriteLine(++r); //5
// Console.WriteLine(r);// 5

//   Console.WriteLine(7 / 2);   // 3 (قسمة صحيحة)
// Console.WriteLine(7 % 2);   // 1 (الباقي)
// Console.WriteLine(7.0 / 2); // 3.5

//  long totalSeconds = 3725; // = 1 ساعة + 2 دقيقة + 5 ثواني        
// long hours = totalSeconds / 3600;        // 1
// //  عدد الساعات الكاملة (كل ساعة = 3600 ثانية)
// long remainingSeconds = totalSeconds % 3600; // 125
// // → الثواني المتبقية بعد استخراج الساعات الكاملة
// long minutes = remainingSeconds / 60;     // 2
// // → عدد الدقائق الكاملة من الباقي
// long seconds = remainingSeconds % 60;     // 5
// // → الثواني المتبقية أخيرًا

// Console.WriteLine(1 + 2 + "3");/// 33
// Console.WriteLine("1" + 2 + 3);// 123
// // ⚠️ فخ مهم: + تُنفذ من اليسار لليمين، فإذا بدأت بنص، كل ما بعده يتحول لنص!
// Console.WriteLine($"3 {3+2} 5");  


// // المرتبة 6: المقارنات الترتيبية وفحص النوع
// // تشمل: <, >, <=, >=, is, as
// Console.WriteLine(10 > 5); // True
// string s = "hello";
// Console.WriteLine(s is string); // True
// object ob="text";
// string? st=ob as string;
// int? sd=ob as int?;
// Console.WriteLine(st);// 123
// Console.WriteLine(sd);// 123
// int f=44;
// int t=70;
// int A=85;

// string resul = (f>50) ?((f>=85) ? "Excellent":"good"):"good luck";
//   Console.WriteLine(resul);
// string resul1 = (t>50) ?((t>=85) ? "Excellent":"good"):"good luck";
//   Console.WriteLine(resul1);
   
//    string resul2 = (A>50) ?((A>=85) ? "Excellent":"good"):"good luck";

// double inv=0.0;

//            while (true) {
// Console.WriteLine("to inter $ in invotory choice 1");
// Console.WriteLine("to Cash withdrawal $ of invotory choice 2");
// Console.WriteLine("to exit choice 3");
// int choice = int.Parse(Console.ReadLine());

//   Console.WriteLine( (choice==1) ? "Enter $" :"inter $ to withdrawal");
//           int mon=int.Parse(Console.ReadLine());
//         // int choice = Convert.ToInt32(Console.ReadLine());
//         // bool success = int.TryParse(Console.ReadLine(), out int choice);
//         switch (choice)
//         {
//           case 1:
//           inv+=mon;
//         Console.WriteLine($"An amount of money has been added to your wallet. {mon}");

//           break;
//           case 2:
//           if (mon <= inv)
//           {
//           inv-=mon;
//           Console.WriteLine($"An amount of money has been withdrawn from your wallet {mon}");
//           }
//           else
//           {
//           Console.WriteLine("The wallet is empty, you can't withdraw");
//           }
//           break;
//           case 3:
//           Environment.Exit(0);
//           break;
//         }
//           Console.WriteLine($" What remains of your portfolio {inv}"); 
//       }
//       object o="rami";
//       string? asSt=o as string;
//        int? asInt=o as int?;
// Console.WriteLine(asInt.HasValue?asInt.Value:"value is null");
// // as تعمل مع referncnc type مثل string or object وتعمل كمان مع Nullable value types (مثل int?, double?)
// // ولا تعمل مع non nullable value type (مثل int and doube)


// string s1="holle";
// string s2=new string("holle".ToCharArray());
// Console.WriteLine(s1 == s2); // True
// //string is refernce type لكن ميكروسفت عملت عليه override في حال عامل ==  
// // فالمقارنة بتكون بين القيم الفعلية لما اقارن بين متعغيرين استرينق
    
//   // person هو نوع عادي بون override فان السلوك المورث الافتراضي للمقارنة ==
//   // للمقارنة بين انثين ابجسكت من نوع person تم مقارنة موقع الانجيكتات في الذاكرة
// person p1 = new person("Ahmad");
// person p2 = new person("Ahmad");
// Console.WriteLine(p1 == p2); // False
// // هنا يقارن عنوان الى باشر عليه ابجيكان فالعناوين مختلفة ولذلك ما ببتساو لانو ما في 
// // override in object of person


// string x="";
// for(int z; z<5; z++)
//       {
//         x+=z;
//       }
// // المشكلة لما اقوم باضافة حرف او نص جدبد على المتغير يقوم بانشاء كاىن جديد مع النسخ المحتوى القديم
// //  مع النص الجديد المضاف فالكاى القديم يتم تركه لتقوم الذاكرة بتنظيفه لما الموشر يزال عنه وياشر على الكاىن الجديد 
// //    وهذا اسمه  (Garbage Collection
// //كل مر لما اضيف نص جديد على المغير رح يخذف كل المحتوى السابق ويقوم بانشاء كاىن الجديد مع المحتوى الجديد يعني
// //  لو بدي اضيف نص جديد بدو يحذف او يغيير الموشر على المحتوى الجديد طب لواضيف 1000 مرةوهيك الذاكرة سوف تستهلك ومعالج يتعب
    
//     // الحل هو StringBuilder انها تقوم باضافة مساحة اضافية او مساحة اكبر من الحاجة buffer 
//     StringBuilder sb= new StringBuilder();
//     for (int i=0; i<5; i++)
//       {
//     // .Append هو يقوم باضافةالنص الجديد على المساحة المحجودة بدون اي تكرار للمحتوى السابق
//      sb.Append(i);
//       }
//     string re=sb.ToString();  // convert to string
//     Console.WriteLine(re);
// sb.Append("holle");
// sb.Insert(5," ");
// sb.Append("abd");
// sb.Replace("abd","#c");
// sb.Insert(8,"yse");
// sb.Remove(8,3);  
// // 🎯 متى تستخدم StringBuilder فعليًا؟
// // ✅ استخدمه عندما:

// // تبني نصًا داخل حلقة (loop) تتكرر عشرات أو آلاف المرات
// // لا تعرف مسبقًا طول النص النهائي
// // تحتاج لتعديلات متكررة على نفس النص (إدراج/حذف/استبدال)


// string s1 = "Four: " + 2 + 2;
// Console.WriteLine(s);
// // Four: 22   ⚠️ (غير متوقع!)

// string s1 = "Four: " + (2 + 2);
// Console.WriteLine(s1);
// // Four: 4    ✅ (صحيح)
// // قاعدة ذهبية يجب حفظها: عند دمج ربط نصوص مع جمع أرقام،
// //  استخدم الأقواس دائمًا لتحديد الترتيب الصحيح، وإلا ستُنفَّذ العمليات من اليسار لليمين.





// int c2=Console.Read();
// string c3=Console.ReadLine();
//     char c4=(char)Console.Read();
//     char c5=Console.ReadLine();
//     char c4=Console.Read();
// char c4 = (char)Console.Read(); // ✅ صحيح - استخدم (char) للتحويل
// char c5 = Console.ReadLine(); // ❌ ReadLine() يعيد string وليس char
// char c4 = Console.Read(); // ❌ خطأ 1: c4 معرّفة أصلاً في سطر 249
//                            // ❌ خطأ 2: Read() يعيد int وليس char
//    int c2 = Console.Read();        // ✅ قراءة رقم كود الحرف
// string c3 = Console.ReadLine();             // ✅ قراءة نص كامل
// char c4 = (char)Console.Read();             // ✅ قراءة حرف بتحويل
// char c5 = Console.ReadLine()[0];            // ✅ أخذ أول حرف من النص
// // أو الأبسط لـ c5:
// string temp = Console.ReadLine();
// char c5 = temp[0];                          // ✅ أخذ أول حرف'
// char cc = char.Parse(Console.ReadLine());             
// int cint = int.Parse(Console.ReadLine());             


//         }
// }}

// //         double inv = 0.0;






// //         bool running = true;

// //         while (running)
// //         {
// //             Console.WriteLine("\n1. Deposit money");
// //             Console.WriteLine("2. Withdraw money");
// //             Console.WriteLine("3. Exit");
// //             Console.Write("Choose an option: ");

// //             if (!int.TryParse(Console.ReadLine(), out int choice))
// //             {
// //                 Console.WriteLine("Invalid input, please enter a number.");
// //                 continue;
// //             }

// //             if (choice == 3)
// //             {
// //                 Console.WriteLine("Goodbye!");
// //                 running = false;
// //                 continue;
// //             }

// //             if (choice != 1 && choice != 2)
// //             {
// //                 Console.WriteLine("Invalid choice, please try again.");
// //                 continue;
// //             }

// //             Console.Write(choice == 1 ? "Enter amount to deposit: " : "Enter amount to withdraw: ");
// //             if (!double.TryParse(Console.ReadLine(), out double mon) || mon <= 0)
// //             {
// //                 Console.WriteLine("Invalid amount, must be a positive number.");
// //                 continue;
// //             }

// //             switch (choice)
// //             {
// //                 case 1:
// //                     inv += mon;
// //                     Console.WriteLine($"Deposited: {mon}");
// //                     break;
// //                 case 2:
// //                     if (mon <= inv)
// //                     {
// //                         inv -= mon;
// //                         Console.WriteLine($"Withdrawn: {mon}");
// //                     }
// //                     else
// //                     {
// //                         Console.WriteLine("Insufficient balance!");
// //                     }
// //                     break;
// //             }

// //             Console.WriteLine($"Current balance: {inv:F2}");
// //         }
// //     }
// // }

// //6. حلقة foreach والمصفوفات (القسم 5)المصفوفة (Array): تمثيل لتسلسل مرتب من عناصر
// //  أو أرقام من نفس النوع.  
// //  الحلقة اللانهائية for ( ; ; ): نظراً لأن جميع الأجزاء اختيارية، يمكن الاستغناء عنها وترك الفواصل المنقوطة فقط لإنشاء حلقة لا تنتهي