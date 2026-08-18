using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text; 
class HashSet<T> : IEnumerable<T>
    {
     
        private Dictionary<T, bool> table;

        public HashSet()
        {
            table = new Dictionary<T, bool>();         
        }

        public int Count = table.Count;

        public void Add(T item)
        {
            table[item] = true;                        
        }

        public bool Find(T item)
        {
            return table.ContainsKey(item);          
        }

        public void Remove(T item)
        {
            table.Remove(item);                    
        }

        public void Clear()
        {
            table.Clear();                            
        }

        public HashSet<T> union(HashSet<T> one)
        {
            var re = new HashSet<T>();
            foreach (T it in this)
                result.Add(it);                      
//هنا لما اقوم اضيف عناصر للمصفوفة الممرررة بعد اضافة عناصر المصفوفة الحالية في حال هنالك تتكرر بين عناصر المصفوفتان يتم حذف احد القيميتن المتكررتين اي اتحاد مع الحفاظ على العناصر المختلفة 
            foreach (T it in one)
                re.Add(it);                     
            return re;                             
        }

        public HashSet<T> intersect(HashSet<T> one)
        {
            var re = new HashSet<T>();
            foreach (T it in this)
            {
                if (one.Find(it))
                    re.Add(it);                  
            }
            return re;                          
        }

        static void Main()
        {
            // اختبار HashedSet
            var set1 = new HashSet<int>();         
            set1.Add(1);
            set1.Add(2);
            set1.Add(4);
            set1.Add(5);
            set1.Add(3);                              

            var set2 = new HashSet<int>();          
            set2.Add(3);
            set2.Add(4);
            set2.Add(5);
            set2.Add(6);

            Console.WriteLine($"A => { set1}");
            Console.WriteLine($"B=> {set2}");
            Console.WriteLine($"عدد عناصر A => {set1.Count}");         

            var union = set1.Union(set2);
            Console.Write(union.OrderBy(x => x));

            var intersect = set1.Intersect(set2);
            Console.Write( intersect.OrderBy(x => x));

            Console.WriteLine($"{set1.Find(3)}");   
            Console.WriteLine($"{setA.Find(7)}");  

            setA.Remove(3);                            
            Console.WriteLine($"{setA.OrderBy(x => x)}");
        }
    }

