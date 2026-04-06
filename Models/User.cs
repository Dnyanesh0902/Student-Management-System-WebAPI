using System;
namespace Student_Management_System.Models
{
	public class User
	{
        public int Id { get; set; }

        public string Username { get; set; }

        public string PasswordHash { get; set; }
    }
}

