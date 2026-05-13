namespace WebApi.Controllers;

using Infrastructure.Interface;
using Infrastructure.Dtos.GroupsDto;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Services;


[ApiController]
[Route("api/group")]
public class GroupController
{
    private readonly IGroupService _groupService;
    public GroupController(IGroupService groupService)
    {
        _groupService = groupService;
    }

    
    [HttpGet]
    public async Task<List<GetGroupDto>> GetGroupsAsync()
    {
        return await _groupService.GetGroupsAsync();
    }

    [HttpGet("{id}")]
    public async Task<Groups?> GetGroupByIdAsync(int id)
    {
        return await _groupService.GetGroupByIdAsync(id);
    }

    [HttpPost]
    public async Task<bool> AddGroupsAsync(Groups group)
    {
        return await _groupService.AddGroupsAsync(group);
    }

    [HttpPut("{id}")]
    public async Task<bool> UpdateGroupsAsync(int id, Groups group)
    {
        group.Id = id;
        return await _groupService.UpdateGroupAsync(group);
    }

    [HttpDelete("{id}")]
    public async Task<bool> DeleteGroupsAsync(int id)
    {
        return await _groupService.DeleteGroupAsync(id);
    }
}