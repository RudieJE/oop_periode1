namespace date_of_birth_calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            TimeSpan время;
            bool running = true;
            if (running)
            {
                Продалжаем();
                время = ВычислятьДата(ВзятьДата());
                Console.WriteLine($"Разница: {время.Days} дней, {время.Hours} часов, {время.Minutes} минута, {время.Seconds} секунды");
                Console.ReadLine();
            }
            else
            {
                return;
            }
        }

        static DateTime ВзятьДата()
        {
            Console.Write("Enter date (yyyy-MM-dd): ");
            DateTime date = DateTime.Parse(Console.ReadLine());
            Console.Write("Enter time (HH:mm): ");
            TimeSpan time = TimeSpan.Parse(Console.ReadLine());
            DateTime result = date + time;
            return result;
        }

        static TimeSpan ВычислятьДата(DateTime v)
        {
            //Console.WriteLine(now); // e.g. 21/09/2025 14:37:12
            DateTime now = DateTime.Now;
            TimeSpan result = now - v;
            return result;
        }

        static bool Продалжаем()
        {
            bool result = false;
            Console.Write("Would You like to continue? Вы хочете продалжать программа? <Y y || N n>: ");
            string strIn = Console.ReadLine();
            if (strIn == "Y" || strIn == "y")
            {
                result = true;
            }
            else
            {
                result = false;
            }
            return result;
        }
    }
}
