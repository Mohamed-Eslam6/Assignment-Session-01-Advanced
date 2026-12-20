using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Q4
{
    internal static class Swap
    {
        //Generic method: declares its own type parameter the compiler usually infers T from the arguments
        public static void swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }
}
