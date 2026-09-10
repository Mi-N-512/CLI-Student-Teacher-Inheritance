using Revision_inheritence.Workfolder;

namespace Revision_inheritence
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Person person = new Person();
            Student student = new Student();
            Teacher teacher = new Teacher();

            person.Greet();
            Console.WriteLine("Student Enter age");
            string input = Console.ReadLine();
            int age = int.Parse(input);
            student.SetAge(age);
            student.Greet();

            Console.WriteLine("Teacher Enter age");
            string input2 = Console.ReadLine();
            int age1 = int.Parse(input2);
            teacher.SetAge(age1);
            teacher.Greet();
            teacher.Explain();

        }
    }
}
