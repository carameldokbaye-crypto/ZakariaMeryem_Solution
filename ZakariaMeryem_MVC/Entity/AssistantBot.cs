using System.ComponentModel.DataAnnotations;

namespace ZakariaMeryem_MVC.Entity
{
    public class AssistantBot
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [StringLength(250)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string SystemPrompt { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
        public ICollection<PromptTemplate> PromptTemplates { get; set; } = new List<PromptTemplate>();
    }
}
