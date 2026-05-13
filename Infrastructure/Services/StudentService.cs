namespace Infrastructure.Services;

using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Dtos.StudentsDto;
using Infrastructure.Interface;
using Microsoft.Extensions.Logging;


public class StudentService(DataContext context, ILogger<StudentService> _logger) : IStudentService
{

    public async Task<List<GetStudentsDto>> GetStudentsAsync()
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            const string sql = @"select Id, FirstName, LastName, Phone, Email from students";
            var students = await connection.QueryAsync<GetStudentsDto>(sql);
            return students.ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving students");
            return new List<GetStudentsDto>();
        }
    }

    public async Task<Students?> GetStudentsByIdAsync(int id)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            var sql = @"select * from students where Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<Students>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving student with Id: {StudentId}", id);
            return null;
        }
    }

    public async Task<bool> AddStudentsAsync(Students student)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            if (string.IsNullOrWhiteSpace(student.FirstName) || string.IsNullOrWhiteSpace(student.LastName) ||
               string.IsNullOrWhiteSpace(student.Phone) || string.IsNullOrWhiteSpace(student.Email))
            {
                System.Console.WriteLine("All fields are required.");
                return false;
            }

            const string checkSql = "select count(1) from students where Email = @Email or Phone = @Phone";
            var exists = await connection.ExecuteScalarAsync<int>(checkSql, student);

            if (exists > 0)
            {
                System.Console.WriteLine("Student with this Email or Phone already exists.");
                return false;
            }

            const string sql = "insert into students (FirstName, LastName, Phone, Email, CreatedDate) values (@FirstName, @LastName, @Phone, @Email, @CreatedDate)";

            await connection.ExecuteAsync(sql, student);
            return true;
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding student");
            return false;
        }
    }

    public async Task<bool> UpdateStudentAsync(Students student)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            if (string.IsNullOrWhiteSpace(student.FirstName) || string.IsNullOrWhiteSpace(student.LastName) ||
               string.IsNullOrWhiteSpace(student.Phone) || string.IsNullOrWhiteSpace(student.Email))
            {
                _logger.LogError("All fields are required.");
                return false;
            }

            const string sql = @"update students set FirstName = @FirstName, LastName = @LastName, 
                            Phone = @Phone, Email = @Email, CreatedDate = @CreatedDate 
                            where Id = @Id";

            var result = await connection.ExecuteAsync(sql, student);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating student with Id: {StudentId}", student.Id);
            return false;
        }
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            const string sql = "delete from students where Id = @Id";
            var result = await connection.ExecuteAsync(sql, new { Id = id });
            return true;
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting student with Id: {StudentId}", id);
            return false;
        }
    }

    public async Task<Students?> GetStudentAvgAsync(int id)
    {
        try
        {
            await using var connection = context.GetConnection();
            await connection.OpenAsync();

            const string sql = @"select s.Id, s.FirstName, avg(p.Grade) as Avg from Students s
                            join ProgressBook p on s.Id = p.StudentId
                            where s.Id = @Id
                            group by s.Id, s.FirstName";
            return await connection.QueryFirstOrDefaultAsync<Students>(sql, new { Id = id });

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving student average with Id: {StudentId}", id);
            return null;
        }
    }

}