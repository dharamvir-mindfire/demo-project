using Microsoft.AspNetCore.Http;

namespace DemoProject.Domain.Dtos
{
    public class TodoDto
    {
        public Int64 Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public IFormFile? File { get; set; }
    }
}
