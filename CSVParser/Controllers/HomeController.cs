using CsvHelper;
using CsvHelper.Configuration;
using CSVParser.Data;
using CSVParser.Models;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace CSVParser.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IAntiforgery _antiforgery;

        public HomeController(ApplicationDbContext db, IAntiforgery antiforgery)
        {
            _db = db;
            _antiforgery = antiforgery;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["CsrfToken"] = _antiforgery.GetAndStoreTokens(HttpContext).RequestToken;

            var items = await _db.Contacts
                .OrderBy(c => c.Id)
                .ToListAsync();

            return View(items);
        }

        public IActionResult Upload()
        {
            ViewData["CsrfToken"] = _antiforgery.GetAndStoreTokens(HttpContext).RequestToken;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Upload(IFormFile file)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Update([FromForm] Contact updated)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Delete(int id)
        {
            throw new NotImplementedException();
        }
    }
}
