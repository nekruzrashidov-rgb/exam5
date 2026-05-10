namespace Infrastructure.Services;

using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Dtos.StudentsDto;
using Infrastructure.Interface;

public class StudentService : IStudentService
{
    private readonly DataContext context = new();

    public async Task<List<GetStudentsDto>> GetStudentsAsync()
    {
        await using var connection = context.GetConnection();
        await connection.OpenAsync();

        const string sql = @"select Id, FirstName, LastName, Phone 
                        from Students 
                        order by Id";
         
        var result = await connection.QueryAsync<GetStudentsDto>(sql);
        return result.ToList();
    }

    public async Task<Students?> GetStudentsByIdAsync(int id)
    {
        await using var connection = context.GetConnection();
        await connection.OpenAsync();

        var sql = @"select * from students where Id = @Id";
        return await connection.QueryFirstOrDefaultAsync<Students>(sql, new { Id = id });
    }

    public async Task<bool> AddStudentsAsync(Students student)
    {
        await using var connection = context.GetConnection();
        await connection.OpenAsync();

        if(string.IsNullOrWhiteSpace(student.FirstName) || string.IsNullOrWhiteSpace(student.LastName) || 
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

    public async Task<bool> UpdateStudentAsync(Students student)
    {
        await using var connection = context.GetConnection();
        await connection.OpenAsync();

        if(string.IsNullOrWhiteSpace(student.FirstName) || string.IsNullOrWhiteSpace(student.LastName) || 
           string.IsNullOrWhiteSpace(student.Phone) || string.IsNullOrWhiteSpace(student.Email))
        {
            System.Console.WriteLine("All fields are required.");
            return false;
        }
        
        const string sql = @"update students set FirstName = @FirstName, LastName = @LastName, 
                            Phone = @Phone, Email = @Email, CreatedDate = @CreatedDate 
                            where Id = @Id";
        
        var result = await connection.ExecuteAsync(sql, student);
        return result > 0;
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {   
        await using var connection = context.GetConnection();
        await connection.OpenAsync();

        const string sql = "delete from students where id = @Id";
        var res = await connection.ExecuteAsync(sql, new { Id = id });
        
        if (res == 0)
        {
            Console.WriteLine("Student with given Id not found.");
            return false;
        }

        return true;
    }

    public async Task<Students?> GetStudentAvgAsync(int id)
    {
        await using var connection = context.GetConnection();
        await connection.OpenAsync();

        const string sql = @"select s.Id, s.FirstName, avg(p.Grade) as Avg from Students s
                            join ProgressBook p on s.Id = p.StudentId
                            where s.Id = @Id
                            group by s.Id, s.FirstName";
        return await connection.QueryFirstOrDefaultAsync<Students>(sql, new { Id = id });
    }

}