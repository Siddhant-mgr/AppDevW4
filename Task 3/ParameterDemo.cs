namespace Task3
{
    class ParameterDemo
    {
        // Method with ref parameter - increases the number by 10
        public void Increase(ref int number)
        {
            number += 10;
        }

        // Method with out parameter - assigns full name
        public void GetFullName(out string fullname)
        {
            fullname = "John Smith";
        }

        // Method with params parameter - returns sum of all numbers
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }
}
