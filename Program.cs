// Console.Write("enter full name: ");
// string fullName = Console.ReadLine()!;

// string[] nameParts = fullName.Split(' ');
// string lastName = nameParts[nameParts.Length - 1];

// Console.WriteLine($"full name: {fullName}");
// Console.WriteLine($"last name: {lastName}");

// Console.Write("enter first name: ");
// string firstName1 = Console.ReadLine()!;

// Console.Write("enter last name: ");
// string lastName1 = Console.ReadLine()!;

// Console.WriteLine($"full name: {firstName1} {lastName1}");

// Console.WriteLine("enter your age: ");
// string age=Console.ReadLine()!;
// Console.WriteLine($"age {age}")

// // sbyte
// // حجمه: 8 bits
// // يقبل: أرقام موجبة وسالبة
// // المدى: من -128 إلى 127
// // القيمة الافتراضية: 0
// sbyte y = 127;




// // short
// // حجمه: 16 bits
// // يقبل: موجبة وسالبة
// // المدى: من -32,768 إلى 32,767
// // القيمة الافتراضية: 0
// short y = 32767;



// // int ⭐ الأكثر استخداماً
// // حجمه: 32 bits
// // يقبل: موجبة وسالبة
// // المدى: من -2,147,483,648 إلى 2,147,483,647
// // القيمة الافتراضية: 0
// // لماذا الأكثر استخداماً؟ لأنه طبيعي للمعالج 32-bit وكافي لمعظم الحسابات
// int year = 2026;



// // long
// // حجمه: 64 bits
// // يقبل: موجبة وسالبة
// // المدى: من -9,223,372,036,854,775,808 إلى 9,223,372,036,854,775,807
// // القيمة الافتراضية: 0L
// long population = 8000000000L;


// // float
// // حجمه: 32 bits
// // للأرقام العشرية
// // القيمة الافتراضية: 0.0f
// // حرف f إلزامي
// float price = 9.99f;


// // double
// // حجمه: 64 bits
// // أدق من float
// // القيمة الافتراضية: 0.0d
// double pi = 3.14159265358979;



// // decimal ⭐ للأموال والحسابات الدقيقة
// // حجمه: 128 bits
// // الأدق في الأرقام العشرية
// // القيمة الافتراضية: 0.0m
// // حرف m إلزامي
// decimal price = 99.99m;



// // bool
// // يقبل قيمتين فقط: true أو false
// // القيمة الافتراضية: false
// bool isMarried = false;


// // char
// // يخزن حرف واحد فقط
// // يُكتب بين علامتي ' '
// // القيمة الافتراضية: '\u0000' (فراغ)
// // ما هو Unicode؟
// // جدول عالمي يعطي كل حرف في كل لغة رقماً خاصاً، مثلاً:
// // حرف a = رقم 97
// // حرف b = رقم 98
// // حرف A = رقم 65
// // مثال:
// char ch = 'a';
// Console.WriteLine("The code of '" + ch + "' is: " + (int)ch);
// // The code of 'a' is: 97
// ch = 'b';
// Console.WriteLine("The code of '" + ch + "' is: " + (int)ch);
// // The code of 'b' is: 98
// ch = 'A';
// Console.WriteLine("The code of '" + ch + "' is: " + (int)ch);
// // The code of 'A' is: 65
// // ملاحظة: (int)ch تحوّل الحرف لرقمه في جدول Unicode.
// // الفرق بين 'A' و 'a':
// // 'A' = 65
// // 'a' = 97
// // الحروف الكبيرة والصغيرة لها أرقام مختلفة!
// char digit = '5';


// // string
// // يخزن نص كامل (سلسلة حروف)
// // يُكتب بين " "
// // القيمة الافتراضية: null
// // يُكتب بين " " (quotation marks)
// // القيمة الافتراضية: null
// // يدعم عمليات كثيرة: دمج، تقسيم، بحث، استبدال
// // Replacement  Searching  Splitting  Concatenation
// string fullName = firstName + " " + lastName;   // دمج (Concatenation)
// string city = "Nablus";



// // object
// // عندما لا نعرف مسبقًا أي نوع بيانات سيُخزَّن في المتغير، أو نريد كتابة كود عام يتعامل مع أي نوع.
// // ماذا يعني "Reference Type"؟
// // النوع object لا يخزن القيمة مباشرة، بل يخزن عنوانًا
// // يقبل أي نوع من البيانات
// // القيمة الافتراضية: null
// object name = "Abdellateef";
// object price2 = 9.99m;



// float negInf = -1.0f / 0.0f;
// Console.WriteLine(negInf); // -Infinity
// float posInf = 1.0f / 0.0f;
// Console.WriteLine(posInf); // Infinity
// float nan = 0.0f / 0.0f;
// Console.WriteLine(nan); // NaN
// //float يحفظ 7 أرقام عشرية فقط — أي رقم بعد السابع يُحذف أو يُقرَّب.
// // مثال:
// float x = 0.123456789f;
// Console.WriteLine(x); // 0.1234568
// float price = 1234567.89f;
// Console.WriteLine(price); // 1234568 ← فقد الأرقام العشرية!




// //حرف d اختياري — لأن كل رقم عشري في C# يُعتبر double تلقائياً
// double doublePI = 3.14;
// Console.WriteLine(doublePI); // 3.14

// double nan = Double.NaN;
// Console.WriteLine(nan); // NaN

// double infinity = Double.PositiveInfinity;
// Console.WriteLine(infinity); // Infinity





// //  نوع الكائن (object)
// // ما هو object؟
// // أبو كل الأنواع في .NET — كل الأنواع ترث منه
// // يقبل أي نوع من البيانات
// // هو Reference Type — يخزن عنوان الذاكرة وليس القيمة مباشرة
// // القيمة الافتراضية: null
// // مثال
// object container1 = 5;        // خزّن رقم صحيح
// object container2 = "Five";   // خزّن نص

// Console.WriteLine("The value of container1 is: " + container1);
// // The value of container1 is: 5
// Console.WriteLine("The value of container2 is: " + container2);
// // The value of container2 is: Five
// // لماذا نستخدم object؟
// // لما لا نعرف مسبقاً نوع البيانات اللي سنخزنها — لكن في الغالب يُفضّل استخدام النوع المحدد لأن object أبطأ.




// // Nullable Types
// // ما هي المشكلة؟
// // الأنواع العادية مثل int و bool و double لا تقبل null:
// // csharpint x = null; // ❌ خطأ!
// // ما هو الحل؟ — Nullable Types!
// // تسمح لك تخزن null في أنواع لا تقبله عادةً.
// // طريقتان لتعريفها:
// // csharp// الطريقة الأولى (الأسهل)
// // int? i = null;
// // الطريقة الثانية (نفس النتيجة)
// Nullable<int> i = null;
// // علامة ? بعد النوع تعني إنه Nullable.
// int i = 5;
// int? ni = i;         // ✅ ممكن تحط int في int?
// Console.WriteLine(ni); // 5
// // ليش هذا يشتغل؟
// // لأن int? يقبل قيم عادية وكمان null.





// // الخصائص المهمة لـ Nullable:
// // 1️⃣ HasValue
// // يخبرك هل في قيمة أم لا:
// int? ni = 5;
// Console.WriteLine(ni.HasValue); // True

// ni = null;
// Console.WriteLine(ni.HasValue); // False
// // عندما تكون قيمة المتغير اختيارية أو غير معروفة بعد >>>>> Nullable
// // لما التكون القيمة اجبارية ومضمومنة استخدم المتغير العادي





// // 2️⃣ Value
// // يرجع القيمة المخزنة:
// int? ni = 5;
// int i = ni.Value;
// Console.WriteLine(i); // 5
// // ⚠️ تحذير: لو استخدمت .Value وهي null بتحصل خطأ:
// ni = null;
// int i = ni.Value; // ❌ System.InvalidOperationException

//  int _ni = null;
// int _i = _ni.Value;   // 💥 InvalidOperationException
// // لو جاولت استخدم .value لمتغير قيمته null .>>>>>>>   InvalidOperationException





// // 3️⃣ GetValueOrDefault()
// // الأأمن — لو في قيمة يرجعها، لو null يرجع الافتراضي (0):
// int? ni = null;
// int i = ni.GetValueOrDefault();
// Console.WriteLine(i); // 0
// // مثال كامل:
// int i = 5;
// int? ni = i;
// Console.WriteLine(ni);           // 5
// Console.WriteLine(ni.HasValue);  // True
// i = ni.Value;
// Console.WriteLine(i);            // 5
// ni = null;
// Console.WriteLine(ni.HasValue);  // False
// i = ni.GetValueOrDefault();
// Console.WriteLine(i);            // 0'


// int? age = null;          // لا يوجد عمر محدد بعد
// double? temperature = null;
// bool? isApproved = null;  // لم يُتخذ قرار بعد (ليس true ولا false)


// // شرح مثال Nullable Types بالتفصيل
// int i = 5;
// int? ni = i;              // تحويل من int عادي إلى int? - مسموح مباشرة
// Console.WriteLine(ni);    // 5

//  i = ni;                // ❌ خطأ! لن يُترجم الكود
// Console.WriteLine(ni.HasValue);   // True




// // 4️⃣ تعيين قيمة جديدة لـ Reference Type
// // str = "Bye";
// // هذا هو الأهم: لا يتم تعديل القيمة القديمة "Hello" في مكانها، بل:

// // يتم تخصيص مكان جديد تمامًا في الـ Heap للقيمة الجديدة "Bye"
// // المتغير str يُعاد توجيهه ليشير للعنوان الجديد
// // القيمة القديمة "Hello" تبقى في الـ Heap لكن بدون أي مرجع يشير إليها (Unreferenced)
// // 
// //  الـ Garbage Collector (نظام التنظيف التلقائي للذاكرة في .NET) سيأتي وينظف هذه القيمة غير المستخدمة لتحرير المساحة

