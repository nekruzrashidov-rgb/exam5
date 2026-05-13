namespace Infrastructure.Services;

using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Dtos.GroupsDto;
using Infrastructure.Interface;
using Microsoft.Extensions.Logging;


public class GroupService(DataContext context,  ILogger<GroupService> _logger) : IGroupService
{
    
    public async Task<List<GetGroupDto>> GetGroupsAsync()
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();


            var sql = @"select Id, Name, StartDate, EndDate from groups";


            var groups = await connection.QueryAsync<GetGroupDto>(sql);
            return groups.ToList();
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving groups");
            return new List<GetGroupDto>();
        }
    }



    public async Task<Groups?> GetGroupByIdAsync(int id)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            const string sql = @"select Id, Name, StartDate, EndDate from groups where Id = @Id";
            var group = await connection.QuerySingleOrDefaultAsync<Groups>(sql, new { Id = id });
            return group;
        }


        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving group by Id");
            return null;
        }
    }



    public async Task<bool> AddGroupsAsync(Groups group)
    {
        await using var connection = context.GetConnection();
        _logger.LogInformation("Adding new group: {GroupName}", group.Name);


        try
        {
            connection.Open();
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, "Error opening database connection");
            return false;
        }


        if (string.IsNullOrWhiteSpace(group.Name))
        {
            System.Console.WriteLine("Name is required.");
            return false;
        }

        const string sql = @"insert into groups (Name, StartDate, EndDate) 
                                values (@Name, @StartDate, @EndDate)";

        try
        {
            await connection.ExecuteAsync(sql, group);
            return true;
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding group");
            return false;
        }
    }



    public async Task<bool> UpdateGroupAsync(Groups group)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            if (string.IsNullOrWhiteSpace(group.Name))
            {
                System.Console.WriteLine("Name is required.");
                return false;
            }

            const string sql = @"update groups set Name = @Name, StartDate = @StartDate, 
                            EndDate = @EndDate where Id = @Id";

            var result = await connection.ExecuteAsync(sql, group);
            return true;
        }

        catch (System.Exception)
        {
            _logger.LogError("Error updating group with Id: {GroupId}", group.Id);
            return false;
        }
    }


    public async Task<bool> DeleteGroupAsync(int id)
    {

        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            const string sql = @"delete from groups where Id = @Id";
            await connection.ExecuteAsync(sql, new { Id = id });
            return true;
        }


        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting group");
            return false;
        }
    }
}