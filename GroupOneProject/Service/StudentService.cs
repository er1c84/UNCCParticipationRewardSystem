using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

/// <summary>
/// Provides CRUD operations for an in-memory collection of students.
/// </summary>
public class StudentService : IStudentService
{
    private readonly List<Student> _students;

    public StudentService()
    {
        //_students = new List<Student>();
        
        _students = new List<Student>
        {
            new Student(1, "John Smith", "john@example.com"),
            new Student(2, "Jane Doe", "jane@example.com")
        };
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
        bool emailAlreadyExists = _students.Any(existing =>
            string.Equals(
                existing.Email.Trim(),
                student.Email.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (emailAlreadyExists)
        {
            throw new ArgumentException(
                "A student with this email already exists.");
        }

        _students.Add(student);
    }

    public IReadOnlyList<Student> GetAllStudents()
    {
        return _students.AsReadOnly();
    }

    public Student FindStudent(int studentId)
    {
        foreach (Student st in _students)
        {
            if (st.StudentId == studentId)
            {
                return st;
            }
        }

        throw new KeyNotFoundException(
            "Student was not found.");
    }

    public void RemoveStudent(int studentId)
    {
        Student student = FindStudent(studentId);

        _students.Remove(student);
    }

    public void UpdateStudentPoints(int studentId, int points)
    {
        Student student = FindStudent(studentId);

        if (points >= 0)
            student.AddPoints(points);
        else 
            student.DecreasePoints(-points);
    }
}