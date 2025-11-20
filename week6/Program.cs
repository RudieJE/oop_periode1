namespace week6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            GetNumber();
            Console.ReadKey();
            return;

        }

        static void GetNumber()
        {
            string user_input = "";
            int day = 0;
            Console.Write("давай число, geef getal: ");
            user_input = Console.ReadLine();
            if (user_input != null)
            {

                day = Int32.Parse(user_input);
                GetDay(day);
            }
        }

        static void GetDay(int number)
        {


            string day = "";
            string message = "";
            switch (number)
            {

                /*
                 Freezing weather → Морозная погода

                Very cold weather → Очень холодная погода

                Cold weather → Холодная погода

                Normal weather → Нормальная погода

                Warm weather → Тёплая погода

                Very warm weather → Очень тёплая погода

                Very hot weather → Очень жаркая погода 
                 */
                case 1:
                    day = "Понельник";
                    message = "freezing weather Морозная погода";
                    Console.Write("\n день: " + day + " " + message);
                    break;

                case 2:
                    day = "вторник";
                    message = "Very cold weather Очень холодная погода";

                    Console.Write("\n день: " + day + " " + message);
                    break;
                case 3:
                    day = "спреда";
                    message = "cold weather Холодная погода";

                    Console.Write("\n день: " + day + " " + message);
                    break;
                case 4:
                    day = "четверг";
                    message = "normal weather Нормальная погода";

                    Console.Write("\n день: " + day + " " + message);
                    break;
                case 5:
                    day = "пятницы";
                    message = "warm weather Тёплая погода";
                    Console.Write("\n день: " + day + " " + message);
                    break;
                case 6:
                    day = "суботта";
                    message = "very warm weater Тёплая погода";

                    Console.Write("\n день: " + day + " " + message);
                    break;
                case 7:
                    day = "воскресене";
                    message = "very hot weather Очень жаркая погода";
                    Console.Write("\n день: " + day + " " + message);
                    break;

                default:
                    Console.Write("\nне хорошего число");
                    break;

            }

        }
    }
}
