using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZakariaMeryem_MVC.Entity
{
    public class Conversation
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = "Nouvelle conversation";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [Required]
        public string UserId { get; set; } = string.Empty;
        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }
        public int AssistantBotId { get; set; }
        [ForeignKey("AssistantBotId")]
        public AssistantBot? AssistantBot { get; set; }
        public ICollection<Message> Messages { get; set; } = new List<Message>();
        public ICollection<ConversationTag> ConversationTags { get; set; } = new List<ConversationTag>();
    }
}
