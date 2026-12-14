using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZakariaMeryem_MVC.Entity
{
    public class Feedback
    {
        [Key]
        public int Id { get; set; }
        [Range(1, 5)]
        public int Rating { get; set; }
        [StringLength(300)]
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int MessageId { get; set; }
        [ForeignKey("MessageId")]
        public Message? Message { get; set; }
        public string UserId { get; set; } = string.Empty;
        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }
    }
}
