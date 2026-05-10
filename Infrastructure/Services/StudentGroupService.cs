namespace Infrastructure.Services;

using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Dtos.GroupsDto;
using Infrastructure.Dtos.StudentGoupDto;
using Infrastructure.Dtos.StudentsDto;
using Infrastructure.Interface;


public class StudentGroupService : IStudentGroups
{

    private readonly DataContext context = new();

    public async Task<List<GetStudentGroupDto>> GetStudentGroupsAsync()
    {
        await using var connection = context.GetConnection();
        connection.Open();

        const string sql = @"select Id, StudentId, GroupId from StudentGroups";
        return (await connection.QueryAsync<GetStudentGroupDto>(sql)).ToList();
    }

    public async Task<bool> AddStudentGroupAsync(StudentGroups StudentGroups)
    {
        using var connection = context.GetConnection();
        connection.Open();


        if(StudentGroups.Id <= 0)
        {
            System.Console.WriteLine("Id must be greater than 0.");
            return false;
        }

        const string checkSql = "select from StudentGroups where Id = @Id";
        var exists = await connection.ExecuteScalarAsync<int>(checkSql, StudentGroups);

        if (exists > 0)
        {
            System.Console.WriteLine("StudentGroup with this Id already exists.");
            return false;
        }

        const string sql = "insert into StudentGroups (StudentId, GroupId, JoinedDate) values (@StudentId, @GroupId, @JoinedDate)";
        await connection.ExecuteAsync(sql, new { StudentId = StudentGroups.StudentId, GroupId = StudentGroups.GroupId, JoinedDate = StudentGroups.JoinedDate });
        return true;
    }

    public async Task<bool> DeleteStudentGroupAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = "delete from StudentGroups where id = @Id";
        var res = await connection.ExecuteAsync(sql, new { Id = id });

        if (res == 0)
        {
            Console.WriteLine("StudentGroup with given Id not found.");
            return false;
        }
        return true;
    }

}

