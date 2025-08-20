using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_7._3
{
    internal class BST
    {
        private Node root; // starting point
        public Node Root { get { return root; } }

        public BST()
        {
            root = null; //initiate root to null
        }
        public void InsertNode(Node tempRoot, int val)
        {
            Node node = new Node(val);
            Node temp = null;
            if (root != null)
            {
                while (tempRoot != null)
                {
                    temp = tempRoot;
                    if (tempRoot.data == val)
                    {
                        Console.WriteLine("Value already exists in the tree.");
                        return; // value already exists, do not insert again
                    }
                    else if (val < tempRoot.data)
                    {
                        tempRoot = tempRoot.left; // go left
                    }
                    else
                    {
                        tempRoot = tempRoot.right; // go right
                    }
                }
                if (val < temp.data)
                {
                    temp.left = node; // insert as left child
                }
                else
                {
                    temp.right = node; // insert as right child
                }
            }
            else
            {
                root = node; // if tree is empty, set root to new node
            }
        }
        public Node Search(int val) //can change output to bool instead if desired
        {
            Node temp = root;
            while (temp != null)
            {
                if (temp.data == val)
                {
                    return temp; // change to True is using Bool return
                }
                else if (val < temp.data)
                {
                    temp = temp.left; // go left
                }
                else
                {
                    temp = temp.right; // go right
                }
            }
            return null; // value not found change to False if using bool return
        }
        //Preorder: Root, Left, Right
        public void PreOrderTraversal(Node tempRoot)
        {
            if (tempRoot != null)
            {
                Console.Write(tempRoot.data + " ");
                PreOrderTraversal(tempRoot.left);
                PreOrderTraversal(tempRoot.right);
            }
        }
        //PostOrder: Left, Right, Root
        public void PostOrderTraversal(Node tempRoot)
        {
            if (tempRoot != null)
            {
                PostOrderTraversal(tempRoot.left);
                PostOrderTraversal(tempRoot.right);
                Console.Write(tempRoot.data + " ");
            }
        }
        //InOrder: Left, Root, Right
        public void InOrderTraversal(Node tempRoot)
        {
            if (tempRoot != null)
            {
                InOrderTraversal(tempRoot.left);
                Console.Write(tempRoot.data + " ");
                InOrderTraversal(tempRoot.right);
            }
        }

        public void SearchAndPrint(int val)
        {
            Console.WriteLine($"Searching for: {val}");
            Node temp = Search(val);
            if (temp == null)
                Console.WriteLine("Value not found.");
            else
            {
                Console.Write($"{val} found, substring from {val} (PreOrder): ");
                PreOrderTraversal(temp);
                Console.WriteLine();
            }
        }
    }
}
