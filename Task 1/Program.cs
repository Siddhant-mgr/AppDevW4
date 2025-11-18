namespace Task1
{
    class Program
    {
        public static void Main(String[] args)
        {
        Student student1 = new Student("Siddhant", 20, "Jhapa");
        Student student2 = new Student("Soohang", 21, "Sunsari");
        Student.numOfStud = 2;
        Console.WriteLine($"The name of first student is {student1.name}. He is {student1.age} years old. He is from {student1.address}.");
        Console.WriteLine($"Our next name of student is {student2.name}. He is {student2.age} years old. He is from {student2.address}.");
        Console.WriteLine($"So our total number of students is {Student.numOfStud}.");

        }

    }

}
