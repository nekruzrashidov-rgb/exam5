namespace Infrastructure.Services;

using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Dtos.ProgresBookDto;
using Infrastructure.Dtos.StudentsDto;
using Infrastructure.Dtos.TimTableDto;
using Infrastructure.Interface;
using Microsoft.Extensions.Logging;


public class ProgressBookService(DataContext context, ILogger<ProgressBookService> _logger) : IProgressBook
{
    public async Task<List<GetProgresBookDto>> GetProgressBook()
    {
        try
        {
            using var connection = context.GetConnection();
            connection.Open();

            const string sql = @"select Id, GroupId, StudentId, Grade from ProgressBook";
            var result = await connection.QueryAsync<GetProgresBookDto>(sql);
            return result.ToList();
        }
        catch (System.Exception)
        {
            _logger.LogError("Error retrieving progress book");
            return new List<GetProgresBookDto>();
        }
    }

    public async Task<bool> AddProgressBook(ProgressBook progressBook)
    {
        try
        {
            using var connection = context.GetConnection();
            connection.Open();

            if (progressBook.GroupId <= 0 || progressBook.StudentId <= 0)
            {
                System.Console.WriteLine("GroupId and StudentId must be greater than 0.");
                return false;
            }

            const string sql = "insert into ProgressBook (GroupId, StudentId, Grade, IsAttended, Date, Notes, LateMinutes) values (@GroupId, @StudentId, @Grade, @IsAttended, @Date, @Notes, @LateMinutes)";
            await connection.ExecuteAsync(sql, new { GroupId = progressBook.GroupId, StudentId = progressBook.StudentId, Grade = progressBook.Grade, IsAttended = progressBook.IsAttended, Date = progressBook.Date, Notes = progressBook.Notes, LateMinutes = progressBook.LateMinutes });
            return true;
        }

        
        catch (System.Exception)
        {
            _logger.LogError("Error adding progress book");
            return false;
        }
    }

    public async Task<bool> UpdateProgressBook(ProgressBook progressBook)
    {
        try
        {
            using var connection = context.GetConnection();
        connection.Open();

        if (progressBook.Id <= 0 || progressBook.GroupId <= 0 || progressBook.StudentId <= 0)
        {
            System.Console.WriteLine("Id, GroupId and StudentId must be greater than 0.");
            return false;
        }

        const string sql = "update ProgressBook set GroupId = @GroupId, StudentId = @StudentId, Grade = @Grade, IsAttended = @IsAttended, Date = @Date, Notes = @Notes, LateMinutes = @LateMinutes where Id = @Id";
        await connection.ExecuteAsync(sql, new { Id = progressBook.Id, GroupId = progressBook.GroupId, StudentId = progressBook.StudentId, Grade = progressBook.Grade, IsAttended = progressBook.IsAttended, Date = progressBook.Date, Notes = progressBook.Notes, LateMinutes = progressBook.LateMinutes });
        return true;
        }
        catch (System.Exception)
        {
            _logger.LogError("Error updating progress book with Id: {ProgressBookId}", progressBook.Id);
            return false;
        }
    }

    public async Task<bool> DeleteProgressBook(int id)
    {
        
        try
        {
            using var connection = context.GetConnection();
            connection.Open();

            const string sql = "delete from ProgressBook where Id = @Id";
            await connection.ExecuteAsync(sql, new { Id = id });
            return true;
        }


        catch (System.Exception)
        {
            _logger.LogError("Error deleting progress book with Id: {ProgressBookId}", id);
            return false;
        }
    }
}
