using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Q9
{
    // new() constraint: T must have a public parameterless constructor, so 'new T()' is allowed
    internal class NewExample<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
}
