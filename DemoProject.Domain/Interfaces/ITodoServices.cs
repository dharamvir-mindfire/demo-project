using DemoProject.Domain.Dtos;

namespace DemoProject.Domain.Interfaces
{
    public interface ITodoServices
    {
        Task<ResponseDto<List<TodoDto>>> GetAll();
        ResponseDto<TodoDto> Get(Int64 id);
        Task<ResponseDto<TodoDto>> Add(TodoDto payload);
        Task<ResponseDto<TodoDto>> Update(TodoDto payload);
        Task<ResponseDto<TodoDto>> Delete(Int64 id);
    }
}
