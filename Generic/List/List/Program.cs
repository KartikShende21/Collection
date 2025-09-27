using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace List
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //integer 
            List<int>list=new List<int>();
            list.Add(1);
            list.Add(2);
            list.Add(3);
            list.Add(4);
            list.Add(5);
            list.Add(6);
            list.Add(7);
            list.Add(6);

            if (list.Count>0)
            {
                foreach(var item in list)
                {
                    Console.WriteLine(item);
                }
            }
            // list.Clear();
            //list.Remove(2);
            
            //string
           List<string> list2 = new List<string>(); 
            list2.Add("a");
            list2.Add("b");
            list2.Add("c");
            list2.Add("d");
            list2.Add("h");
            list2.Add("i");
            list2.Add("e");
            list2.Add("f");
            list2.Add("g");
            list2.Add("h");
            list2.Sort();
            list2.Reverse();
            if (list2.Count > 0)
            {
                foreach (var item in list2)
                {
                    Console.WriteLine(item);
                }
            }

        }
    }
}
