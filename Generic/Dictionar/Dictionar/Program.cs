using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictionar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int,string> d=new Dictionary<int,string>();
            d.Add(1,"Kartik");
            d.Add(2, "Akash");
            d.Add(3, "amit");
            d.Add(4, "Kartik");
            if (d.Count>0)
            {
                foreach(var item in d)
                {
                    //Console.WriteLine(item);
                    Console.WriteLine("Id="+item.Key+" "+"value="+item.Value);
                }
            }
        }
    }
}
