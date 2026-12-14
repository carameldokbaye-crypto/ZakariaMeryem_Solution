using System.ComponentModel.DataAnnotations.Schema;

namespace ZakariaMeryem_MVC.Entity
{
    public class ConversationTag
    {
        public int ConversationId { get; set; }
        [ForeignKey("ConversationId")]
        public Conversation? Conversation { get; set; }
        public int TagId { get; set; }
        [ForeignKey("TagId")]
        public Tag? Tag { get; set; }
    }
}
