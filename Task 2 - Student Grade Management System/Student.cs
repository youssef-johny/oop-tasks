using System.Collections.ObjectModel;
using System.Globalization;
using System.Net.Mail;

namespace GradeManagement;

public sealed class Student
{
    private readonly Dictionary<string, double> grades = new(StringComparer.OrdinalIgnoreCase);

    public string StudentId { get; }
    public string Name { get; }
    public string Email { get; }
    public IReadOnlyDictionary<string, double> Grades { get; }

    public Student(string studentId, string name, string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(studentId);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        email = email.Trim();
        if (!MailAddress.TryCreate(email, out MailAddress? address) || address.Address != email)
            throw new ArgumentException("Enter a valid email address.", nameof(email));

        StudentId = studentId.Trim();
        Name = name.Trim();
        Email = email;
        Grades = new ReadOnlyDictionary<string, double>(grades);
    }

    public void AddGrade(string subject, double grade)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);
        if (!double.IsFinite(grade) || grade < 0 || grade > 100)
            throw new ArgumentOutOfRangeException(nameof(grade), "Grades must be between 0 and 100.");
        grades[subject.Trim()] = grade;
    }

    public double GetGrade(string subject)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);
        return grades.TryGetValue(subject.Trim(), out double grade)
            ? grade
            : throw new KeyNotFoundException($"No grade exists for {subject.Trim()}.");
    }

    // A student with no recorded grades has an average of zero.
    public double CalculateAverage() => grades.Count == 0 ? 0 : grades.Values.Average();

    public char GetLetterGrade() => CalculateAverage() switch
    {
        >= 90 => 'A',
        >= 80 => 'B',
        >= 70 => 'C',
        >= 60 => 'D',
        _ => 'F'
    };

    public string GetStudentInfo()
    {
        var lines = new List<string>
        {
            "=== Student Information ===",
            $"ID: {StudentId}",
            $"Name: {Name}",
            $"Email: {Email}",
            "Grades:"
        };
        foreach (var (subject, grade) in grades)
            lines.Add($"  {subject}: {grade.ToString("F2", CultureInfo.InvariantCulture)}");
        lines.Add($"Average: {CalculateAverage().ToString("F2", CultureInfo.InvariantCulture)} ({GetLetterGrade()})");
        return string.Join(Environment.NewLine, lines);
    }
}
