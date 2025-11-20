using System;

namespace Oefening8_4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Karakter: ");
            char karakter = char.Parse(Console.ReadLine());

            char kleineLetter = char.ToLower(karakter);

            Console.WriteLine($"Kleine letter: {kleineLetter}");
        }
    }
}
