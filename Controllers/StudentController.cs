using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Student_Management_System.Models;
using Student_Management_System.Services;
using Student_Management_System.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Student_Management_System.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllStudent()
        {
            var students = await _studentService.GetAllStudent();
            return Ok(students);
        }
        [HttpPost]
        public async Task<IActionResult> AddStudent(Student student)
        {
            await _studentService.AddStudent(student);
            return Ok(student);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _studentService.GetStudentById(id);
            if (student == null)
                return NotFound("Student Not Found");
            return Ok(student);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateStudent(Student student)
        {
            await _studentService.UpdateStudent(student);
            return Ok(student);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            await _studentService.DeleteStudent(id);
            return Ok("Student deleted Successfully");
        }
    }
}

