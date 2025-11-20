namespace toets
{
    internal class Program
    {
        static void Main(string[] args)
        {

            float gewichtKG = 76f;
            float lengteM = 1.86f;
            float bmi;

            bmi = gewichtKG / (lengteM * lengteM);
            Console.WriteLine("Het bmi is: " + bmi);
            Console.WriteLine("============================================");
            Console.WriteLine("Het bmi is: " + bmi + " Lengte in M: " + lengteM + " Gewicht in KG: " + gewichtKG);
            Console.ReadLine();

        }
    }
}
