using System.Diagnostics;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CalculatorLibrary
{
    public class Calculator
    {
        JsonWriter writer;
        public int operationCount = 0;
        public Calculator()
        {
            StreamWriter logFile = File.CreateText("calculatorlog.json");
            logFile.AutoFlush = true;
            writer = new JsonTextWriter(logFile);
            writer.Formatting = Formatting.Indented;
            writer.WriteStartObject();
            writer.WritePropertyName("Operations");
            writer.WriteStartArray();
            writer.WriteEndArray();
            writer.WriteEndObject();
            writer.Close();
        }

        public double DoOperation(double num1, double num2, string op)
        {
            double result = double.NaN;
            switch (op)
            {
                case "a":
                    result = num1 + num2;
                    SaveOperationsToFile(num1, num2, "+", result);
                    break;
                case "s":
                    result = num1 - num2;
                    SaveOperationsToFile(num1, num2, "-", result);
                    break;
                case "m":
                    result = num1 * num2;
                    SaveOperationsToFile(num1, num2, "x", result);
                    break;
                case "d":
                    if (num2 != 0)
                    {
                        result = num1 / num2;
                    }
                    SaveOperationsToFile(num1, num2, "/", result);
                    break;
                default:
                    break;
            }
            operationCount = operationCount + 1;
            return result;
        }
        public double PerformScientificOperation(double num, string op)
        {
            double result = double.NaN;
            switch (op)
            {
                case "x":
                    result = Math.Sqrt(num);
                    SaveOperationsToFile(num, null, "√", result);
                    break;
                case "t":
                    Console.WriteLine("Enter the exponent value:");
                    string input = Console.ReadLine()?.Trim();
                    if (double.TryParse(input, out double exponent))
                    {
                        result = Math.Pow(num, exponent);
                        SaveOperationsToFile(num, exponent, "^", result);
                    }
                    else
                        Console.WriteLine("Invalid exponent value.");
                    break;
                case "p":
                    result = Math.Pow(10, num);
                    SaveOperationsToFile(num, null, "10^", result);
                    break;
                case "s":
                    result = Math.Sin(num);
                    SaveOperationsToFile(num, null, "sin", result);
                    break;
                case "c":
                    result = Math.Cos(num);
                    SaveOperationsToFile(num, null, "cos", result);
                    break;
                default:
                    Console.WriteLine("Invalid scientific operation.");
                    break;
            }
            return result;
        }
        public void ShowOperations()
        {
            JObject json = JObject.Parse(File.ReadAllText("calculatorlog.json"));
            JArray operations = (JArray)json["Operations"]!;
            Console.WriteLine("----------------------------------------------------------------------------------------------------\n");
            for (int i = 0; i < operations.Count; i++)
                Console.WriteLine($"\t\t{i + 1}. {operations[i]["Operand1"]} {operations[i]["Operation"]} {operations[i]["Operand2"]} = {operations[i]["Result"]}");
            Console.WriteLine("\n");
            Console.WriteLine("----------------------------------------------------------------------------------------------------\n");
        }
        public void SaveOperationsToFile(double operand1, double? operand2, string operation, double result)
        {
            JArray operations;
            using (StreamReader file = File.OpenText("calculatorlog.json"))
            using (JsonTextReader reader = new JsonTextReader(file))
            {
                JObject json = JObject.Load(reader);
                operations = (JArray)json["Operations"]!;
            }
            JObject newOperation = new JObject
            {
                ["Operand1"] = operand1,
                ["Operand2"] = operand2,
                ["Operation"] = operation,
                ["Result"] = result
            };
            operations.Add(newOperation);          
            using (StreamWriter file = File.CreateText("calculatorlog.json"))
            using (JsonTextWriter writer = new JsonTextWriter(file))
            {
                writer.Formatting = Formatting.Indented;

                JObject json = new JObject
                {
                    ["Operations"] = operations
                };
                json.WriteTo(writer);
            }
        }
        public void RemoveOperation(string? input)
        {
            JObject json = JObject.Parse(File.ReadAllText("calculatorlog.json"));
            JArray operations = (JArray)json["Operations"]!;
            if (int.TryParse(input, out int index) && index > 0 && index <= operations.Count)
            {
                operations.RemoveAt(index - 1);
                json["Operations"] = operations;
                File.WriteAllText("calculatorlog.json", json.ToString());
                Console.WriteLine($"Operation {index} removed.");
            }
            else
                Console.WriteLine("Invalid operation number.");
        }
        public string ReuseOperation(int index)
        {
            string result = "";
            JObject json = JObject.Parse(File.ReadAllText("calculatorlog.json"));
            JArray operations = (JArray)json["Operations"]!;
            if (index >= 0 && index < operations.Count)
            {
                var operation = operations[index];
                result = operation["Result"]!.ToString();

            }
            else
                Console.WriteLine("Invalid operation index.");
           return result;
        }
    }
}
