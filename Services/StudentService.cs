using System;
using Student_Management_System.Models;
using Student_Management_System.Repositories;
namespace Student_Management_System.Services
{
	public class StudentService :IStudentService
	{
		private readonly IStudentRepository _repository;
		public StudentService(IStudentRepository repository)
		{
			_repository = repository;
		}
		public async Task<IEnumerable<Student>> GetAllStudent()
		{
			return await _repository.GetAllStudent();
		}
		public async Task<Student> GetStudentById(int id)
		{
			return await _repository.GetStudentById(id);
		}
		public async Task AddStudent(Student student)
		{
			await _repository.AddStudent(student);
		}
		public async Task UpdateStudent(Student student)
		{
			await _repository.UpdateStudent(student);
		}
		public async Task DeleteStudent(int id)
		{
			await _repository.DeleteStudent(id);
		}
    }
}

