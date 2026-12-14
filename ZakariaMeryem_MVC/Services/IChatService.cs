using ZakariaMeryem_MVC.Entity;

namespace ZakariaMeryem_MVC.Services
{
    public interface IChatService
    {
        Task<Message> SendMessageAsync(int conversationId, string userMessage);
    }
}
