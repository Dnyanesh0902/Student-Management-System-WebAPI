using System;
using Student_Management_System.Data;
using Student_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore;
namespace Student_Management_System.Repositories
{
	public class StudentRepository :IStudentRepository
	{
		private readonly AppDbContext _context;
		public StudentRepository(AppDbContext context)
		{
			_context = context;
		}
		public async Task<IEnumerable<Student>> GetAllStudent()
		{
			return await _context.Students.ToListAsync();
		}

		public async Task<Student> GetStudentById(int id)
		{
			return await _context.Students.FindAsync(id);
		}
		public async Task AddStudent(Student student)
		{
			_context.Students.Add(student);
			await _context.SaveChangesAsync();
		}
		public async Task UpdateStudent(Student student)
		{
			_context.Students.Update(student);
			await _context.SaveChangesAsync();
		}
		public async Task DeleteStudent(int id)
		{
			var result = await _context.Students.FindAsync(id);

			if(result != null)
			{
				_context.Students.Remove(result);
				await _context.SaveChangesAsync();
			}
		}
    }
}

