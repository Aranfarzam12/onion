using System.ComponentModel.DataAnnotations;

namespace task.Domain.Models
{
    public class Categories
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "enter a name !")]
        [MaxLength(20)]
        public string? Name { get; set; }

        public List<ToDos> ToDos { get; set; }

        
    }
}
