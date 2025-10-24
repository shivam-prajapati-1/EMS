using EMS.Application.Services;
using EMS.Domain.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly StudentService _service;
        public StudentsController(StudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAllStudents());

        [HttpGet("{id}")]
        public IActionResult Get(int id) => Ok(_service.GetStudentById(id));

        [HttpPost]
        public IActionResult Create([FromBody] StudentDTO dto)
        {
            _service.AddStudent(dto);
            return Ok();
        }

        [HttpPut]
        public IActionResult Update([FromBody] StudentDTO dto)
        {
            _service.UpdateStudent(dto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.DeleteStudent(id);
            return Ok();
        }
    }
}
