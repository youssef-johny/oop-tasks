using System.Globalization;

namespace GradeManagement;

public sealed class GradeBook
{
    private readonly List<Student> students = new();

    public string ClassName { get; }
    public IReadOnlyList<Student> Students { get; }

    public GradeBook(string className)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(className);
        ClassName = className.Trim();
        Students = students.AsReadOnly();
    }

    public void AddStudent(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);
        if (FindStudent(student.StudentId) is not null)
            throw new InvalidOperationException("A student with this ID already exists.");
        students.Add(student);
    }

    public bool RemoveStudent(string studentId)
    {
        Student? student = FindStudent(studentId);
        return student is not null && students.Remove(student);
    }

    public Student? FindStudent(string studentId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(studentId);
        return students.FirstOrDefault(student => student.StudentId == studentId.Trim());
    }

    // Each student contributes equally, including students with no grades.
    public double GetClassAverage() => students.Count == 0 ? 0 : students.Average(student => student.CalculateAverage());

    public IReadOnlyList<Student> GetTopStudents(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        return students.OrderByDescending(student => student.CalculateAverage())
            .ThenBy(student => student.StudentId, StringComparer.Ordinal)
            .Take(count).ToList().AsReadOnly();
    }

    public IReadOnlyList<Student> GetStudentsByLetterGrade(char letterGrade)
    {
        char letter = char.ToUpperInvariant(letterGrade);
        if (letter is not ('A' or 'B' or 'C' or 'D' or 'F'))
            throw new ArgumentException("Letter grade must be A, B, C, D, or F.", nameof(letterGrade));
        return students.Where(student => student.GetLetterGrade() == letter).ToList().AsReadOnly();
    }

    public void DisplayAllStudents()
    {
        Console.WriteLine($"=== {ClassName} - All Students ===");
        foreach (Student student in students)
            Console.WriteLine($"{student.StudentId} - {student.Name}: {student.CalculateAverage().ToString("F2", CultureInfo.InvariantCulture)} ({student.GetLetterGrade()})");
    }
}
