using ComicSystem.Data;
using ComicSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ComicSystem.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ComicSystemContext _context;
        public CustomersController(ComicSystemContext context) => _context = context;

        public IActionResult Register() => View(new Customer());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Customer customer)
        {
            if (!ModelState.IsValid) return View(customer);
            customer.RegistrationDate = DateTime.Now;
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            TempData["CustomerID"] = customer.CustomerID;
            return RedirectToAction("Index", "ComicBooks");
        }
    }
}
