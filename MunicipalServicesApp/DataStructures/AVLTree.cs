using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.DataStructures
{
    public class AVLTree<TKey, TValue> where TKey : IComparable<TKey>
    {
        public class Node
        {
            public TKey Key;
            public TValue Value;
            public Node Left, Right;
            public int Height;
            public Node(TKey k, TValue v) { Key = k; Value = v; Height = 1; }
        }

        public Node Root { get; private set; }

        private int Height(Node n) => n?.Height ?? 0;

        private int BalanceFactor(Node n) => Height(n.Right) - Height(n.Left);

        private void UpdateHeight(Node n) => n.Height = Math.Max(Height(n.Left), Height(n.Right)) + 1;

        private Node RotateRight(Node y)
        {
            var x = y.Left;
            var T2 = x.Right;
            x.Right = y;
            y.Left = T2;
            UpdateHeight(y); UpdateHeight(x);
            return x;
        }

        private Node RotateLeft(Node x)
        {
            var y = x.Right;
            var T2 = y.Left;
            y.Left = x;
            x.Right = T2;
            UpdateHeight(x); UpdateHeight(y);
            return y;
        }

        private Node Balance(Node node)
        {
            UpdateHeight(node);
            int bf = BalanceFactor(node);
            if (bf < -1)
            {
                if (BalanceFactor(node.Left) > 0)
                    node.Left = RotateLeft(node.Left);
                return RotateRight(node);
            }
            if (bf > 1)
            {
                if (BalanceFactor(node.Right) < 0)
                    node.Right = RotateRight(node.Right);
                return RotateLeft(node);
            }
            return node;
        }

        public void Insert(TKey key, TValue value) => Root = Insert(Root, key, value);

        private Node Insert(Node node, TKey key, TValue value)
        {
            if (node == null) return new Node(key, value);
            int cmp = key.CompareTo(node.Key);
            if (cmp < 0) node.Left = Insert(node.Left, key, value);
            else if (cmp > 0) node.Right = Insert(node.Right, key, value);
            else node.Value = value;
            return Balance(node);
        }

        // In-order traversal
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

        // Range query
        public IEnumerable<TValue> Range(TKey low, TKey high)
        {
            return RangeImpl(Root, low, high);
        }

        private IEnumerable<TValue> RangeImpl(Node node, TKey low, TKey high)
        {
            if (node == null) yield break;
            int cmpLow = node.Key.CompareTo(low);
            int cmpHigh = node.Key.CompareTo(high);
            if (cmpLow > 0)
            {
                foreach (var v in RangeImpl(node.Left, low, high)) yield return v;
            }
            if (cmpLow >= 0 && cmpHigh <= 0) yield return node.Value;
            if (cmpHigh < 0)
            {
                foreach (var v in RangeImpl(node.Right, low, high)) yield return v;
            }
        }
    }
}
