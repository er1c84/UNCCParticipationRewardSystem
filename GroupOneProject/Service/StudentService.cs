using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

/// <summary>
/// Implement IStudentService to facilitate CRUD operations on a collection of Student objects
/// </summary>
public class StudentService : IStudentService
{
    /// <summary>
    ///  list of student objects
    /// </summary>
    private List<Student> _students;
    
    public StudentService()
    {
        _students = new List<Student>();
    }

    public void AddStudent(Student student)
    {
        foreach (Student st in _students)
        {
            if (st == student)
            {
                throw new Exception("Student already exists");
            }
        }
    }

    public IReadOnlyList<Student> GetAllStudents()
    {
        IReadOnlyList<Student> retList = _students;
        return retList;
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
        Student  student = FindStudent(studentId);
        if (student == null)
        {
            throw new NotImplementedException("Student not found");
        }
        
        throw new NotImplementedException();
    }

    public void UpdateStudentPoints(int studentId, int points)
    {
        Student  student = FindStudent(studentId);
        if (student == null)
        {
            throw new NotImplementedException("Student not found");
        }
        
        student.AddPoints(points);
    }
}