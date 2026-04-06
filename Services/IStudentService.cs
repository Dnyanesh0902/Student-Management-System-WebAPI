using System;
using Student_Management_System.Data;
using Student_Management_System.Models;
namespace Student_Management_System.Services
{
	public interface IStudentService
	{
		Task<IEnumerable<Student>> GetAllStudent();
		Task<Student> GetStudentById(int id);
		Task AddStudent(Student student);
		Task UpdateStudent(Student student);
		Task DeleteStudent(int id);

	}
}

