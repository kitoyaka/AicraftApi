using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Collections; 

// Наші перевірені гібридні підключення
using AircraftApi.Data;
using AicraftApi.Controllers;

namespace AircraftApi.Tests
{
    public class DetectionControllerTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }


        /// ТЕСТ 1: Базовий тест перевірки успішного отримання запису
        [Fact]
        public async Task GetAllAircraft_ShouldReturnAllItemsFromDatabase()
        {
            using var context = GetInMemoryDbContext();
            context.AircraftSpecs.Add(new() 
            { 
                Id = 1, ClassName = "Su25", DisplayName = "Су-25", 
                Description = "Штурмовик", MaxSpeed = "950 км/год", Manufacturer = "Сухой" 
            });
            await context.SaveChangesAsync();

            var controller = new DetectionController(null!, context);
            var result = await controller.GetAllAircraft();

            var okResult = Assert.IsType<OkObjectResult>(result); 
            var returnedList = Assert.IsAssignableFrom<IEnumerable>(okResult.Value); 
            Assert.NotEmpty(returnedList); 
        }

        /// ТЕСТ 2: Перевірка поведінки системи, якщо база даних абсолютно порожня
        [Fact]
        public async Task GetAllAircraft_WhenDatabaseIsEmpty_ShouldReturnOkWithEmptyList()
        {
            using var context = GetInMemoryDbContext();
            var controller = new DetectionController(null!, context);

            var result = await controller.GetAllAircraft();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedList = Assert.IsAssignableFrom<IEnumerable>(okResult.Value);
            
            int count = 0;
            foreach (var item in returnedList) count++;
            Assert.Equal(0, count); 
        }


        /// ТЕСТ 3: Перевірка роботи з множинними записами (Масиви даних)
        [Fact]
        public async Task GetAllAircraft_WhenMultipleAircraftExist_ShouldReturnAllRecords()
        {
            using var context = GetInMemoryDbContext();
            
            
            context.AircraftSpecs.Add(new() { Id = 1, ClassName = "Su25", DisplayName = "Су-25", Description = "Дет", MaxSpeed = "0", Manufacturer = "Н/Д" });
            context.AircraftSpecs.Add(new() { Id = 2, ClassName = "F16", DisplayName = "F-16", Description = "Дет", MaxSpeed = "0", Manufacturer = "Н/Д" });
            context.AircraftSpecs.Add(new() { Id = 3, ClassName = "Mavic3", DisplayName = "Mavic 3", Description = "Дет", MaxSpeed = "0", Manufacturer = "Н/Д" });
            await context.SaveChangesAsync();

            var controller = new DetectionController(null!, context);
            var result = await controller.GetAllAircraft();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedList = Assert.IsAssignableFrom<IEnumerable>(okResult.Value);
            
            int count = 0;
            foreach (var item in returnedList) count++;
            Assert.Equal(3, count); 
        }

  
        /// ТЕСТ 4: Перевірка цілісності та коректності мапування полів (Data Integrity)
        [Fact]
        public async Task GetAllAircraft_ReturnedData_ShouldMaintainFieldIntegrity()
        {
            using var context = GetInMemoryDbContext();
            string expectedManufacturer = "Baykar Makina";
            string expectedSpeed = "220 км/год";

            context.AircraftSpecs.Add(new() 
            { 
                Id = 5, 
                ClassName = "Bayraktar", 
                DisplayName = "Байрактар ТБ2",
                Manufacturer = expectedManufacturer,
                MaxSpeed = expectedSpeed,
                Description = "Тестовий опис безпілотника" 
            });
            await context.SaveChangesAsync();

            var controller = new DetectionController(null!, context);
            var result = await controller.GetAllAircraft();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedList = Assert.IsAssignableFrom<IEnumerable>(okResult.Value);
            
            foreach (dynamic aircraft in returnedList)
            {
                Assert.Equal(expectedManufacturer, (string)aircraft.Manufacturer);
                Assert.Equal(expectedSpeed, (string)aircraft.MaxSpeed);
            }
        }


        /// ТЕСТ 5: Архітектурний тест на валідність типу повернення HTTP-контексту
        [Fact]
        public async Task GetAllAircraft_Result_ShouldBeOfActionResultType()
        {
            using var context = GetInMemoryDbContext();
            var controller = new DetectionController(null!, context);

            var result = await controller.GetAllAircraft();

            Assert.NotNull(result);
            Assert.IsAssignableFrom<IActionResult>(result);
        }

        /// ТЕСТ 6: Симуляція стрес-тесту / Стрес-навантаження (Load Testing)
        [Fact]
        public async Task GetAllAircraft_ShouldHandleLargeDataset_WithoutCrashing()
        {
            using var context = GetInMemoryDbContext();
            for (int i = 1; i <= 100; i++)
            {
                context.AircraftSpecs.Add(new() 
                { 
                    Id = i, 
                    ClassName = $"Drone_{i}", 
                    DisplayName = $"Тестовий БПЛА №{i}",
                    Description = "Генерація", 
                    MaxSpeed = "100",          
                    Manufacturer = "Тест"      
                });
            }
            await context.SaveChangesAsync();

            var controller = new DetectionController(null!, context);
            var result = await controller.GetAllAircraft();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedList = Assert.IsAssignableFrom<IEnumerable>(okResult.Value);
            
            int count = 0;
            foreach (var item in returnedList) count++;
            Assert.Equal(100, count); 
        }
    }
}