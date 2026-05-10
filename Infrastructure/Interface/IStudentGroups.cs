namespace Infrastructure.Interface;
using Domain.Models;
using Infrastructure.Dtos.StudentGoupDto;


public interface IStudentGroups
{
    Task<List<GetStudentGroupDto>> GetStudentGroupsAsync(); 
    Task<bool> AddStudentGroupAsync(StudentGroups StudentGroups);
    Task<bool> DeleteStudentGroupAsync(int id);
}
