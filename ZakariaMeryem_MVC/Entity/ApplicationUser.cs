using Microsoft.AspNetCore.Identity;

namespace ZakariaMeryem_MVC.Entity
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
