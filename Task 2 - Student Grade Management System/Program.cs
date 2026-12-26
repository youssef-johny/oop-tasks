using System.Globalization;
using GradeManagement;

var gradeBook = new GradeBook("Computer Science 101");
var alice = new Student("S001", "Alice Johnson", "alice@school.com");
var bob = new Student("S002", "Bob Smith", "bob@school.com");
var charlie = new Student("S003", "Charlie Brown", "charlie@school.com");

alice.AddGrade("Math", 95);
alice.AddGrade("English", 88);
alice.AddGrade("Science", 92);
bob.AddGrade("Math", 78);
bob.AddGrade("English", 85);
bob.AddGrade("Science", 80);
charlie.AddGrade("Math", 90);
charlie.AddGrade("English", 92);
charlie.AddGrade("Science", 89);

gradeBook.AddStudent(alice);
gradeBook.AddStudent(bob);
gradeBook.AddStudent(charlie);
gradeBook.DisplayAllStudents();
Console.WriteLine($"\nClass Average: {gradeBook.GetClassAverage().ToString("F2", CultureInfo.InvariantCulture)}");
Console.WriteLine("\nTop 2 Students:");
foreach (Student student in gradeBook.GetTopStudents(2))
    Console.WriteLine($"{student.Name}: {student.CalculateAverage().ToString("F2", CultureInfo.InvariantCulture)}");
Console.WriteLine();
Console.WriteLine(alice.GetStudentInfo());
Console.WriteLine("\nStudents with B:");
foreach (Student student in gradeBook.GetStudentsByLetterGrade('B'))
    Console.WriteLine(student.Name);
