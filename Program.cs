using Student_Managment_System.Models;
using Student_Managment_System.Services;

StudentServices service = new StudentServices();

while (true)
{
    Console.WriteLine("1 Add Student");
    Console.WriteLine("2 Show Students");
    Console.WriteLine("3 Add Grade");
    Console.WriteLine("4 Delete Student");
    Console.WriteLine("5 Exit");

    var choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.Write("Id: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("First Name: ");
        string firstName = Console.ReadLine();

        Console.Write("Last Name: ");
        string lastName = Console.ReadLine();

        Console.Write("Age: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Major: ");
        string major = Console.ReadLine();

        Student student = new Student (id, firstName, lastName, age, major,StudentStatus.Active);

        service.AddStudent(student);
    }

    else if (choice == "2")
    {
        var students = service.GetAllStudents();

        foreach (var s in students)
        {
            Console.WriteLine(s);
        }
    }

    else if (choice == "3")
    {
        Console.Write("Student Id: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Grade: ");
        double grade = double.Parse(Console.ReadLine());

        service.AddGradeToStudent(id, grade);
    }

    else if (choice == "4")
    {
        Console.Write("Student Id: ");
        int id = int.Parse(Console.ReadLine());

        service.DeleteStudentbyId(id);
    }

    else if (choice == "5")
    {
        break;
    }
}
