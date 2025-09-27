using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stack_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack s = new Stack();
            s.Push("First");
            s.Push("Second");
            s.Push("Third");

            Console.WriteLine(s.Pop()); // Third
            Console.WriteLine(s.Pop()); // Second

            Console.ReadLine();
        }
    }
}
