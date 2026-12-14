using System.Net.Http.Headers;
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
        private readonly IConfiguration _config;
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(25) };

        public ChatService(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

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
                conv.Title = userMessage.Length > 35 ? userMessage[..35] + "..." : userMessage;

            string aiReply = await GenerateSmartReplyAsync(conv, userMessage);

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

        private async Task<string> GenerateSmartReplyAsync(Conversation conv, string userMessage)
        {
            var apiKey = _config["OpenAI:ApiKey"];
            var endpoint = _config["OpenAI:Endpoint"] ?? "https://api.openai.com/v1/chat/completions";
            var model = _config["OpenAI:Model"] ?? "gpt-4o-mini";

            if (!string.IsNullOrWhiteSpace(apiKey) && !apiKey.StartsWith("TA_CLE"))
            {
                try
                {
                    var messages = new List<object>
                    {
                        new { role = "system", content = (conv.AssistantBot?.SystemPrompt ?? "Tu es un assistant utile.") + " Réponds toujours en français." }
                    };
                    foreach (var m in conv.Messages)
                        messages.Add(new { role = m.SenderRole == "User" ? "user" : "assistant", content = m.Content });
                    messages.Add(new { role = "user", content = userMessage });

                    using var req = new HttpRequestMessage(HttpMethod.Post, endpoint);
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                    req.Content = JsonContent.Create(new { model, messages });

                    var resp = await _http.SendAsync(req);
                    if (resp.IsSuccessStatusCode)
                    {
                        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
                        var text = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
                        if (!string.IsNullOrWhiteSpace(text)) return text.Trim();
                    }
                }
                catch { }
            }

            try
            {
                var url = "https://text.pollinations.ai/" + Uri.EscapeDataString($"[Rôle: {conv.AssistantBot?.Name ?? "Assistant"} - {conv.AssistantBot?.SystemPrompt}] Réponds en français à : {userMessage}");
                var freeText = await _http.GetStringAsync(url);
                if (!string.IsNullOrWhiteSpace(freeText) && !freeText.TrimStart().StartsWith("{") && !freeText.TrimStart().StartsWith("<"))
                    return freeText.Trim();
            }
            catch { }

            return LocalIntelligentReply(conv.AssistantBot?.Name ?? "Assistant", userMessage);
        }

        private static string LocalIntelligentReply(string botName, string prompt)
        {
            var q = prompt.ToLowerInvariant().Trim();

            if (q is "salut" or "bonjour" or "bonsoir" or "coucou" || q.StartsWith("bonjour ") || q.StartsWith("salut "))
                return $"Bonjour ! Je suis {botName}. Posez-moi votre question (code C#, ASP.NET Core, SQL Server ou tout autre sujet) et je vous réponds tout de suite.";

            if (q.Contains("ça va") || q.Contains("ca va") || q.Contains("comment vas"))
                return $"Très bien, merci ! Je suis prêt à vous aider. Sur quoi travaillez-vous aujourd'hui ?";

            if (q.Contains("gateau") || q.Contains("gâteau") || q.Contains("recette"))
                return $"Voici une recette rapide de gâteau au yaourt : mélangez 1 pot de yaourt nature, 2 pots de sucre, 3 œufs, 3 pots de farine, 1/2 pot d'huile et 1 sachet de levure chimique. Enfournez 30 min à 180 °C.";

            if (q.Contains("mvc") || q.Contains("asp.net") || q.Contains("contrôleur") || q.Contains("controller"))
                return $"En ASP.NET Core MVC, l'architecture sépare le Modèle (entités EF Core dans Entity/), la Vue (pages Razor .cshtml dans Views/) et le Contrôleur (Controllers/), qui délègue la logique métier aux Services injectés par dépendance.";

            if (q.Contains("entity") || q.Contains("sql") || q.Contains("migration") || q.Contains("base de données"))
                return $"Entity Framework Core traduit vos classes C# en tables SQL Server (DB_ZakariaMeryem) via ApplicationDbContext et les migrations (dotnet ef migrations add puis dotnet ef database update).";

            if (q.Contains("c#") || q.Contains("csharp") || q.Contains("java") || q.Contains("polymorphisme"))
                return $"En programmation orientée objet (C# / Java), le polymorphisme permet d'appeler la même méthode sur une classe mère ou une interface (ex. IChatService) tout en exécutant le comportement spécifique de la classe dérivée.";

            if (q.Contains("merci"))
                return $"Avec plaisir ! N'hésitez pas si vous avez une autre question.";

            return $"[{botName}] Concernant « {prompt} » : pour obtenir une réponse détaillée sur mesure, précisez le contexte ou le résultat attendu (ou renseignez une clé gratuite Groq/OpenAI dans appsettings.json pour activer le modèle LLM complet).";
        }
    }
}
