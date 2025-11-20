using System.Text.RegularExpressions;

namespace console_calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool running = false;
            Console.Write("Hello Would you like to calculate? <Y y or N n>: ");
            string strIn = "";
            strIn = Console.ReadLine();
            if (strIn == "Y" || strIn == "y")
            {
                running = true;
            }
            else
            {
                running = false;
            }

            while (running)
            {
                Calculate();
                Console.Write("Продалжаем? Continue? <Y y or N n>: ");
                strIn = Console.ReadLine();
                if (strIn == "Y" || strIn == "y")
                {
                    running = true;
                }
                else
                {
                    running = false;
                }
            }
            return;
        }

        static void Calculate()
        {
            var ops = new Dictionary<string, Func<float, float, float>>()
            {
                { "+", (a, b) => a + b },
                { "-", (a, b) => a - b },
                { "*", (a, b) => a * b },
                { "/", (a, b) => a / b }
            };
            // Pick dynamically
            var op = ops[TakeAndVerifyOperator()];
            Console.WriteLine(op(ВзятьИподтверждатьВодномЧисло(), ВзятьИподтверждатьВторойЧисло())); // 14

            //op = ops["*"];
            //Console.WriteLine(op(10, 4)); // 40
        }

        static float ВзятьИподтверждатьВодномЧисло()
        {
            string numberPattern = @"^-?\d+(\.\d+)?$";
            float result = 0;
            string число = "";
            Console.Write("Give the first number/Давайте первое число: ");
            число = Console.ReadLine();
            if (Regex.IsMatch(число, numberPattern))
            {
                result = float.Parse(число);
            }
            else
            {
                Console.WriteLine("Required is a number/Должно дать числа");
            }
            return result;
        }

        static float ВзятьИподтверждатьВторойЧисло()
        {
            string numberPattern = @"^-?\d+(\.\d+)?$";
            float result = 0;
            string число = "";
            Console.Write("Give the second number/Давайте второе число: ");
            число = Console.ReadLine();
            if (Regex.IsMatch(число, numberPattern))
            {
                result = float.Parse(число);
            }
            else
            {
                Console.WriteLine("Required is a number/Должно дать числа");
            }
            return result;
        }
        static string TakeAndVerifyOperator()
        {
            string patternOperator = @"^(\+|\-|\*|/|%|\+\+|\-\-|=|\+=|\-=|\*=|/=|%=)$";
            string operatorR;
            string result = "";

            Console.Write("Fill in the operator/Давайте оператор: ");
            operatorR = Console.ReadLine();

            if (Regex.IsMatch(operatorR, patternOperator))
            {
                switch (operatorR)
                {
                    case "+":
                        result = operatorR;
                        break;

                    case "-":
                        result = operatorR;

                        break;

                    case "%":
                        result = operatorR;

                        break;

                    case "*":
                        result = operatorR;
                        break;

                    case "/":
                        result = operatorR;
                        break;

                    default:
                        Console.WriteLine("operator unavailable/Оператор не имеется");
                        break;
                }
            }
            return result;
        }
    }
}