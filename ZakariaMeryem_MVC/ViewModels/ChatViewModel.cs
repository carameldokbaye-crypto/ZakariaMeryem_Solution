using ZakariaMeryem_MVC.Entity;

namespace ZakariaMeryem_MVC.ViewModels
{
    public class ChatViewModel
    {
        public List<Conversation> Conversations { get; set; } = new();
        public Conversation? ActiveConversation { get; set; }
        public List<AssistantBot> AvailableBots { get; set; } = new();
        public List<Tag> AvailableTags { get; set; } = new();
        public List<PromptTemplate> PromptTemplates { get; set; } = new();
    }
}
