using System;

namespace Oefening_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef de Lengte a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Geef de Lengte b: ");
            double b = double.Parse(Console.ReadLine());

            double uitkomst = Math.Sqrt(a * a + b * b);

            string result = String.Format("Berekende lengte c: {0:F1}", uitkomst);
            Console.WriteLine(result);
        }
    }
}
