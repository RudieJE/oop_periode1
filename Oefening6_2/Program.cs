using System;

namespace Oefening6_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef de temperatuur: ");
            int temperatuur = int.Parse(Console.ReadLine());

            string message;

            if (temperatuur < 0)
            {
                message = "Freezing weather";
            }
            else if (temperatuur >= 0 && temperatuur < 10)
            {
                message = "Very Cold weather";
            }
            else if (temperatuur >= 10 && temperatuur < 20)
            {
                message = "Cold weather";
            }
            else if (temperatuur >= 20 && temperatuur < 30)
            {
                message = "Normal in Temp";
            }
            else if (temperatuur >= 30 && temperatuur < 40)
            {
                message = "Its Hot";
            }
            else
            {
                message = "Its Very Hot";
            }

            Console.WriteLine($"Message: {message}.");
        }
    }
}
