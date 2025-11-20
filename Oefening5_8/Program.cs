using System;

namespace Oefening5_8
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef een getal: ");
            int getal = int.Parse(Console.ReadLine());

            if (getal % 7 == 0)
            {
                Console.WriteLine("Dit getal is WEL deelbaar door 7");
            }
            else
            {
                Console.WriteLine("Dit getal is NIET deelbaar door 7");
            }
        }
    }
}
