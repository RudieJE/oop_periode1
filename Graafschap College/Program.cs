using System.Text.RegularExpressions;


namespace Graafschap_College
{
    internal class Program
    {
        public static void AskTheAsks()
        {
            float user_input_to_float;
            string price_transaction;
            string user_input;
            string question_exit = "would you like to exit the program?: ";
            string to_be_paid_message = "The amount to be paid for the purchase is: ";
            string question_coffee = "Would you like to buy the product of €24.99?: ";
            string questionAmount = "How many of, would you like to purchase?: ";
            string pattern = @"([0-9]+|[A-Za-z]+|[^A-Za-z0-9]+)";


            //wanna buy?
            Console.WriteLine(question_coffee);
            user_input = Console.ReadLine();

            if (Regex.IsMatch(user_input, pattern))
            {
                if (user_input == "Y" || user_input == "y")
                {
                    //ask for amount
                    Console.WriteLine(questionAmount);
                    user_input = Console.ReadLine();

                    //convert amount to float and math it.
                    user_input_to_float = float.Parse(user_input);

                    price_transaction = CalculateTransactionWithTax(user_input_to_float);
                    Console.WriteLine(to_be_paid_message + price_transaction);

                    //program completed, exit?
                    Console.WriteLine(question_exit);
                    user_input = Console.ReadLine();
                    if (user_input == "Y" || user_input == "y")
                    {
                        return;
                    }
                    else
                    {
                        AskTheAsks();
                    }

                }
                else if (user_input == "N" || user_input == "n")
                {
                    //continue?
                    string local_input;
                    Console.WriteLine("There are no other offerings available, want to continue?: ");
                    local_input = Console.ReadLine();
                    if (user_input == "Y" || user_input == "y")
                    {
                        AskTheAsks();
                    }
                    else
                    {
                        return;
                    }
                }
            }
            else
            {
                //procceed with the input when it the string are not letters:
                Console.WriteLine("the input was invalid.");
                return;
            }
        }
        static string CalculateTransactionWithTax(float value)
        {
            string result = "";
            float price = 24.99f;
            float price_after_tax;
            float price_before_tax;
            float amount_tax;
            float amount;
            float taxes_in_percentages = 21f;
            float factor = taxes_in_percentages / 100f;
            if (value is float)
            {
                amount = value;
                price_before_tax = price * amount;
                amount_tax = price_before_tax * factor;
                price_after_tax = price_before_tax + amount_tax;
                result = price_after_tax.ToString();
                return result;
            }
            else
            {
                result = "invalid Datatype method CalculateTransactionWithTax Line 8";
                return result;
            }
            return result;
        }
        static void Main()
        {
            AskTheAsks();
            return;
            //ask for coffee
        }
    }
}
