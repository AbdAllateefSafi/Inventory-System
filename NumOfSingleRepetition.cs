using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
class NumOfSingleRepetition
{
    static void main()
    {
        int[] num=[1,3,4,5,6,5,3,23,6,3,2,7,8,6,56,7,8,5,6,8,5,34,3,2,4,6];
        Dictionary<int, int> saveOdd=new Directory<int, int>();
foreach(var num1 in num)
        {
            if (saveOdd.ContainsKey(num1))
            {
                saveOdd[num1]++;
            }
            else
            {
                saveOdd[num1]=1;
            }
        }
        
            
      var result = sequence.Where(num => freq[num] % 2 == 0).ToList();
// هي الخطوة تقوم بحذف الفتاح الذي يبلغ قيمته عدد فردي وقيمته تعتمد على عدد العناصر الذي هو يشير عليها 
            Console.Write($"المتتالية بعد الحذف {result}");
        
    }

}
