using System;

namespace Oefening5_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int getal = random.Next(1, 101);

            Console.WriteLine($"Random geheel getal 1-100: {getal}");
        }
    }
}
