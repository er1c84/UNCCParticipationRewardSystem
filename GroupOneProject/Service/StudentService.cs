using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

/// <summary>
/// Implements IStudent Service which facilitates CRUD operations on a collection of Student objects
/// </summary>
public class StudentService : IStudentService
{
    /// <summary>
    /// private collection of Student objects
    /// </summary>
    private readonly List<Student> _students;

    public StudentService()
    {
        _students = new List<Student>();
    }

    public void AddStudent(Student student)
    {
        if (student == null)
        {
            throw new ArgumentNullException(nameof(student));
        }

        foreach (Student st in _students)
        {
            if (st.StudentId == student.StudentId)
            {
                throw new ArgumentException(
                    "A student with this ID already exists.");
            }
        }

        _students.Add(student);
    }

    public IReadOnlyList<Student> GetAllStudents()
    {
        return _students.AsReadOnly();
    }

    public Student? FindStudent(int studentId)
    {
        foreach (Student st in _students)
        {
            if (st.StudentId == studentId)
            {
                return st;
            }
        }

        return null;
    }

    public void RemoveStudent(int studentId)
    {
        Student? student = FindStudent(studentId);

        if (student == null)
        {
            throw new KeyNotFoundException(
                "Student was not found.");
        }

        _students.Remove(student);
    }

    public void UpdateStudentPoints(int studentId, int points)
    {
        Student? student = FindStudent(studentId);

        if (student == null)
        {
            throw new KeyNotFoundException(
                "Student was not found.");
        }

        student.AddPoints(points);
    }
}