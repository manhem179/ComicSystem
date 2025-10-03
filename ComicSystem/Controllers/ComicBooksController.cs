using ComicSystem.Data;
using ComicSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicSystem.Controllers
{
    public class ComicBooksController : Controller
    {
        private readonly ComicSystemContext _context;
        public ComicBooksController(ComicSystemContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var list = await _context.ComicBooks.AsNoTracking().ToListAsync();
            return View(list);
        }

        public IActionResult Create() => View(new ComicBook());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ComicBook book)
        {
            if (!ModelState.IsValid) return View(book);
            _context.ComicBooks.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.ComicBooks.FindAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ComicBook book)
        {
            if (!ModelState.IsValid) return View(book);
            _context.ComicBooks.Update(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.ComicBooks.FindAsync(id);
            if (book != null)
            {
                _context.ComicBooks.Remove(book);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
