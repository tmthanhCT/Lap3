namespace Lap3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student();
            Student student2 = new Student(1, "Alice", "Smith", new DateTime(2000, 5, 15));
            Console.WriteLine("Student 1 Details:");
            student1.DisplayInfo();
            Console.WriteLine("\nStudent 2 Details:");
            student2.DisplayInfo();
        }
    }
}
