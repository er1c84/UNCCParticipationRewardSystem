using System;

namespace GroupOneProject.Domain;

/// <summary>
/// Represents a student in the campus achievement system.
/// </summary>
public class Student
{
    /// <summary>
    /// Gets the student's unique identifier.
    /// </summary>
    public int StudentId { get; }

    /// <summary>
    /// Gets the student's name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the student's email address.
    /// </summary>
    public string Email { get; }

    /// <summary>
    /// Gets the total points earned by the student.
    /// </summary>
    public int Points { get; private set; }

    /// <summary>
    /// Creates a new student with zero points.
    /// </summary>
    /// <param name="studentId">The student's unique identifier.</param>
    /// <param name="name">The student's name.</param>
    /// <param name="email">The student's email address.</param>
    public Student(int studentId, string name, string email)
    {
        if (studentId <= 0)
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

    /// <summary>
    /// Adds points to the student's total.
    /// </summary>
    /// <param name="points">The number of points to add.</param>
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