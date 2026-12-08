using AnimalShelter.Data;
using AnimalShelter.Data.Models;
using AnimalShelter.Web.Controllers;
using AnimalShelter.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AnimalShelter.Tests
{
    public class AnimalsControllerTests
    {
        // Вспомогательный метод: создает контекст БД в памяти и настраивает HttpContext для контроллера
        private (AnimalsController, AnimalShelterContext) SetupController()
        {
            var options = new DbContextOptionsBuilder<AnimalShelterContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var context = new AnimalShelterContext(options);
            var controller = new AnimalsController(context);

            // Настраиваем фейковый HttpContext, чтобы работали Cookies
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
            controller.ControllerContext.HttpContext.Response.Cookies.Append("Test", "Test");

            return (controller, context);
        }

        [Fact]
        public async Task Index_ReturnsViewWithAnimals()
        {
            // Arrange
            var (controller, context) = SetupController();
            context.Animals.Add(new Animal { Nickname = "Барсик", Species = "Кот", Status = "Доступен" });
            context.Animals.Add(new Animal { Nickname = "Шарик", Species = "Собака", Status = "Доступен" });
            await context.SaveChangesAsync();

            // Act
            var result = await controller.Index(null, 1);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<IEnumerable<Animal>>(viewResult.Model);
            Assert.Equal(2, model.Count());
        }

        [Fact]
        public async Task Create_Post_ValidModel_AddsAnimalAndRedirects()
        {
            // Arrange
            var (controller, context) = SetupController();
            var model = new AnimalFormViewModel { Nickname = "Мурка", Species = "Кошка", Status = "Доступен" };

            // Act
            var result = await controller.Create(model);

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            Assert.Equal(1, context.Animals.Count());
        }

        [Fact]
        public async Task Edit_Get_ReturnsNotFound_WhenIdIsNull()
        {
            // Arrange
            var (controller, _) = SetupController();

            // Act
            var result = await controller.Edit(null);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteConfirmed_RemovesAnimal()
        {
            // Arrange
            var (controller, context) = SetupController();
            var animal = new Animal { Nickname = "Тест", Species = "Собака" };
            context.Animals.Add(animal);
            await context.SaveChangesAsync();

            // Act
            var result = await controller.DeleteConfirmed(animal.Id);

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            Assert.Equal(0, context.Animals.Count());
        }
    }
}
