using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Q10
{
    internal interface IShape
    {
        double Area();
    }

    // Interface constraint: T must implement the interface, so its members can be called
    internal class InterfaceExample<T> where T : IShape
    {
        public double GetArea(T shape)
        {
            return shape.Area();
        }
    }
}
