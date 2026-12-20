using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Q6
{
    //Generic interface: defines a contract that works for any type T
    internal interface IRepository<T>
    {
        void Add(T item);
        void Remove(T item);
        IEnumerable<T> GetAll();
    }
}
