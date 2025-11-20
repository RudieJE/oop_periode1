using System;

namespace Oefening3_7
{
    class Program
    {
        static void Main(string[] args)
        {
            double temperatuur = 21;
            double temperatuurStijging = 0.78;

            double verwachteTemperatuur = temperatuur + temperatuurStijging;

            Console.WriteLine($"De verwachte temperatuur is {verwachteTemperatuur} graden Celsius");
        }
    }
}
