using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Q14
{
    internal class SafeList<T>
    {
        private readonly List<T> _items = new();

        public void Add(T item)
        {
            _items.Add(item);
        }

        public T? this[int index]
        {
            get
            {
                if (index >= 0 && index < _items.Count)
                {
                    return _items[index];
                }
                return default;
            }
        }
    }
}
