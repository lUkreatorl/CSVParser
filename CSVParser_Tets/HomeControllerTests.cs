using CSVParser.Controllers;
using CSVParser.Data;
using CSVParser.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Text;
using Xunit;

namespace CSVParser_Tets
{
    public class HomeControllerTests
    {
        private static ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        private static HomeController GetController(ApplicationDbContext context)
        {
            var loggerMock = new Mock<ILogger<HomeController>>();
            var controller = new HomeController(context, loggerMock.Object);

            var httpContext = new DefaultHttpContext();

            var tempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };
            controller.TempData = tempData;

            return controller;
        }

        [Fact]
        public async Task Index_ReturnsViewWithContacts()
        {
            // Arrange
            var context = GetDbContext();
            context.Contacts.AddRange(
                new Contact { Name = "John", Phone = "123" },
                new Contact { Name = "Alice", Phone = "456" }
            );
            await context.SaveChangesAsync();

            var controller = GetController(context);

            // Act
            var result = await controller.Index() as ViewResult;

            // Assert
            Assert.NotNull(result);
            var model = Assert.IsAssignableFrom<List<Contact>>(result.Model);
            Assert.Equal(2, model.Count);
        }

        [Fact]
        public async Task Update_ValidData_ReturnsOk()
        {
            // Arrange
            var context = GetDbContext();
            var existing = new Contact { Id = 1, Name = "Old Name", Phone = "111", Salary = 100 };
            context.Contacts.Add(existing);
            await context.SaveChangesAsync();

            var controller = GetController(context);
            controller.ModelState.Clear(); // валідація успішна

            var updatedContact = new Contact
            {
                Id = 1,
                Name = "New Name",
                Phone = "222",
                Salary = 200
            };

            // Act
            var result = await controller.Update(updatedContact) as OkObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode ?? 200);

            var updated = await context.Contacts.FindAsync(1);
            Assert.Equal("New Name", updated?.Name);
            Assert.Equal("222", updated?.Phone);
            Assert.Equal(200, updated?.Salary);
        }

        [Fact]
        public async Task Update_ContactNotFound_ReturnsNotFound()
        {
            // Arrange
            var context = GetDbContext();
            var controller = GetController(context);
            controller.ModelState.Clear();

            var updatedContact = new Contact
            {
                Id = 99,
                Name = "New",
                Phone = "123"
            };

            // Act
            var result = await controller.Update(updatedContact);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Contact not found", notFoundResult.Value);
        }

        [Fact]
        public async Task Update_InvalidModel_ReturnsBadRequest()
        {
            // Arrange
            var context = GetDbContext();
            var controller = GetController(context);

            // моделюємо помилку валідації
            controller.ModelState.AddModelError("Name", "Required");

            var updatedContact = new Contact { Id = 1 };

            // Act
            var result = await controller.Update(updatedContact);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid data", badRequest.Value);
        }

        [Fact]
        public async Task Delete_ValidId_DeletesContact()
        {
            // Arrange
            var context = GetDbContext();
            var contact = new Contact { Id = 1, Name = "John", Phone = "123" };
            context.Contacts.Add(contact);
            await context.SaveChangesAsync();

            var controller = GetController(context);
            controller.ModelState.Clear();

            // Act
            var result = await controller.Delete(1) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Index", result.ActionName);

            var deletedContact = await context.Contacts.FindAsync(1);
            Assert.Null(deletedContact);
        }

        [Fact]
        public async Task Delete_InvalidId_ReturnsRedirectWithError()
        {
            // Arrange
            var context = GetDbContext();
            var controller = GetController(context);
            controller.ModelState.Clear();

            // Act
            var result = await controller.Delete(0) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Index", result.ActionName);
            Assert.Equal("Can't delete contact.", controller.TempData["Error"]);
        }


        private static IFormFile CreateTestCsv(string content)
        {
            var bytes = Encoding.UTF8.GetBytes(content);
            var stream = new MemoryStream(bytes);
            return new FormFile(stream, 0, bytes.Length, "file", "contacts.csv");
        }

        [Fact]
        public async Task Upload_ValidCsv_ImportsData()
        {
            // Arrange
            var context = GetDbContext();
            var controller = GetController(context);
            controller.ModelState.Clear();

            var csvContent = "Name,Date of birth,Married,Phone,Salary\n" +
                             "John,1990-01-01,true,123,1000\n" +
                             "Alice,1995-02-02,false,456,2000";

            var file = CreateTestCsv(csvContent);

            // Act
            var result = await controller.Upload(file) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Index", result.ActionName);

            var contacts = await context.Contacts.ToListAsync();
            Assert.Equal(2, contacts.Count);
            Assert.Equal("John", contacts[0].Name);
            Assert.Equal(1000, contacts[0].Salary);
        }
    }
}