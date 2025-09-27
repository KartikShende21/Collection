using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hashtable_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hashtable table=new Hashtable();
            table.Add(1, "one");
            table.Add(2, "two");
            table.Add(3, "three");
            table.Add(4, "four");
            table.Add(5, "four");
            Console.WriteLine("HashTable element is=");
            foreach(DictionaryEntry entry in table)
            {
                Console.WriteLine(entry.Key+" "+entry.Value);
            }
        }
    }
}
