using DemoProject.Data.Models;
using DemoProject.Database;
using DemoProject.Domain.Dtos;
using DemoProject.Domain.Interfaces;
using DemoProject.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace DemoProject.Test
{
    public class TodoServicesTests
    {
        private readonly TodoServices todoServices;

        public TodoServicesTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var mockDbContext = new Mock<AppDbContext>(options);
            var mockAzureBlobService = new Mock<IAzureBlobService>();
            var todos = new List<Todo>
            {
                new Todo { Id = 1, Name = "John Doe", },
                new Todo { Id = 2, Name = "Jane Smith", }
            }.AsQueryable();

            var mockDbSet = new Mock<DbSet<Todo>>();
            mockDbSet.As<IQueryable<Todo>>().Setup(m => m.Provider).Returns(todos.Provider);
            mockDbSet.As<IQueryable<Todo>>().Setup(m => m.Expression).Returns(todos.Expression);
            mockDbSet.As<IQueryable<Todo>>().Setup(m => m.ElementType).Returns(todos.ElementType);
            mockDbSet.As<IQueryable<Todo>>().Setup(m => m.GetEnumerator()).Returns(todos.GetEnumerator());
            mockDbContext.Setup(c => c.Todos).Returns(mockDbSet.Object);

            todoServices = new TodoServices(mockDbContext.Object, mockAzureBlobService.Object);
        }

        [Fact]
        public async Task GetAll()
        {
            var response = await todoServices.GetAll();

            Assert.Equal(200, response.StatusCode);
            Assert.Equal(2, response.Data?.Count ?? 0);
        }

        [Fact]
        public void Get()
        {
            var response = todoServices.Get(2);

            Assert.Equal(200, response.StatusCode);
            Assert.NotNull(response.Data);
        }

        [Fact]
        public async Task Add()
        {
            var payload = new TodoDto
            {
                Name = "Dharamvir",
            };
            var response = await todoServices.Add(payload);

            Assert.Equal(200, response.StatusCode);
            Assert.NotNull(response.Data);
        }

        [Fact]
        public async Task Update()
        {
            var payload = new TodoDto
            {
                Id = 2,
                Name = "Dharamvir",
            };
            var response = await todoServices.Update(payload);

            Assert.Equal(200, response.StatusCode);
            Assert.NotNull(response.Data);
        }
    }
}
