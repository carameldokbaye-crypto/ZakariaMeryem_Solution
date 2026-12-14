using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZakariaMeryem_MVC.Data;
using ZakariaMeryem_MVC.Entity;

namespace ZakariaMeryem_MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TagsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TagsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index() => View(await _context.Tags.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create(string name, string colorHex)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                _context.Tags.Add(new Tag { Name = name.Trim(), ColorHex = string.IsNullOrWhiteSpace(colorHex) ? "#198754" : colorHex });
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag != null) { _context.Tags.Remove(tag); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
