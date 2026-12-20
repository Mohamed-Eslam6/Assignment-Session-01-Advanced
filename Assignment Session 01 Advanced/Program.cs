using Assignment_Session_01_Advanced.Classes;
using Assignment_Session_01_Advanced.Q4;
using System.ComponentModel;

namespace Assignment_Session_01_Advanced
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Answers

            #region Q1

            // Generic class has one or more type parameters that are replaced by real types when it is used
            // Why: type safety (errors at compile no casting, no boxing or unboxing for value types 

            #endregion

            #region Q13

            // 'default' returns the default value of null for reference types, 0 / false / zeroed struct for value types

            #endregion

            #region Q15

            // Covariance (out): More derived type can be used where a less derived one is expected
            // 'out' means T is used only as output (return values)

            #endregion

            #region Q16

            // Contravariance (in): Less derived type can be used where a more derived one is expected
            // 'in' means T is used only as input (parameters)

            #endregion

            #region Q17

            // Covariance (out): keeps the inheritance direction, applies to outputs
            // Contravariance (in): reverses it, applies to inputs
            // Variance works only on interfaces and delegates, with reference types

            #endregion

            #region Q18

            // Each closed generic type is a separate type with its own static members

            #endregion

            #region Test
            
            Contanier<int> c = new Contanier<int>();
            c.Add(5); // 0
            c.Add(6); // 1
            c.Add(3); // 2
            Console.WriteLine(c.Get(0));
            Console.WriteLine(c.Get(1));
            Console.WriteLine(c.Get(2));


            int x = 1, y = 2;
            Console.WriteLine($"x = {x} , y = {y}");
            Swap.swap(ref x, ref y);
            Console.WriteLine("-------------After Swaping-----------");
            Console.WriteLine($"x = {x} , y = {y}"); 

            #endregion

            #endregion
        }
    }
}
