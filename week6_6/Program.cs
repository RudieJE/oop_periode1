namespace week6_6
{
    internal class Program
    {
        /*  
         *  Oefening6_6
            Maak een raad spelletje: laat de gebruiker een getal invoeren in woorden van een t/m zes. 
            Programmeer een vast getal voor deze eerste opzet. Als de gebruiker gewonnen, verloren, of verkeerd heeft ingevoerd dan meld je dat.  
         */
        static void Main(string[] args)
        {
            RunProgram();
            return;
        }

        static void RunProgram()
        {
            //run the main loop of the program isPlaying=true
            bool isPlaying = false;

            Console.Write("Would you like to play? Press either Y y or N n: ");
            string answer = Console.ReadLine()?.ToUpper();

            if (answer == "Y")
            {
                isPlaying = true;
            }
            else
            {
                return; // exit if N or anything else
            }

            while (isPlaying)
            {
                Playy();

                Console.Write("Would you like to EXIT? Y or N? ");
                answer = Console.ReadLine()?.ToUpper();

                if (answer == "N")
                {
                    isPlaying = true;
                }
                else
                {
                    isPlaying = false;
                }
            }
        }
        static void Playy()
        {
            int userNumber;

            while (true)
            {
                Console.Write("Guess the number 1 t/m 6: ");
                string userInput = Console.ReadLine();

                if (int.TryParse(userInput, out userNumber) && userNumber >= 1 && userNumber <= 6)
                {
                    break; // valid input, leave loop
                }
                else
                {
                    Console.WriteLine("Invalid input, please enter a number between 1 and 6.");
                }
            }

            int answer = CreateRandomNumber();
            bool winner = CheckAnswer(answer, userNumber);

            if (winner)
            {
                PrintYellow("You have Won!! The number was " + MapNumberToString(answer) + " And your answer was: " + MapNumberToString(userNumber));
                Console.WriteLine("You have won! The number was " + MapNumberToString(answer) + " And your answer was: " + MapNumberToString(userNumber));
            }
            else
            {
                PrintRed("You have lost! The number was " + MapNumberToString(answer) + " And your answer was: " + MapNumberToString(userNumber));
                Console.WriteLine("You have lost! The number was " + MapNumberToString(answer) + " And your answer was: " + MapNumberToString(userNumber));
            }
        }



        static void PrintRed(string stringsOf)
        {
            // Set text color to red
            Console.ForegroundColor = ConsoleColor.Red;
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

        static int CreateRandomNumber()
        {
            Random rnd = new Random();
            // Random integer between 0 and 6
            int num1 = rnd.Next(7);
            string message = "Random int (0–6): " + num1;
            // Random integer between 50 and 100 (exclusive upper bound)
            int num2 = rnd.Next(50, 100);
            string message1 = "Random int (50-99): " + num2;
            // Random double between 0.0 and 1.0
            double num3 = rnd.NextDouble();
            string message3 = "Random double (0.0-1.0): " + num3.ToString();
            return num1;
        }


        static string MapNumberToString(int number)
        {
            string stringNumber = "";
            switch (number)
            {
                case 1:
                    stringNumber = "een";
                    break;
                case 2:
                    stringNumber = "twee";
                    break;
                case 3:
                    stringNumber = "drie";
                    break;
                case 4:
                    stringNumber = "vier";
                    break;
                case 5:
                    stringNumber = "vijf";
                    break;
                case 6:
                    stringNumber = "zes";
                    break;
            }
            return stringNumber;
        }

        static bool CheckAnswer(int answer, int input)
        {
            return answer != input ? false : true;
        }


    }
}
