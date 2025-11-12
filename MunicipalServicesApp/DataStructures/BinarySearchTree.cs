using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.DataStructures
{
    public class BinarySearchTree<TKey, TValue> where TKey : IComparable<TKey>
    {
        public class Node
        {
            public TKey Key;
            public TValue Value;
            public Node Left, Right;
            public Node(TKey k, TValue v) { Key = k; Value = v; }
        }

        public Node Root { get; private set; }

        public void Insert(TKey key, TValue value)
        {
            Root = Insert(Root, key, value);
        }

        private Node Insert(Node node, TKey key, TValue value)
        {
            if (node == null) return new Node(key, value);
            int cmp = key.CompareTo(node.Key);
            if (cmp < 0) node.Left = Insert(node.Left, key, value);
            else if (cmp > 0) node.Right = Insert(node.Right, key, value);
            else node.Value = value; // replace
            return node;
        }

        public TValue Find(TKey key)
        {
            var n = Root;
            while (n != null)
            {
                int cmp = key.CompareTo(n.Key);
                if (cmp == 0) return n.Value;
                n = cmp < 0 ? n.Left : n.Right;
            }
            return default(TValue);
        }

        public IEnumerable<TValue> InOrder()
        {
            var stack = new Stack<Node>();
            var cur = Root;
            while (cur != null || stack.Count > 0)
            {
                while (cur != null) { stack.Push(cur); cur = cur.Left; }
                cur = stack.Pop();
                yield return cur.Value;
                cur = cur.Right;
            }
        }
    }
}
