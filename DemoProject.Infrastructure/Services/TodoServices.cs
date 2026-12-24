using DemoProject.Data.Models;
using DemoProject.Database;
using DemoProject.Domain.Dtos;
using DemoProject.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DemoProject.Infrastructure.Services;

public sealed class TodoServices(AppDbContext _context, IAzureBlobService _azureBlobService) : ITodoServices
{
    public async Task<ResponseDto<List<TodoDto>>> GetAll()
    {
        var todos = _context.Todos
            .Select(p => new TodoDto
            {
                Id = p.Id,
                Name = p.Name ?? string.Empty,
                FileName = p.FileName ?? string.Empty,
            })
            .ToList();
        foreach (var item in todos)
        {
            if (item.FileName != null)
            {
                item.FileUrl = await _azureBlobService.GenerateTemporaryUrlAsync(item.FileName);
            }
        }
        return new ResponseDto<List<TodoDto>>
        {
            StatusCode = 200,
            Data = todos
        };
    }

    public ResponseDto<TodoDto> Get(long id)
    {
        var todo = _context.Todos.FirstOrDefault(p => p.Id == id);
        if (todo is null)
        {
            return new ResponseDto<TodoDto> { StatusCode = 404, Message = "Todo not found." };
        }

        return new ResponseDto<TodoDto>
        {
            StatusCode = 200,
            Data = new TodoDto
            {
                Id = todo.Id,
                Name = todo.Name ?? string.Empty,
            }
        };
    }
    public async Task<ResponseDto<TodoDto>> Add([FromForm] TodoDto payload)
    {
        if (payload is null)
        {
            return new ResponseDto<TodoDto> { StatusCode = 400, Message = "Todo payload is required." };
        }
        string? filename = null;
        if (payload.File != null)
        {
            filename = await _azureBlobService.UploadFileAsync(payload.File);
        }
        var entity = new Todo
        {
            Name = payload.Name,
            FileName = filename
        };

        await _context.Todos.AddAsync(entity);
        _context.SaveChanges();

        payload.Id = entity.Id;
        return new ResponseDto<TodoDto>
        {
            StatusCode = 200,
            Data = payload,
            Message = "Todo added successfully."
        };
    }

    public async Task<ResponseDto<TodoDto>> Update(TodoDto payload)
    {
        if (payload is null)
        {
            return new ResponseDto<TodoDto> { StatusCode = 400, Message = "Todo payload is required." };
        }

        var existing = _context.Todos.FirstOrDefault(p => p.Id == payload.Id);
        if (existing is null)
        {
            return new ResponseDto<TodoDto> { StatusCode = 404, Message = "Todo not found." };
        }
        if (payload.File != null)
        {
            if (existing.FileName != null)
            {
                await _azureBlobService.DeleteFileAsync(existing.FileName);
            }
            existing.FileName = await _azureBlobService.UploadFileAsync(payload.File);
        }
        existing.Name = payload.Name;
        _context.Update(existing);
        _context.SaveChanges();

        return new ResponseDto<TodoDto>
        {
            StatusCode = 200,
            Data = payload,
            Message = "Todo updated successfully."
        };
    }

    public async Task<ResponseDto<TodoDto>> Delete(long id)
    {
        var todo = _context.Todos.FirstOrDefault(p => p.Id == id);
        if (todo is null)
        {
            return new ResponseDto<TodoDto> { StatusCode = 404, Message = "Todo not found." };
        }
        if (todo.FileName != null)
        {
            await _azureBlobService.DeleteFileAsync(todo.FileName);
        }
        _context.Todos.Remove(todo);
        _context.SaveChanges();

        return new ResponseDto<TodoDto>
        {
            StatusCode = 200,
            Message = "Todo deleted successfully."
        };
    }
}
