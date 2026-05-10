namespace Infrastructure.Interface;
using Domain.Models;
using Infrastructure.Dtos.StudentsDto;

public interface IStudentService
{
    Task<List<GetStudentsDto>> GetStudentsAsync();
    Task<Students?> GetStudentsByIdAsync(int id);
    Task<bool> AddStudentsAsync(Students student);
    Task<bool> UpdateStudentAsync(Students student);
    Task<bool> DeleteStudentAsync(int id);
    Task<Students?> GetStudentAvgAsync(int id);
}