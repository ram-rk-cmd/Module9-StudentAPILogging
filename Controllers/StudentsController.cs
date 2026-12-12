using Microsoft.AspNetCore.Mvc;
using Module9_StudentAPILogging.Models;

namespace Module9_StudentAPILogging.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private static List<Student> students = new List<Student>
    {
        new Student { Id = 1, Name = "Ramkumar", Department = "IT" },
        new Student { Id = 2, Name = "Arjun", Department = "CSE" },
        new Student { Id = 3, Name = "Priya", Department = "ECE" }
    };

    private readonly ILogger<StudentsController> logger;

    public StudentsController(ILogger<StudentsController> logger)
    {
        this.logger = logger;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetAll()
    {
        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Student> GetById(int id)
    {
        try
        {
            var s = students.FirstOrDefault(x => x.Id == id);
            if (s == null)
            {
                logger.LogWarning("Student {StudentId} not found", id);
                return NotFound();
            }

            logger.LogInformation("Student {StudentId} retrieved", id);
            return Ok(s);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting student {StudentId}", id);
            return StatusCode(500);
        }
    }

    [HttpGet("error")]
    public IActionResult TestError()
    {
        try
        {
            throw new InvalidOperationException("Something went wrong");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error happened");
            return StatusCode(500);
        }
    }
}
