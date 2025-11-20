using System;

namespace Oefening5_3
{
    class Program
    {
        static void Main(string[] args)
        {
            double appels = 3.45;
            double peren = 4.01;

            Console.WriteLine($"Appels: {appels}");
            Console.WriteLine($"Peren: {peren}");

            if (appels == peren)
            {
                Console.WriteLine("Appels zijn WEL even duur als peren");
            }
            else
            {
                Console.WriteLine("Appels zijn NIET even duur als peren");
            }
        }
    }
}
