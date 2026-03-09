using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace doga
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tomb = new int[15];
            Random rnd = new Random();

            for (int i = 0; i < tomb.Length; i++)
            {
                tomb[i] = rnd.Next(1, 101);
            }

            for (int i = 0; i < tomb.Length; i++)
            {
                Console.Write(tomb[i]);

                if (i<tomb.Length - 1)
                {
                    Console.Write(",");
                }
            }
            Console.ReadKey();
        }
    }
}
