namespace week6_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunProgram();
        }

        public static string GetUserInput()
        {
            string? user_input = Console.ReadLine();
            return user_input == null ? user_input = "GetUserInput() user_input:null" : user_input.ToLower();
        }

        public static void RunProgram()
        {
            bool isRunning = false;
            if (!isRunning)
            {
                Console.Write("Would you like to start a game?: ");
                string user_input = GetUserInput();

                if (user_input == "y")
                {
                    isRunning = true;
                }

            }

            while (isRunning)
            {
                PrintMagenta("Game is running...");
                CoinANumber();
                Console.Write("Want to EXIT? Y or N: ");
                string user_input = GetUserInput();
                if (user_input == "y")
                {
                    isRunning = false;
                    Console.WriteLine("Goodbye");
                }
            }
        }

        public static void CoinANumber()
        {
            Console.Write("Coin a number:");
            string user_input = GetUserInput();
            int parsedValue = TryIntParseAndPrint(user_input);
            GetDayNumber(parsedValue);
        }


        public enum NumbersAppendedToDays
        {
            maandag = 1, dinsdag = 2, woensdag = 3, donderdag = 4,
            vrijdag = 5, zaterdag = 6, zondag = 7
        }

        public static void GetDayNumber(int number)
        {
            switch (number)
            {
                case (int)NumbersAppendedToDays.maandag:
                    Console.WriteLine("GetDayByNumber" + (int)NumbersAppendedToDays.maandag);
                    PrintYellow("GetDayByNumber" + (int)NumbersAppendedToDays.maandag + NumbersAppendedToDays.maandag);
                    break;
                case (int)NumbersAppendedToDays.dinsdag:
                    Console.WriteLine("GetDayByNumber" + (int)NumbersAppendedToDays.dinsdag);
                    PrintYellow("GetDayByNumber" + (int)NumbersAppendedToDays.dinsdag + NumbersAppendedToDays.dinsdag);
                    break;
                case (int)NumbersAppendedToDays.woensdag:
                    Console.WriteLine("GetDayByNumber" + (int)NumbersAppendedToDays.woensdag);
                    PrintYellow("GetDayByNumber" + (int)NumbersAppendedToDays.woensdag + NumbersAppendedToDays.woensdag);
                    break;
                case (int)NumbersAppendedToDays.donderdag:
                    Console.WriteLine("GetDayByNumber" + (int)NumbersAppendedToDays.donderdag);
                    PrintYellow("GetDayByNumber" + (int)NumbersAppendedToDays.donderdag + NumbersAppendedToDays.donderdag);
                    break;
                case (int)NumbersAppendedToDays.vrijdag:
                    Console.WriteLine("GetDayByNumber" + (int)NumbersAppendedToDays.vrijdag);
                    PrintYellow("GetDayByNumber" + (int)NumbersAppendedToDays.vrijdag + NumbersAppendedToDays.vrijdag);
                    break;
                case (int)NumbersAppendedToDays.zaterdag:
                    Console.WriteLine("GetDayByNumber" + (int)NumbersAppendedToDays.zaterdag);
                    PrintYellow("GetDayByNumber" + (int)NumbersAppendedToDays.zaterdag + NumbersAppendedToDays.zaterdag);
                    break;
                case (int)NumbersAppendedToDays.zondag:
                    Console.WriteLine("GetDayByNumber" + (int)NumbersAppendedToDays.zondag);
                    PrintYellow("GetDayByNumber" + (int)NumbersAppendedToDays.zondag + NumbersAppendedToDays.zondag);
                    break;
                default:
                    Console.WriteLine("Number Does not exist on the collection");
                    PrintRed("Number Does not exist on the collection");
                    break;
            }
        }

        static void PrintRed(string stringsOf)
        {
            // Set text color to red
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(stringsOf);
            Console.ForegroundColor = ConsoleColor.White;
        }


        static void PrintMagenta(string stringsOf)
        {
            // Set text color to red
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(stringsOf);
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void PrintYellow(string stringsOf)
        {
            // Set text color to red
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(stringsOf);
            Console.ForegroundColor = ConsoleColor.White;
        }

        public static int TryIntParseAndPrint(string? input)
        {
            int result;
            while (true)
            {
                if (int.TryParse(input, out int number))
                {
                    result = number;
                    return result;
                }
                else
                {
                    Console.WriteLine($"Invalid input. Please enter an integer value. You entered: {number}");
                }
            }
        }
    }
}
