namespace Infrastructure.Interface;
using Domain.Models;
using Infrastructure.Dtos;
using Infrastructure.Dtos.GroupsDto;

public interface IGroupService
{
    Task<List<GetGroupDto>> GetGroupsAsync();
    Task<Groups?> GetGroupByIdAsync(int id);
    Task<bool> AddGroupsAsync(Groups group);
    Task<bool> UpdateGroupAsync(Groups group);
    Task<bool> DeleteGroupAsync(int id);

}
