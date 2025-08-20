using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_7._3
{
    internal class Node
    {
        public int data;
        public Node left;
        public Node right;
        public Node(int val)
        {
            data = val;
            left = null;
            right = null;
        }
    }
}
