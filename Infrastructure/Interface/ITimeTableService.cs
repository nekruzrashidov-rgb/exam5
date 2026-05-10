namespace Infrastructure.Interface;
using Domain.Models;
using Infrastructure.Dtos.TimTableDto;


public interface ITimeTableService
{
    Task<List<GetTimeTableDto>> GetTimeTable();
    Task<bool> AddTimeTable(TimeTable timeTable);
    Task<bool> UpdateTimeTable(TimeTable timeTable);
    Task<bool> DeleteTimeTable(int id);
}
