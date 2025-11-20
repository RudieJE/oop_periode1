namespace week6_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            RunProgram();
        }

        static void RunProgram()
        {
            bool isplaying = false;
            
            if (!isplaying)
            {
                PrintMagenta("Game is starting?...");
                Console.Write("Would you like to start a game? Y or N: ");
                string user_input = GetUserInput();
                if (user_input.ToLower() == "y")
                {
                    isplaying = true;
                }
            }
            while (isplaying)
            {
                
                PrintMagenta("Game is running...");
                string number = PickAnumber();
                PickChoiceBasedOnInput(number);

                Console.Write("Would you like to end the game? Y or N: ");
                string user_input = GetUserInput();
                if (user_input.ToLower() == "y")
                {
                    isplaying = false;
                    Console.WriteLine("Goodbye");
                    return;
                }
            }
        }

        static string PickAnumber()
        {
            while (true)
            {
                Console.Write("Choose by either a number from 1 to 7 or a day of the week in order to show the day");
                string user_input = GetUserInput();
                return user_input;

            }
        }



        static void PickChoiceBasedOnInput(string user_input)
        {
            switch (user_input)
            {
                case "1":
                case "maandag":
                    PrintYellow("You picked maandag");
                    break;
                case "2":
                case "dinsdag":
                    PrintYellow("You picked dinsdag");
                    break;
                case "3":
                case "woensdag":
                    PrintYellow("You picked woensdag");
                    break;
                case "4":
                case "donderdag":
                    PrintYellow("You picked donderdag");
                    break;
                case "5":
                case "vrijdag":
                    PrintYellow("You picked vrijdag");
                    break;
                case "6":
                case "zaterdag":
                    PrintYellow("You picked zaterdag");
                    break;
                case "7":
                case "zondag":
                    PrintYellow("You picked zondag");
                    break;
                default:
                    PrintRed("Invalid input, please try again.");
                    break;
            }
        }

        static string GetUserInput()
        {
            string? user_input = Console.ReadLine();
            if (user_input == null)
            {
                return user_input = "GetUserInput() user_input:null";
            }
            else
            {
                return user_input = user_input.ToLower();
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
    }
}
