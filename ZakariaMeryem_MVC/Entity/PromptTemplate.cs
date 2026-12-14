using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZakariaMeryem_MVC.Entity
{
    public class PromptTemplate
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string PromptText { get; set; } = string.Empty;
        public int AssistantBotId { get; set; }
        [ForeignKey("AssistantBotId")]
        public AssistantBot? AssistantBot { get; set; }
    }
}
