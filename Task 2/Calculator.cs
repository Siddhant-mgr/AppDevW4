namespace Task2
{
    class Calculator
    {
        // Void method that prints welcome message
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // Method that adds two numbers and returns the result
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Method that multiplies two numbers with num2 as optional parameter (default value = 1)
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }

    }

}