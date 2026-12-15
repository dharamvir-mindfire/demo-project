using DemoProject.Data.Models;
using DemoProject.Database;
using DemoProject.Domain.Dtos;
using DemoProject.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DemoProject.Infrastructure.Services;

public sealed class PersonServices : IPersonServices
{
    private readonly AppDbContext _context;

    public PersonServices(AppDbContext context)
    {
        _context = context;
    }

    public ResponseDto<List<PersonDto>> GetAll()
    {
        var persons = _context.Persons
            .Select(p => new PersonDto
            {
                Id = p.Id,
                Name = p.Name ?? string.Empty,
                Email = p.Email ?? string.Empty,
                PhoneNumber = p.PhoneNumber ?? string.Empty,
                Address = p.Address ?? string.Empty
            })
            .ToList();

        return new ResponseDto<List<PersonDto>>
        {
            StatusCode = 200,
            Data = persons
        };
    }

    public ResponseDto<PersonDto> Get(long id)
    {
        var person = _context.Persons.FirstOrDefault(p => p.Id == id);
        if (person is null)
        {
            return new ResponseDto<PersonDto> { StatusCode = 404, Message = "Person not found." };
        }

        return new ResponseDto<PersonDto>
        {
            StatusCode = 200,
            Data = new PersonDto
            {
                Id = person.Id,
                Name = person.Name ?? string.Empty,
                Email = person.Email ?? string.Empty,
                PhoneNumber = person.PhoneNumber ?? string.Empty,
                Address = person.Address ?? string.Empty
            }
        };
    }
    public ResponseDto<PersonDto> Add(PersonDto payload)
    {
        if (payload is null)
        {
            return new ResponseDto<PersonDto> { StatusCode = 400, Message = "Person payload is required." };
        }

        var entity = new Person
        {
            Name = payload.Name,
            Email = payload.Email,
            PhoneNumber = payload.PhoneNumber,
            Address = payload.Address,
        };

        var personType = new PersonType() { PersonId = entity.Id };

        _context.Persons.AddAsync(entity);
        _context.PersonTypes.Add(personType);
        _context.SaveChanges();

        payload.Id = entity.Id;
        return new ResponseDto<PersonDto>
        {
            StatusCode = 200,
            Data = payload,
            Message = "Person added successfully."
        };
    }

    public ResponseDto<PersonDto> Update(PersonDto payload)
    {
        if (payload is null)
        {
            return new ResponseDto<PersonDto> { StatusCode = 400, Message = "Person payload is required." };
        }

        var existing = _context.Persons.AsNoTracking().FirstOrDefault(p => p.Id == payload.Id);
        if (existing is null)
        {
            return new ResponseDto<PersonDto> { StatusCode = 404, Message = "Person not found." };
        }

        existing.Name = payload.Name;
        existing.Email = payload.Email;
        existing.PhoneNumber = payload.PhoneNumber;
        existing.Address = payload.Address;
        _context.SaveChanges();

        return new ResponseDto<PersonDto>
        {
            StatusCode = 200,
            Data = payload,
            Message = "Person updated successfully."
        };
    }

    public ResponseDto<PersonDto> Delete(long id)
    {
        var person = _context.Persons.FirstOrDefault(p => p.Id == id);
        if (person is null)
        {
            return new ResponseDto<PersonDto> { StatusCode = 404, Message = "Person not found." };
        }

        _context.Persons.Remove(person);
        _context.SaveChanges();

        return new ResponseDto<PersonDto>
        {
            StatusCode = 200,
            Message = "Person deleted successfully."
        };
    }
}
