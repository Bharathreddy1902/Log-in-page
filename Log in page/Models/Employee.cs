using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeeApp.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required] public string Name { get; set; }

        [EmailAddress] public string Email { get; set; }

        public string Gender { get; set; }

        // We'll store comma-separated qualifications like "B.Tech,MBA"
        public string Qualification { get; set; }

        [DataType(DataType.Date)] public DateTime? DOB { get; set; }

        // saved path to wwwroot/uploads/filename
        public string ProfilePicture { get; set; }
        public string Document { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
