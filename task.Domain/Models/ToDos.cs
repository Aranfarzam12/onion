using System.ComponentModel.DataAnnotations;

namespace task.Domain.Models
{
    public class ToDos
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="please enter a title")]
        [MaxLength(20)]
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; } = false;

        public int UserId { get; set; }
        public Users user { get; set; }

        public int CategoryId { get; set; }
        public Categories category { get; set; }
    }
}
