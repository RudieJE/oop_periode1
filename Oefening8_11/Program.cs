using System;

namespace Oefening8_11
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef een woord: ");
            string woord = Console.ReadLine();

            if (woord.Length >= 3)
            {
                string output = woord.Substring(0, 2) + "#" + woord.Substring(3);
                Console.WriteLine($"Output: {output}");
            }
            else
            {
                Console.WriteLine("Het woord is te kort om de 3e letter te vervangen.");
            }
        }
    }
}
