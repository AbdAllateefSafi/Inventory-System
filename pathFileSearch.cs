
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;


class pathFileSearch
{
    public void seachFile( string path)
    {
        
        string  [] extentionEXEfile=Directory.GetFiles(path,"*.exe");
          foreach(string file in extentionEXEfile)
        {
            Console.WriteLine(file);
        }
        string [] extentionEXEfolder=Directory.GetDirectories(path);
        foreach(string pathFolder in extentionEXEfolder)
        {
            // هي الطريقة عشان اخلي كل مجلد يمر عليه من نفس الدالة
            seachFile(pathFolder);
//هنااستخدمنا dfs لانو يتم التعمق في في المجلدات للوصول الى كل الملفات 
        }

    }
 static void Main()
        {
            string targetPath = @"C:\Windows";       
            SearchExeFiles(targetPath);              
        }
}