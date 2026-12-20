using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Q11
{
    internal class Animal
    {
        public virtual string Speak()
        {
            return "...";
        }
        // Base class constraint: T must be that class or derive from it
        internal class BaseClassExample<T> where T : Animal
        {
            public string MakeSound(T animal)
            {
                return animal.Speak();
            }
        }
    }
}
