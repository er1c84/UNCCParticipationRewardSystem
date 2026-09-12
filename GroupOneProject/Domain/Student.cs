using System;

namespace GroupOneProject.Domain;

public class Student
{
    public string StudentId { get; }
    public string Name { get; }
    public string Email { get; }
    public int Points { get; private set; }

    public Student(string studentId, string name, string email)
    {
        if (string.IsNullOrWhiteSpace(studentId))
        {
            throw new ArgumentException("Student ID cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email cannot be empty.");
        }

        StudentId = studentId;
        Name = name;
        Email = email;
        Points = 0;
    }

    public void AddPoints(int points)
    {
        if (points < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(points),
                "Points must be greater than zero.");
        }

        Points += points;
    }
}