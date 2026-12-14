using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ZakariaMeryem_MVC.Entity;

namespace ZakariaMeryem_MVC.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<AssistantBot> AssistantBots { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ConversationTag> ConversationTags { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<PromptTemplate> PromptTemplates { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ConversationTag>().HasKey(ct => new { ct.ConversationId, ct.TagId });
            builder.Entity<ConversationTag>().HasOne(ct => ct.Conversation).WithMany(c => c.ConversationTags).HasForeignKey(ct => ct.ConversationId);
            builder.Entity<ConversationTag>().HasOne(ct => ct.Tag).WithMany(t => t.ConversationTags).HasForeignKey(ct => ct.TagId);
            builder.Entity<Feedback>().HasOne(f => f.User).WithMany(u => u.Feedbacks).HasForeignKey(f => f.UserId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
