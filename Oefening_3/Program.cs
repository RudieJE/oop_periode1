using System;

namespace Oefening_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef de lengte of breedte: ");
            int grootte = int.Parse(Console.ReadLine());

            Random random = new Random();

            for (int i = 0; i < grootte; i++)
            {
                for (int j = 0; j < grootte; j++)
                {
                    int getal = random.Next(0, 10);
                    Console.Write(getal);

                    if (j < grootte - 1)
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
