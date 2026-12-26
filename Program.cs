namespace Simple_Math_Expression_Evaluator
{
    internal class Program
    {
        const string sympols = "-+*/%^√powmod";
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter a math expression to evaluate (e.g., 2 + 2):");
                string input = Console.ReadLine()!.ToLower();
                string[] quesTokens = input!.Split(' ');

                var exp = new Expressions();
                double result = 0;
                if (input == "exit" || input == "quit")
                {
                    Console.WriteLine("Exiting the program.");
                    break;
                }
                if (quesTokens.Length == 3)
                {
                    if (double.TryParse(quesTokens[0], out double value1) && double.TryParse(quesTokens[2], out double value2))
                    {
                        exp.leftSideOperand = value1;
                        exp.rightSideOperand = value2;

                        if (sympols.Contains(quesTokens[1]))
                        {
                            exp.operation = GetMathOperation(quesTokens[1]);
                            result = checkOperation(lhs: exp.leftSideOperand, rhs: exp.rightSideOperand, operation: quesTokens[1]);

                            PrintResult(result, exp.rightSideOperand, exp.operation, exp.leftSideOperand);
                        }

                    }
                    else InvalidMessage();
                }
                else if (quesTokens.Length == 2)
                {
                    bool shorCutCheck = (quesTokens[0] == "√" || quesTokens[0] == "sqrt" || quesTokens[0] == "sin" || quesTokens[0] == "cos" || quesTokens[0] == "tan");
                    if (shorCutCheck && double.TryParse(quesTokens[1], out double value))
                    {
                        exp.rightSideOperand = value;
                        exp.operation = GetMathOperation(quesTokens[0]);
                        result = checkOperation(rhs: exp.rightSideOperand, operation: quesTokens[0]);
                        PrintResult(result, exp.rightSideOperand, exp.operation);

                    }
                    else InvalidMessage();

                }
                else InvalidMessage();
                  
                
            }
        }

        private static MathOperation GetMathOperation(string operation)
        {
            return operation switch
            {
                "+" => MathOperation.Addition,
                "-" => MathOperation.Subtraction,
                "*" => MathOperation.Multiplication,
                "/" => MathOperation.Division,
                "%" => MathOperation.Modulus,
                "mod" => MathOperation.Modulus,
                "^" => MathOperation.Power,
                "pow" => MathOperation.Power,
                "√" => MathOperation.SquareRoot,
                "sqrt" => MathOperation.SquareRoot,
                "sin" => MathOperation.Sine,
                "cos" => MathOperation.Cosine,
                "tan" => MathOperation.Tangent,
                _ => MathOperation.None
            };
        }

        private static double checkOperation(double rhs, string operation, double lhs = 0)
        {
            double result = 0;
            if (operation == "+") return result = lhs + rhs;
            if (operation == "-") return result = lhs - rhs;
            if (operation == "*") return result = lhs * rhs;
            if (operation == "/") return result = lhs / rhs;
            if (operation == "^" || operation == "pow") return result = Math.Pow(lhs, rhs);
            if (operation == "√" || operation == "sqrt") return result = Math.Sqrt(rhs);
            if (operation == "%" || operation == "mod") return result = lhs % rhs;
            if (operation == "sin") return result = Math.Sin(rhs);
            if (operation == "cos") return result = Math.Cos(rhs);
            if (operation == "tan") return result = Math.Tan(rhs);

            Console.WriteLine("invalid operation. Choose from this symbols (+, -, *, /, %, ^, pow, mod)");
            return result;
        }
        private static void InvalidMessage()
        {
            Console.WriteLine("\nInvalid input. Please enter a valid math expression.");
            Console.WriteLine("Examples of valid expressions:");
            Console.WriteLine("2 + 2");
            Console.WriteLine("5 * 3");
            Console.WriteLine("10 / 2");
            Console.WriteLine("15 - 7");
            Console.WriteLine("9 % 4");
            Console.WriteLine("2 ^ 3");
            Console.WriteLine("√ 16");
            Console.WriteLine("sin 30");
            Console.WriteLine("cos 60");
            Console.WriteLine("tan 45");
            Console.WriteLine("\n ################################## \n");

        }
        private static void PrintResult(double result, double rhs, MathOperation operation, double lhs = 0)
        {
            Console.WriteLine($"LHS {lhs}, OPERATION {operation}, RHS {rhs}");

            Console.WriteLine($"result:  {result} ");

        }
    }
}
