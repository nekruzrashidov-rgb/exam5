namespace WebApi.Controllers;

using Infrastructure.Interface;
using Infrastructure.Dtos.StudentsDto;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Services;


[ApiController]
[Route("api/student")]
public class StudentController
{
    private readonly IStudentService _studentService;
    public StudentController(IStudentService studentService)
    {
        _studentService = studentService;
    }


    [HttpGet]
    public async Task<List<GetStudentsDto>> GetStudentsAsync()
    {
        return await _studentService.GetStudentsAsync();
    }

    [HttpGet("with-avg")]
    public async Task<Students?> GetStudentAvgAsync(int id)
    {
        return await _studentService.GetStudentAvgAsync(id);
    }

    [HttpGet("{id}")]
    public async Task<Students?> GetStudentsByIdAsync(int id)
    {
        return await _studentService.GetStudentsByIdAsync(id);
    }

    [HttpPost]
    public async Task<bool> AddStudentsAsync(Students student)
    {
        return await _studentService.AddStudentsAsync(student);
    }

    [HttpPut("{id}")]
    public async Task<bool> UpdateStudentsAsync(int id, Students student)
    {
        student.Id = id;
        return await _studentService.UpdateStudentAsync(student);
    }

    [HttpDelete("{id}")]
    public async Task<bool> DeleteStudentsAsync(int id)
    {
        return await _studentService.DeleteStudentAsync(id);
    }

}