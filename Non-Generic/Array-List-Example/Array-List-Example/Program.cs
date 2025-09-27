using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_List_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList arrayList = new ArrayList();
            arrayList.Add(1);
            arrayList.Add("kartik");
            arrayList.Add(2.845);

            Console.WriteLine("Array List Element=");
            foreach (var i in arrayList)
            {
                Console.WriteLine(i);
            }

        }
    }
}
