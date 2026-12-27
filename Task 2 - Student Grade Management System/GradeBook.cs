using System;
using System.Collections.Generic;
using System.Linq;

public class GradeBook
{
    public string ClassName { get; set; }
    public List<Student> Students { get; set; }

    public GradeBook(string className)
    {
        ClassName = className;
        Students = new List<Student>();
    }

    public void AddStudent(Student student)
    {
        Students.Add(student);
    }

    public bool RemoveStudent(string studentId)
    {
        Student? student = FindStudent(studentId);
        if (student == null) return false;
        return Students.Remove(student);
    }

    public Student? FindStudent(string studentId)
    {
        return Students.FirstOrDefault(s => s.StudentId == studentId);
    }

    public double GetClassAverage()
    {
        if (Students.Count == 0) return 0.0;
        return Students.Average(s => s.CalculateAverage());
    }

    public List<Student> GetTopStudents(int count)
    {
        return Students
            .OrderByDescending(s => s.CalculateAverage())
            .Take(count)
            .ToList();
    }

    public void DisplayAllStudents()
    {
        Console.WriteLine($"=== {ClassName} - All Students ===");
        foreach (var student in Students)
        {
            Console.WriteLine($"{student.StudentId} - {student.Name}: {student.CalculateAverage():F2} ({student.GetLetterGrade()})");
        }
    }

    public List<Student> GetStudentsByLetterGrade(string letterGrade)
    {
        return Students
            .Where(s => s.GetLetterGrade().Equals(letterGrade, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
