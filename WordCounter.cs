
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text; 
class WordCounter
    {
        static void Main()
        {
            string text = File.ReadAllText("Readme.txt", Encoding.UTF8); 
            
     char[] separators = { ' ', '.', ',', '!', '?', '-', '–', '\n', '\r', '\t' };
            string[] words = text.Split(separator);
            Dictionary<string, int> Counter = new Dictionary<string, int>();   
            foreach (string word in words)
            {
                string wordLow = word.ToLower().Trim(); 

                if (string.IsNullOrEmpty(wordLow))   
                    continue;

                if (Counter.ContainsKey(wordLow))
                    Counter[wordLow]++;          
                else
                    Counter[wordLow] = 1;          
            }
// الان انا بدي ارتب النتاىج حسب عدد التكرارت تصاعدي باستخدم OrderBy
            var sortedWords = wordCount.OrderBy(v => v.Value);
            foreach (var p in sortedWords)
                Console.WriteLine($"  {p.Key} → {p.Value}");
        }

    }
