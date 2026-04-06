using System;
using Student_Management_System.Models;
using Student_Management_System.Data;
namespace Student_Management_System.Repositories
{
	public interface IStudentRepository
	{
		Task<IEnumerable<Student>> GetAllStudent();
		Task<Student> GetStudentById(int id);
		Task AddStudent(Student student);
		Task UpdateStudent(Student student);
		Task DeleteStudent(int id);
	}
}

