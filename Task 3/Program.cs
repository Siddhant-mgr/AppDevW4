namespace Task3
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create an object of ParameterDemo class
            ParameterDemo demo = new ParameterDemo();

            // 1. Testing ref parameter
            Console.WriteLine("Testing ref parameter");
            int myNumber = 5;
            Console.WriteLine($"Before Increase: {myNumber}");
            demo.Increase(ref myNumber);
            Console.WriteLine($"After Increase: {myNumber}");

            // 2. Testing out parameter
            Console.WriteLine("\nTesting out parameter");
            string fullName;
            demo.GetFullName(out fullName);
            Console.WriteLine($"Full Name: {fullName}");

            // 3. Testing params parameter
            Console.WriteLine("\nTesting params parameter");

            // Calling with multiple arguments
            int sum1 = demo.SumAll(1, 2, 3, 4, 5);
            Console.WriteLine($"Sum of 1, 2, 3, 4, 5: {sum1}");

            // Calling with different number of arguments
            int sum2 = demo.SumAll(10, 20, 30);
            Console.WriteLine($"Sum of 10, 20, 30: {sum2}");

            // Calling with just one argument
            int sum3 = demo.SumAll(100);
            Console.WriteLine($"Sum of 100: {sum3}");

            // Calling with no arguments
            int sum4 = demo.SumAll();
            Console.WriteLine($"Sum of no numbers: {sum4}");
        }
    }

}
