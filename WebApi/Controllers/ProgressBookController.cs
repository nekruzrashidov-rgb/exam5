namespace WebApi.Controllers;

using Infrastructure.Interface;
using Infrastructure.Dtos.StudentsDto;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Services;
using Infrastructure.Dtos.TimTableDto;
using Infrastructure.Dtos.ProgresBookDto;


[ApiController]
[Route("api/progressbook")]
public class ProgressBookController
{
    private readonly IProgressBook _progressBookService;
    public ProgressBookController(IProgressBook progressBookService)
    {
        _progressBookService = progressBookService;
    }


    [HttpGet]
    public async Task<List<GetProgresBookDto>> GetProgressBookAsync()
    {
        return await _progressBookService.GetProgressBook();
    }

    [HttpPost]
    public async Task<bool> AddProgressBookAsync(ProgressBook progressBook)
    {
        return await _progressBookService.AddProgressBook(progressBook);
    }

    [HttpPut("{id}")]
    public async Task<bool> UpdateProgressBookAsync(int id, ProgressBook progressBook)
    {
        progressBook.Id = id;
        return await _progressBookService.UpdateProgressBook(progressBook);
    }   

    [HttpDelete("{id}")]
    public async Task<bool> DeleteProgressBookAsync(int id)
    {
        return await _progressBookService.DeleteProgressBook(id);
    }
}