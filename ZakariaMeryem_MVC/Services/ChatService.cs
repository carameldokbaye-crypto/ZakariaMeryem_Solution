using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ZakariaMeryem_MVC.Data;
using ZakariaMeryem_MVC.Entity;

namespace ZakariaMeryem_MVC.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext _context;
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(25) };

        public ChatService(ApplicationDbContext context) => _context = context;

        public async Task<Message> SendMessageAsync(int conversationId, string userMessage)
        {
            var conv = await _context.Conversations
                .Include(c => c.AssistantBot)
                .Include(c => c.Messages.OrderBy(m => m.SentAt))
                .FirstOrDefaultAsync(c => c.Id == conversationId)
                ?? throw new InvalidOperationException("Conversation introuvable.");

            var userMsg = new Message
            {
                ConversationId = conversationId,
                SenderRole = "User",
                Content = userMessage,
                SentAt = DateTime.UtcNow
            };
            _context.Messages.Add(userMsg);
            await _context.SaveChangesAsync();

            if (conv.Title == "Nouvelle discussion" && userMessage.Length > 0)
            {
                conv.Title = userMessage.Length > 35 ? userMessage[..35] + "..." : userMessage;
            }

            string aiReply = await CallFreeAiAsync(conv, userMessage);

            var botMsg = new Message
            {
                ConversationId = conversationId,
                SenderRole = "Assistant",
                Content = aiReply,
                SentAt = DateTime.UtcNow
            };
            _context.Messages.Add(botMsg);
            await _context.SaveChangesAsync();

            return botMsg;
        }

        private static async Task<string> CallFreeAiAsync(Conversation conv, string userMessage)
        {
            var messages = new List<object>
            {
                new { role = "system", content = (conv.AssistantBot?.SystemPrompt ?? "Tu es un assistant utile.") + " Réponds toujours en français de façon claire, précise et naturelle." }
            };

            foreach (var m in conv.Messages)
            {
                messages.Add(new { role = m.SenderRole == "User" ? "user" : "assistant", content = m.Content });
            }
            messages.Add(new { role = "user", content = userMessage });

            try
            {
                var response = await _http.PostAsJsonAsync("https://text.pollinations.ai/openai", new
                {
                    model = "openai",
                    messages = messages
                });

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    var reply = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
                    if (!string.IsNullOrWhiteSpace(reply)) return reply.Trim();
                }
            }
            catch { }

            return $"[{conv.AssistantBot?.Name}] Impossible de joindre le serveur IA pour le moment. Vérifiez votre connexion Internet.";
        }
    }
}
