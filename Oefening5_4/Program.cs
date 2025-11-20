using System;

namespace Oefening5_4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Jaartal: ");
            int jaar = int.Parse(Console.ReadLine());

            if (jaar % 4 == 0)
            {
                Console.WriteLine("Dit is een schrikkeljaar");
            }
            else
            {
                Console.WriteLine("Dit is GEEN schrikkeljaar");
            }
        }
    }
}
