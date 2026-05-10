namespace Infrastructure.Services;

using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Dtos.GroupsDto;
using Infrastructure.Interface;

public class GroupService : IGroupService
{
    private readonly DataContext context = new(); 

    public async Task<List<GetGroupDto>> GetGroupsAsync()
    {
        await using var connection = context.GetConnection();
        await connection.OpenAsync();

        const string sql = @"select Id, Name, CreatedDate from Groups order by Id";
        var result = await connection.QueryAsync<GetGroupDto>(sql);
        return result.ToList();
    }

    public async Task<Groups?> GetGroupByIdAsync(int id)
    {
        await using var connection = context.GetConnection();
        await connection.OpenAsync();

        var sql = @"select * from groups where Id = @Id";
        return await connection.QueryFirstOrDefaultAsync<Groups>(sql, new { Id = id });
    }

    public async Task<bool> AddGroupsAsync(Groups group)
    {
        await using var connection = context.GetConnection();
        await connection.OpenAsync();

        if (string.IsNullOrWhiteSpace(group.Name))
        {
            System.Console.WriteLine("Group name is required.");
            return false;
        }

        const string checkSql = "select count(1) from groups where Name = @Name";
        var exists = await connection.ExecuteScalarAsync<int>(checkSql, group);

        if (exists > 0)
        {
            System.Console.WriteLine("Group with this name already exists.");
            return false;
        }

        const string sql = """
            insert into groups (Name, StartDate, EndDate, CreatedDate) 
            values (@Name, @StartDate, @EndDate, @CreatedDate)
            """;

        await connection.ExecuteAsync(sql, group);
        return true;
    }

    public async Task<bool> UpdateGroupAsync(Groups group)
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
        return result > 0;
    }

    public async Task<bool> DeleteGroupAsync(int id)
    {
        await using var connection = context.GetConnection();
        await connection.OpenAsync();

        const string sql = "delete from groups where id = @Id";
        var res = await connection.ExecuteAsync(sql, new { Id = id });

        if (res == 0)
        {
            Console.WriteLine("Group with given Id not found.");
            return false;
        }

        return true;
    }
}