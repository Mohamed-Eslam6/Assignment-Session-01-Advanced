using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Classes
{
    internal class Contanier<T>
    {
        private readonly List<T> _items = new();

        public void Add(T item)
        {
            _items.Add(item);
        }
        public T Get(int index)
        {
            for(int i = 0; i < _items.Count; i++)
            {
                if(i == index)
                {
                    return _items[i];
                }
            }
            throw new Exception("Not Valid Item");
        }
    }
}
