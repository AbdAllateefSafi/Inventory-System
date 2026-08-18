using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
class UndirectGraph
{
    public int vertice;
    List<T>[]adjList;
public UndirectGraph(int v)
    {
        this.vertice=v;
        adjList=new List<T>[v];

        for(int i; i<v; i++)
        {
            adjList[i] =new List<T>();
        }
    }

public void addEdg(T x , T y)
    {
        adjList[x].Add[y];
        adjList[y].Add[x];
//لان العملية او grafe هي غير متجهلة قمنا بجعل كلاهما يتجه الاى الاخر اي يستطيع كلا منها الذهاب للاخر اي في اتجاهين
    }
public void RecursiveInNode(T node, bool[] visit)
    {
        visit[node]=true;
        // هنا العقدة الممررة من البراميتر يضع لها قيمة true يعني تم زيارتها
        Console.WriteLine($"{node}");

        foreach(int i in adjList[node])
        {
            if (!visit[i])
            {RecursiveInNode(i,visit);
            //هي طريقة Recursive اذا هذا الجار لم يتم زيارته قم وزره بالتوفق مع dfs
            }
        }
    }
public void dfs(T node)
    {
       bool [] b=new bool[vertice];
       //هي المصفوفة عشان بدي اتبع العقدة التى تم زيارتها 
RecursiveInNode(node, b);
            Console.WriteLine();
    }
        
        static void Main()
        {
            UndirectGraph<int> g = new UndirectGraph<int>();
g.addEdg(4,5);
g.addEdg(2,4);
g.addEdg(6,5);
g.addEdg(1,1);
g.addEdg(3,2);
g.addEdg(1,4);
g.addEdg(6,2);
g.dfs(4);
}}