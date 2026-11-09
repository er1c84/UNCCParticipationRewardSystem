using GroupOneProject.Domain;

namespace GroupOneProject.Contracts;

/// <summary>
/// Facilitates CRUD operations on a collection of Student objects
/// </summary>
public interface IStudentService
{
    /// <summary>
    /// Adds a Student object to the list of students
    /// </summary>
    /// <param name="student">The student object being added to the list</param>
    /// <exception cref="ArgumentException">Thrown when the student already exists in the collection</exception>
    void AddStudent(Student student);
    
    /// <summary>
    /// Returns a copy list of all student objects
    /// </summary>
    /// <returns> Returns a copy list of all student objects</returns>
    IReadOnlyList<Student> GetAllStudents();
    
    /// <summary>
    /// Retrieves a specific Student using a unique identifier
    /// </summary>
    /// <param name="studentId">The unique global identifier (GUID) of the student.</param>
    /// <returns>The matching <see cref="Student"/> object.</returns>
    /// <exception cref="KeyNotFoundException">Thrown when a student with the given Guid is not found.</exception>
    Student FindStudent(int studentId);

    /// <summary>
    /// Adds the Points amount to the Student object specified by the StudentID unique identfier.
    /// </summary>
    /// <param name="studentId">The unique globally unique identifier (GUID) of the customer.</param>
    /// <param name="points">Amount of points to be added to the Student's Points</param>
    /// <exception cref="KeyNotFoundException">Thrown when a student with the given Guid is not found.</exception>
    void UpdateStudentPoints(int studentId, int points);

    /// <summary>
    /// Deletes the Student object correlated to the StudentId from the collection
    /// </summary>
    /// <param name="studentId">The unique globally unique identifier (GUID) of the customer.</param>
    /// <exception cref="KeyNotFoundException">Thrown when a student with the given Guid is not found.</exception>
    void RemoveStudent(int studentId);
}