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