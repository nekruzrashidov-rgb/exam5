namespace Infrastructure.Services;

using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Dtos.GroupsDto;
using Infrastructure.Dtos.StudentGoupDto;
using Infrastructure.Dtos.StudentsDto;
using Infrastructure.Interface;
using Microsoft.Extensions.Logging;

public class StudentGroupService(DataContext context, ILogger<StudentGroupService> _logger) : IStudentGroups
{


    public async Task<List<GetStudentGroupDto>> GetStudentGroupsAsync()
    {
        try
        {
            await using var connection = context.GetConnection();
            connection.Open();

            const string sql = @"select Id, StudentId, GroupId from StudentGroups";
            return (await connection.QueryAsync<GetStudentGroupDto>(sql)).ToList();

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving student groups");
            return new List<GetStudentGroupDto>();
        }
    }

    public async Task<bool> AddStudentGroupAsync(StudentGroups StudentGroups)
    {
        try
        {
            using var connection = context.GetConnection();
            connection.Open();


            if (StudentGroups.Id <= 0)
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


        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding student group");
            return false;
        }
    }

    public async Task<bool> DeleteStudentGroupAsync(int id)
    {
        try
        {

            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            const string sql = "delete from StudentGroups where id = @Id";
            var res = await connection.ExecuteAsync(sql, new { Id = id });

            if (res == 0)
            {
                Console.WriteLine("StudentGroup with given Id not found.");
                return false;
            }
            return true;
        }

        catch (Exception ex)
        {

            _logger.LogError(ex, "Error deleting student group with Id: {StudentGroupId}", id);
            return false;
        }
    }

}

