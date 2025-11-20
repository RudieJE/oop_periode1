using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace calculating_with_pi
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Expand with functionality in order to catch the error that are given the user inputs undesired datatypes

            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            IntPtr consoleHandle = GetConsoleWindow();

            // Get current window rect
            GetWindowRect(consoleHandle, out RECT rect);

            // Move and resize (x=100, y=100, width=800px, height=600px)
            MoveWindow(consoleHandle, 100, 100, 1600, 800, true);

            bool running = true;
            while (running)
            {

                try
                {
                    string result;
                    result = СпрашивайФигура();
                    dynamic? result_dynamic;
                    result_dynamic = ПроверятьтекстТакжеПереводить(result);
                    Dictionary<string, double> result_dictionary;

                    result_dictionary = СпрашивайУказания(result_dynamic);
                    //Will rewrite the calculation function in order to make the type of figure that is used visible with proper unit naming when serving the answer.
                    Dictionary<string, dynamic> result_Определять = Определять(result_dynamic, result_dictionary);
                    string отвечание = "The answer is: " + result_Определять["результат"].ToString() + " фигура использовало: " + result_Определять["фигура"];
                    Console.WriteLine(отвечание);
                }
                catch (Exception e)
                {

                    Console.Write("======================================================================================================================================================================\n\n\n" + e + "\n\n\n======================================================================================================================================================================\n\n\n\n");
                }

            }


        }

        static Dictionary<string, dynamic> Определять(string фигура, Dictionary<string, double> параметры)
        {
            string ошибокСообшение = "Ошибка: введены некорректные данные — неверный тип.";
            double результат = 0.00;
            Dictionary<string, dynamic> отвечание = new Dictionary<string, dynamic>();

            // helper function to safely retrieve parameters
            double GetParam(string name)
            {
                if (!параметры.TryGetValue(name, out double value))
                    throw new ArgumentException($"Отсутствует параметр: {name}");
                return value;
            }

            switch (фигура.ToLower())
            {
                case "треугольник":
                case "triangle":
                case "driehoek":
                    {
                        double основание = GetParam("основание");
                        double высото = GetParam("высото");
                        результат = (основание * высото) / 2;
                        отвечание["результат"] = результат;
                        отвечание["фигура"] = фигура;
                        return отвечание;
                    }

                case "квадрат":
                case "square":
                case "vierkant":
                case "прямоугольник":
                case "rechthoek":
                case "rectangle":
                    {
                        double высото = GetParam("высото");
                        double длина = GetParam("длина");
                        отвечание["результат"] = результат;
                        отвечание["фигура"] = фигура;
                        return отвечание;
                    }

                case "circle":
                case "cirkel":
                case "круг":
                    {
                        double радиус = GetParam("радиус");
                        результат = Math.PI * радиус * радиус;
                        отвечание["результат"] = результат;
                        отвечание["фигура"] = фигура;
                        return отвечание;
                    }

                case "цилиндр":
                case "cilinder":
                case "cylinder":
                    {
                        double радиус = GetParam("радиус");
                        double высото = GetParam("высото");
                        результат = радиус * радиус * Math.PI * высото;
                        отвечание["результат"] = результат;
                        отвечание["фигура"] = фигура;
                        return отвечание;
                    }

                case "конус":
                case "cone":
                case "kegel":
                    {
                        double радиус = GetParam("радиус");
                        double высото = GetParam("высото");
                        результат = (радиус * радиус * Math.PI * высото) / 3;
                        отвечание["результат"] = результат;
                        отвечание["фигура"] = фигура;
                        return отвечание;
                    }

                case "шар":
                case "sphere":
                case "bol":
                    {
                        double радиус = GetParam("радиус");
                        результат = (4.0 / 3.0) * Math.PI * Math.Pow(радиус, 3);
                        отвечание["результат"] = результат;
                        отвечание["фигура"] = фигура;
                        return отвечание;
                    }

                case "куб":
                case "cube":
                case "kubus":
                    {
                        double ширина = GetParam("ширина");
                        double высото = GetParam("высото");
                        double длина = GetParam("длина");
                        результат = ширина * высото * длина;
                        отвечание["результат"] = результат;
                        отвечание["фигура"] = фигура;
                        return отвечание;
                    }

                case "пирамида":
                case "piramide":
                case "piramid":
                    {
                        double основание = GetParam("основание");
                        double высото = GetParam("высото");
                        результат = (основание * высото) / 3;
                        отвечание["результат"] = результат;
                        отвечание["фигура"] = фигура;
                        return отвечание;
                    }

                default:
                    throw new ArgumentException(ошибокСообшение);
            }
        }
        static dynamic ПроверятьтекстТакжеПереводить(string текст)
        {
            //check tekst and translate to proper datatype
            string числа_патроны = @"^\d+$"; //numberPattern Числа (digits 0–9)
            string Латинские_буквы = @"^[A-Za-z]+$"; //latinLetters Латинские буквы (A–Z, a–z)
            string кирилическиеБуквые = @"^\p{IsCyrillic}+$"; //кириллические буквы (А–Я, а–я, Ё, ё)
            string ошибокСообшение = "Ошибка: введены некорректные данные — неверный тип."; //errormessage

            //string Специальные_символы = @"[^A-Za-z0-9-А-Яа-яЁё]"; //specialCharacters Специальные символы (не цифры и не латинские буквы)

            //case string s when Regex.IsMatch(s, Специальные_символы):
            //    char newS = Char.Parse(s);
            //    return newS;
            string input = "Привет";
            bool isCyrillic = Regex.IsMatch(input, кирилическиеБуквые);
            bool isCyril = Regex.IsMatch(текст, кирилическиеБуквые);

            Console.WriteLine($"DEBUG: [{текст}] length={текст.Length}");
            Console.WriteLine("is cyrillic: " + isCyrillic);
            Console.WriteLine("есть кирил: " + isCyril);



            switch (текст)
            {
                case string ж when Regex.IsMatch(ж, кирилическиеБуквые):
                    string newЖ = ж;
                    return newЖ;

                case string y when Regex.IsMatch(y, Латинские_буквы):
                    string newY = y;
                    return newY;
                case string x when Regex.IsMatch(x, числа_патроны):
                    double newX = double.Parse(x);
                    return newX;

                default:
                    ошибокСообшение = "эти потроны не совсем соединить pattern does not match";
                    throw new ArgumentException(ошибокСообшение);
            }

        }
        static string СпрашивайФигура()
        {
            //ask what form type
            string какойФорм = "какой форм вы хочет вычислить? Welke vorm wil je gaan berekenen?: ";
            string ошибокСообшение = "Ошибка: введены некорректные данные — неверный тип."; //errormessage
            string фигура;

            Console.Write(какойФорм);
            фигура = Console.ReadLine();
            dynamic scopedФигура = ПроверятьтекстТакжеПереводить(фигура);

            if (фигура != null && scopedФигура != null)
            {

                if (scopedФигура is string)
                {
                    фигура = scopedФигура;
                }
                else
                {
                    throw new ArgumentException("СпрашивайФигура() => фигура[" + фигура + "], => scopedФигура[" + scopedФигура + "] " + ошибокСообшение);
                }
            }
            else
            {
                throw new ArgumentException("СпрашивайФигура() => фигура[" + фигура + "], => scopedФигура[" + scopedФигура + "] " + ошибокСообшение);

            }
            return фигура;
        }
        static Dictionary<string, double> СпрашивайУказания(string фигура)
        {
            string ошибокСообшение = "Ошибка: введены некорректные фигура — неверный тип. Incorrect given figure"; //errormessage
            string вопроскДавайоснование = "Какое основание? (What is the base?)";
            string вопроскДавайвысото = "Какая высота? (What is the height)?: ";
            string вопроскДавайдлина = "Какая длина? (What is the length?)";
            string вопроскДавайширина = "Какая ширина? (What is the width?)";
            string вопроскДавайРадиус = "Какой радиус? (What is the radius?)";
            Dictionary<string, double> параметры = new Dictionary<string, double>();
            switch (фигура)
            {
                case "цилиндр":
                case "Цилиндр":
                case "Cilinder":
                case "cilinder":
                case "Cylinder":
                case "cylinder":
                    //результат = радиус * радиус * Math.PI * высото;
                    Console.Write(вопроскДавайвысото); //height
                    параметры["высото"] = ПроверятьтекстТакжеПереводить(Console.ReadLine()); //height
                    Console.Write(вопроскДавайРадиус); //radius
                    параметры["радиус"] = ПроверятьтекстТакжеПереводить(Console.ReadLine()); //radius
                    return параметры;
                case "конус":
                case "Конус":
                case "Cone":
                case "cone":
                case "Kegel":
                case "kegel":
                    //результат = (радиус * радиус * Math.PI * высото) * 1 / 3;
                    Console.Write(вопроскДавайвысото); //height
                    параметры["высото"] = ПроверятьтекстТакжеПереводить(Console.ReadLine());
                    Console.Write(вопроскДавайРадиус);//height
                    параметры["радиус"] = ПроверятьтекстТакжеПереводить(Console.ReadLine()); //radius
                    return параметры;
                case "шар":
                case "Sphere":
                case "sphere":
                case "Bol":
                case "bol":
                    //результат = (радиус * радиус * радиус * Math.PI) * 1 / 4;
                    Console.Write(вопроскДавайРадиус);
                    параметры["радиус"] = ПроверятьтекстТакжеПереводить(Console.ReadLine()); //radius
                    return параметры;
                case "куб":
                case "Куб":
                case "Kubus":
                case "kubus":
                case "Cube":
                case "cube":
                    //результат = ширина * высото * длина;
                    Console.Write(вопроскДавайвысото); //height
                    параметры["высото"] = ПроверятьтекстТакжеПереводить(Console.ReadLine()); //height
                    Console.Write(вопроскДавайширина);
                    параметры["ширина"] = ПроверятьтекстТакжеПереводить(Console.ReadLine()); //width
                    Console.Write(вопроскДавайдлина);
                    параметры["длина "] = ПроверятьтекстТакжеПереводить(Console.ReadLine()); //length
                    return параметры;
                case "пирамида":
                case "Пирамида":
                case "Piramide":
                case "piramide":
                case "piramid":
                case "Piramid":
                    //результат = (основание * высото) * 1 / 3;
                    Console.Write(вопроскДавайвысото); //height
                    параметры["высото"] = ПроверятьтекстТакжеПереводить(Console.ReadLine()); //height
                    Console.Write(вопроскДавайоснование);
                    параметры["основание"] = ПроверятьтекстТакжеПереводить(Console.ReadLine()); //base
                    return параметры;
                case "треугольник":
                case "Треугольник":
                case "triangle":
                case "Triangle":
                case "Driehoek":
                case "driehoek":
                    //результат = (основание * длина) / 2; // some calculation
                    Console.Write(вопроскДавайоснование);
                    параметры["основание"] = ПроверятьтекстТакжеПереводить(Console.ReadLine());
                    Console.Write(вопроскДавайвысото);
                    параметры["высото"] = ПроверятьтекстТакжеПереводить(Console.ReadLine()); //length
                    return параметры;
                case "квадрат":
                case "Квадрат":
                case "Square":
                case "square":
                case "vierkant":
                case "Vierkant":
                case "Прямоугольник":
                case "прямоугольник":
                case "Rechthoek":
                case "rechthoek":
                case "Rectangle":
                case "rectangle":
                    //результат = высото * длина; // some calculation
                    Console.Write(вопроскДавайдлина);
                    параметры["длина "] = ПроверятьтекстТакжеПереводить(Console.ReadLine()); //length
                    Console.Write(вопроскДавайвысото); //height
                    параметры["высото"] = ПроверятьтекстТакжеПереводить(Console.ReadLine()); //heightм
                    return параметры;
                case "Circle":
                case "circle":
                case "Cirkel":
                case "cirkel":
                case "Круг":
                case "круг":
                    //результат = Math.PI * радиус * радиус; // some calculation
                    Console.Write(вопроскДавайРадиус);
                    параметры["радиус"] = ПроверятьтекстТакжеПереводить(Console.ReadLine()); //radius
                    return параметры;
                default:
                    throw new ArgumentException(ошибокСообшение);
            }

        }
        // WinAPI functions
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }
    }
}
