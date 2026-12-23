using DemoProject.Domain.Dtos;

namespace DemoProject.Domain.Interfaces
{
    public interface IPersonServices
    {
        Task<ResponseDto<List<PersonDto>>> GetAll();
        ResponseDto<PersonDto> Get(Int64 id);
        Task<ResponseDto<PersonDto>> Add(PersonDto payload);
        Task<ResponseDto<PersonDto>> Update(PersonDto payload);
        ResponseDto<PersonDto> Delete(Int64 id);
    }
}
