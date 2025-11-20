using System;

namespace Oefening6_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geeft de grade: ");
            char grade = char.Parse(Console.ReadLine());

            string beschrijving;

            switch (grade)
            {
                case 'E':
                    beschrijving = "Excellent";
                    break;
                case 'V':
                    beschrijving = "Very Good";
                    break;
                case 'G':
                    beschrijving = "Good";
                    break;
                case 'A':
                    beschrijving = "Average";
                    break;
                case 'F':
                    beschrijving = "Fail";
                    break;
                default:
                    beschrijving = "Onbekende grade";
                    break;
            }

            Console.WriteLine($"In woorden is dat: {beschrijving}");
        }
    }
}
