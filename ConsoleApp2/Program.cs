using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Node
    {
        public Node(int value)
        {
            this.value = value;
        }

        public int value { get; set; }
        public Node Next { get; set; }
        public Node Previous { get; set; }
    }

    public class LinkedList
    {
        public Node Root { get; set; }

        public LinkedList() { }

        public LinkedList(int[] values)
        {
            foreach (int value in values)
            {
                Add(value);
            }
        }

        public void Add(int value)
        {
            if (Root == null)
            {
                Root = new Node(value);
                return;
            }

            Node current = Root;
            while (current.Next != null)
            {
                current = current.Next;
            }

            Node newNode = new Node(value);
            current.Next = newNode;
            newNode.Previous = current;
        }

        public int Search(int value)
        {
            Node current = Root;
            int index = 0;

            while (current != null)
            {
                if (current.value == value)
                    return index;

                current = current.Next;
                index++;
            }

            return -1;
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            int[] listdata = new int[] { 1, 2, 3, 4, 5 };
            LinkedList li = new LinkedList(listdata);

            int result = li.Search(3);

            Console.WriteLine($"A 3 indexe: {result}");

            Console.ReadKey();
        }
    }
    class Treenode
    {
        public Treenode(int value)
        {
            this.value = value;
        }
        public int value { get; set; }

        public Treenode Parent { get; set; }
        public Treenode Left { get; set; }
        public Treenode Right { get; set; }

    }
    class Binarytree
    {
        public Binarytree() { }

        public Binarytree(int[] values)
        {
            foreach (int value in values)
            {
                this.Insert(value);
            }
        }
        public Treenode Root { get; set; }
        public void Insert(int value)
        {
            if (Root == null)
            {
                Root = new Treenode(value);
            }
            else
            {
                Treenode currrent = Root;
                while (currrent != null)
                {
                    if (currrent.value > value)
                    {
                        if (currrent.Left == null)
                        {
                            currrent.Left = new Treenode(value);
                            currrent.Left.Parent = currrent;
                            return;
                        }
                        else
                        {
                            currrent = currrent.Left;
                        }

                    }
                    else if (currrent.value < value)
                    {
                        if (currrent.Right == null)
                        {
                            currrent.Right = new Treenode(value);
                            currrent.Right.Parent = currrent;
                            return;
                        }
                        else
                        {
                            currrent = currrent.Right;
                        }
                    }
                    else return;

                }
            }

        }
        public void Inorder(Action<int> action)
        {
            _inorder(Root, action);

        }
        private void _inorder(Treenode root,Action<int> action)
        {
            if (root == null)
            {
                return;
            }
            _inorder(root.Left, action);
            action(root.value);
            _inorder(root.Right, action);
        }
    }
}
       



    








