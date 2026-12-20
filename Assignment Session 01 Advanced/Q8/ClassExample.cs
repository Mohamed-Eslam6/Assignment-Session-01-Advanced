using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Q8
{
    // class constraint: T must be a reference type
    internal class ClassExample<T> where T : class
    {
        public T? Value { get; set; }
    }
}
