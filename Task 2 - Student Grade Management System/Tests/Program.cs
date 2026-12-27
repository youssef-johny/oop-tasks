System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

static void Near(double actual, double expected, string message)
{
    Check(Math.Abs(actual - expected) < 0.000001, $"{message}: expected {expected}, got {actual}");
}

var alice = new Student("S001", "Alice", "alice@school.com");
Check(alice.StudentId == "S001" && alice.Name == "Alice" && alice.Email == "alice@school.com", "Student fields");
Near(alice.CalculateAverage(), 0, "Empty student average");
Check(alice.GetLetterGrade() == "F" && alice.GetGrade("Math") is null, "Empty grades");

alice.AddGrade("Math", 95);
alice.AddGrade("English", 88);
alice.AddGrade("Science", 92);
Near(alice.GetGrade("Math") ?? double.NaN, 95, "Grade lookup");
Near(alice.CalculateAverage(), 275.0 / 3, "Student average");
Check(alice.GetLetterGrade() == "A", "Letter grade");
alice.AddGrade("Math", 94);
Check(alice.Grades.Count == 3 && alice.GetGrade("Math") == 94, "Update grade");
alice.AddGrade("Math", 95);
Check(alice.GetStudentInfo().Contains("English: 88.00") && alice.GetStudentInfo().Contains("Average: 91.67 (A)"),
    "Formatted student information");

foreach (var (score, letter) in new (double, string)[]
    { (100, "A"), (90, "A"), (89.9, "B"), (80, "B"), (70, "C"), (60, "D"), (59.9, "F"), (0, "F") })
{
    var student = new Student("T", "Test", "test@school.com");
    student.AddGrade("Subject", score);
    Check(student.GetLetterGrade() == letter, $"Letter boundary {score}");
}

var bob = new Student("S002", "Bob", "bob@school.com");
bob.AddGrade("Math", 78);
bob.AddGrade("English", 85);
bob.AddGrade("Science", 80);
var charlie = new Student("S003", "Charlie", "charlie@school.com");
charlie.AddGrade("Math", 90);
charlie.AddGrade("English", 92);
charlie.AddGrade("Science", 89);

var book = new GradeBook("Computer Science 101");
Near(book.GetClassAverage(), 0, "Empty class average");
Check(book.GetTopStudents(2).Count == 0, "Empty ranking");
book.AddStudent(alice);
book.AddStudent(bob);
book.AddStudent(charlie);
Check(book.Students.Count == 3 && ReferenceEquals(book.FindStudent("S001"), alice), "Add and search");
Check(book.FindStudent("missing") is null, "Unknown student");
Near(book.GetClassAverage(), 263.0 / 3, "Class average");
Check(book.GetTopStudents(2).SequenceEqual(new[] { alice, charlie }), "Top students");
Check(book.GetTopStudents(0).Count == 0 && book.GetTopStudents(20).Count == 3, "Ranking limits");
Check(book.GetStudentsByLetterGrade("a").SequenceEqual(new[] { alice, charlie }), "Filter A");
Check(book.GetStudentsByLetterGrade("B").SequenceEqual(new[] { bob }), "Filter B");

TextWriter original = Console.Out;
using var output = new StringWriter();
try
{
    Console.SetOut(output);
    book.DisplayAllStudents();
}
finally { Console.SetOut(original); }
Check(output.ToString().Contains("S001 - Alice: 91.67 (A)") && output.ToString().Contains("S002 - Bob: 81.00 (B)"),
    "Display students");
Check(book.RemoveStudent("S002") && book.FindStudent("S002") is null && !book.RemoveStudent("S002"), "Remove student");
Near(book.GetClassAverage(), 91, "Average after removal");
Console.WriteLine("All gradebook checks passed.");
