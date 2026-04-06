using System;
using Student_Management_System.Data;
using Student_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore;
namespace Student_Management_System.Data
{
	public class AppDbContext :DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) :base(options)
		{

		}
		public DbSet<Student> Students { get; set; }
		public DbSet<User> users { get; set; }
		
	}
}

