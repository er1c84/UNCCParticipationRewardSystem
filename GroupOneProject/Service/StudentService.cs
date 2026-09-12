using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

public class StudentService : IStudentService
{
    private IReadOnlyList<Student> _students;
    
    public StudentService()
    {
        _students = new List<Student>();
    }

    public void AddStudent(Student student)
    {
        
    }

    public Student FindStudent(int studentId)
    {
        
    }

    public void RemoveStudent(string studentId)
    {
        throw new NotImplementedException();
    }

    public void UpdateStudentPoints(string studentId, int points)
    {
        throw new NotImplementedException();
    }
}