using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Q7
{
    // struct constraint: T must be a non-nullable value type
    internal struct StructExample<T> where T : struct
    {
         public T Value { get; set; }
    }
}
