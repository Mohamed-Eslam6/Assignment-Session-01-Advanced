using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Q3
{
    // Multiple type parameters: let one generic type work with several independent types
    internal class Pair<TKey , TValue>
    {
        public TKey Key { get; }
        public TValue Value { get; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public override string ToString()
        {
            return $"Value : {Value} , Key : {Key}";
        }
    }
}
