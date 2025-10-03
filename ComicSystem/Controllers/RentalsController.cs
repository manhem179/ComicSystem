using ComicSystem.Data;
using ComicSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicSystem.Controllers
{
    public class RentalsController : Controller
    {
        private readonly ComicSystemContext _context;
        public RentalsController(ComicSystemContext context) => _context = context;

        public async Task<IActionResult> Create()
        {
            ViewBag.Customers = await _context.Customers.ToListAsync();
            ViewBag.Books = await _context.ComicBooks.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int customerId, int comicBookId, int quantity, DateTime returnDate)
        {
            var rental = new Rental
            {
                CustomerID = customerId,
                RentalDate = DateTime.Now,
                ReturnDate = returnDate,
                Status = "Đang thuê"
            };
            _context.Rentals.Add(rental);
            await _context.SaveChangesAsync();

            var book = await _context.ComicBooks.FindAsync(comicBookId);
            var detail = new RentalDetail
            {
                RentalID = rental.RentalID,
                ComicBookID = comicBookId,
                Quantity = quantity,
                PricePerDay = book?.PricePerDay ?? 0
            };
            _context.RentalDetails.Add(detail);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "ComicBooks");
        }
    }
}
