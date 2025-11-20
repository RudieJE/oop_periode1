Console.OutputEncoding = System.Text.Encoding.UTF8;
namespace ДополнительноеУпражение
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string name;
            string numbers = @"([0-9])";
            string letters = @"([A-Za-z])";
            string lettersAndNumbers = @"([^A-Za-z0-9])";

            Console.WriteLine("Давайте тво/й/е/я имя: ");
            name = Console.ReadLine();

            Console.WriteLine($"Вы ввели: {name}");
            Console.WriteLine("Нажмите любую клавишу, чтобы выйти...");
            Console.ReadKey();
        }
    }
}
