using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZakariaMeryem_MVC.Data;
using ZakariaMeryem_MVC.Entity;
using ZakariaMeryem_MVC.Services;
using ZakariaMeryem_MVC.ViewModels;

namespace ZakariaMeryem_MVC.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IChatService _chatService;

        public ChatController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IChatService chatService)
        {
            _context = context;
            _userManager = userManager;
            _chatService = chatService;
        }

        public async Task<IActionResult> Index(int? id)
        {
            var userId = _userManager.GetUserId(User)!;

            var conversations = await _context.Conversations
                .Include(c => c.AssistantBot)
                .Include(c => c.ConversationTags).ThenInclude(ct => ct.Tag)
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            Conversation? activeConv = null;
            if (id.HasValue)
            {
                activeConv = await _context.Conversations
                    .Include(c => c.AssistantBot)
                    .Include(c => c.Messages.OrderBy(m => m.SentAt)).ThenInclude(m => m.Feedbacks)
                    .Include(c => c.ConversationTags).ThenInclude(ct => ct.Tag)
                    .FirstOrDefaultAsync(c => c.Id == id.Value && c.UserId == userId);
            }
            else if (conversations.Any())
            {
                activeConv = await _context.Conversations
                    .Include(c => c.AssistantBot)
                    .Include(c => c.Messages.OrderBy(m => m.SentAt)).ThenInclude(m => m.Feedbacks)
                    .Include(c => c.ConversationTags).ThenInclude(ct => ct.Tag)
                    .FirstOrDefaultAsync(c => c.Id == conversations.First().Id);
            }

            var vm = new ChatViewModel
            {
                Conversations = conversations,
                ActiveConversation = activeConv,
                AvailableBots = await _context.AssistantBots.Where(b => b.IsActive).ToListAsync(),
                AvailableTags = await _context.Tags.ToListAsync(),
                PromptTemplates = activeConv != null
                    ? await _context.PromptTemplates.Where(p => p.AssistantBotId == activeConv.AssistantBotId).ToListAsync()
                    : new List<PromptTemplate>()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateConversation(int assistantBotId)
        {
            var userId = _userManager.GetUserId(User)!;
            var conv = new Conversation
            {
                UserId = userId,
                AssistantBotId = assistantBotId,
                Title = "Nouvelle discussion",
                CreatedAt = DateTime.Now
            };
            _context.Conversations.Add(conv);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { id = conv.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendMessage(int conversationId, string content)
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                await _chatService.SendMessageAsync(conversationId, content);
            }
            return RedirectToAction(nameof(Index), new { id = conversationId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleTag(int conversationId, int tagId)
        {
            var existing = await _context.ConversationTags
                .FirstOrDefaultAsync(ct => ct.ConversationId == conversationId && ct.TagId == tagId);

            if (existing != null)
                _context.ConversationTags.Remove(existing);
            else
                _context.ConversationTags.Add(new ConversationTag { ConversationId = conversationId, TagId = tagId });

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { id = conversationId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddFeedback(int conversationId, int messageId, int rating)
        {
            var userId = _userManager.GetUserId(User)!;
            var fb = new Feedback
            {
                MessageId = messageId,
                UserId = userId,
                Rating = rating,
                CreatedAt = DateTime.Now
            };
            _context.Feedbacks.Add(fb);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { id = conversationId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConversation(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var conv = await _context.Conversations.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
            if (conv != null)
            {
                _context.Conversations.Remove(conv);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
