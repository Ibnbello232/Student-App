using System.ComponentModel.DataAnnotations;

namespace Student_System_Management.Models.Entities
{
    public class User
    {

        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public string Password { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }

    public class Admin
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }

        public string Email { get; set; }
        public string Phone  { get; set; }

        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }


}
