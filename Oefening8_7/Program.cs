using System;

namespace Oefening8_7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef je naam: ");
            string naam = Console.ReadLine();

            for (int i = 0; i < naam.Length; i++)
            {
                Console.WriteLine(naam[i]);
            }
        }
    }
}
