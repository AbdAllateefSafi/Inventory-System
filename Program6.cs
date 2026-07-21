using System;

class Program6
{
    static void Main()
    {
        // هي try لتعامل مع الخطا بحيث ما يوقف البرنامج وينفذ سطر معين عند حدوث اي خطا مثل ادخل خطا او التعامل مع مصفوفة فلرغة او التقسيم على صفر
        try
        {
           // يطبع تاريخ ووقت تشغيل البرنامج.
            Console.WriteLine("Date , Time =>" + DateTime.Now);
            Random random = new Random();
            int[] listprices = new int[5];
            for (int i = 0; i < listprices.Length; i++)
            {
                listprices[i] = random.Next(10, 201);
            }
            Console.WriteLine("Prices:");
            for (int i = 0; i < listprices.Length; i++)
            {
                Console.WriteLine(listprices[i] );
            }
            int max = MaxPrice(listprices, 0);
            Console.WriteLine("Highest Price =>" + max );
        }
        catch (Exception error)
        {
            Console.WriteLine(error.Message);
        }
        finally
        {
            Console.WriteLine("Program finished.");
        }
    }
    static int MaxPrice(int[] price, int index)
    {
        if (index == price.Length - 1)
        {
            return price[index];
        }
        int max = MaxPrice(price, index + 1);
        if (price[index] > max)
        {
            return price[index];
        }
        else
        {
            return max;
        }
    }
}