using System;
using System.ComponentModel.DataAnnotations;

namespace StudentDBFirst.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        public string Course { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
