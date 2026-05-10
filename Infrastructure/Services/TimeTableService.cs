namespace Infrastructure.Services;

using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Dtos.StudentsDto;
using Infrastructure.Dtos.TimTableDto;
using Infrastructure.Interface;

public class TimeTableService : ITimeTableService
{
    private readonly DataContext context = new();

    public async Task<List<GetTimeTableDto>> GetTimeTable()
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = @"select Id, GroupId, DayOfWeek, FromTime, ToTime, CreatedDate, UpdatedDate from TimeTable";
        var result = await connection.QueryAsync<GetTimeTableDto>(sql);
        return result.ToList();
    }

    public async Task<bool> AddTimeTable(TimeTable timeTable)
    {
        using var connection = context.GetConnection();
        connection.Open();

        if(timeTable.GroupId <= 0 || timeTable.DayOfWeek <= 0)
        {
            System.Console.WriteLine("GroupId and DayOfWeek must be greater than 0.");
            return false;
        }

        const string checkSql = "select from TimeTable where GroupId = @GroupId and DayOfWeek = @DayOfWeek";
        var exists = await connection.ExecuteScalarAsync<int>(checkSql, timeTable);

        if (exists > 0)
        {
            System.Console.WriteLine("A time table entry already exists for this group and day.");
            return false;   
        }

        const string sql = "insert into TimeTable (GroupId, DayOfWeek, FromTime, ToTime, CreatedDate, UpdatedDate) values (@GroupId, @DayOfWeek, @FromTime, @ToTime, @CreatedDate, @UpdatedDate)";
        await connection.ExecuteAsync(sql, new { GroupId = timeTable.GroupId, DayOfWeek = timeTable.DayOfWeek, FromTime = timeTable.FromTime, ToTime = timeTable.ToTime, CreatedDate = timeTable.CreatedDate, UpdatedDate = timeTable.UpdatedDate });
        return true;

    }

    public async Task<bool> UpdateTimeTable(TimeTable timeTable)
    {
        using var connection = context.GetConnection();
        connection.Open();

        if(timeTable.Id <= 0 || timeTable.GroupId <= 0 || timeTable.DayOfWeek <= 0)
        {
            System.Console.WriteLine("Id, GroupId and DayOfWeek must be greater than 0.");
            return false;
        }

        const string checkSql = "select from TimeTable where Id = @Id";
        var exists = await connection.ExecuteScalarAsync<int>(checkSql, timeTable);

        if (exists == 0)
        {
            System.Console.WriteLine("TimeTable with this Id does not exist.");
            return false;   
        }

        const string sql = "update TimeTable set GroupId = @GroupId, DayOfWeek = @DayOfWeek, FromTime = @FromTime, ToTime = @ToTime, UpdatedDate = @UpdatedDate where Id = @Id";
        await connection.ExecuteAsync(sql, new { Id = timeTable.Id, GroupId = timeTable.GroupId, DayOfWeek = timeTable.DayOfWeek, FromTime = timeTable.FromTime, ToTime = timeTable.ToTime, UpdatedDate = timeTable.UpdatedDate });
        return true;
    }

    public async Task<bool> DeleteTimeTable(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = "delete from TimeTable where Id = @Id";
        await connection.ExecuteAsync(sql, new { Id = id });
        return true;
    }

}

