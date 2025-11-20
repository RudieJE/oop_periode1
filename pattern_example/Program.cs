namespace pattern_example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            int n = 5;
            int counter;
            int n_nested = 5;
            int counter_nested;
            for (counter = 0; counter < n; counter++)
            {
                for (counter_nested = 0; counter_nested < n_nested; counter_nested++)
                {
                    //inside this for loopw we will print the row
                    Console.Write("o ");
                }
                //inside this loop after iterating the nested loop we want to go to the next line and repeat building the row.
                Console.WriteLine(" ");
            }

            Console.WriteLine("");

            int x = 5;
            int iterator;
            int x_nested = 5;
            int iterator_nested;
            for (iterator = 0; iterator < x; iterator++)
            {
                //in order to have the row printed proportionalle take the iterator of the outer loop,
                //With each iteration in the outer loop, one will be added in the inner loop.
                for (iterator_nested = 0; iterator_nested < iterator; iterator_nested++)
                {
                    Console.Write("*");
                }
                Console.WriteLine("");
            }
            WaitForExit();
        }

        static void WaitForExit()
        {
            Console.ReadKey(true); // waits for any key press
            Environment.Exit(0);   // terminates the application
        }
    }
}
