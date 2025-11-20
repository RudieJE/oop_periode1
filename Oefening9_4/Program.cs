using System;

namespace Oefening_4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef een zin op: ");
            string zin = Console.ReadLine();

            string[] woorden = zin.Split(' ');

            Console.WriteLine("Lossen woorden:");

            foreach (string woord in woorden)
            {
                Console.WriteLine(woord);
            }
        }
    }
}
