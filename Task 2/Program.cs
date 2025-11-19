namespace Task2
{
    class Program
    {
        public static void Main(string[] args)
        {
            // Create an object of Calculator class
            Calculator calc = new Calculator();

            // Call PrintWelcome method
            calc.PrintWelcome();

            // Call Add method and print the value
            int additionResult = calc.Add(10, 5);
            Console.WriteLine($"Addition: 10 + 5 = {additionResult}");

            // Call Multiply method with both parameters and print the value
            int multiplyResult1 = calc.Multiply(6, 7);
            Console.WriteLine($"Multiplication: 6 * 7 = {multiplyResult1}");

            // Call Multiply method with optional parameter (using default value) and print the value
            int multiplyResult2 = calc.Multiply(8);
            Console.WriteLine($"Multiplication: 8 * 1 = {multiplyResult2}");
        }
    }
}
