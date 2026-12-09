using System.Text.RegularExpressions;
using CalculatorLibrary;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        bool endApp = false;
        Console.WriteLine("Console Calculator in C#\r");
        Console.WriteLine("------------------------\n");
        Calculator calculator = new Calculator();

        while (!endApp)
        {
            string? numInput1 = "";
            string? numInput2 = "";
            double result = 0;
            Console.WriteLine("Choose an operator from the following list:");
            MenuOperations();
            MenuOptions();
            Console.WriteLine("press any other key and Enter to continue");
            Console.WriteLine("------------------------\n");
            Console.WriteLine("Your option?\n");
            Console.WriteLine("------------------------\n");
            string? op = Console.ReadLine()?.Trim().ToLower();
            bool validInput1 = !string.IsNullOrWhiteSpace(op) && Regex.IsMatch(op, "^(a|s|m|d|u|o|q|n|c)$");
            while (validInput1)
            {
                bool validInput2 = !string.IsNullOrWhiteSpace(op) && Regex.IsMatch(op, "^(u|o|q|n|c)$");
                while (validInput2)
                {
                    switch (op)
                    {
                        case "u":
                            Console.WriteLine("----------------------------------------------------------------------------------------------------\n");
                            Console.WriteLine($"\t\tCalculator has been used {calculator.operationCount} times.\n");
                            Console.WriteLine("----------------------------------------------------------------------------------------------------\n");
                            break;
                        case "n":
                            return;
                        case "o":
                            bool valid = false;
                            while (!valid)
                            {
                                calculator.ShowOperations();
                                Menu3();
                                string? selected = Console.ReadLine()?.Trim().ToLower();
                                bool validMenu3 = !string.IsNullOrWhiteSpace(selected) && selected == "r";
                                while (validMenu3)
                                {
                                    Console.WriteLine("Enter the number of the operation to remove:");
                                    string? input = Console.ReadLine()?.Trim();
                                    calculator.RemoveOperation(input);
                                    calculator.ShowOperations();
                                    Menu3();
                                    selected = Console.ReadLine()?.Trim().ToLower();
                                    validMenu3 = !string.IsNullOrWhiteSpace(selected) && selected == "r";
                                    valid = selected == "b";
                                }
                                valid = selected == "b";
                                if (string.IsNullOrWhiteSpace(selected) || !Regex.IsMatch(selected, "^(r|b)$"))
                                {
                                    Console.WriteLine("----------------------------------------------------------------------------------------------------\n");
                                    Console.WriteLine("\t\tError: Unrecognized input.\n");
                                    Console.WriteLine("----------------------------------------------------------------------------------------------------\n");
                                }
                            }
                          break;
                        case "q":
                            calculator.ShowOperations();
                            Console.WriteLine("Enter the number of the operation to reuse:");
                            string? input2 = Console.ReadLine()?.Trim();

                            if (int.TryParse(input2, out int index))
                            {
                                numInput1 = calculator.ReuseOperation(index - 1);
                                Console.WriteLine($"Reusing operation result: {numInput1}");
                                MenuOperations();
                                op = Console.ReadLine()?.Trim().ToLower();
                                goto labelReuse;
                            }
                            else
                                Console.WriteLine("Error: Unrecognized input.");

                            break;
                        case "c":
                            bool validScientific = false;
                            while (!validScientific)
                            {
                                MenuScientific();
                                Console.WriteLine("------------------------\n");
                                Console.WriteLine("Your option?\n");
                                Console.WriteLine("------------------------\n");
                                string? selected2 = Console.ReadLine()?.Trim().ToLower();
                                bool validScientificInput = !string.IsNullOrWhiteSpace(selected2) && Regex.IsMatch(selected2, "^(x|t|p|s|c)$");
                                while (validScientificInput)
                                {
                                    Console.WriteLine("Enter a number to perform the scientific operation:");
                                    string? input3 = Console.ReadLine()?.Trim();
                                    double cleanNum3 = 0;
                                    while (!double.TryParse(input3, NumberStyles.Float, CultureInfo.InvariantCulture, out cleanNum3))
                                    {
                                        Console.WriteLine("This is not valid input. Please enter a numeric value.");
                                        input3 = Console.ReadLine()?.Trim();
                                    }
                                    double scientificResult = calculator.PerformScientificOperation(cleanNum3, selected2);
                                    if (double.IsNaN(scientificResult))
                                        Console.WriteLine("This operation will result in a mathematical error.\n");
                                    else
                                    {
                                        Console.WriteLine("----------------------------------------------------------------------------------------------------\n");
                                        Console.WriteLine($"\t\tResult of the scientific operation: {scientificResult}\n");
                                        Console.WriteLine("----------------------------------------------------------------------------------------------------\n");
                                        validScientificInput = false;
                                    }                               
                                }
                                validScientific = selected2 == "b";
                            }
                            break;
                        default:
                            break;
                    }
                    MenuOperations();
                    MenuOptions();
                    Console.WriteLine("------------------------\n");
                    Console.WriteLine("Your option?\n");
                    Console.WriteLine("------------------------\n");
                    op = Console.ReadLine()?.Trim().ToLower();

                    if (!string.IsNullOrWhiteSpace(op) && Regex.IsMatch(op, "^(a|s|m|d)$"))
                        validInput2 = false;
                }
                Console.Write("Type a number, and then press Enter: ");
                numInput1 = Console.ReadLine();
            labelReuse:
                double cleanNum1 = 0;
                while (!double.TryParse(numInput1, NumberStyles.Float, CultureInfo.InvariantCulture, out cleanNum1))
                {
                    Console.Write("This is not valid input. Please enter a numeric value: ");
                    numInput1 = Console.ReadLine();
                }

                Console.Write("Type another number, and then press Enter: ");
                numInput2 = Console.ReadLine();

                double cleanNum2 = 0;
                while (!double.TryParse(numInput2, NumberStyles.Float, CultureInfo.InvariantCulture, out cleanNum2))
                {
                    Console.Write("This is not valid input. Please enter a numeric value: ");
                    numInput2 = Console.ReadLine();
                }

                if (op == null || !Regex.IsMatch(op, "^(a|s|m|d)$"))
                    Console.WriteLine("Error: Unrecognized input.");
                else
                {
                    try
                    {
                        result = calculator.DoOperation(cleanNum1, cleanNum2, op);
                        if (double.IsNaN(result))
                            Console.WriteLine("This operation will result in a mathematical error.\n");
                        else
                        {
                            Console.WriteLine("----------------------------------------------------------------------------------------------------\n");
                            Console.WriteLine("\t\tYour result: {0:0.##}\n", result);
                        }

                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Oh no! An exception occurred trying to do the math.\n - Details: " + e.Message);
                    }
                }
                Console.WriteLine("----------------------------------------------------------------------------------------------------\n");

                validInput1 = false;
            }

            if(string.IsNullOrWhiteSpace(op) || !Regex.IsMatch(op, "^(a|s|m|d|u|o|q|n|c)$"))
            {

                Console.WriteLine("----------------------------------------------------------------------------------------------------\n");
                Console.WriteLine("\t\tError: Unrecognized input.\n");
                Console.WriteLine("----------------------------------------------------------------------------------------------------\n");
            }
        }         
        return;
    }
    static void MenuOperations()
    {
        Console.WriteLine("\tA - Add");
        Console.WriteLine("\tS - Subtract");
        Console.WriteLine("\tM - Multiply");
        Console.WriteLine("\tD - Divide");
    }
    static void MenuOptions()
    {      
        Console.WriteLine("\tC - scientific calculator");
        Console.WriteLine("\tU - Show Calculator Usage");
        Console.WriteLine("\tO - Show or Remove Operations Performed");
        Console.WriteLine("\tQ - Reuse an operation");
        Console.WriteLine("\tN - Exit");
    }
    static void Menu3()
    {
        Console.WriteLine("\n");
        Console.WriteLine("------------------------\n");
        Console.WriteLine("Choose an option from the following list:");
        Console.WriteLine("\tR - Remove an operation");
        Console.WriteLine("\tB - Back to main menu");
    }
    static void MenuScientific()
    {
        Console.WriteLine("\n");
        Console.WriteLine("------------------------\n");
        Console.WriteLine("Choose an option from the following list:");
        Console.WriteLine("\tX - Square Root (√x)");
        Console.WriteLine("\tT - Taking the Power (xʸ)");
        Console.WriteLine("\tP - Power of Ten (10ˣ)");
        Console.WriteLine("\tS - Sine (sin)");
        Console.WriteLine("\tC - Cosine (cos)");
        Console.WriteLine("\tB - Back to main menu");
    }
}
