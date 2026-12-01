using System;

namespace GroupOneProject.Domain;

/// <summary>
/// Represents a student in the campus achievement system.
/// </summary>
public class Student
{
    public int StudentId { get; }

    public string Name { get; }

    public string Email { get; }

    public int Points { get; private set; }

    /// <summary>
    /// Creates a new student with zero points.
    /// </summary>
    /// <param name="studentId">The student's unique identifier.</param>
    /// <param name="name">The student's name.</param>
    /// <param name="email">The student's email address.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the student identifier is empty.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="name"/> or <paramref name="email"/> is null.
    /// </exception>
    public Student(int studentId, string name, string email)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException("Student ID cannot be empty.", nameof(studentId));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentNullException(nameof(name));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentNullException(nameof(email));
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

        Points = checked(Points + points);
    }
    
    /// <summary>
    /// Decreases points from the student's total.
    /// </summary>
    /// <param name="points">The number of points to subtract.</param>
    public void DecreasePoints(int points)
    {
        if (points < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(points),
                "Points must be greater than zero.");
        }

        Points -= points;
    }
}
