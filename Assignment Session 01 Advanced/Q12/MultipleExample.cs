using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Q12
{
    internal class MultipleExample<T> where T : class, IComparable<T>, new()
    {
        // Multiple constraints are comma separated
        // Order: class or struct first, then base class, then interfaces, and new() last
        public T Create()
        {
            return new T();
        }
    }
}
