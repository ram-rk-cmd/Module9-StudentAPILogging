using Microsoft.AspNetCore.Mvc;
using Module9_StudentAPILogging.Models;

namespace Module9_StudentAPILogging.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private static readonly List<Student> _students = new()
    {
        new Student { Id = 1, Name = "Ramkumar R", Department = "IT" },
        new Student { Id = 2, Name = "Arjun", Department = "CSE" },
        new Student { Id = 3, Name = "Priya", Department = "ECE" }
    };

    private readonly ILogger<StudentsController> _logger;

    public StudentsController(ILogger<StudentsController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetAllStudents()
    {
        _logger.LogInformation("Retrieved all students. Count: {StudentCount}", _students.Count);
        return Ok(_students);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Student> GetStudentById(int id)
    {
        try
        {
            Student? student = _students.FirstOrDefault(s => s.Id == id);
            if (student is null)
            {
                _logger.LogWarning("Student with ID {StudentId} was not found.", id);
                return NotFound(new { Message = $"Student with ID {id} not found." });
            }

            _logger.LogInformation("Successfully retrieved student {StudentId} ({StudentName}).", id, student.Name);
            return Ok(student);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while retrieving student {StudentId}.", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "An unexpected error occurred." });
        }
    }

    [HttpGet("simulate-error")]
    public IActionResult SimulateError()
    {
        try
        {
            throw new InvalidOperationException("Simulated database connection failure in Student API.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred in StudentsController.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "An unexpected error occurred." });
        }
    }

    [HttpPost]
    public ActionResult<Student> CreateStudent([FromBody] Student newStudent)
    {
        if (newStudent is null)
        {
            return BadRequest("Student payload is required.");
        }

        if (newStudent.Id <= 0)
        {
            newStudent.Id = _students.Count > 0 ? _students.Max(s => s.Id) + 1 : 1;
        }

        _students.Add(newStudent);
        _logger.LogInformation("Created new student {StudentId} ({StudentName}).", newStudent.Id, newStudent.Name);
        return CreatedAtAction(nameof(GetStudentById), new { id = newStudent.Id }, newStudent);
    }
}
