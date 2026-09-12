using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

public class StudentService : IStudentService
{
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