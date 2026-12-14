using System.ComponentModel.DataAnnotations;

namespace ZakariaMeryem_MVC.Entity
{
    public class Tag
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        [StringLength(20)]
        public string ColorHex { get; set; } = "#198754";
        public ICollection<ConversationTag> ConversationTags { get; set; } = new List<ConversationTag>();
    }
}
