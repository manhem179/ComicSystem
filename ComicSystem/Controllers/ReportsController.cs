using ComicSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicSystem.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ComicSystemContext _context;
        public ReportsController(ComicSystemContext context) => _context = context;

        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> Index(DateTime startDate, DateTime endDate)
        {
            var query = from r in _context.Rentals
                        join d in _context.RentalDetails on r.RentalID equals d.RentalID
                        join c in _context.Customers on r.CustomerID equals c.CustomerID
                        join b in _context.ComicBooks on d.ComicBookID equals b.ComicBookID
                        where r.RentalDate >= startDate && r.RentalDate <= endDate
                        select new
                        {
                            BookName = b.Title,
                            RentalDate = r.RentalDate,
                            ReturnDate = r.ReturnDate,
                            CustomerName = c.FullName,
                            Quantity = d.Quantity
                        };

            var results = await query.ToListAsync();
            ViewBag.Results = results;
            return View();
        }
    }
}
