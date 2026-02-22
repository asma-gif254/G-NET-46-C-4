

//class SimpleCalculator
//        {
           
//            public static double Add(double a, double b) => a + b;

//            public static double Subtract(double a, double b) => a - b;

//            public static double Multiply(double a, double b) => a * b;

//            public static double Divide(double a, double b)
//            {
//                if (b == 0)
//                {
//                    Console.WriteLine("Error: Division by zero is not allowed.");
//                    return 0;
//                }
//                return a / b;
//            }

//            static void Main()
//            {
                
//                Console.Write("Enter the first number: ");
//                double num1 = double.Parse(Console.ReadLine());

//                Console.Write("Enter the second number: ");
//                double num2 = double.Parse(Console.ReadLine());

//                Console.Write("Enter the operation (+, -, *, /): ");
//                char operation = Console.ReadLine()[0];

//                double result = 0;
//                bool validOperation = true;

//                switch (operation)
//                {
//                    case '+':
//                        result = Add(num1, num2);
//                        break;
//                    case '-':
//                        result = Subtract(num1, num2);
//                        break;
//                    case '*':
//                        result = Multiply(num1, num2);
//                        break;
//                    case '/':
//                        result = Divide(num1, num2);
//                        break;
//                    default:
//                        Console.WriteLine("Invalid operation!");
//                        validOperation = false;
//                        break;
//                }

//                if (validOperation)
//                {
//                    Console.WriteLine($"\nResult: {num1} {operation} {num2} = {result}");
//                }
//            }
//}
   