using System.ComponentModel.DataAnnotations;


namespace task.Domain.Models
{
    public class Users
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Enter a name please !")]
        [MaxLength(10)]
        public string? Name { get; set; }
        [Required(ErrorMessage ="Enter Email Please !")]
        [MaxLength(20)]
        public string Email { get; set; }
        [Required(ErrorMessage ="you should enter a password !!!")]
        public string Password { get; set; }

        public List<ToDos> ToDos { get; set; }
    }
}
