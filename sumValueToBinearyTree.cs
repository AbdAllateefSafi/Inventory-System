
using System;
using System.Collections;
using System.Collections.Generic;
class BinaryTree
{
    public T value;
    public BinaryTree left;
        public BinaryTree right;

public BinaryTree(T value)
    {
     this.value=value;   
    }
}
class sumLevel
{
  public void calculatSum(BinaryTree root)
    {
        if (root == null)
        {
            return;
        }
        // هنا استخدمنا الطابور لانو الاانسب ل BFS واستحدمنا bfs لانو هنا انا احتاج ان امر على كل المستويات بالترتيب 
            Queue<BinaryTree> Q=new Queue<BinaryTree>();
            Q.Enqueue(root);
            var level=0;
        while (Q.Count > 0)
        {
           int Slevel=Q.Count;
            int sumLevel=0;
            for(int i; i<Slevel; i++)
            {
                BinaryTree B=Q.Dequeue();
                sumLevel+=B.value;
                if (B.left != null)
                {
                    Q.Enqueue(B.left);

                }
                 if (B.right != null)
                {
                    Q.Enqueue(B.right);

                }
Console.WriteLine($"sum level{level++}");

            }


        }




    }  
    static void Main()
    {
var root=new BinaryTree(1);
root.left=new BinaryTree(2);
root.right=new BinaryTree(3);
root.left.left=new BinaryTree(4);
root.left.right=new BinaryTree(5);
root.right.left=new BinaryTree(6);
root.right.right=new BinaryTree(7);
calculatSum(root);
    }


}
