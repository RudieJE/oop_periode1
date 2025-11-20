using System;

namespace Oefening4_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Type een geheel getal: ");
            int getal = int.Parse(Console.ReadLine());

            Console.WriteLine($"Het ingevoerde getal is: {getal}");
        }
    }
}
