using System;

namespace Oefening8_8
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef een woord: ");
            string woord = Console.ReadLine();

            for (int i = 0; i < woord.Length; i++)
            {
                Console.WriteLine(woord);
            }
        }
    }
}
