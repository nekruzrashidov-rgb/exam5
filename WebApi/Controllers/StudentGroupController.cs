namespace WebApi.Controllers;

using Infrastructure.Interface;
using Infrastructure.Dtos.StudentGoupDto;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Services;


[ApiController]
[Route("api/studentgroup")]
public class StudentGroupsController
{
    private readonly IStudentGroups _studentGroups;
    public StudentGroupsController(IStudentGroups studentGroups)
    {
        _studentGroups = studentGroups;
    }


    [HttpGet]
    public async Task<List<GetStudentGroupDto>> GetStudentGroupsAsync()
    {
        return await _studentGroups.GetStudentGroupsAsync();
    }

    [HttpPost]
    public async Task<bool> AddStudentGroupsAsync(StudentGroups studentGroup)
    {
        return await _studentGroups.AddStudentGroupAsync(studentGroup);
    }

    [HttpDelete("{id}")]
    public async Task<bool> DeleteStudentGroupsAsync(int id)
    {
        return await _studentGroups.DeleteStudentGroupAsync(id);
    }
}