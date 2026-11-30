using GroupOneProject.Contracts;
using GroupOneProject.DTO;
using Microsoft.AspNetCore.Mvc;

namespace GroupOneProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public IActionResult GetAllStudents()
    {
        var students = _studentService.GetAllStudents();

        var response = students.Select(student => new StudentResponse(
            student.StudentId,
            student.Name,
            student.Email,
            student.Points
        ));

        return Ok(response);
    }

    [HttpGet("{studentId:int}")]
    public IActionResult GetStudent(int studentId)
    {
        try
        {
            var student = _studentService.FindStudent(studentId);

            var response = new StudentResponse(
                student.StudentId,
                student.Name,
                student.Email,
                student.Points
            );

            return Ok(response);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}