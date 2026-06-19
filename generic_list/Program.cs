using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace generic_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> num = new List<int>();
            num.Add(5);
            num.Add(2);
            num.Add(4);
            num.Add(3);
            num.Add(1);
            Console.WriteLine("Numbers in the list");
            foreach (int i in num)
            {
                Console.WriteLine(i);
            }

            num.Sort();
            Console.WriteLine("After sorting the list");
            foreach (int i in num)
            {
                Console.WriteLine(i);
            }

            num.Remove(4);
            Console.WriteLine("After removing  the element from list");
            foreach (int i in num)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("Total number of elements from the list" + num.Count);
            Console.WriteLine("contains 4 " + num.Contains(4));
            num.Clear();
            Console.WriteLine("Total number of elements from the list" + num.Count);

        }
    }
}
