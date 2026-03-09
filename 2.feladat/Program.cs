using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tomb = new int[20];
            Random rnd = new Random();

            Console.WriteLine("A tömb elemei: ");

            for (int i = 0; i < tomb.Length; i++)
            {
                tomb[i] = rnd.Next(0, 10);
                Console.Write(tomb[i] + "");
            }

            Console.WriteLine();

            Console.Write("Adj meg egy számot 0-9 között: ");
            int.TryParse(Console.ReadLine(), out int szam);

            int db = 0;

            for (int i = 0; i < tomb.Length; i++)
            {
                if (tomb[i] == szam)
                {
                    db++;
                }
            }

            Console.WriteLine($"Ez a szám: {szam}, ennyiszer jelent meg a tömbben: {db} ");
            Console.ReadKey();
        }
    }
}
