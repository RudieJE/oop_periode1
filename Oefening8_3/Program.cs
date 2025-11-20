using System;

namespace Oefening8_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef een woord: ");
            string woord = Console.ReadLine();

            string output = woord.Replace('h', '#').Replace('H', '#');

            Console.WriteLine($"Output: {output}");
        }
    }
}
