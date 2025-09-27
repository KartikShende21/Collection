using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stack
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> s = new Stack<int>();
            s.Push(1);
            s.Push(2);
            s.Push(3);
                
            s.Push(4);
            s.Push(5);
            s.Push(6);

            s.Push(7);
            s.Push(8);
            s.Push(9);
            s.Pop();
            foreach(int i in s) {Console.WriteLine(i); }
        }
    }
}
