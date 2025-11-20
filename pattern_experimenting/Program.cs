namespace pattern_experimenting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //состроите треугольник. объяснение от интернета. сылку: https://www.youtube.com/watch?v=xzstcj3Cuso
            Console.WriteLine("Hello, World!");
            LeftTriangle();
            Console.WriteLine("");
            RightTriangle();
        }

        static void LeftTriangle()
        {
            int n = 5;
            int counter;

            int n_nested = 5;
            int counter_nested;

            int x_nested = 0;
            int iterator_nested;

            for (counter = 0; counter <= n; counter++)
            {
                for (counter_nested = counter; counter_nested <= n_nested; counter_nested++)
                {
                    Console.Write("N ");
                }
                for (iterator_nested = counter; iterator_nested >= x_nested; iterator_nested--)
                //instead of counting up, counting down and instead of equalizing lesser than, it's greater than.
                {
                    Console.Write("I ");
                }

                Console.WriteLine(" ");
            }

        }

        static void RightTriangle()
        {
            int n = 5;
            int counter;
            int n_nested = 5;
            int counter_nested;
            for (counter = 0; counter <= n; counter++)
            {
                for (counter_nested = counter; counter_nested <= n_nested; counter_nested++)
                {
                    //inside this for loopw we will print the row
                    Console.Write("o ");
                }
                //inside this loop after iterating the nested loop we want to go to the next line and repeat building the row.
                Console.WriteLine(" ");
            }

        }
    }
}
