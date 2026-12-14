using Microsoft.EntityFrameworkCore;
using OpenAI.Chat;
using ZakariaMeryem_MVC.Data;
using ZakariaMeryem_MVC.Entity;

namespace ZakariaMeryem_MVC.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public ChatService(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<Message> SendMessageAsync(int conversationId, string userMessage)
        {
            var conversation = await _context.Conversations
                .Include(c => c.AssistantBot)
                .Include(c => c.Messages)
                .FirstOrDefaultAsync(c => c.Id == conversationId)
                ?? throw new Exception("Conversation introuvable.");

            // 1. Sauvegarder le message de l'utilisateur
            var userMsgEntity = new Message
            {
                ConversationId = conversationId,
                Content = userMessage,
                SenderRole = "User",
                SentAt = DateTime.Now
            };
            _context.Messages.Add(userMsgEntity);

            // Mettre à jour le titre si c'est le 1er message
            if (!conversation.Messages.Any())
            {
                conversation.Title = userMessage.Length > 40 ? userMessage.Substring(0, 40) + "..." : userMessage;
            }
            await _context.SaveChangesAsync();

            // 2. Générer la réponse IA (OpenAI ou Mode Démo si pas de clé API)
            string aiReply;
            var apiKey = _config["OpenAI:ApiKey"];
            var model = _config["OpenAI:Model"] ?? "gpt-4o-mini";

            if (!string.IsNullOrWhiteSpace(apiKey) && apiKey != "TA_CLE_API_ICI")
            {
                try
                {
                    ChatClient client = new(model: model, apiKey: apiKey);
                    var history = new List<ChatMessage>
                    {
                        new SystemChatMessage(conversation.AssistantBot?.SystemPrompt ?? "Tu es un assistant IA utile.")
                    };

                    foreach (var m in conversation.Messages.OrderBy(x => x.SentAt).TakeLast(10))
                    {
                        if (m.SenderRole == "User") history.Add(new UserChatMessage(m.Content));
                        else history.Add(new AssistantChatMessage(m.Content));
                    }

                    ChatCompletion completion = await client.CompleteChatAsync(history);
                    aiReply = completion.Content[0].Text;
                }
                catch (Exception ex)
                {
                    aiReply = $"[Erreur API OpenAI] : {ex.Message}";
                }
            }
            else
            {
                // Mode simulation intelligent si la clé API n'est pas encore renseignée
                var botName = conversation.AssistantBot?.Name ?? "Assistant IA";
                aiReply = $"[{botName}] J'ai bien reçu votre demande : \"{userMessage}\". " +
                          $"En tant que {botName} ({conversation.AssistantBot?.Description}), voici mon analyse : " +
                          $"pour résoudre ce point efficacement en .NET / C#, structurez votre logique dans un service dédié et validez chaque entrée utilisateur. " +
                          $"(Configurez votre clé OpenAI dans appsettings.json pour activer les réponses GPT en direct).";
            }

            // 3. Sauvegarder la réponse de l'assistant
            var botMsgEntity = new Message
            {
                ConversationId = conversationId,
                Content = aiReply,
                SenderRole = "Assistant",
                SentAt = DateTime.Now
            };
            _context.Messages.Add(botMsgEntity);
            await _context.SaveChangesAsync();

            return botMsgEntity;
        }
    }
}
