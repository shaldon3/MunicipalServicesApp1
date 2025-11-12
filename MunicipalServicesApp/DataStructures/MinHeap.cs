using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.DataStructures
{
    public class MinHeap<T> where T : IComparable<T>
    {
        private List<T> _data = new List<T>();

        public int Count => _data.Count;

        public void Add(T item)
        {
            _data.Add(item);
            int i = _data.Count - 1;
            while (i > 0)
            {
                int p = (i - 1) / 2;
                if (_data[p].CompareTo(_data[i]) <= 0) break;
                var tmp = _data[p]; _data[p] = _data[i]; _data[i] = tmp;
                i = p;
            }
        }

        public T Pop()
        {
            if (_data.Count == 0) throw new InvalidOperationException();
            T root = _data[0];
            _data[0] = _data[_data.Count - 1];
            _data.RemoveAt(_data.Count - 1);
            int i = 0;
            while (true)
            {
                int left = 2 * i + 1, right = 2 * i + 2, smallest = i;
                if (left < _data.Count && _data[left].CompareTo(_data[smallest]) < 0) smallest = left;
                if (right < _data.Count && _data[right].CompareTo(_data[smallest]) < 0) smallest = right;
                if (smallest == i) break;
                var tmp = _data[i]; _data[i] = _data[smallest]; _data[smallest] = tmp;
                i = smallest;
            }
            return root;
        }

        public T Peek() => _data.Count > 0 ? _data[0] : default(T);
    }
}
