using System;

class Program
{
    static void Main()
    {
        GradeBook gradeBook = new GradeBook("Computer Science 101");

        Student student1 = new Student("S001", "Alice Johnson", "alice@school.com");
        Student student2 = new Student("S002", "Bob Smith", "bob@school.com");
        Student student3 = new Student("S003", "Charlie Brown", "charlie@school.com");

        student1.AddGrade("Math", 95.0);
        student1.AddGrade("English", 88.0);
        student1.AddGrade("Science", 92.0);

        student2.AddGrade("Math", 78.0);
        student2.AddGrade("English", 85.0);
        student2.AddGrade("Science", 80.0);

        student3.AddGrade("Math", 90.0);
        student3.AddGrade("English", 92.0);
        student3.AddGrade("Science", 89.0);

        gradeBook.AddStudent(student1);
        gradeBook.AddStudent(student2);
        gradeBook.AddStudent(student3);

        gradeBook.DisplayAllStudents();
        Console.WriteLine();

        Console.WriteLine($"Class Average: {gradeBook.GetClassAverage():F2}");
        Console.WriteLine();

        var topStudents = gradeBook.GetTopStudents(2);
        Console.WriteLine("Top 2 Students:");
        foreach (var student in topStudents)
        {
            Console.WriteLine($"{student.Name}: {student.CalculateAverage():F2}");
        }
        Console.WriteLine();

        Console.WriteLine(student1.GetStudentInfo());
    }
}
