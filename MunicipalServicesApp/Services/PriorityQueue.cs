using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.Services
{
    // Simple PriorityQueue for .NET Framework using SortedDictionary<int, Queue<T>>
    public class PriorityQueue<T>
    {
        private readonly SortedDictionary<int, Queue<T>> _dict;

        // if ascending false => higher int means higher priority (we iterate descending)
        private readonly bool _ascending;

        public PriorityQueue(bool ascending = false)
        {
            _ascending = ascending;
            _dict = new SortedDictionary<int, Queue<T>>();
        }

        public void Enqueue(T item, int priority)
        {
            int key = priority;
            if (!_dict.ContainsKey(key))
                _dict[key] = new Queue<T>();
            _dict[key].Enqueue(item);
        }

        public T Dequeue()
        {
            if (_dict.Count == 0)
                throw new InvalidOperationException("Empty priority queue");

            // Choose key to remove based on ordering preference
            int key = _ascending ? FirstKey() : LastKey();
            var q = _dict[key];
            var item = q.Dequeue();
            if (q.Count == 0)
                _dict.Remove(key);
            return item;
        }

        private int FirstKey()
        {
            foreach (var k in _dict.Keys)
                return k;
            throw new InvalidOperationException("No keys");
        }

        private int LastKey()
        {
            int key = 0;
            var enumerator = _dict.Keys.GetEnumerator();
            while (enumerator.MoveNext())
            {
                key = enumerator.Current;
            }
            return key;
        }

        public bool Any()
        {
            return _dict.Count > 0;
        }
    }
}
