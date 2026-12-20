using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Q5
{
    internal static class FindMax
    {
        public static T Max<T>(T[] items) where T : IComparable<T>
        {
            T max = items[0];
            for (int i = 1; i < items.Length; i++)
            {
                if (items[i].CompareTo(max) > 0)
                {
                    max = items[i];
                }
            }
            return max;
        }
    }
}
