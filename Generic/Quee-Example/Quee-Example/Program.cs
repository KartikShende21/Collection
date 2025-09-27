using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quee_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<int>q= new Queue<int>();
            q.Enqueue(1);
            q.Enqueue(2);
            q.Enqueue(3);
            q.Enqueue(4);
            q.Enqueue(5);
            q.Dequeue();
            foreach(int i in q)
            {
                Console.WriteLine(i);
            }
        }
    }
}
