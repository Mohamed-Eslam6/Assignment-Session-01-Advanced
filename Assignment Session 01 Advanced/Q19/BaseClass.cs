using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Q19
{
    // Generic class can be inherited by closing the type argument, passing T on, or adding parameters
    internal class BaseClass<T>{}
    internal class ClosedChild : BaseClass<int> { }
    internal class OpenChild<T> : BaseClass<T> { }
    internal class ExtendedChild<T, U> : BaseClass<T> { }
}
