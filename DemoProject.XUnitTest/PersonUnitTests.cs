using DemoProject.Data.Models;
using DemoProject.Database;
using DemoProject.Domain.Dtos;
using DemoProject.Domain.Interfaces;
using DemoProject.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace DemoProject.Test
{
    public class PersonServicesTests
    {
        private readonly PersonServices personServices;

        public PersonServicesTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var mockDbContext = new Mock<AppDbContext>(options);
            var mockAzureBlobService = new Mock<IAzureBlobService>();
            var persons = new List<Person>
            {
                new Person { Id = 1, Name = "John Doe", Email = "john.doe@example.com", PhoneNumber = "1234567890", Address = "123 Main St" },
                new Person { Id = 2, Name = "Jane Smith", Email = "john.smith@example.com", PhoneNumber = "1234567890", Address = "123 Main St" }
            }.AsQueryable();

            var mockDbSet = new Mock<DbSet<Person>>();
            mockDbSet.As<IQueryable<Person>>().Setup(m => m.Provider).Returns(persons.Provider);
            mockDbSet.As<IQueryable<Person>>().Setup(m => m.Expression).Returns(persons.Expression);
            mockDbSet.As<IQueryable<Person>>().Setup(m => m.ElementType).Returns(persons.ElementType);
            mockDbSet.As<IQueryable<Person>>().Setup(m => m.GetEnumerator()).Returns(persons.GetEnumerator());
            mockDbContext.Setup(c => c.Persons).Returns(mockDbSet.Object);

            personServices = new PersonServices(mockDbContext.Object, mockAzureBlobService.Object);
        }

        [Fact]
        public async Task GetAll()
        {
            var response = await personServices.GetAll();

            Assert.Equal(200, response.StatusCode);
            Assert.Equal(2, response.Data?.Count ?? 0);
        }

        [Fact]
        public void Get()
        {
            var response = personServices.Get(2);

            Assert.Equal(200, response.StatusCode);
            Assert.NotNull(response.Data);
        }

        [Fact]
        public async Task Add()
        {
            var payload = new PersonDto
            {
                Name = "Dharamvir",
                Email = "dharamvir1@mindfiresolutions.com"
            };
            var response = await personServices.Add(payload);

            Assert.Equal(200, response.StatusCode);
            Assert.NotNull(response.Data);
        }

        [Fact]
        public async Task Update()
        {
            var payload = new PersonDto
            {
                Id = 2,
                Name = "Dharamvir",
                Email = "dharamvir1@mindfiresolutions.com"
            };
            var response = await personServices.Update(payload);

            Assert.Equal(200, response.StatusCode);
            Assert.NotNull(response.Data);
        }
    }
}
