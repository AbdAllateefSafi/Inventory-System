using System;
using System.Collections.Generic;


class TreeNode<T>

{
    public T value;
     public List<TreeNode<T>> Child{get;set;}

     public TreeNode(T Value){
        this.value=Value;
        Child=new List<TreeNode<T>>();
    }


}
class Children
{
    public int leafCount;
    public int internalCount;

    public void CountNode(TreeNode<T> node)
    {
        if (node == unll)
        {
            return;
        }
        if (node.Child.Count == 0)
        {
            leafCount++;
        }
        else
        {
            internalCount++;
// هي الطريقة اسمها DFS عشان تقدر اتعمق داخل الشجرة وادخل على كل ابن واشوف هل هل الابن يحتوى على ابناء ام هو اخر ابن 
        foreach (var Child in node.Child)
            {
               CountNode(Child); 
            }
    }

}

   
       var root=new TreeNode<int>();
       var node1=new TreeNode<int>();
       var node2=new TreeNode<int>();
       var node3=new TreeNode<int>();
       var node4=new TreeNode<int>();
              var node5=new TreeNode<int>();
       var node6=new TreeNode<int>();

root.Child.Add(node1);
root.Child.Add(node2);
node1.Child.Add(node3);
node1.Child.Add(node4);
node2.Child.Add(node5);
node2.Child.Add(node6);
Children c= new Children();
c.CountNode(root);


    }
}
