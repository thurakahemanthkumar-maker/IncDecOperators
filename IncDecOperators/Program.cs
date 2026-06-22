using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncDecOperators
{
    /*
 * Increment and Decrement Operator:
 * Increment operator is used to increase the value by 1.
 * Decrement operator is used to decrease the value by 1.
 *
 * Types of Increment Operator:
 * 1) Pre Increment (++a): First increases the value, then uses it.
 * 2) Post Increment (a++): First uses the value, then increases it.
 *
 * Types of Decrement Operator:
 * 1) Pre Decrement (--a): First decreases the value, then uses it.
 * 2) Post Decrement (a--): First uses the value, then decreases it.
 */
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 10;

            Console.WriteLine("value of a is " + a);
            Console.WriteLine("before pre increment the value is " + a);
            Console.WriteLine("value while pre increment is " + (++a));
            Console.WriteLine("after incrementing value is " + a);

            int b = 10;

            Console.WriteLine("value of b is " + b);
            Console.WriteLine("before post increment the value is " + b);
            Console.WriteLine("value while post increment the value is " + (b++));
            Console.WriteLine("after post increment value is " + b);

            int c = 10;

            Console.WriteLine("value of c is " + c);
            Console.WriteLine("before pre decrement value is " + c);
            Console.WriteLine("value while pre decrement is " + (--c));
            Console.WriteLine("value after pre decrement is " + c);

            int d = 10;

            Console.WriteLine("value of d is " + d);
            Console.WriteLine("before post decrement value is " + d);
            Console.WriteLine("value while post decrement is " + (d--));
            Console.WriteLine("value after post decrement is " + d);
        }
    }
}