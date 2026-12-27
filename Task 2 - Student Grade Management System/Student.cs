using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public string StudentId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public Dictionary<string, double> Grades { get; set; }

    public Student(string studentId, string name, string email)
    {
        StudentId = studentId;
        Name = name;
        Email = email;
        Grades = new Dictionary<string, double>();
    }

    public void AddGrade(string subject, double grade)
    {
        Grades[subject] = grade;
    }

    public double? GetGrade(string subject)
    {
        return Grades.TryGetValue(subject, out double grade) ? grade : null;
    }

    public double CalculateAverage()
    {
        if (Grades.Count == 0) return 0.0;
        return Grades.Values.Average();
    }

    public string GetLetterGrade()
    {
        double avg = CalculateAverage();
        if (avg >= 90) return "A";
        if (avg >= 80) return "B";
        if (avg >= 70) return "C";
        if (avg >= 60) return "D";
        return "F";
    }

    public string GetStudentInfo()
    {
        string info = $"=== Student Information ===\n";
        info += $"ID: {StudentId}\n";
        info += $"Name: {Name}\n";
        info += $"Email: {Email}\n";
        info += "Grades:\n";

        foreach (var pair in Grades)
        {
            info += $"  {pair.Key}: {pair.Value:F2}\n";
        }

        info += $"Average: {CalculateAverage():F2} ({GetLetterGrade()})";
        return info;
    }
}
