namespace WebApi.Controllers;

using Infrastructure.Interface;
using Infrastructure.Dtos.StudentsDto;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Services;
using Infrastructure.Dtos.TimTableDto;

[ApiController]
[Route("api/timetable")]
public class TimeTableController
{
    private readonly ITimeTableService _timeTableService;
    
    public TimeTableController(ITimeTableService timeTableService)
    {
        _timeTableService = timeTableService;
    }
    

    [HttpGet]
    public async Task<List<GetTimeTableDto>> GetTimeTableAsync()
    {
        return await _timeTableService.GetTimeTable();
    }

    [HttpPost]
    public async Task<bool> AddTimeTableAsync(TimeTable timeTable)
    {
        return await _timeTableService.AddTimeTable(timeTable);
    }

    [HttpPut("{id}")]
    public async Task<bool> UpdateTimeTableAsync(int id, TimeTable timeTable)
    {
        timeTable.Id = id;
        return await _timeTableService.UpdateTimeTable(timeTable);
    }   

    [HttpDelete("{id}")]
    public async Task<bool> DeleteTimeTableAsync(int id)
    {
        return await _timeTableService.DeleteTimeTable(id);
    }
}