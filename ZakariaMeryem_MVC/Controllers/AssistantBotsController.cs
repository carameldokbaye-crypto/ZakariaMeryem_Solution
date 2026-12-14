using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZakariaMeryem_MVC.Data;
using ZakariaMeryem_MVC.Entity;

namespace ZakariaMeryem_MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AssistantBotsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AssistantBotsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index() => View(await _context.AssistantBots.ToListAsync());

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(AssistantBot bot)
        {
            if (!ModelState.IsValid) return View(bot);
            _context.AssistantBots.Add(bot);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var bot = await _context.AssistantBots.FindAsync(id);
            return bot == null ? NotFound() : View(bot);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AssistantBot bot)
        {
            if (!ModelState.IsValid) return View(bot);
            _context.AssistantBots.Update(bot);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var bot = await _context.AssistantBots.FindAsync(id);
            if (bot != null) { _context.AssistantBots.Remove(bot); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
