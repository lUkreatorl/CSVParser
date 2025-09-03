using CsvHelper;
using CsvHelper.Configuration;
using CSVParser.Data;
using CSVParser.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace CSVParser.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext db, ILogger<HomeController> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {

            var items = await _db.Contacts
                .OrderBy(c => c.Id)
                .ToListAsync();

            return View(items);
        }

        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Error form validating.";
                return RedirectToAction(nameof(Index));
            }

            var isValid = IsFileValid(file);

            if (!isValid)
            {
                ModelState.AddModelError("file", "The file is not valid. Please upload a valid CSV file.");
                TempData["Error"] = "Please, select a CSV-file.";
                return RedirectToAction(nameof(Index));
            }

            List<Contact> contacts;

            try
            {
                contacts = await ReadFileAsync(file);

                if (contacts.Count == 0)
                {
                    TempData["Error"] = "Can't find a records in a CSV file.";
                    return RedirectToAction(nameof(Index));
                }

                await _db.Contacts.AddRangeAsync(contacts);
                await _db.SaveChangesAsync();

                TempData["Success"] = $"Imported {contacts.Count} record(s).";
                return RedirectToAction(nameof(Index));
            }
            catch (HeaderValidationException)
            {
                TempData["Error"] = "CSV not contains required headers (Name, Date of birth, Married, Phone, Salary).";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Import error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromBody] Contact updated)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data");

            var contact = await _db.Contacts.FindAsync(updated.Id);
            if (contact == null)
                return NotFound("Contact not found");

            contact.Name = updated.Name;
            contact.DateOfBirth = updated.DateOfBirth;
            contact.Married = updated.Married;
            contact.Phone = updated.Phone;
            contact.Salary = updated.Salary;

            await _db.SaveChangesAsync();

            return Ok(new { message = "Contact updated successfully" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Error form validating.";
                return RedirectToAction(nameof(Index));
            }

            if (id <= 0)
            {
                TempData["Error"] = "Can't delete contact.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var entity = await _db.Contacts.FindAsync(id);
                if (entity == null)
                {
                    TempData["Error"] = "Can't delete contact.";
                    return RedirectToAction("Index");
                }

                _db.Contacts.Remove(entity);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Contact deleted.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Can't delete contact.";
                _logger.LogError(ex, ex.Message, id);
            }


            TempData["Success"] = $"Contact deleted.";
            return RedirectToAction(nameof(Index));
        }

        private static bool IsFileValid(IFormFile file)
        {
            bool isValid = true;
            var allowedExtensions = new[] { ".csv" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (file == null || file.Length == 0 || string.IsNullOrEmpty(extension) || !allowedExtensions.Contains(extension))
            {
                isValid = false;
            }

            return isValid;
        }

        private static async  Task<List<Contact>> ReadFileAsync(IFormFile file)
        {
            var contacts = new List<Contact>();

            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream);
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                TrimOptions = TrimOptions.Trim,
                BadDataFound = null, //Ignore bad data
            };

            using var csv = new CsvReader(reader, config);

            await csv.ReadAsync();
            csv.ReadHeader();

            while (await csv.ReadAsync())
            {
                var name = csv.GetField("Name") ?? string.Empty;
                var dobRaw = csv.GetField("Date of birth");
                var marriedRaw = csv.GetField("Married");
                var phone = csv.GetField("Phone");
                var salaryRaw = csv.GetField("Salary");

                if (string.IsNullOrWhiteSpace(name))
                    continue;

                DateTime? dob = null;
                if (!string.IsNullOrWhiteSpace(dobRaw) &&
                    DateTime.TryParse(dobRaw, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDob))
                {
                    dob = parsedDob.Date;
                }

                bool married = false;
                if (!string.IsNullOrWhiteSpace(marriedRaw))
                {
                    married = marriedRaw.Trim().ToLower() switch
                    {
                        "true" or "1" or "yes" or "y" => true,
                        _ => false
                    };
                }

                decimal? salary = null;
                if (!string.IsNullOrWhiteSpace(salaryRaw) &&
                    decimal.TryParse(salaryRaw, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedSalary))
                {
                    salary = parsedSalary;
                }

                var contact = new Contact
                {
                    Name = name.Trim(),
                    DateOfBirth = dob,
                    Married = married,
                    Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
                    Salary = salary
                };

                contacts.Add(contact);
            }

            return contacts;
        }
    }
}
