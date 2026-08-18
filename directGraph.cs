using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
class DirectGraph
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
// هنا يكون الاتجاه واحد فقط 
    }
    public void dfs(T node)
    {
       bool [] b=new bool[vertice];
       Queue<int> Q=new Queue<int>();
       b[node]=true;
    Q.Enqueue(node);

        while (Q.Count > 0)
        {
       T current=Q.Dequeue(node);
       Console.WriteLine(current);
       foreach(T i in adjList[current]){

                if (!b[i])
                {
                    b[i]=true;
                        Q.Enqueue(i);
                }
            
            }     
Console.WriteLine();
        }
}
   static void Main()
        {
      
            DirectedGraph g = new DirectedGraph(6);

            g.AddEdge(0, 1);                          
            g.AddEdge(2, 4);                        
            g.AddEdge(5, 1);                          
            g.AddEdge(4, 7);                           
            g.AddEdge(6, 9);                       
            g.dfs(0);   
                                          
        }
    }
