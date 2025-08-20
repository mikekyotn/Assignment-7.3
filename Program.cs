namespace Assignment_7._3
{
    //Given the root of a binary search tree (BST) and an integer val.
    //Find the node in the BST that the node's value equals val and return the subtree
    //rooted with that node. If such a node does not exist, return null.
    //Status: Complete
    internal class Program
    {
        static void Main(string[] args)
        {
            //build a test BST
            BST tree = new BST();
            tree.InsertNode(tree.Root, 50);
            tree.InsertNode(tree.Root, 30);
            tree.InsertNode(tree.Root, 70);
            tree.InsertNode(tree.Root, 20);
            tree.InsertNode(tree.Root, 40);
            tree.InsertNode(tree.Root, 80);
            tree.InsertNode(tree.Root, 90);
            tree.InsertNode(tree.Root, 75);
            Console.Write("InOrder Print: ");
            tree.InOrderTraversal(tree.Root);
            Console.WriteLine();
            Console.Write("PreOrderPrint: ");
            tree.PreOrderTraversal(tree.Root);
            Console.WriteLine();
            tree.SearchAndPrint(80);
            tree.SearchAndPrint(10);
            
            Console.ReadKey();
        }
    }
}
