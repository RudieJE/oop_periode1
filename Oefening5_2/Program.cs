using System;

namespace Oefening5_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Input getal: ");
            int getal = int.Parse(Console.ReadLine());

            if (getal >= 0)
            {
                Console.WriteLine("Het getal is positief");
            }
            else
            {
                Console.WriteLine("Het getal is negatief");
            }
        }
    }
}
